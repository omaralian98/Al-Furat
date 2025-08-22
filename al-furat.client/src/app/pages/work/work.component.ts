import { Component, OnInit, signal } from '@angular/core';
import { WorkProject } from '../../models/WorkProject';
import { WorkProjectService } from '../../services/work-project.service';
import {TranslateService} from '@ngx-translate/core';

@Component({
  selector: 'app-work',
  standalone: false,
  templateUrl: './work.component.html',
  styleUrl: './work.component.css'
})
export class WorkComponent implements OnInit {
  projects: WorkProject[] = [];

  constructor(private workProjectService: WorkProjectService, private translate: TranslateService) {
  }

  ngOnInit(): void {
    this.workProjectService.getWorkProjects()
      .subscribe(workProjects => {
        this.projects = workProjects;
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
    return project.mainImage?.url || '../../../assets/images/No_Image.jpg';
  }

  getMainImageAlt(project: WorkProject): string {
    return project.mainImage?.altText || project.title;
  }
}
