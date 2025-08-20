import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TeamMember } from '../models/TeamMember';
import { ApiService } from './api.service';


@Injectable({
  providedIn: 'root'
})
export class TeamMemberService extends ApiService {

  private BaseUrl: string = "/TeamMembers"

  getAll(): Observable<TeamMember[]> {
    return this.get<TeamMember[]>(this.BaseUrl);
  }

  getById(id: number): Observable<TeamMember> {
    return this.get<TeamMember>(`${this.BaseUrl}/${id}`);
  }

  create(teamMember: Partial<TeamMember>): Observable<TeamMember> {
    return this.post<TeamMember>(this.BaseUrl, teamMember);
  }

  update(id: number, teamMember: Partial<TeamMember>): Observable<TeamMember> {
    return this.put<TeamMember>(`${this.BaseUrl}/${id}`, teamMember);
  }

  deleteTeamMember(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }
} 
