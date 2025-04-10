import { Component, Input, OnInit } from '@angular/core';

@Component({
  selector: 'app-navigation-item',
  standalone: false,
  templateUrl: './navigation-item.component.html',
  styleUrl: './navigation-item.component.css'
})
export class NavigationItemComponent implements OnInit {
  @Input() text: string = 'No Text';
  @Input() navigateTo: string = '/';

  ngOnInit(): void {
  }
}
