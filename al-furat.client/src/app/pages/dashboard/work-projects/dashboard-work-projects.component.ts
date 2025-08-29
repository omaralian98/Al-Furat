import { Component, OnInit, signal } from '@angular/core';
import {
  CreateWorkProject,
  CreateWorkProjectTranslation,
  CreateWorkProjectContentBlock,
  UpdateWorkProject,
  UpdateWorkProjectTranslation,
  UpdateWorkProjectContentBlock,
  WorkProject,
  WorkProjectContentBlock,
  UploadImage,
  Image,
  LanguageCode,
  ContentBlockType
} from '../../../models';
import { WorkProjectService, ToastService } from '../../../services';
import { TranslateService } from '@ngx-translate/core';
import {
  faEdit,
  faGlobe,
  faLink,
  faPlus,
  faTimes,
  faTrash,
  faUpload,
  faUsers
} from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-dashboard-work-projects',
  templateUrl: './dashboard-work-projects.component.html',
  styleUrls: ['./dashboard-work-projects.component.css', '../dashboard.component.css'],
  standalone: false
})
export class DashboardWorkProjectsComponent implements OnInit {

  isLoading = signal<boolean>(true);
  errorMessage = signal<string | undefined>(undefined);
  showAddForm = signal<boolean>(false);
  endReached = signal<boolean>(false);

   pageNumber = 1;
   readonly pageSize = 20;

  workProjects: WorkProject[] = [];
  editingProject: WorkProject | undefined = undefined;

  newProject: CreateWorkProject & { translations: any[] } = {
    completionDate: undefined,
    client: '',
    dimensions: '',
    durationInDays: undefined,
    mainImage: undefined,
    translations: [
      {
        languageCode: LanguageCode.En,
        title: '',
        excerpt: '',
        description: '',
        technique: '',
        materials: '',
        location: '',
        contentBlocks: []
      } as CreateWorkProjectTranslation
    ]
  };

  mainUploadImage: UploadImage | null = null;
  mainImagePreviewUrl: string | null = null;
  mainImageRemoved: boolean = false; // used when editing to signal removal of existing image

  // per content-block previews map: key = `${tIndex}_${bIndex}`
  contentBlockImagePreviews: Record<string, string | null> = {};

  LanguageCode = LanguageCode;
  ContentBlockType = ContentBlockType;

  formErrors: string[] = [];
  isSubmitting = signal<boolean>(false);

  protected readonly addIcon = faPlus;
  protected readonly editIcon = faEdit;
  protected readonly deleteIcon = faTrash;
  protected readonly closeIcon = faTimes;
  protected readonly usersIcon = faUsers;
  protected readonly linkIcon = faLink;
  protected readonly uploadIcon = faUpload;
  protected readonly globeIcon = faGlobe;

  constructor(
    private workProjectService: WorkProjectService,
    private toastService: ToastService,
    private translateService: TranslateService,
  ) {}

  ngOnInit(): void {
    this.resetPagination();
    this.loadWorkProjects();
    this.initializeForm();
  }

  loadWorkProjects(): void {
    if (this.endReached() || this.isLoading()) return;

    this.isLoading.set(true);
    this.errorMessage.set(undefined);

    this.workProjectService.getWorkProjects({
      pageNumber: this.pageNumber,
      pageSize: this.pageSize
    }).subscribe({
      next: (paged) => {
        this.workProjects = [...this.workProjects, ...paged.items];

        this.pageNumber += 1;

        if (!paged.hasNextPage || paged.items.length === 0) {
          this.endReached.set(true);
        }

        this.isLoading.set(false);
      },
      error: (err) => {
        this.isLoading.set(false);
        this.errorMessage.set(err?.message || 'Failed to load projects');
        this.toastService.showError('DASHBOARD.WORK_PROJECTS.MESSAGES.LOAD_ERROR');
      }
    });
  }

  retryLoad(): void {
    this.resetPagination();
    this.loadWorkProjects();
  }

  showAddProjectForm(): void {
    this.showAddForm.set(true);
    this.editingProject = undefined;
    this.initializeForm();
  }

  showEditProjectForm(project: WorkProject): void {
    this.editingProject = project;
    this.showAddForm.set(true);

    // Build form model based on editingProject (translations + content blocks)
    this.newProject = {
      completionDate: project.completionDate ? new Date(project.completionDate) : undefined,
      client: project.client || '',
      dimensions: project.dimensions || '',
      durationInDays: project.durationInDays ?? undefined,
      mainImage: undefined, // upload field - not set until user picks new file
      translations: (project.translations || []).map((t) => ({
        languageCode: t.languageCode,
        title: t.title || '',
        excerpt: t.excerpt || '',
        description: t.description || '',
        technique: t.technique || '',
        materials: t.materials || '',
        location: t.location || '',
        contentBlocks: (t.contentBlocks || []).map((b: WorkProjectContentBlock) => ({
          id: b.id,
          displayOrder: b.displayOrder,
          blockType: b.blockType as ContentBlockType,
          content: b.content || '',
          existingImage: b.image ?? null,
          image: undefined // upload field (UploadImage) for replacements
        }))
      }))
    } as any;

    // Set main image preview from existing project
    this.mainUploadImage = null;
    this.mainImagePreviewUrl = project.mainImage?.url ?? null;
    this.mainImageRemoved = false;

    // Reset content block previews map for existing images
    this.contentBlockImagePreviews = {};
    this.newProject.translations.forEach((t: any, tIndex: number) => {
      (t.contentBlocks || []).forEach((b: any, bIndex: number) => {
        const key = `${tIndex}_${bIndex}`;
        this.contentBlockImagePreviews[key] = b.existingImage ? b.existingImage.url : null;
      });
    });

    this.formErrors = [];
  }

  cancelForm(): void {
    this.showAddForm.set(false);
    this.editingProject = undefined;
    this.initializeForm();
  }

  saveProject(): void {
    if (!this.validateForm()) return;

    this.isSubmitting.set(true);

    if (this.editingProject) {
      this.updateProject();
    } else {
      this.createProject();
    }
  }

  createProject(): void {
    // Build CreateWorkProject object from newProject
    const payload: CreateWorkProject = {
      completionDate: this.newProject.completionDate,
      client: this.newProject.client,
      dimensions: this.newProject.dimensions,
      durationInDays: this.newProject.durationInDays,
      mainImage: this.mainUploadImage || undefined,
      translations: (this.newProject.translations || []).map((t: any) => {
        const translation: CreateWorkProjectTranslation = {
          languageCode: t.languageCode,
          title: t.title,
          excerpt: t.excerpt,
          description: t.description,
          technique: t.technique,
          materials: t.materials,
          location: t.location,
          contentBlocks: (t.contentBlocks || []).map((b: any) => {
            const block: CreateWorkProjectContentBlock = {
              displayOrder: b.displayOrder,
              blockType: b.blockType,
              content: b.content,
              image: b.image
            };
            return block;
          })
        };
        return translation;
      })
    };

    this.workProjectService.createWorkProject(payload).subscribe({
      next: (created) => {
        this.workProjects.push(created);
        this.showAddForm.set(false);
        this.initializeForm();
        this.isSubmitting.set(false);
        this.toastService.showSuccess('DASHBOARD.WORK_PROJECTS.MESSAGES.CREATED_SUCCESS');
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.toastService.showError('DASHBOARD.WORK_PROJECTS.MESSAGES.CREATE_ERROR');
      }
    });
  }

  updateProject(): void {
    if (!this.editingProject) return;

    // Build UpdateWorkProject payload
    const payload: UpdateWorkProject = {
      id: this.editingProject.id!,
      completionDate: this.newProject.completionDate,
      client: this.newProject.client,
      dimensions: this.newProject.dimensions,
      durationInDays: this.newProject.durationInDays,
      // existing main image kept unless removed
      mainImage: this.mainImageRemoved ? undefined : (this.editingProject.mainImage ?? undefined),
      mainImageToReplace: this.mainUploadImage || undefined,
      translations: []
    };

    (this.newProject.translations || []).forEach((t: any) => {
      const translation: UpdateWorkProjectTranslation = {
        languageCode: t.languageCode,
        title: t.title,
        excerpt: t.excerpt,
        description: t.description,
        technique: t.technique,
        materials: t.materials,
        location: t.location,
        contentBlocks: []
      };

      (t.contentBlocks || []).forEach((b: any) => {
        const block: UpdateWorkProjectContentBlock = {
          id: b.id ?? 0,
          displayOrder: b.displayOrder,
          blockType: b.blockType,
          content: b.content,
          existingImage: b.existingImage ?? undefined,
          imageToReplace: b.image ?? undefined
        };
        translation.contentBlocks!.push(block);
      });

      payload.translations.push(translation);
    });

    this.workProjectService.updateWorkProject(payload).subscribe({
      next: (updated) => {
        const idx = this.workProjects.findIndex(p => p.id === updated.id);
        if (idx !== -1) this.workProjects[idx] = updated;
        this.showAddForm.set(false);
        this.editingProject = undefined;
        this.initializeForm();
        this.isSubmitting.set(false);
        this.toastService.showSuccess('DASHBOARD.WORK_PROJECTS.MESSAGES.UPDATED_SUCCESS');
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.toastService.showError('DASHBOARD.WORK_PROJECTS.MESSAGES.UPDATE_ERROR');
      }
    });
  }

  deleteProject(projectId: number): void {
    if (!confirm('Are you sure you want to delete this project?')) return;
    this.workProjectService.deleteWorkProject(projectId).subscribe({
      next: () => {
        this.workProjects = this.workProjects.filter(p => p.id !== projectId);
        this.toastService.showSuccess('DASHBOARD.WORK_PROJECTS.MESSAGES.DELETED_SUCCESS');
      },
      error: () => {
        this.toastService.showError('DASHBOARD.WORK_PROJECTS.MESSAGES.DELETE_ERROR');
      }
    });
  }

  addTranslation(): void {
    if (!this.newProject.translations) this.newProject.translations = [];
    this.newProject.translations.push({
      languageCode: LanguageCode.En,
      title: '',
      excerpt: '',
      description: '',
      technique: '',
      materials: '',
      location: '',
      contentBlocks: []
    } as CreateWorkProjectTranslation);
  }

  removeTranslation(index: number): void {
    if (!this.newProject.translations) return;
    if (this.newProject.translations.length <= 1) return;
    this.newProject.translations.splice(index, 1);
  }

  addContentBlock(translationIndex: number): void {
    const t = this.newProject.translations[translationIndex];
    if (!t.contentBlocks) t.contentBlocks = [];
    t.contentBlocks.push({
      id: 0,
      displayOrder: (t.contentBlocks.length > 0 ? t.contentBlocks[t.contentBlocks.length - 1].displayOrder + 1 : 0),
      blockType: ContentBlockType.Text,
      content: '',
      image: undefined,
      existingImage: undefined
    } as CreateWorkProjectContentBlock);
  }

  removeContentBlock(translationIndex: number, blockIndex: number): void {
    const t = this.newProject.translations[translationIndex];
    if (!t || !t.contentBlocks) return;
    t.contentBlocks.splice(blockIndex, 1);
    const key = `${translationIndex}_${blockIndex}`;
    delete this.contentBlockImagePreviews[key];
  }

  onMainImageUpload(event: any): void {
    const file = event.target.files?.[0];
    if (!file) return;
    this.mainUploadImage = {
      file,
      altText: file.name,
      caption: `Main image`
    } as UploadImage;

    const reader = new FileReader();
    reader.onload = (e: any) => {
      this.mainImagePreviewUrl = e.target.result;
    };
    reader.readAsDataURL(file);

    this.mainImageRemoved = false;
  }

  removeMainImage(): void {
    // Remove selected upload (if any) and clear preview.
    this.mainUploadImage = null;
    this.mainImagePreviewUrl = null;

    // If editing existing project, mark mainImageRemoved true to signal deletion.
    if (this.editingProject) {
      this.mainImageRemoved = true;
    }
  }

  onContentBlockImageUpload(event: any, tIndex: number, bIndex: number): void {
    const file = event.target.files?.[0];
    if (!file) return;
    const t = this.newProject.translations[tIndex];
    if (!t.contentBlocks) t.contentBlocks = [];
    const block = t.contentBlocks[bIndex];
    block.image = {
      file,
      altText: file.name,
      caption: `Content block image`
    } as UploadImage;

    const reader = new FileReader();
    const key = `${tIndex}_${bIndex}`;
    reader.onload = (e: any) => {
      this.contentBlockImagePreviews[key] = e.target.result;
    };
    reader.readAsDataURL(file);
  }

  removeContentBlockImage(tIndex: number, bIndex: number): void {
    const t = this.newProject.translations[tIndex];
    if (!t || !t.contentBlocks) return;
    const block = t.contentBlocks[bIndex];

    // remove any newly uploaded image
    block.image = undefined;
    // mark existing image as removed
    block.existingImage = undefined;

    const key = `${tIndex}_${bIndex}`;
    this.contentBlockImagePreviews[key] = null;
  }

  private validateForm(): boolean {
    this.formErrors = [];

    if (!this.newProject.translations || this.newProject.translations.length === 0) {
      this.formErrors.push('At least one translation is required');
    } else {
      const hasValid = this.newProject.translations.some((t: any) =>
        t.title && t.title.toString().trim().length > 0
      );
      if (!hasValid) {
        this.formErrors.push('At least one translation must have a valid title');
      }
    }

    return this.formErrors.length === 0;
  }

  private initializeForm(): void {
    this.newProject = {
      completionDate: undefined,
      client: '',
      dimensions: '',
      durationInDays: undefined,
      mainImage: undefined,
      translations: [
        {
          languageCode: LanguageCode.En,
          title: '',
          excerpt: '',
          description: '',
          technique: '',
          materials: '',
          location: '',
          contentBlocks: []
        } as CreateWorkProjectTranslation
      ]
    } as any;

    this.mainUploadImage = null;
    this.mainImagePreviewUrl = null;
    this.mainImageRemoved = false;
    this.contentBlockImagePreviews = {};
    this.formErrors = [];
    this.isSubmitting.set(false);
  }

  private resetPagination(): void {
    this.pageNumber = 1;
    this.endReached.set(false);
    this.workProjects = [];
    this.errorMessage.set(undefined);
    this.isLoading.set(false);
  }

  scrollDistance = 3;
  scrollUpDistance = 1.5;
  throttle = 50;

  onScrollDown(ev: any) {
    this.loadWorkProjects();
  }

  formatTime(durationInDays: number | undefined): string {
    if (!durationInDays) {
      return '0';
    }
    const years = Math.floor(durationInDays / 365);
    const remainingDaysAfterYears = durationInDays % 365;
    const months = Math.floor(remainingDaysAfterYears / 30);
    const days = Math.floor(remainingDaysAfterYears % 30);

    const parts = [];
    if (years > 0) parts.push(`${years} ${this.translateService.instant(years === 1 ? 'COMMON.TIME.YEAR' : 'COMMON.TIME.YEARS')}`);
    if (months > 0) parts.push(`${months} ${this.translateService.instant(months === 1 ? 'COMMON.TIME.MONTH' : 'COMMON.TIME.MONTHS')}`);
    if (days > 0 || parts.length === 0) parts.push(`${days} ${this.translateService.instant(days === 1 ? 'COMMON.TIME.DAY' : 'COMMON.TIME.DAYS')}`);

    return parts.join(' ');
  }

  updateDate(date: any) {
    this.newProject.completionDate = date ? new Date(date) : undefined;
  }
}

