import {Injectable} from '@angular/core';
import {Observable, of} from 'rxjs';
import {CreateTeamMember, LanguageCode, Platform, TeamMember, UpdateTeamMember} from '../models';
import {ApiService} from './api.service';
import {PagedResult} from '../models/PagedResult';
import {HttpClient, HttpParams} from '@angular/common/http';
import {catchError, map} from 'rxjs/operators';
import {environment} from '../../environments/environment';
import {LanguageService} from './language.service';
import {ToastService} from './toast.service';


@Injectable({
  providedIn: 'root'
})
export class TeamMemberService extends ApiService {

  private BaseUrl: string = "/TeamMembers"

  private language: LanguageService;
  constructor(
    http: HttpClient,
    languageService: LanguageService,
    toastService: ToastService
  ) {
    super(http, languageService, toastService)
    this.language = languageService;
  }

  getTeamMembers(): Observable<TeamMember[]> {
    let params = new HttpParams()
      .set('pageNumber', '1')
      .set('pageSize', '100');

    return this.get<PagedResult<TeamMember>>(`${this.BaseUrl}`, params).pipe(
      map(res => res.items),
      catchError((err) => {
        if (environment.useLocalData) {
          let currentLanguage= this.language.convertToLanguageCode(this.language.getCurrentLang())!;
          console.log(currentLanguage);
          let teamMembers = [
            {
              id: 1,
              name: currentLanguage === LanguageCode.Ar ? 'سمير العليان' : 'Samir Al-Alyan',
              role: currentLanguage === LanguageCode.Ar ? 'مؤسس' : 'Founder',
              phone: '+963 933 457 088',
              socialLinks: [
                {
                  platform: Platform.Facebook,
                  url: 'https://www.facebook.com/profile.php?id=100002105857162'
                },
                {
                  platform: Platform.WhatsApp,
                  url: 'https://wa.me/963933457088'
                }
              ],
              profileImage: {
                url: '../../assets/images/founders-pictures/samir.jpg'
              }
            },
            {
              id: 2,
              name: currentLanguage == LanguageCode.Ar ? 'سعيد العليان' : 'Saeed Al-Alyan',
              role: currentLanguage == LanguageCode.Ar ? 'مؤسس' : 'Founder',
              bio: '',
              email: '',
              phone: '',
              socialLinks: [
                {
                  platform: Platform.Facebook,
                  url: 'https://www.facebook.com/saeed.alian35'
                }
              ],
              profileImage: {
                url: '../../assets/images/founders-pictures/saeed.jpg'
              }
            },
            {
              id: 3,
              name: currentLanguage == LanguageCode.Ar ? 'سليمان العليان' : 'Suleiman Al-Alyan',
              role: currentLanguage == LanguageCode.Ar ? 'مؤسس' : 'Founder',
              bio: '',
              email: '',
              phone: '',
              socialLinks: [
                {
                  platform: Platform.Facebook,
                  url: 'https://www.facebook.com/profile.php?id=100010629821723'
                }
              ],
              profileImage: {
                url: '../../assets/images/founders-pictures/suleiman.jpg'
              }
            },
            {
              id: 4,
              name: currentLanguage == LanguageCode.Ar ? 'سليم العليان' : 'Salim Al-Alyan',
              role: currentLanguage == LanguageCode.Ar ? 'مؤسس' : 'Founder',
              bio: '',
              email: '',
              phone: '+936 937 962 090',
              socialLinks: [
                {
                  platform: Platform.Facebook,
                  url: 'https://www.facebook.com/salim.alayan.3'
                },
                {
                  platform: Platform.WhatsApp,
                  url: 'https://wa.me/936937962090'
                }
              ],
              profileImage: {
                url: '../../assets/images/founders-pictures/salim.jpg'
              }
            }
          ] as TeamMember[];

          return of(teamMembers);
        }
        else {
          return [];
        }
      })
    );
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

    if ('id' in data && data.id) {
      formData.append('id', data.id.toString());
    }
    if (data.email) {
      formData.append('email', data.email);
    }
    if (data.phone) {
      formData.append('phone', data.phone);
    }

    if (data.profileImage && data.profileImage.file) {
      formData.append('profileImage', data.profileImage.file);
    }

    if (data.socialLinks && data.socialLinks.length > 0) {
      data.socialLinks.forEach((socialLink, index) => {
        formData.append(`SocialLinks[${index}].Platform`, socialLink.platform.toString());
        formData.append(`SocialLinks[${index}].Url`, socialLink.url);
      });
    }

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
