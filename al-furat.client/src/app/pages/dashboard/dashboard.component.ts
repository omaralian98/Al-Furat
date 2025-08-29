import { Component, OnInit } from '@angular/core';
import {faBriefcase, faImages, faBlog, faUsers, faPlus} from '@fortawesome/free-solid-svg-icons';
import { DashboardService, DashboardStats } from '../../services';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css'],
  standalone: false
})
export class DashboardComponent implements OnInit {
  stats: DashboardStats = {
    workProjects: 0,
    galleryItems: 0,
    blogPosts: 0,
    teamMembers: 0
  };

  isLoading = true;
  hasError = false;
  errorMessage = '';

  constructor(
    private dashboardService: DashboardService
  ) {}

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    this.isLoading = true;
    this.hasError = false;
    this.errorMessage = '';

    this.dashboardService.loadStats().subscribe({
      next: (stats) => {
        console.log(stats);
        this.stats = stats;
        this.isLoading = false;
        this.hasError = false;
      },
      error: (error) => {
        console.error('Error loading dashboard stats:', error);
        this.isLoading = false;
        this.hasError = true;
        this.errorMessage = error.message || 'Failed to load dashboard statistics';
      }
    });
  }

  retryLoad(): void {
    this.loadStats();
  }

  protected readonly workProjectsIcon = faBriefcase;
  protected readonly galleryImagesIcon = faImages;
  protected readonly blogIcon = faBlog;
  protected readonly usersIcon = faUsers;
  protected readonly addIcon = faPlus;
}
