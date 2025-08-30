import {Component, OnInit} from '@angular/core';
import {
  faGlobeAsia,
  faBars,
  faDashboard,
  faBriefcase,
  faImages,
  faBlog,
  faUsers,
  faUserShield,
  faUser,
  faSignOutAlt,
  faHomeAlt,
  faEdit
} from '@fortawesome/free-solid-svg-icons';
import {Router} from '@angular/router';
import {AuthService} from '../../services';

@Component({
  selector: 'app-dashboard-layout',
  templateUrl: './dashboard-layout.component.html',
  styleUrls: ['./dashboard-layout.component.css'],
  standalone: false
})
export class DashboardLayoutComponent implements OnInit {
  isSidebarCollapsed = false;
  currentUser: any = null;
  private readonly IS_SIDE_BAR_COLLAPSED_KEY = 'side_bar';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {
  }

  ngOnInit(): void {
    const persisted = localStorage.getItem(this.IS_SIDE_BAR_COLLAPSED_KEY);
    this.isSidebarCollapsed = persisted === 'true';

    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
    });
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed = !this.isSidebarCollapsed;
    localStorage.setItem(this.IS_SIDE_BAR_COLLAPSED_KEY, String(this.isSidebarCollapsed));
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
  protected readonly teamIcon = faUsers;
  protected readonly userIcon = faUser;
  protected readonly signOutIcon = faSignOutAlt;
  protected readonly homeIcon = faHomeAlt;
  protected readonly usersIcon = faUserShield;
  protected readonly profileIcon = faEdit;
}
