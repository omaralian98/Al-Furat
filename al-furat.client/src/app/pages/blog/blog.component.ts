import { Component, OnInit, signal } from '@angular/core';
import { BlogPost } from '../../models';
import { BlogPostService } from '../../services';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-blog',
  standalone: false,
  templateUrl: './blog.component.html',
  styleUrls: ['./blog.component.css']
})
export class BlogComponent implements OnInit {
  blogPosts: BlogPost[] = [];

  endReached = signal<boolean>(false);
  isLoading = signal<boolean>(false);
  errorMessage = signal<string | undefined>(undefined);

  pageNumber = 1;
  readonly pageSize = 6;

  // infinite scroll config (same as your work page)
  scrollDistance = 1;
  scrollUpDistance = 1.5;
  throttle = 50;

  constructor(private blogPostService: BlogPostService, private translate: TranslateService) {}

  ngOnInit(): void {
    this.loadBlogPosts();
  }

  loadBlogPosts(): void {
    if (this.isLoading() || this.endReached()) return;

    this.isLoading.set(true);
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
        this.errorMessage.set(err?.message || 'Failed to load posts');
        this.isLoading.set(false);
      }
    });
  }

  onScrollDown(ev: any) {
    this.loadBlogPosts();
  }

  formatDate(date: Date | undefined): string {
    if (!date) return '';
    let dateObject = new Date(date);
    return dateObject.toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: '2-digit' });
  }

  getFeaturedImageUrl(post: BlogPost): string {
    return post.featuredImage?.url || 'assets/images/No_Image.jpg';
  }

  getReadTime(post: BlogPost): string {
    if (!post.readTimeInMinutes && post.readTimeInMinutes !== 0) return '';
    return `${post.readTimeInMinutes} ${this.translate.instant('COMMON.MINUTES_SHORT', { value: post.readTimeInMinutes })}`;
  }
}
