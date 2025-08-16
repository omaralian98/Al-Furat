import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { GalleryItem } from '../models/GalleryItem';
import { ApiService, PaginationParams } from './api.service';

export interface GalleryFilters {
  isActive?: boolean;
  parentId?: number;
  searchTerm?: string;
}

@Injectable({
  providedIn: 'root'
})
export class GalleryService extends ApiService {
  
  getAll(filters?: GalleryFilters, pagination?: PaginationParams): Observable<GalleryItem[]> {
    let params = this.createHttpParams({ ...filters, ...pagination });
    return this.get<GalleryItem[]>('/Gallery', params);
  }

  getById(id: number): Observable<GalleryItem> {
    return this.get<GalleryItem>(`/Gallery/${id}`);
  }

  getActive(): Observable<GalleryItem[]> {
    return this.get<GalleryItem[]>('/Gallery', this.createHttpParams({ isActive: true }));
  }

  getRootItems(): Observable<GalleryItem[]> {
    return this.get<GalleryItem[]>('/Gallery', this.createHttpParams({ parentId: null }));
  }

  getByParent(parentId: number): Observable<GalleryItem[]> {
    return this.get<GalleryItem[]>('/Gallery', this.createHttpParams({ parentId }));
  }

  search(searchTerm: string): Observable<GalleryItem[]> {
    return this.get<GalleryItem[]>('/Gallery', this.createHttpParams({ searchTerm }));
  }

  create(galleryItem: Partial<GalleryItem>): Observable<GalleryItem> {
    return this.post<GalleryItem>('/Gallery', galleryItem);
  }

  update(id: number, galleryItem: Partial<GalleryItem>): Observable<GalleryItem> {
    return this.put<GalleryItem>(`/Gallery/${id}`, galleryItem);
  }

  deleteGalleryItem(id: number): Observable<void> {
    return this.delete<void>(`/Gallery/${id}`);
  }

  // Get localized content for a specific language
  getLocalizedContent(galleryItem: GalleryItem, languageCode: string) {
    const localizedContent = galleryItem.localizedContents?.find(lc => lc.languageCode === languageCode);
    return localizedContent || null;
  }

  // Get localized title
  getLocalizedTitle(galleryItem: GalleryItem, languageCode: string): string {
    const localized = this.getLocalizedContent(galleryItem, languageCode);
    return localized?.title || galleryItem.text || '';
  }

  // Get localized description
  getLocalizedDescription(galleryItem: GalleryItem, languageCode: string): string {
    const localized = this.getLocalizedContent(galleryItem, languageCode);
    return localized?.description || '';
  }
} 
 
 
 