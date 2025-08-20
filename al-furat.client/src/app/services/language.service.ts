import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly LANGUAGE_KEY = 'user_language';

  constructor(public translate: TranslateService) {
    this.translate.addLangs(['en', 'ar']);
    this.translate.setDefaultLang('ar');

    this.useLang(this.getCurrentLang(), false);
  }

  useLang(lang: string, shouldRefresh: boolean = true) {
    this.translate.use(lang);
    document.documentElement.lang = lang;
    document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';

    if (shouldRefresh) {
      window.location.reload();
    }

    localStorage.setItem(this.LANGUAGE_KEY, lang);
  }

  getCurrentLang(): string {
    const savedLang = localStorage.getItem(this.LANGUAGE_KEY);
    const browserLang = this.translate.getBrowserLang();
    const defaultLang = browserLang?.match(/en|ar/) ? browserLang : 'ar';

    return savedLang ?? defaultLang;
  }
}
