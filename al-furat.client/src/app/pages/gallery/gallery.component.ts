import {Component, EventEmitter, Input, OnInit, Output, signal, ViewChild} from '@angular/core';
import {GalleryItem} from '../../models';
import {GalleryService, ToastService} from '../../services';
import {NgxMasonryComponent} from 'ngx-masonry';
import {of} from 'rxjs';
import {catchError, tap} from 'rxjs/operators';
import {PagedResult} from '../../models/PagedResult';
import {GalleryConfiguration} from '../../models/GalleryConfiguration';

@Component({
  selector: 'app-gallery',
  standalone: false,
  templateUrl: './gallery.component.html',
  styleUrl: './gallery.component.css'
})
export class GalleryComponent implements OnInit {
  @Input() editModeMasonryOptions = signal<GalleryConfiguration | undefined>(undefined);
  @Input() scrollContainer?: string;
  @Output() onSelect: EventEmitter<number> = new EventEmitter<number>();
  @ViewChild(NgxMasonryComponent) masonry!: NgxMasonryComponent;

  items = signal<GalleryItem[]>([]);
  isLoading = signal<boolean>(true);

  masonryOptions = signal<GalleryConfiguration | undefined>(undefined);

  page = 1;
  isLoadingMore = signal<boolean>(false);
  endReached = signal<boolean>(false);
  hasConfig = signal<boolean>(false);

  selectedItem: number = 0;

  selectItem(id: number) {
    this.selectedItem = id;
    this.onSelect?.emit(id);
  }

  constructor(private galleryService: GalleryService, private toastService: ToastService) {
  }

  ngOnInit(): void {
    this.isLoading.set(true);

    this.hasConfig.set(!!this.editModeMasonryOptions());

    if (this.hasConfig()) {
      this.masonryOptions = this.editModeMasonryOptions;
      this.isLoading.set(false);
      this.loadNextPage();
      return;
    }

    this.isLoading.set(true);

    this.galleryService.getGalleryConfiguration().pipe(
      tap((config) => {
        this.masonryOptions.set(config);
      }),
      catchError((err) => {
        this.toastService.showError(err?.toString?.() ?? 'Failed to load gallery configuration');
        return of(undefined);
      })
    ).subscribe(() => {
      this.isLoading.set(false);
      this.loadNextPage();
    });
  }

  loadNextPage(): void {
    if (this.isLoadingMore() || this.endReached() || !this.masonryOptions()?.pageSize) {
      return;
    }

    this.isLoadingMore.set(true);

    this.galleryService.getGalleryItems({pageNumber: this.page, pageSize: this.masonryOptions()?.pageSize!}).subscribe({
      next: (resp: PagedResult<GalleryItem>) => {
        const incoming: GalleryItem[] = resp.items ?? [];


        this.items.set([...this.items(), ...incoming]);

        if (incoming.length === 0 || !resp.hasNextPage) {
          this.endReached.set(true);
          return;
        }

        if (incoming.length < this.masonryOptions()?.pageSize!) {
          this.endReached.set(true);
        } else {
          this.page += 1;
        }

      },
      error: (error) => {
        this.toastService.showError(error.toString());
      },
      complete: () => {
        this.isLoadingMore.set(false);
      }
    });
  }

  reloadLayout(): void {
    if (this.masonry) {
      this.masonry.reloadItems();
      this.masonry.layout();
    }
  }

  scrollDistance = 3;
  scrollUpDistance = 1.5;
  throttle = 30;

  onScrollDown(ev: any) {
    this.loadNextPage();
  }

  timeout: any;

  imageLoaded() {
    clearTimeout(this.timeout);
    this.timeout = setTimeout(() => {
      this.reloadLayout();
    }, 500);
  }
}
