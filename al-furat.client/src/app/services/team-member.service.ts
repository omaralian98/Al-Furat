import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TeamMember } from '../models/TeamMember';
import { ApiService, PaginationParams } from './api.service';

export interface TeamMemberFilters {
  isActive?: boolean;
  category?: string;
  searchTerm?: string;
}

@Injectable({
  providedIn: 'root'
})
export class TeamMemberService extends ApiService {
  
  getAll(filters?: TeamMemberFilters, pagination?: PaginationParams): Observable<TeamMember[]> {
    let params = this.createHttpParams({ ...filters, ...pagination });
    return this.get<TeamMember[]>('/TeamMembers', params);
  }

  getById(id: number): Observable<TeamMember> {
    return this.get<TeamMember>(`/TeamMembers/${id}`);
  }

  getActive(): Observable<TeamMember[]> {
    return this.get<TeamMember[]>('/TeamMembers', this.createHttpParams({ isActive: true }));
  }

  getByCategory(category: string): Observable<TeamMember[]> {
    return this.get<TeamMember[]>('/TeamMembers', this.createHttpParams({ category }));
  }

  search(searchTerm: string): Observable<TeamMember[]> {
    return this.get<TeamMember[]>('/TeamMembers', this.createHttpParams({ searchTerm }));
  }

  getFeatured(): Observable<TeamMember[]> {
    return this.get<TeamMember[]>('/TeamMembers', this.createHttpParams({ isFeatured: true }));
  }

  create(teamMember: Partial<TeamMember>): Observable<TeamMember> {
    return this.post<TeamMember>('/TeamMembers', teamMember);
  }

  update(id: number, teamMember: Partial<TeamMember>): Observable<TeamMember> {
    return this.put<TeamMember>(`/TeamMembers/${id}`, teamMember);
  }

  deleteTeamMember(id: number): Observable<void> {
    return this.delete<void>(`/TeamMembers/${id}`);
  }

  // Get localized content for a specific language
  getLocalizedContent(teamMember: TeamMember, languageCode: string) {
    const localizedContent = teamMember.localizedContents?.find(lc => lc.languageCode === languageCode);
    return localizedContent || null;
  }

  // Get localized title
  getLocalizedTitle(teamMember: TeamMember, languageCode: string): string {
    const localized = this.getLocalizedContent(teamMember, languageCode);
    return localized?.title || teamMember.name;
  }

  // Get localized description/bio
  getLocalizedDescription(teamMember: TeamMember, languageCode: string): string {
    const localized = this.getLocalizedContent(teamMember, languageCode);
    return localized?.description || teamMember.bio || '';
  }
} 
 
 
 