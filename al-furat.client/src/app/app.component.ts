import { Component } from '@angular/core';
import {LanguageService} from './services';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.css'
})
export class AppComponent {
  constructor(private languageService: LanguageService) {
  }
}
