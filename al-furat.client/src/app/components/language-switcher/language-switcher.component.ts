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

  selectedLang: Language = this.languages[0];

  constructor(private languageService: LanguageService) { }

  onLanguageSelect(selectedLang: any): void {
    this.selectedLang = selectedLang;
    this.languageService.useLang(selectedLang.code);
  }
}
