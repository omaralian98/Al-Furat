import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BlogPost } from '../models/BlogPost';
import { ApiService, PaginationParams } from './api.service';

@Injectable({
  providedIn: 'root'
})
export class BlogPostService extends ApiService {

  private BaseUrl: string = "/BlogPosts";

  getAll(pagination?: PaginationParams): Observable<BlogPost[]> {
    let params = this.createHttpParams({...pagination });
    return this.get<BlogPost[]>(this.BaseUrl, params);
  }

  getById(id: number): Observable<BlogPost> {
    return this.get<BlogPost>(`${this.BaseUrl}${id}`);
  }

  create(blogPost: Partial<BlogPost>): Observable<BlogPost> {
    return this.post<BlogPost>(this.BaseUrl, blogPost);
  }

  update(id: number, blogPost: Partial<BlogPost>): Observable<BlogPost> {
    return this.put<BlogPost>(`${this.BaseUrl}${id}`, blogPost);
  }

  deleteBlogPost(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}${id}`);
  }
} 
