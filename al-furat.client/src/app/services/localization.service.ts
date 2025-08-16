import { Injectable } from '@angular/core';
import { Observable, BehaviorSubject } from 'rxjs';
import { LanguageService } from './language.service';
import { LocalizedContent } from '../models/LocalizedContent';

export interface LocalizedData {
  title: string;
  description?: string;
  content?: string;
  metaTitle?: string;
  metaDescription?: string;
  metaKeywords?: string;
}

@Injectable({
  providedIn: 'root'
})
export class LocalizationService {
  private currentLanguageSubject = new BehaviorSubject<string>('en');
  public currentLanguage$ = this.currentLanguageSubject.asObservable();

  constructor(private languageService: LanguageService) {
    // Subscribe to language changes
    this.languageService.translate.onLangChange.subscribe(event => {
      this.currentLanguageSubject.next(event.lang);
    });
    
    // Set initial language
    this.currentLanguageSubject.next(this.languageService.translate.currentLang);
  }

  // Get current language
  getCurrentLanguage(): string {
    return this.currentLanguageSubject.value;
  }

  // Get localized content for current language
  getLocalizedContent<T extends { localizedContents?: LocalizedContent[] }>(
    entity: T,
    fallbackTitle?: string,
    fallbackDescription?: string
  ): LocalizedData {
    const currentLang = this.getCurrentLanguage();
    const localizedContent = entity.localizedContents?.find(lc => lc.languageCode === currentLang);
    
    return {
      title: localizedContent?.title || fallbackTitle || '',
      description: localizedContent?.description || fallbackDescription || '',
      content: localizedContent?.content || '',
      metaTitle: localizedContent?.metaTitle || '',
      metaDescription: localizedContent?.metaDescription || '',
      metaKeywords: localizedContent?.metaKeywords || ''
    };
  }

  // Get localized title
  getLocalizedTitle<T extends { localizedContents?: LocalizedContent[] }>(
    entity: T,
    fallbackTitle: string
  ): string {
    const currentLang = this.getCurrentLanguage();
    const localizedContent = entity.localizedContents?.find(lc => lc.languageCode === currentLang);
    return localizedContent?.title || fallbackTitle;
  }

  // Get localized description
  getLocalizedDescription<T extends { localizedContents?: LocalizedContent[] }>(
    entity: T,
    fallbackDescription: string
  ): string {
    const currentLang = this.getCurrentLanguage();
    const localizedContent = entity.localizedContents?.find(lc => lc.languageCode === currentLang);
    return localizedContent?.description || fallbackDescription;
  }

  // Get localized content text
  getLocalizedContentText<T extends { localizedContents?: LocalizedContent[] }>(
    entity: T,
    fallbackContent: string
  ): string {
    const currentLang = this.getCurrentLanguage();
    const localizedContent = entity.localizedContents?.find(lc => lc.languageCode === currentLang);
    return localizedContent?.content || fallbackContent;
  }

  // Check if entity has localized content for current language
  hasLocalizedContent<T extends { localizedContents?: LocalizedContent[] }>(entity: T): boolean {
    const currentLang = this.getCurrentLanguage();
    return entity.localizedContents?.some(lc => lc.languageCode === currentLang) || false;
  }

  // Get all available languages for an entity
  getAvailableLanguages<T extends { localizedContents?: LocalizedContent[] }>(entity: T): string[] {
    return entity.localizedContents?.map(lc => lc.languageCode) || [];
  }

  // Switch language
  switchLanguage(languageCode: string): void {
    this.languageService.useLang(languageCode);
  }

  // Get language direction (RTL/LTR)
  getLanguageDirection(languageCode?: string): 'rtl' | 'ltr' {
    const lang = languageCode || this.getCurrentLanguage();
    return lang === 'ar' ? 'rtl' : 'ltr';
  }

  // Get current language direction
  getCurrentLanguageDirection(): 'rtl' | 'ltr' {
    return this.getLanguageDirection();
  }
} 
 
 
 