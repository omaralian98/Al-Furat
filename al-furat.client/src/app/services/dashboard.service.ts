import { Injectable } from '@angular/core';
import { Observable, forkJoin, map, of } from 'rxjs';
import { WorkProjectService, GalleryService, BlogPostService, TeamMemberService } from './index';

import { catchError } from 'rxjs/operators';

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
    const workProjects$ = this.workProjectService.getWorkProjects().pipe(
      map(res => res.totalCount),
      catchError(() => of(-1))
    );

    const galleryItems$ = this.galleryService.getGalleryItems().pipe(
      map(res => res.totalCount),
      catchError(() => of(-1))
    );

    const blogPosts$ = this.blogPostService.getBlogPosts().pipe(
      map(posts => posts.totalCount),
      catchError(() => of(-1))
    );

    const teamMembers$ = this.teamMemberService.getTeamMembers().pipe(
      map(members => members.length),
      catchError(() => of(-1))
    );

    return forkJoin({
      workProjects: workProjects$,
      galleryItems: galleryItems$,
      blogPosts: blogPosts$,
      teamMembers: teamMembers$
    });
  }
}
