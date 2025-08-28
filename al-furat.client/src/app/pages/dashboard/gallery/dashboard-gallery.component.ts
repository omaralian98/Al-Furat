import {Component, OnInit, signal} from '@angular/core';
import {GalleryService, LanguageService, ToastService} from '../../../services';
import {
  CreateGalleryItem,
  CreateTeamMember,
  GalleryItem,
  LanguageCode, parseLanguageCode,
  UpdateGalleryItem,
  UploadImage
} from '../../../models';
import {NgxMasonryOptions} from 'ngx-masonry';
import {catchError, finalize, tap} from 'rxjs/operators';
import {firstValueFrom, Observable, of} from 'rxjs';
import {faPlus, faTimes, faUpload} from '@fortawesome/free-solid-svg-icons';
import {GalleryConfiguration} from '../../../models/GalleryConfiguration';

@Component({
  selector: 'app-dashboard-gallery',
  templateUrl: './dashboard-gallery.component.html',
  styleUrls: ['./dashboard-gallery.component.css', '../dashboard.component.css'],
  standalone: false
})
export class DashboardGalleryComponent implements OnInit {
  galleryItems: GalleryItem[] = [];
  isLoading = signal<boolean>(true);


  selectedItem= signal<GalleryItem | undefined>(undefined);
  newItem= signal<CreateGalleryItem | undefined>(undefined);

  showForm= signal<boolean>(false);
  isSubmitting = signal<boolean>(false);

  masonryOptions = signal<GalleryConfiguration | undefined>(undefined);

  uploadImage: UploadImage | undefined = undefined;
  imagePreviewUrl: string | undefined = undefined;

  uploadSubImages: UploadImage[] = []
  subImagesPreviewUrl: string[] = [];

  constructor(private galleryService: GalleryService,
              private toastService: ToastService,
              private languageService: LanguageService
  ) {
    this.resetForm();
  }

  ngOnInit(): void {
    this.galleryService.getGalleryConfiguration().pipe(
      tap((config) => {
        this.masonryOptions.set(config);
        if (config) {
          this.optionEntries = (Object.keys(config) as Array<keyof GalleryConfiguration>).map((key) => {
            const v = (config as any)[key];
            const t = typeof v;
            const type: 'number' | 'boolean' | 'text' =
              t === 'number' ? 'number' : t === 'boolean' ? 'boolean' : 'text';
            return {key, type};
          });
        }
      }),
      catchError((err) => {
        this.toastService.showError(err?.toString?.() ?? 'Failed to load gallery configuration');
        return of(undefined);
      })
    ).subscribe(() => {
      this.isLoading.set(false);
    });
  }

  optionEntries: Array<{ key: keyof GalleryConfiguration; type: 'number' | 'boolean' | 'text' }> = [];

  getOption<K extends keyof GalleryConfiguration>(key: K): GalleryConfiguration[K] | undefined {
    const cfg = this.masonryOptions();
    return cfg ? (cfg as any)[key] : undefined;
  }

  keyToString<K extends keyof GalleryConfiguration>(key: K): string {
    return String(key);
  }

  asBool(v: unknown): boolean {
    return v === true;
  }

  setOption<K extends keyof GalleryConfiguration>(
    key: K,
    value: GalleryConfiguration[K] | null | '',
    coerceNumber = false
  ): void {
    const next =
      value === '' || value === null
        ? undefined
        : (coerceNumber ? (Number(value) as unknown as GalleryConfiguration[K]) : value);

    this.masonryOptions.update(prev => ({
      ...(prev ?? {}),
      [key]: next as GalleryConfiguration[K]
    }));
  }

  reload() {
    this.isLoading.set(true);
    setTimeout(() => this.isLoading.set(false), 500);
  }

  save(): void {
    const options = this.masonryOptions();
    if (!options) {
      this.toastService.showError('No configuration to save');
      return;
    }

    this.isSubmitting.set(true);
    this.galleryService.setGalleryConfiguration(options).pipe(
      finalize(() => this.isSubmitting.set(false))
    ).subscribe({
      next: (updated) => {
        this.masonryOptions.set(updated);
        this.reload();
        this.toastService.showSuccess('Configuration saved successfully');
      },
      error: (err) => {
        const msg = err?.message ?? err?.toString?.() ?? 'Failed to save configuration';
        this.toastService.showError(msg);
      }
    });
  }

  showAddItemForm(): void {
    this.resetForm();
    this.showForm.set(true);
  }

  addTranslation(): void {
    if (this.newItem()!.translations === undefined) {
      this.newItem()!.translations = [];
    }
    this.newItem()!.translations!.push({
      languageCode: LanguageCode.En,
      text: ''
    });
  }

  removeTranslation(index: number): void {
    if (this.newItem()!.translations!.length >= 0 && index >= 0) {
      this.newItem()!.translations!.splice(index, 1);
    }
  }

  updateDisplayOrder(value: number): void {
    const item = this.newItem();
    if (item) {
      item.displayOrder = value;
      this.newItem.set({...item});
    }
  }

  updateLanguageCode(index: number, value: string): void {
    const item = this.newItem()!;
    if (item && item.translations) {
      item.translations[index].languageCode = parseLanguageCode(value)!;
      this.newItem.set({...item});
    }
  }

  cancelForm(): void {
    this.showForm.set(false);
    this.selectedItem.set(undefined);
    this.resetForm();
  }

  saveItem(): void {
    this.isSubmitting.set(true);

    let request$: Observable<any>;
    let isUpdate = this.selectedItem();
    if (isUpdate) {
      request$ = this.updateItem();
    } else {
      request$ = this.createItem();
    }

    request$.pipe(
      finalize(() => {
        this.isSubmitting.set(false);

        this.toastService.showSuccess(
          isUpdate
            ? 'DASHBOARD.GALLERY.MESSAGES.UPDATED_SUCCESS'
            : 'DASHBOARD.GALLERY.MESSAGES.CREATED_SUCCESS'
        );
      })
    ).subscribe({
      error: (error) => {
        this.toastService.showError(error?.toString?.() ?? 'Failed to save gallery item');
      }
    });
  }

  createItem(): Observable<GalleryItem | undefined> {
    const item: CreateGalleryItem = {
      displayOrder: this.newItem()?.displayOrder || 0,
      image: this.uploadImage || undefined,
      subImages: this.uploadSubImages,
      translations: this.newItem()?.translations || []
    };

    return this.galleryService.createGalleryItem(item).pipe(
      tap((createdItem) => {
        this.galleryItems.push(createdItem);
        this.resetForm();
        this.reload();
      })
    );
  }

  updateItem(): Observable<GalleryItem | undefined> {
    if (!this.selectedItem()) {
      return of(undefined);
    }

    const item: UpdateGalleryItem = {
      id: this.selectedItem()?.id!,
      displayOrder: this.newItem()?.displayOrder || 0,
      existingImage: this.selectedItem()?.image || undefined,
      imageToReplace: this.uploadImage || undefined,
      existingSubImages: this.selectedItem()?.subImages,
      subImagesToAdd: this.uploadSubImages,
      translations: this.newItem()?.translations || []
    };

    if (this.uploadImage) {
      item.imageToReplace = this.uploadImage;
      item.existingImage = undefined;
    }

    return this.galleryService.updateGalleryItem(item).pipe(
      tap((updatedItem) => {
        const index = this.galleryItems.findIndex(i => i.id === updatedItem.id);
        if (index !== -1) {
          this.galleryItems[index] = updatedItem;
        }
        this.resetForm();
        this.reload();
      })
    );
  }

  deleteItem(itemId: number): void {
    if (confirm('Are you sure you want to delete this gallery item?')) {
      this.galleryService.deleteGalleryItem(itemId).subscribe({
        next: () => {
          this.toastService.showSuccess('DASHBOARD.GALLERY.MESSAGES.DELETED_SUCCESS');
          this.showForm.set(false);
          this.reload();
        },
        error: (error) => {
          this.toastService.showError('DASHBOARD.GALLERY.MESSAGES.DELETED_SUCCESS');
        }
      });
    }
  }

  onImageUpload(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.uploadImage = {
        file: file,
        altText: file.name,
        caption: `Gallery image`
      };

      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.imagePreviewUrl = e.target.result;
      };
      reader.readAsDataURL(file);
    }
  }

  onSubImageUpload(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.uploadSubImages.push({
        file: file,
        altText: file.name,
        caption: `Gallery image`
      });

      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.subImagesPreviewUrl.push(e.target.result);
      };
      reader.readAsDataURL(file);
    }
  }

  removeGalleryImage(): void {
    this.uploadImage = undefined;
    if (this.selectedItem()){
      this.selectedItem()!.image = undefined;
    }
    this.imagePreviewUrl = undefined;
  }

  removeGallerySubImage(index: number): void {
    this.subImagesPreviewUrl.splice(index, 1);
    this.uploadSubImages.splice(index, 1);
    if (this.selectedItem() && this.selectedItem()!.subImages){
      this.selectedItem()!.subImages!.splice(index, 1);
    }
  }

  private resetForm(): void {
    this.showForm.set(false);
    this.newItem.set({
      displayOrder: 0,
      image: undefined,
      subImages: [],
      translations: []
    });
    this.selectedItem.set(undefined);
    this.imagePreviewUrl = undefined;
    this.subImagesPreviewUrl = [];
    this.uploadImage = undefined;
    this.uploadSubImages = [];

  }


  async openEditForm(id: number) {
    const item = await this.fetchGalleryItem(id);
    this.selectedItem.set(item);
    if (item !== undefined) {

      this.galleryItems.push(item);
      if (item.image) {
        this.imagePreviewUrl = item.image.url;
      } else {
        this.imagePreviewUrl = undefined;
        this.uploadImage = undefined;
      }
      if (item.subImages && item.subImages.length > 0) {
        this.subImagesPreviewUrl = item.subImages.map(subImage => subImage.url);
      } else {
        this.subImagesPreviewUrl = [];
        this.uploadSubImages = [];
      }

      this.newItem.set({
        displayOrder: item.displayOrder,
        image: undefined,
        subImages: [],
        translations: item.translations
      });
      this.showForm.set(true);
    }
  }

  async fetchGalleryItem(id: number): Promise<GalleryItem | undefined> {
    let item = this.galleryItems.find(x => x.id === id);
    if (item === undefined){
      item = await firstValueFrom(this.galleryService.getGalleryItemById(id));
    }
    return item;
  }

  protected readonly uploadIcon = faUpload;
  protected readonly closeIcon = faTimes;
  protected readonly addIcon = faPlus;
  protected readonly parseLanguageCode = parseLanguageCode;
  protected readonly LanguageCode = LanguageCode;
  protected readonly String = String;
}
