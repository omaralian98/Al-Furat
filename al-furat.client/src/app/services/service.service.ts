import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Service } from '../models/Service';
import { ApiService, PaginationParams } from './api.service';

export interface ServiceFilters {
  isActive?: boolean;
  isFeatured?: boolean;
  searchTerm?: string;
}

@Injectable({
  providedIn: 'root'
})
export class ServiceService extends ApiService {
  
  getAll(filters?: ServiceFilters, pagination?: PaginationParams): Observable<Service[]> {
    let params = this.createHttpParams({ ...filters, ...pagination });
    return this.get<Service[]>('/Services', params);
  }

  getById(id: number): Observable<Service> {
    return this.get<Service>(`/Services/${id}`);
  }

  getBySlug(slug: string): Observable<Service> {
    return this.get<Service>(`/Services/slug/${slug}`);
  }

  getActive(): Observable<Service[]> {
    return this.get<Service[]>('/Services', this.createHttpParams({ isActive: true }));
  }

  getFeatured(): Observable<Service[]> {
    return this.get<Service[]>('/Services', this.createHttpParams({ isFeatured: true }));
  }

  search(searchTerm: string): Observable<Service[]> {
    return this.get<Service[]>('/Services', this.createHttpParams({ searchTerm }));
  }

  create(service: Partial<Service>): Observable<Service> {
    return this.post<Service>('/Services', service);
  }

  update(id: number, service: Partial<Service>): Observable<Service> {
    return this.put<Service>(`/Services/${id}`, service);
  }

  deleteService(id: number): Observable<void> {
    return this.delete<void>(`/Services/${id}`);
  }

  // Get localized content for a specific language
  getLocalizedContent(service: Service, languageCode: string) {
    const localizedContent = service.localizedContents?.find(lc => lc.languageCode === languageCode);
    return localizedContent || null;
  }

  // Get localized title
  getLocalizedTitle(service: Service, languageCode: string): string {
    const localized = this.getLocalizedContent(service, languageCode);
    return localized?.title || service.title;
  }

  // Get localized description
  getLocalizedDescription(service: Service, languageCode: string): string {
    const localized = this.getLocalizedContent(service, languageCode);
    return localized?.description || service.description || '';
  }

  // Get localized content
  getLocalizedContentText(service: Service, languageCode: string): string {
    const localized = this.getLocalizedContent(service, languageCode);
    return localized?.content || service.content || '';
  }
} 
 
 
 