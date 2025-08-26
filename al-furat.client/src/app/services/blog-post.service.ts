import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BlogPost } from '../models';
import { ApiService } from './api.service';
import {QueryParameters} from '../models/QueryParameters';

@Injectable({
  providedIn: 'root'
})
export class BlogPostService extends ApiService {

  private BaseUrl: string = "/BlogPosts";

  getBlogPosts(param?: QueryParameters): Observable<BlogPost[]> {
    let params = this.createHttpParams({...param });
    return this.get<BlogPost[]>(this.BaseUrl, params);
  }

  getBlogPostById(id: number): Observable<BlogPost> {
    return this.get<BlogPost>(`${this.BaseUrl}/${id}`);
  }

  createBlogPost(blogPost: Partial<BlogPost>): Observable<BlogPost> {
    return this.post<BlogPost>(this.BaseUrl, blogPost);
  }

  updateBlogPost(blogPost: Partial<BlogPost>): Observable<BlogPost> {
    return this.put<BlogPost>(`${this.BaseUrl}/${blogPost.id}`, blogPost);
  }

  deleteBlogPost(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }
}
