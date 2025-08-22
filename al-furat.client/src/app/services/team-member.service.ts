import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TeamMember } from '../models/TeamMember';
import { ApiService } from './api.service';


@Injectable({
  providedIn: 'root'
})
export class TeamMemberService extends ApiService {

  private BaseUrl: string = "/TeamMembers"

  getTeamMembers(): Observable<TeamMember[]> {
    return this.get<TeamMember[]>(this.BaseUrl);
  }

  getTeamMemberById(id: number): Observable<TeamMember> {
    return this.get<TeamMember>(`${this.BaseUrl}/${id}`);
  }

  createTeamMember(teamMember: Partial<TeamMember>): Observable<TeamMember> {
    return this.post<TeamMember>(this.BaseUrl, teamMember);
  }

  updateTeamMember(teamMember: Partial<TeamMember>): Observable<TeamMember> {
    return this.put<TeamMember>(`${this.BaseUrl}/${teamMember.id}`, teamMember);
  }

  deleteTeamMember(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }
} 
