import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { GalleryItem } from '../models/GalleryItem';
import { ApiService, PaginationParams } from './api.service';

@Injectable({
  providedIn: 'root'
})
export class GalleryService extends ApiService {

  private BaseUrl: string = "/Gallery"

  getAll(pagination?: PaginationParams): Observable<GalleryItem[]> {
    let params = this.createHttpParams({...pagination });
    return this.get<GalleryItem[]>(this.BaseUrl, params);
  }

  getById(id: number): Observable<GalleryItem> {
    return this.get<GalleryItem>(`/Gallery/${id}`);
  }

  create(galleryItem: Partial<GalleryItem>): Observable<GalleryItem> {
    return this.post<GalleryItem>(this.BaseUrl, galleryItem);
  }

  update(id: number, galleryItem: Partial<GalleryItem>): Observable<GalleryItem> {
    return this.put<GalleryItem>(`${this.BaseUrl}${id}`, galleryItem);
  }

  deleteGalleryItem(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}${id}`);
  }
} 
