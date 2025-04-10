import { Component, Input } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-logo',
  standalone: false,
  templateUrl: './logo.component.html',
  styleUrl: './logo.component.css'
})
export class LogoComponent {
  @Input() singleLine: boolean = true;
  constructor(private router:Router) {

  }

  onClick(): void {
    this.router.navigateByUrl('/');
  }
}
