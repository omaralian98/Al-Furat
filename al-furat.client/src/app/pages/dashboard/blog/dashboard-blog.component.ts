import { Component, OnInit, signal } from '@angular/core';
import {
  BlogPost,
  CreateBlogPost,
  UpdateBlogPost,
  BlogPostTranslation,
  UploadImage,
  Image,
  LanguageCode
} from '../../../models';
import { BlogPostService, ToastService } from '../../../services';
import { TranslateService } from '@ngx-translate/core';
import { faEdit, faPlus, faTrash, faTimes, faUpload, faUsers } from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-dashboard-blog',
  templateUrl: './dashboard-blog.component.html',
  styleUrls: ['./dashboard-blog.component.css', '../dashboard.component.css'],
  standalone: false
})
export class DashboardBlogComponent implements OnInit {
  isLoading = signal<boolean>(true);
  errorMessage = signal<string | undefined>(undefined);
  showAddForm = signal<boolean>(false);
  isSubmitting = signal<boolean>(false);
  endReached = signal<boolean>(false);

  pageNumber = 1;
  readonly pageSize = 20;

  blogPosts: BlogPost[] = [];
  editingPost: BlogPost | undefined = undefined;

  newPost: CreateBlogPost & { translations: BlogPostTranslation[] } = {
    author: '',
    publishDate: undefined,
    readTimeInMinutes: undefined,
    featuredImage: undefined,
    translations: [
      {
        languageCode: LanguageCode.En,
        title: '',
        excerpt: '',
        content: ''
      }
    ]
  };

  featuredUploadImage: UploadImage | null = null;
  featuredPreviewUrl: string | null = null;
  featuredRemoved = false;

  LanguageCode = LanguageCode;

  formErrors: string[] = [];

  protected readonly addIcon = faPlus;
  protected readonly editIcon = faEdit;
  protected readonly deleteIcon = faTrash;
  protected readonly closeIcon = faTimes;
  protected readonly usersIcon = faUsers;
  protected readonly uploadIcon = faUpload;

  constructor(
    private blogPostService: BlogPostService,
    private toastService: ToastService,
    private translateService: TranslateService
  ) {}

  ngOnInit(): void {
    this.resetPagination();
    this.loadBlogPosts();
    this.initializeForm();
  }

  loadBlogPosts(): void {
    if (this.endReached() || this.isLoading()) return;

    this.isLoading.set(true);
    this.errorMessage.set(undefined);

    this.blogPostService.getBlogPosts({
      pageNumber: this.pageNumber,
      pageSize: this.pageSize
    }).subscribe({
      next: (paged) => {
        this.blogPosts = [...this.blogPosts, ...paged.items];

        this.pageNumber += 1;

        if (!paged.hasNextPage || paged.items.length === 0) {
          this.endReached.set(true);
        }

        this.isLoading.set(false);
      },
      error: (err) => {
        this.isLoading.set(false);
        this.errorMessage.set(err?.message || 'Failed to load blog posts');
        this.toastService.showError('DASHBOARD.BLOGS.MESSAGES.LOAD_ERROR');
      }
    });
  }

  retryLoad(): void {
    this.loadBlogPosts();
  }

  // ---------- Form show/hide ----------
  showAddBlogForm(): void {
    this.showAddForm.set(true);
    this.editingPost = undefined;
    this.initializeForm();
  }

  showEditBlogForm(post: BlogPost): void {
    this.editingPost = post;
    this.showAddForm.set(true);

    // Map existing post to form model:
    this.newPost = {
      author: post.author || '',
      publishDate: post.publishDate ? new Date(post.publishDate) : undefined,
      readTimeInMinutes: post.readTimeInMinutes ?? undefined,
      featuredImage: undefined, // upload slot for replacement
      translations: (post.translations || []).map(t => ({
        languageCode: t.languageCode,
        title: t.title,
        excerpt: t.excerpt,
        content: t.content
      }))
    };

    this.featuredUploadImage = null;
    this.featuredPreviewUrl = post.featuredImage?.url ?? null;
    this.featuredRemoved = false;
    this.formErrors = [];
  }

  cancelForm(): void {
    this.showAddForm.set(false);
    this.editingPost = undefined;
    this.initializeForm();
  }

  // ---------- Create / Update ----------
  savePost(): void {
    if (!this.validateForm()) return;

    this.isSubmitting.set(true);

    if (this.editingPost) {
      this.updatePost();
    } else {
      this.createPost();
    }
  }

  createPost(): void {
    const payload: CreateBlogPost = {
      author: this.newPost.author,
      publishDate: this.newPost.publishDate,
      readTimeInMinutes: this.newPost.readTimeInMinutes,
      featuredImage: this.featuredUploadImage || undefined,
      translations: this.newPost.translations
    };

    this.blogPostService.createBlogPost(payload).subscribe({
      next: (created) => {
        this.blogPosts.unshift(created);
        this.showAddForm.set(false);
        this.initializeForm();
        this.isSubmitting.set(false);
        this.toastService.showSuccess('DASHBOARD.BLOGS.MESSAGES.CREATED_SUCCESS');
      },
      error: () => {
        this.isSubmitting.set(false);
        this.toastService.showError('DASHBOARD.BLOGS.MESSAGES.CREATE_ERROR');
      }
    });
  }

  updatePost(): void {
    if (!this.editingPost) return;

    const payload: UpdateBlogPost = {
      id: this.editingPost.id!,
      author: this.newPost.author,
      publishDate: this.newPost.publishDate,
      readTimeInMinutes: this.newPost.readTimeInMinutes,
      featuredImage: this.featuredRemoved ? undefined : (this.editingPost.featuredImage ?? undefined),
      featuredImageToReplace: this.featuredUploadImage || undefined,
      translations: this.newPost.translations
    };

    this.blogPostService.updateBlogPost(payload).subscribe({
      next: (updated) => {
        const idx = this.blogPosts.findIndex(b => b.id === updated.id);
        if (idx !== -1) this.blogPosts[idx] = updated;
        this.showAddForm.set(false);
        this.editingPost = undefined;
        this.initializeForm();
        this.isSubmitting.set(false);
        this.toastService.showSuccess('DASHBOARD.BLOGS.MESSAGES.UPDATED_SUCCESS');
      },
      error: () => {
        this.isSubmitting.set(false);
        this.toastService.showError('DASHBOARD.BLOGS.MESSAGES.UPDATE_ERROR');
      }
    });
  }

  deletePost(id: number): void {
    if (!confirm(this.translateService.instant('DASHBOARD.BLOGS.CONFIRM_DELETE'))) return;
    this.blogPostService.deleteBlogPost(id).subscribe({
      next: () => {
        this.blogPosts = this.blogPosts.filter(b => b.id !== id);
        this.toastService.showSuccess('DASHBOARD.BLOGS.MESSAGES.DELETED_SUCCESS');
      },
      error: () => {
        this.toastService.showError('DASHBOARD.BLOGS.MESSAGES.DELETE_ERROR');
      }
    });
  }

  // ---------- Translations ----------
  addTranslation(): void {
    if (!this.newPost.translations) this.newPost.translations = [];
    this.newPost.translations.push({
      languageCode: LanguageCode.En,
      title: '',
      excerpt: '',
      content: ''
    });
  }

  removeTranslation(index: number): void {
    if (!this.newPost.translations || this.newPost.translations.length <= 1) return;
    this.newPost.translations.splice(index, 1);
  }

  // ---------- Featured image handlers ----------
  onFeaturedImageUpload(event: any): void {
    const file = event.target.files?.[0];
    if (!file) return;

    this.featuredUploadImage = {
      file,
      altText: file.name,
      caption: `Featured image`
    } as UploadImage;

    const reader = new FileReader();
    reader.onload = (e: any) => {
      this.featuredPreviewUrl = e.target.result;
    };
    reader.readAsDataURL(file);

    // replacing existing image
    this.featuredRemoved = false;
  }

  removeFeaturedImage(): void {
    this.featuredUploadImage = null;
    this.featuredPreviewUrl = null;
    if (this.editingPost) {
      this.featuredRemoved = true;
    }
  }

  // ---------- Validation & init ----------
  private validateForm(): boolean {
    this.formErrors = [];

    if (!this.newPost.translations || this.newPost.translations.length === 0) {
      this.formErrors.push(this.translateService.instant('DASHBOARD.BLOGS.VALIDATIONS.AT_LEAST_ONE_TRANSLATION'));
      return false;
    }

    const hasTitle = this.newPost.translations.some(t => t.title && t.title.trim().length > 0);
    if (!hasTitle) {
      this.formErrors.push(this.translateService.instant('DASHBOARD.BLOGS.VALIDATIONS.AT_LEAST_ONE_TITLE'));
    }

    return this.formErrors.length === 0;
  }

  private initializeForm(): void {
    this.newPost = {
      author: '',
      publishDate: undefined,
      readTimeInMinutes: undefined,
      featuredImage: undefined,
      translations: [
        {
          languageCode: LanguageCode.En,
          title: '',
          excerpt: '',
          content: ''
        }
      ]
    };
    this.featuredUploadImage = null;
    this.featuredPreviewUrl = null;
    this.featuredRemoved = false;
    this.formErrors = [];
    this.isSubmitting.set(false);
  }

  private resetPagination(): void {
    this.pageNumber = 1;
    this.endReached.set(false);
    this.blogPosts = [];
    this.errorMessage.set(undefined);
    this.isLoading.set(false);
  }

  scrollDistance = 3;
  scrollUpDistance = 1.5;
  throttle = 50;

  onScrollDown(ev: any) {
    this.loadBlogPosts();
  }

  updateDate(date: any) {
    this.newPost.publishDate = date ? new Date(date) : undefined;
  }
}
