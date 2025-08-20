import { Component, OnInit, signal } from '@angular/core';
import { WorkProject } from '../../models/WorkProject';
import { WorkProjectService } from '../../services/work-project.service';

@Component({
  selector: 'app-work',
  standalone: false,
  templateUrl: './work.component.html',
  styleUrl: './work.component.css'
})
export class WorkComponent implements OnInit {
  projects: WorkProject[] = [];

  constructor(private workProjectService: WorkProjectService) {
  }

  ngOnInit(): void {
    this.workProjectService.getAll()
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

  //TODO Add Localization
  formatTime(durationInDays: number | undefined): string {
    if (!durationInDays) {
      return '0';
    }
    const years = Math.floor(durationInDays / 365);
    const remainingDaysAfterYears = durationInDays % 365;
    const months = Math.floor(remainingDaysAfterYears / 30);
    const days = Math.floor(remainingDaysAfterYears % 30);

    const parts = [];
    if (years > 0) parts.push(`${years} ${years === 1 ? 'year' : 'years'}`);
    if (months > 0) parts.push(`${months} ${months === 1 ? 'month' : 'months'}`);
    if (days > 0 || parts.length === 0) parts.push(`${days} ${days === 1 ? 'day' : 'days'}`);

    return parts.join(' ');
  }

  getMainImageUrl(project: WorkProject): string {
    return project.mainImage?.url || '../../../assets/images/No_Image.jpg';
  }

  getMainImageAlt(project: WorkProject): string {
    return project.mainImage?.altText || project.title;
  }
}
