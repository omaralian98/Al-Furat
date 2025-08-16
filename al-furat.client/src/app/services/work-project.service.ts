import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { WorkProject } from '../models/WorkProject';
import { ApiService, PaginationParams } from './api.service';

export interface WorkProjectFilters {
  isActive?: boolean;
  category?: string;
  technique?: string;
  isFeatured?: boolean;
  searchTerm?: string;
}

@Injectable({
  providedIn: 'root'
})
export class WorkProjectService extends ApiService {
  
  getAll(filters?: WorkProjectFilters, pagination?: PaginationParams): Observable<WorkProject[]> {
    let params = this.createHttpParams({ ...filters, ...pagination });
    return this.get<WorkProject[]>('/WorkProjects', params);
  }

  getById(id: number): Observable<WorkProject> {
    return this.get<WorkProject>(`/WorkProjects/${id}`);
  }

  getActive(): Observable<WorkProject[]> {
    return this.get<WorkProject[]>('/WorkProjects', this.createHttpParams({ isActive: true }));
  }

  getByCategory(category: string): Observable<WorkProject[]> {
    return this.get<WorkProject[]>('/WorkProjects', this.createHttpParams({ category }));
  }

  getByTechnique(technique: string): Observable<WorkProject[]> {
    return this.get<WorkProject[]>('/WorkProjects', this.createHttpParams({ technique }));
  }

  getFeatured(): Observable<WorkProject[]> {
    return this.get<WorkProject[]>('/WorkProjects', this.createHttpParams({ isFeatured: true }));
  }

  search(searchTerm: string): Observable<WorkProject[]> {
    return this.get<WorkProject[]>('/WorkProjects', this.createHttpParams({ searchTerm }));
  }

  getCategories(): Observable<string[]> {
    return this.get<string[]>('/WorkProjects/categories');
  }

  getTechniques(): Observable<string[]> {
    return this.get<string[]>('/WorkProjects/techniques');
  }

  create(workProject: Partial<WorkProject>): Observable<WorkProject> {
    return this.post<WorkProject>('/WorkProjects', workProject);
  }

  update(id: number, workProject: Partial<WorkProject>): Observable<WorkProject> {
    return this.put<WorkProject>(`/WorkProjects/${id}`, workProject);
  }

  deleteWorkProject(id: number): Observable<void> {
    return this.delete<void>(`/WorkProjects/${id}`);
  }

  // Get localized content for a specific language
  getLocalizedContent(workProject: WorkProject, languageCode: string) {
    const localizedContent = workProject.localizedContents?.find(lc => lc.languageCode === languageCode);
    return localizedContent || null;
  }

  // Get localized title
  getLocalizedTitle(workProject: WorkProject, languageCode: string): string {
    const localized = this.getLocalizedContent(workProject, languageCode);
    return localized?.title || workProject.title;
  }

  // Get localized description
  getLocalizedDescription(workProject: WorkProject, languageCode: string): string {
    const localized = this.getLocalizedContent(workProject, languageCode);
    return localized?.description || workProject.description || '';
  }

  // Get localized content
  getLocalizedContentText(workProject: WorkProject, languageCode: string): string {
    const localized = this.getLocalizedContent(workProject, languageCode);
    return localized?.content || '';
  }
} 
 
 
 