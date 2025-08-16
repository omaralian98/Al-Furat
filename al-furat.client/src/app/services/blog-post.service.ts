import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BlogPost } from '../models/BlogPost';
import { ApiService, PaginationParams } from './api.service';

export interface BlogPostFilters {
  isActive?: boolean;
  category?: string;
  author?: string;
  isFeatured?: boolean;
  searchTerm?: string;
  fromDate?: Date;
  toDate?: Date;
}

@Injectable({
  providedIn: 'root'
})
export class BlogPostService extends ApiService {
  
  getAll(filters?: BlogPostFilters, pagination?: PaginationParams): Observable<BlogPost[]> {
    let params = this.createHttpParams({ ...filters, ...pagination });
    return this.get<BlogPost[]>('/BlogPosts', params);
  }

  getById(id: number): Observable<BlogPost> {
    return this.get<BlogPost>(`/BlogPosts/${id}`);
  }

  getBySlug(slug: string): Observable<BlogPost> {
    return this.get<BlogPost>(`/BlogPosts/slug/${slug}`);
  }

  getActive(): Observable<BlogPost[]> {
    return this.get<BlogPost[]>('/BlogPosts', this.createHttpParams({ isActive: true }));
  }

  getByCategory(category: string): Observable<BlogPost[]> {
    return this.get<BlogPost[]>('/BlogPosts', this.createHttpParams({ category }));
  }

  getByAuthor(author: string): Observable<BlogPost[]> {
    return this.get<BlogPost[]>('/BlogPosts', this.createHttpParams({ author }));
  }

  getFeatured(): Observable<BlogPost[]> {
    return this.get<BlogPost[]>('/BlogPosts', this.createHttpParams({ isFeatured: true }));
  }

  getRecent(limit: number = 5): Observable<BlogPost[]> {
    return this.get<BlogPost[]>('/BlogPosts', this.createHttpParams({ limit }));
  }

  search(searchTerm: string): Observable<BlogPost[]> {
    return this.get<BlogPost[]>('/BlogPosts', this.createHttpParams({ searchTerm }));
  }

  getCategories(): Observable<string[]> {
    return this.get<string[]>('/BlogPosts/categories');
  }

  getAuthors(): Observable<string[]> {
    return this.get<string[]>('/BlogPosts/authors');
  }

  create(blogPost: Partial<BlogPost>): Observable<BlogPost> {
    return this.post<BlogPost>('/BlogPosts', blogPost);
  }

  update(id: number, blogPost: Partial<BlogPost>): Observable<BlogPost> {
    return this.put<BlogPost>(`/BlogPosts/${id}`, blogPost);
  }

  deleteBlogPost(id: number): Observable<void> {
    return this.delete<void>(`/BlogPosts/${id}`);
  }

  // Get localized content for a specific language
  getLocalizedContent(blogPost: BlogPost, languageCode: string) {
    const localizedContent = blogPost.localizedContents?.find(lc => lc.languageCode === languageCode);
    return localizedContent || null;
  }

  // Get localized title
  getLocalizedTitle(blogPost: BlogPost, languageCode: string): string {
    const localized = this.getLocalizedContent(blogPost, languageCode);
    return localized?.title || blogPost.title;
  }

  // Get localized excerpt
  getLocalizedExcerpt(blogPost: BlogPost, languageCode: string): string {
    const localized = this.getLocalizedContent(blogPost, languageCode);
    return localized?.description || blogPost.excerpt || '';
  }

  // Get localized content
  getLocalizedContentText(blogPost: BlogPost, languageCode: string): string {
    const localized = this.getLocalizedContent(blogPost, languageCode);
    return localized?.content || blogPost.content || '';
  }
} 
 
 
 