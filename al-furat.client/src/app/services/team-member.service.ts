import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {CreateTeamMember, TeamMember, UpdateTeamMember} from '../models';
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

  createTeamMember(teamMember: CreateTeamMember): Observable<TeamMember> {
    const formData = this.convertToFormData(teamMember);
    return this.post<TeamMember>(this.BaseUrl, formData);
  }

  updateTeamMember(teamMember: UpdateTeamMember): Observable<TeamMember> {
    const formData = this.convertToFormData(teamMember);
    return this.put<TeamMember>(this.BaseUrl, formData);
  }

  private convertToFormData(data: Partial<CreateTeamMember> | UpdateTeamMember): FormData {
    const formData = new FormData();

    // Add basic fields
    if ('id' in data && data.id) {
      formData.append('id', data.id.toString());
    }
    if (data.email) {
      formData.append('email', data.email);
    }
    if (data.phone) {
      formData.append('phone', data.phone);
    }

    // Add profile image if present
    if (data.profileImage && data.profileImage.file) {
      formData.append('profileImage', data.profileImage.file);
    }

    // Add social links as individual form fields
    if (data.socialLinks && data.socialLinks.length > 0) {
      data.socialLinks.forEach((socialLink, index) => {
        formData.append(`SocialLinks[${index}].Platform`, socialLink.platform.toString());
        formData.append(`SocialLinks[${index}].Url`, socialLink.url);
      });
    }

    // Add translations as individual form fields
    if (data.translations && data.translations.length > 0) {
      data.translations.forEach((translation, index) => {
        formData.append(`Translations[${index}].LanguageCode`, translation.languageCode.toString());
        formData.append(`Translations[${index}].Name`, translation.name);
        if (translation.role) {
          formData.append(`Translations[${index}].Role`, translation.role);
        }
        if (translation.bio) {
          formData.append(`Translations[${index}].Bio`, translation.bio);
        }
      });
    }

    return formData;
  }

  deleteTeamMember(id: number): Observable<boolean> {
    return this.delete<boolean>(`${this.BaseUrl}/${id}`);
  }
}
