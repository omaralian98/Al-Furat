import { Component, Input, OnInit } from '@angular/core';
import { faBars, faXmark } from '@fortawesome/free-solid-svg-icons'

@Component({
  selector: 'app-navigation',
  standalone: false,
  templateUrl: './navigation.component.html',
  styleUrl: './navigation.component.css'
})
export class NavigationComponent implements OnInit {
  @Input() text: string = 'No Text';
  @Input() navigateTo: string = '/';
  faMenu = faBars;
  showNavMenu: boolean = false;

  ngOnInit(): void {
  }

  toggleShowNavMenu(): void {
    this.showNavMenu = !this.showNavMenu;
    this.faMenu = this.showNavMenu ? faXmark : faBars;
  }
}
