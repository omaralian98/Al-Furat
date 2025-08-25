import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import {LanguageCode} from '../models';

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

  convertToLanguageCode(inputString: string): LanguageCode | undefined {
    const normalizedInput = inputString.toUpperCase().replace(/ /g, '_');

    for (const enumKey of Object.keys(LanguageCode)) {
      if (typeof LanguageCode[enumKey as keyof typeof LanguageCode] === 'string') {
        const enumValue = LanguageCode[enumKey as keyof typeof LanguageCode] as unknown as string;
        if (enumValue.toUpperCase().replace(/ /g, '_') === normalizedInput) {
          return LanguageCode[enumKey as keyof typeof LanguageCode] as LanguageCode;
        }
      }
    }
    return undefined;
  }
}
