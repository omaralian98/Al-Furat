import { Component, OnInit } from '@angular/core';
import { WorkProjectService } from '../../services/work-project.service';
import { GalleryService } from '../../services/gallery.service';
import { BlogPostService } from '../../services/blog-post.service';
import { TeamMemberService } from '../../services/team-member.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css'],
  standalone: false
})
export class DashboardComponent implements OnInit {
  stats = {
    workProjects: 0,
    galleryItems: 0,
    blogPosts: 0,
    teamMembers: 0
  };

  isLoading = true;

  constructor(
    private workProjectService: WorkProjectService,
    private galleryService: GalleryService,
    private blogPostService: BlogPostService,
    private teamMemberService: TeamMemberService
  ) {}

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    this.isLoading = true;

    // Load work projects count
    this.workProjectService.getWorkProjects().subscribe({
      next: (projects) => {
        this.stats.workProjects = projects.length;
      },
      error: (error) => {
        console.error('Error loading work projects:', error);
      }
    });

    // Load gallery items count
    this.galleryService.getGalleryItems().subscribe({
      next: (items) => {
        this.stats.galleryItems = items.length;
      },
      error: (error) => {
        console.error('Error loading gallery items:', error);
      }
    });

    // Load blog posts count
    this.blogPostService.getBlogPosts().subscribe({
      next: (posts) => {
        this.stats.blogPosts = posts.length;
      },
      error: (error) => {
        console.error('Error loading blog posts:', error);
      }
    });

    // Load team members count
    this.teamMemberService.getTeamMembers().subscribe({
      next: (members) => {
        this.stats.teamMembers = members.length;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading team members:', error);
        this.isLoading = false;
      }
    });
  }
}
