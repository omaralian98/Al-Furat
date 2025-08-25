import {Injectable} from '@angular/core';
import {Observable, of} from 'rxjs';
import {CompanyProfile, LanguageCode, Platform, SetCompanyProfile} from '../models';
import {ApiService} from './api.service';
import {HttpClient} from '@angular/common/http';
import {LanguageService} from './language.service';
import {ToastService} from './toast.service';
import {catchError, shareReplay} from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class CompanyProfileService extends ApiService {

  private companyProfile$?: Observable<CompanyProfile>;
  private language: LanguageService;

  constructor(http: HttpClient,
              languageService: LanguageService,
              toastService: ToastService) {
    super(http, languageService, toastService);
    this.language = languageService;
    this.reloadCompanyProfile();
  }

  private BaseUrl: string = "/CompanyProfile"

  private reloadCompanyProfile(): void {
    this.companyProfile$ = undefined;
  }

  getCompanyProfile(): Observable<CompanyProfile> {
    if (!this.companyProfile$) {
      this.companyProfile$ = this.get<CompanyProfile>(this.BaseUrl).pipe(
        catchError(() => this.fetchFallbackProfile()),
        shareReplay(1)
      );
    }

    return this.companyProfile$;
  }

  setCompanyProfile(setCompanyProfile: SetCompanyProfile): Observable<CompanyProfile> {
    return this.put<CompanyProfile>(`${this.BaseUrl}`, setCompanyProfile);
  }

  private fetchFallbackProfile(): Observable<CompanyProfile> {
    let languageCode = this.language.convertToLanguageCode(this.language.translate.currentLang || 'ar')!;
    return of({
      name: languageCode === LanguageCode.En ? "Al-Furat Orientals" : "الفرات للشرقيات",
      location: languageCode === LanguageCode.En ? "Syria - Damascus" : "سوريا - دمشق",
      email: "Alfurat@alfurat.com",
      phone: "+963 946 149 745",
      socialLinks: [
        {
          platform: Platform.Facebook,
          url: "https://facebook.com"
        },
        {
          platform: Platform.WhatsApp,
          url: "https://whatsApp.com"
        },
        {
          platform: Platform.Instagram,
          url: "https://instagram.com"
        },
        {
          platform: Platform.Twitter,
          url: "https://twitter.com"
        }
      ]
    } as CompanyProfile);
  }
}
