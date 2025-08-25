import { Injectable } from '@angular/core';
import { Observable, forkJoin, map } from 'rxjs';
import { WorkProjectService, GalleryService, BlogPostService, TeamMemberService } from './index';

export interface DashboardStats {
  workProjects: number;
  galleryItems: number;
  blogPosts: number;
  teamMembers: number;
}

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  constructor(
    private workProjectService: WorkProjectService,
    private galleryService: GalleryService,
    private blogPostService: BlogPostService,
    private teamMemberService: TeamMemberService
  ) {}

  loadStats(): Observable<DashboardStats> {
    throw Error;
    // return forkJoin({
    //   workProjects: this.workProjectService.getWorkProjects(),
    //   galleryItems: this.galleryService.getGalleryItems(),
    //   blogPosts: this.blogPostService.getBlogPosts(),
    //   teamMembers: this.teamMemberService.getTeamMembers()
    // }).pipe(
    //   map(results => ({
    //     workProjects: results.workProjects.length,
    //     //galleryItems: results.galleryItems.length,
    //     blogPosts: results.blogPosts.length,
    //     teamMembers: results.teamMembers.length
    //   }))
    // );
  }
}
