import { Component, OnInit } from '@angular/core';
import {faGlobeAsia, faBars, faDashboard, faBriefcase, faImages, faBlog, faUsers, faUser, faSignOutAlt} from '@fortawesome/free-solid-svg-icons';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard-layout',
  templateUrl: './dashboard-layout.component.html',
  styleUrls: ['./dashboard-layout.component.css'],
  standalone: false
})
export class DashboardLayoutComponent implements OnInit {
  isSidebarCollapsed = false;
  currentUser: any = null;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
    });
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed = !this.isSidebarCollapsed;
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  protected readonly languageSwitcherIcon = faGlobeAsia;
  protected readonly menuIcon = faBars;
  protected readonly dashboardIcon = faDashboard;
  protected readonly workProjectsIcon = faBriefcase;
  protected readonly galleryImagesIcon = faImages;
  protected readonly blogIcon = faBlog;
  protected readonly usersIcon = faUsers;
  protected readonly userIcon = faUser;
  protected readonly signOutIcon = faSignOutAlt;
}
