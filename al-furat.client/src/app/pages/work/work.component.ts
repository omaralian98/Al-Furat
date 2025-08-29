import { Component, OnInit, signal } from '@angular/core';
import { WorkProject } from '../../models';
import { WorkProjectService } from '../../services';
import {TranslateService} from '@ngx-translate/core';

@Component({
  selector: 'app-work',
  standalone: false,
  templateUrl: './work.component.html',
  styleUrl: './work.component.css'
})
export class WorkComponent implements OnInit {
  workProjects: WorkProject[] = [];

  endReached = signal<boolean>(false);
  isLoading = signal<boolean>(false);
  errorMessage = signal<string| undefined>(undefined);

  pageNumber = 1;
  readonly pageSize = 2;

  constructor(private workProjectService: WorkProjectService, private translate: TranslateService) {
  }

  ngOnInit(): void {
    this.loadWorkProjects();
  }

  loadWorkProjects(): void {
    if (this.isLoading() || this.endReached()) return;

    this.isLoading.set(true);
    this.workProjectService.getWorkProjects({
      pageNumber: this.pageNumber,
      pageSize: this.pageSize
    }).subscribe({
      next: (paged) => {
        this.workProjects = [...this.workProjects, ...paged.items];

        this.pageNumber += 1;

        if (!paged.hasNextPage || paged.items.length === 0) {
          this.endReached.set(true);
        }
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.message || 'Failed to load projects');
        this.isLoading.set(false);
      }
    });
  }


  formatDate(date: Date | undefined): string {
    if (!date) return '';
    let dateObject = new Date(date);
    return dateObject.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'numeric',
      day: '2-digit'
    });
  }

  formatTime(durationInDays: number | undefined): string {
    if (!durationInDays) {
      return '0';
    }
    const years = Math.floor(durationInDays / 365);
    const remainingDaysAfterYears = durationInDays % 365;
    const months = Math.floor(remainingDaysAfterYears / 30);
    const days = Math.floor(remainingDaysAfterYears % 30);

    const parts = [];
    if (years > 0) parts.push(`${years} ${this.translate.instant(years === 1 ? 'COMMON.TIME.YEAR' : 'COMMON.TIME.YEARS')}`);
    if (months > 0) parts.push(`${months} ${this.translate.instant(months === 1 ? 'COMMON.TIME.MONTH' : 'COMMON.TIME.MONTHS')}`);
    if (days > 0 || parts.length === 0) parts.push(`${days} ${this.translate.instant(days === 1 ? 'COMMON.TIME.DAY' : 'COMMON.TIME.DAYS')}`);

    return parts.join(' ');
  }

  getMainImageUrl(project: WorkProject): string {
    return project.mainImage?.url || 'assets/images/No_Image.jpg';
  }

  getMainImageAlt(project: WorkProject): string {
    return project.mainImage?.altText || project.title;
  }

  scrollDistance = 1;
  scrollUpDistance = 1.5;
  throttle = 50;

  onScrollDown(ev: any) {
    this.loadWorkProjects();
  }
}
