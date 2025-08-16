import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { TeamMember } from '../../models/TeamMember';
import { TeamMemberService } from '../../services/team-member.service';
import { LocalizationService } from '../../services/localization.service';
import { DataLoadingService, DataState } from '../../services/data-loading.service';

@Component({
  selector: 'app-team-members-list',
  template: `
    <div class="team-members-container">
      <!-- Loading State -->
      <div *ngIf="dataState.loading && dataState.data.length === 0" class="loading">
        <p>Loading team members...</p>
      </div>

      <!-- Error State -->
      <div *ngIf="dataState.error" class="error">
        <p>Error: {{ dataState.error }}</p>
        <button (click)="refresh()">Retry</button>
      </div>

      <!-- Team Members Grid -->
      <div *ngIf="!dataState.loading && dataState.data.length > 0" class="team-grid">
        <div *ngFor="let member of dataState.data" class="team-member-card">
          <div class="member-image">
            <img 
              *ngIf="member.profileImage" 
              [src]="member.profileImage.url" 
              [alt]="member.profileImage.altText || getLocalizedTitle(member)"
              class="profile-image"
            />
            <div *ngIf="!member.profileImage" class="placeholder-image">
              <i class="fas fa-user"></i>
            </div>
          </div>
          
          <div class="member-info">
            <h3 class="member-name">{{ getLocalizedTitle(member) }}</h3>
            <p class="member-role">{{ member.role }}</p>
            <p class="member-bio">{{ getLocalizedDescription(member) }}</p>
            
            <!-- Social Links -->
            <div *ngIf="member.socialLinks?.length" class="social-links">
              <a 
                *ngFor="let social of member.socialLinks" 
                [href]="social.url" 
                target="_blank"
                class="social-link"
                [title]="social.platform"
              >
                <i [class]="social.iconClass || 'fas fa-link'"></i>
              </a>
            </div>
          </div>
        </div>
      </div>

      <!-- Load More Button -->
      <div *ngIf="dataState.hasMore && !dataState.loading" class="load-more">
        <button (click)="loadMore()" class="load-more-btn">
          Load More Team Members
        </button>
      </div>

      <!-- No More Data -->
      <div *ngIf="!dataState.hasMore && dataState.data.length > 0" class="no-more">
        <p>All team members loaded</p>
      </div>

      <!-- Empty State -->
      <div *ngIf="!dataState.loading && !dataState.error && dataState.data.length === 0" class="empty">
        <p>No team members found</p>
      </div>
    </div>
  `,
  styles: [`
    .team-members-container {
      padding: 20px;
      max-width: 1200px;
      margin: 0 auto;
    }

    .loading, .error, .empty, .no-more {
      text-align: center;
      padding: 40px;
      color: #666;
    }

    .error {
      color: #d32f2f;
    }

    .error button {
      background: #d32f2f;
      color: white;
      border: none;
      padding: 10px 20px;
      border-radius: 4px;
      cursor: pointer;
      margin-top: 10px;
    }

    .team-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
      gap: 20px;
      margin-bottom: 30px;
    }

    .team-member-card {
      border: 1px solid #e0e0e0;
      border-radius: 8px;
      overflow: hidden;
      transition: transform 0.2s, box-shadow 0.2s;
    }

    .team-member-card:hover {
      transform: translateY(-2px);
      box-shadow: 0 4px 12px rgba(0,0,0,0.1);
    }

    .member-image {
      height: 200px;
      overflow: hidden;
      background: #f5f5f5;
    }

    .profile-image {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }

    .placeholder-image {
      display: flex;
      align-items: center;
      justify-content: center;
      height: 100%;
      font-size: 48px;
      color: #ccc;
    }

    .member-info {
      padding: 20px;
    }

    .member-name {
      margin: 0 0 8px 0;
      font-size: 18px;
      font-weight: 600;
      color: #333;
    }

    .member-role {
      margin: 0 0 12px 0;
      color: #666;
      font-style: italic;
    }

    .member-bio {
      margin: 0 0 16px 0;
      color: #555;
      line-height: 1.5;
    }

    .social-links {
      display: flex;
      gap: 10px;
    }

    .social-link {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 36px;
      height: 36px;
      background: #f0f0f0;
      border-radius: 50%;
      color: #666;
      text-decoration: none;
      transition: background 0.2s, color 0.2s;
    }

    .social-link:hover {
      background: #007bff;
      color: white;
    }

    .load-more {
      text-align: center;
      margin-top: 30px;
    }

    .load-more-btn {
      background: #007bff;
      color: white;
      border: none;
      padding: 12px 24px;
      border-radius: 6px;
      cursor: pointer;
      font-size: 16px;
      transition: background 0.2s;
    }

    .load-more-btn:hover {
      background: #0056b3;
    }

    .load-more-btn:disabled {
      background: #ccc;
      cursor: not-allowed;
    }
  `]
})
export class TeamMembersListComponent implements OnInit, OnDestroy {
  dataState: DataState<TeamMember> = {
    data: [],
    loading: false,
    error: null,
    totalCount: 0,
    hasMore: true
  };

  private destroy$ = new Subject<void>();
  private lazyDataSource: any;

  constructor(
    private teamMemberService: TeamMemberService,
    private localizationService: LocalizationService,
    private dataLoadingService: DataLoadingService
  ) {}

  ngOnInit(): void {
    this.initializeLazyLoading();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private initializeLazyLoading(): void {
    this.lazyDataSource = this.dataLoadingService.createLazyDataSource<TeamMember>(
      (params) => this.teamMemberService.getAll({ isActive: true }, params),
      {
        pageSize: 6,
        autoLoad: true,
        cacheResults: true,
        resetOnRefresh: true
      }
    );

    this.lazyDataSource.data$
      .pipe(takeUntil(this.destroy$))
      .subscribe((state: DataState<TeamMember>) => {
        this.dataState = state;
      });
  }

  loadMore(): void {
    this.lazyDataSource.loadMore();
  }

  refresh(): void {
    this.lazyDataSource.refresh();
  }

  getLocalizedTitle(member: TeamMember): string {
    return this.localizationService.getLocalizedTitle(member, member.name);
  }

  getLocalizedDescription(member: TeamMember): string {
    return this.localizationService.getLocalizedDescription(member, member.bio || '');
  }
} 
 
 
 