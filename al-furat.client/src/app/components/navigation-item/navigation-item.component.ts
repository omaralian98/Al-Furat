import { Component, Input, OnInit, HostListener } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-navigation-item',
  standalone: false,
  templateUrl: './navigation-item.component.html',
  styleUrls: ['./navigation-item.component.css']
})
export class NavigationItemComponent implements OnInit {
  @Input() text: string = 'No Text';
  @Input() navigateTo: string = '/';

  constructor(private router: Router) { }

  ngOnInit(): void { }

  navigate(): void {
    if (this.navigateTo) {
      this.router.navigate([this.navigateTo]);
    }
  }

  @HostListener('click')
  onClick() {
    this.navigate();
  }
}
