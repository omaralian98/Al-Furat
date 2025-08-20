import { Component } from '@angular/core';
import { LanguageService } from '../../services/language.service';

interface Language {
  code: string;
  display: string;
  flag: string;
}

@Component({
  selector: 'app-language-switcher',
  standalone: false,
  templateUrl: './language-switcher.component.html',
  styleUrl: './language-switcher.component.css'
})

export class LanguageSwitcherComponent {
  languages: Language[] = [
    { code: 'en', display: 'English', flag: 'assets/flags/en.png' },
    { code: 'ar', display: 'العربية', flag: 'assets/flags/ar.png' }
  ];

  selectedLang!: Language;

  constructor(private languageService: LanguageService) {
    let lang = languageService.getCurrentLang();
    if (lang == 'en') {
      this.selectedLang = this.languages[0];
    }
    else if (lang == 'ar') {
      this.selectedLang = this.languages[1];
    }
  }

  onLanguageSelect(selectedLang: Language): void {
    this.languageService.useLang(selectedLang.code, selectedLang !== this.selectedLang);
    this.selectedLang = selectedLang;
  }
}
