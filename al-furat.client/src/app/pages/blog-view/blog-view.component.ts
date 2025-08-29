import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BlogPost } from '../../models';
import { BlogPostService } from '../../services';
import { TranslateService } from '@ngx-translate/core';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-blog-view',
  standalone: false,
  templateUrl: './blog-view.component.html',
  styleUrls: ['./blog-view.component.css']
})
export class BlogViewComponent implements OnInit, OnDestroy {
  post?: BlogPost;
  selectedIndex: number = 0;
  imageList: { url: string; altText?: string }[] = [];
  private sub?: Subscription;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private blogPostService: BlogPostService,
    private translate: TranslateService
  ) {}

  ngOnInit(): void {
    this.sub = this.route.paramMap.subscribe(params => {
      const idParam = params.get('id');
      const id = idParam ? Number(idParam) : NaN;
      if (!id || isNaN(id)) {
        this.router.navigate(['/blog']);
        return;
      }

      this.blogPostService.getBlogPostById(id).subscribe({
        next: (p) => {
          this.post = p;
          this.selectedIndex = 0;
          this.imageList = this.buildImageList();
        },
        error: () => this.router.navigate(['/blog'])
      });
    });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  getMainImageUrl(): string {
    if (!this.post) return 'assets/images/No_Image.jpg';
    const current = this.getCurrentImage();
    return current?.url || this.post.featuredImage?.url || 'assets/images/No_Image.jpg';
  }

  getCurrentImage(): { url: string; altText?: string } | undefined {
    if (!this.post) return undefined;
    if (this.imageList.length === 0) {
      if (this.post.featuredImage?.url) return { url: this.post.featuredImage.url, altText: this.post.title };
      return undefined;
    }
    const index = Math.max(0, Math.min(this.selectedIndex, this.imageList.length - 1));
    return this.imageList[index];
  }

  selectImage(i: number): void {
    this.selectedIndex = i;
  }

  formatDate(date?: Date): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: '2-digit' });
  }

  formatTime(mins?: number): string {
    if (!mins && mins !== 0) return '';
    return `${mins} ${this.translate.instant(mins > 1 ? 'COMMON.TIME.MINUTES' : 'COMMON.TIME.MINUTE')}`;
  }

  buildImageList(): { url: string; altText?: string }[] {
    if (!this.post) return [];
    const list: { url: string; altText?: string }[] = [];
    if (this.post.featuredImage?.url) list.push({ url: this.post.featuredImage.url, altText: this.post.title });

    const blocks = (this.post.content ? [] : []); // will fill below using content blocks if present
    // content blocks might be on top-level post.translations? No — DTO includes top-level content fields; client side has contentBlocks in BlogPost model?
    // We expect the server returns post.contentBlocks similar to WorkProject — check your BlogPost DTO shape; if you added contentBlocks, adjust accordingly.
    // For now, check for (post as any).contentBlocks to collect images:
    const contentBlocks = (this.post as any).contentBlocks || [];
    for (const b of contentBlocks) {
      if (b.blockType === 'Image' && b.image?.url) {
        list.push({ url: b.image.url, altText: b.image.altText });
      }
    }
    return list;
  }
}
