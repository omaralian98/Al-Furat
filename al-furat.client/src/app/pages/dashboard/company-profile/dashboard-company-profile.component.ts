import { Component, OnInit, signal } from '@angular/core';
import { faEdit, faSave, faTimes, faLink, faPlus, faGlobe } from '@fortawesome/free-solid-svg-icons';
import { TranslateService } from '@ngx-translate/core';
import { ToastService, CompanyProfileService } from '../../../services';
import {
  CompanyProfile,
  SetCompanyProfile,
  CompanyProfileTranslation,
  LanguageCode,
  SocialLink,
  Platform
} from '../../../models';

@Component({
  selector: 'app-dashboard-company-profile',
  templateUrl: './dashboard-company-profile.component.html',
  styleUrls: ['./dashboard-company-profile.component.css', '../dashboard.component.css'],
  standalone: false
})
export class DashboardCompanyProfileComponent implements OnInit {
  profile: CompanyProfile | null = null;

  isLoading = signal<boolean>(true);
  isSubmitting = signal<boolean>(false);
  errorMessage = signal<string | undefined>(undefined);
  showEditForm = signal<boolean>(false);

  editModel: Partial<SetCompanyProfile> = {
    email: '',
    phone: '',
    translations: [],
    socialLinks: []
  };

  formErrors: string[] = [];

  LanguageCode = LanguageCode;
  Platform = Platform;

  protected readonly editIcon = faEdit;
  protected readonly saveIcon = faSave;
  protected readonly closeIcon = faTimes;
  protected readonly linkIcon = faLink;
  protected readonly addIcon = faPlus;
  protected readonly globeIcon = faGlobe;

  constructor(
    private companyProfileService: CompanyProfileService,
    private toastService: ToastService,
    private translateService: TranslateService
  ) {}

  ngOnInit(): void {
    this.loadProfile();
    this.initializeEditModel();
  }

  loadProfile(): void {
    this.isLoading.set(true);
    this.errorMessage.set(undefined);

    this.companyProfileService.getCompanyProfile().subscribe({
      next: (p) => {
        this.profile = p;
        this.isLoading.set(false);
        this.mapProfileToEditModel(p);
      },
      error: (err) => {
        this.isLoading.set(false);
        this.errorMessage.set(err?.message || 'Failed to load company profile');
        this.toastService.showError('DASHBOARD.COMPANY_PROFILE.MESSAGES.LOAD_ERROR');
      }
    });
  }

  retryLoad(): void {
    this.loadProfile();
  }

  showEdit(): void {
    this.mapProfileToEditModel(this.profile || undefined);
    this.showEditForm.set(true);
  }

  cancelEdit(): void {
    this.showEditForm.set(false);
    this.formErrors = [];
    this.isSubmitting.set(false);
    this.mapProfileToEditModel(this.profile || undefined);
  }

  saveProfile(): void {
    if (!this.validateForm()) return;

    this.isSubmitting.set(true);

    const payload: SetCompanyProfile = {
      email: this.editModel.email,
      phone: this.editModel.phone,
      translations: (this.editModel.translations || []).map(t => ({ ...t } as CompanyProfileTranslation)),
      socialLinks: (this.editModel.socialLinks || []).map(s => ({ ...s }))
    } as SetCompanyProfile;

    this.companyProfileService.setCompanyProfile(payload).subscribe({
      next: (updated) => {
        this.profile = updated;
        this.toastService.showSuccess('DASHBOARD.COMPANY_PROFILE.MESSAGES.UPDATED_SUCCESS');
        this.showEditForm.set(false);
        this.isSubmitting.set(false);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.toastService.showError('DASHBOARD.COMPANY_PROFILE.MESSAGES.UPDATE_ERROR');
      }
    });
  }

  addTranslation(): void {
    if (!this.editModel.translations) this.editModel.translations = [];
    this.editModel.translations.push({
      languageCode: this.currentLanguageCode(),
      name: '',
      location: ''
    } as CompanyProfileTranslation);
  }

  removeTranslation(index: number): void {
    if (!this.editModel.translations) return;
    if (this.editModel.translations.length > 1) {
      this.editModel.translations.splice(index, 1);
    }
  }

  addSocialLink(): void {
    if (!this.editModel.socialLinks) this.editModel.socialLinks = [];
    this.editModel.socialLinks.push({ platform: Platform.Other, url: '' } as SocialLink);
  }

  removeSocialLink(index: number): void {
    if (!this.editModel.socialLinks) return;
    this.editModel.socialLinks.splice(index, 1);
  }

  getPlatformName(platform: Platform): string {
    const key = platform.toString().toUpperCase();
    return this.translateService.instant(`DASHBOARD.COMPANY_PROFILE.PLATFORMS.${key}`);
  }

  getTranslatedName(profile: CompanyProfile | null): string {
    if (!profile) return '';
    const lang = this.translateService.currentLang || 'en';
    const match = (profile.translations || []).find(t => this.langMatchesCode(lang, t.languageCode));
    if (match && match.name) return match.name;
    if (profile.name) return profile.name;
    if ((profile.translations || []).length > 0) return profile.translations[0].name || '';
    return '';
  }

  getTranslatedLocation(profile: CompanyProfile | null): string {
    if (!profile) return '';
    const lang = this.translateService.currentLang || 'en';
    const match = (profile.translations || []).find(t => this.langMatchesCode(lang, t.languageCode));
    if (match && match.location) return match.location!;
    if (profile.location) return profile.location;
    if ((profile.translations || []).length > 0) return profile.translations[0].location || '';
    return '';
  }

  private langMatchesCode(lang: string, code: LanguageCode | undefined): boolean {
    if (!code) return false;
    if (lang.toLowerCase().startsWith('en')) return code === LanguageCode.En;
    return code === LanguageCode.Ar;
  }

  private currentLanguageCode(): LanguageCode {
    const lang = this.translateService.currentLang || 'en';
    return lang.toLowerCase().startsWith('en') ? LanguageCode.En : LanguageCode.Ar;
  }

  private validateForm(): boolean {
    this.formErrors = [];

    const translations = this.editModel.translations || [];
    if (translations.length === 0) {
      this.formErrors.push(this.translateService.instant('DASHBOARD.COMPANY_PROFILE.VALIDATIONS.AT_LEAST_ONE_TRANSLATION'));
    } else {
      const hasValid = translations.some(t => t.name && t.name.trim().length > 0);
      if (!hasValid) {
        this.formErrors.push(this.translateService.instant('DASHBOARD.COMPANY_PROFILE.VALIDATIONS.AT_LEAST_ONE_NAME'));
      }
    }

    if (this.editModel.socialLinks) {
      const invalid = this.editModel.socialLinks.filter(l => !l.url || !l.url.trim());
      if (invalid.length > 0) {
        this.formErrors.push(this.translateService.instant('DASHBOARD.COMPANY_PROFILE.VALIDATIONS.SOCIAL_LINKS_URLS'));
      }
    }

    return this.formErrors.length === 0;
  }

  private initializeEditModel(): void {
    this.editModel = {
      email: '',
      phone: '',
      translations: [
        { languageCode: this.currentLanguageCode(), name: '', location: '' }
      ],
      socialLinks: []
    };
  }

  private mapProfileToEditModel(p?: CompanyProfile | null): void {
    if (!p) {
      this.initializeEditModel();
      return;
    }

    this.editModel.email = p.email;
    this.editModel.phone = p.phone;

    this.editModel.socialLinks = (p.socialLinks || []).map(s => ({ ...s }));

    if (p.translations && p.translations.length > 0) {
      this.editModel.translations = p.translations.map(t => ({ ...t } as CompanyProfileTranslation));
    } else {
      this.editModel.translations = [
        {
          languageCode: this.currentLanguageCode(),
          name: p.name || '',
          location: p.location || ''
        } as CompanyProfileTranslation
      ];
    }
  }
}
