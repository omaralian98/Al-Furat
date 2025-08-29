import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BlogPost, CreateBlogPost, UpdateBlogPost } from '../models';
import { ApiService } from './api.service';
import { QueryParameters } from '../models/QueryParameters';
import { PagedResult } from '../models/PagedResult';

@Injectable({
  providedIn: 'root'
})
export class BlogPostService extends ApiService {

  private BaseUrl: string = "/BlogPosts";

  getBlogPosts(param?: QueryParameters): Observable<PagedResult<BlogPost>> {
    let params = this.createHttpParams({ ...param });
    return this.get<PagedResult<BlogPost>>(this.BaseUrl, params);
  }

  getBlogPostById(id: number): Observable<BlogPost> {
    return this.get<BlogPost>(`${this.BaseUrl}/${id}`);
  }

  createBlogPost(blogPost: CreateBlogPost): Observable<BlogPost> {
    const formData = this.convertToFormData(blogPost);
    return this.post<BlogPost>(this.BaseUrl, formData);
  }

  updateBlogPost(blogPost: UpdateBlogPost): Observable<BlogPost> {
    const formData = this.convertToFormData(blogPost);
    return this.put<BlogPost>(`${this.BaseUrl}`, formData);
  }

  deleteBlogPost(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }


  private convertToFormData(data: CreateBlogPost | UpdateBlogPost): FormData {
    const fd = new FormData();

    const isUpdate = 'id' in data;

    if (isUpdate && data.id) {
      fd.append('Id', data.id.toString());
    }

    if (data.author) {
      fd.append('Author', data.author);
    }

    if (data.publishDate) {
      fd.append('PublishDate', data.publishDate.toISOString());
    }

    if (data.readTimeInMinutes !== undefined && data.readTimeInMinutes !== null) {
      fd.append('ReadTimeInMinutes', data.readTimeInMinutes.toString());
    }

    if (isUpdate) {
      if (data.featuredImage) {
        fd.append(`featuredImage.id`, data.featuredImage.id.toString());
        fd.append(`featuredImage.url`, data.featuredImage.url);
        fd.append(`featuredImage.altText`, data.featuredImage.altText?.toString() || '');
        fd.append(`featuredImage.contentType`, data.featuredImage.contentType);
        fd.append(`featuredImage.caption`, data.featuredImage.caption?.toString() || '');
      }

      if (data.featuredImageToReplace && 'file' in data.featuredImageToReplace) {
        fd.append('featuredImageToReplace.file', data.featuredImageToReplace.file);
      }
    }
    else if (data.featuredImage && 'file' in data.featuredImage){
      fd.append('featuredImage.file', data.featuredImage.file);
    }

    const maybeFeat: any = (data as any).featuredImage;
    if (maybeFeat && typeof maybeFeat === 'object' && 'file' in maybeFeat && maybeFeat.file) {
      fd.append('FeaturedImage', maybeFeat.file);
    }

    const maybeReplace: any = (data as any).featuredImageToReplace;
    if (maybeReplace && typeof maybeReplace === 'object' && 'file' in maybeReplace && maybeReplace.file) {
      fd.append('FeaturedImageToReplace', maybeReplace.file);
    }

    if (data.translations && data.translations.length > 0) {
      data.translations.forEach((t, i) => {
        if (t.languageCode !== undefined && t.languageCode !== null) {
          fd.append(`Translations[${i}].LanguageCode`, t.languageCode.toString());
        }
        if (t.title !== undefined && t.title !== null) {
          fd.append(`Translations[${i}].Title`, t.title);
        }
        if (t.excerpt !== undefined && t.excerpt !== null) {
          fd.append(`Translations[${i}].Excerpt`, t.excerpt);
        }
        if (t.content !== undefined && t.content !== null) {
          fd.append(`Translations[${i}].Content`, t.content);
        }
      });
    }

    return fd;
  }
}
