import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { WorkProject } from '../../models/WorkProject';
import { WorkProjectService } from '../../services/work-project.service';
import { TranslateService } from '@ngx-translate/core';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-work-view',
  standalone: false,
  templateUrl: './work-view.component.html',
  styleUrl: './work-view.component.css'
})
export class WorkViewComponent implements OnInit, OnDestroy {
  project?: WorkProject;
  selectedIndex: number = 0;
  private sub?: Subscription;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private workProjectService: WorkProjectService,
    private translate: TranslateService
  ) {}

  ngOnInit(): void {
    this.sub = this.route.paramMap.subscribe(params => {
      const idParam = params.get('id');
      const id = idParam ? Number(idParam) : NaN;
      if (!id || isNaN(id)) {
        this.router.navigate(['/work']);
        return;
      }
      this.workProjectService.getById(id).subscribe({
        next: (proj) => {
          this.project = proj;
          this.selectedIndex = 0;
        },
        error: () => this.router.navigate(['/work'])
      });
    });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  getMainImageUrl(): string {
    if (!this.project) return '../../../assets/images/No_Image.jpg';
    const current = this.getCurrentImage();
    return current?.url || this.project.mainImage?.url || '../../../assets/images/No_Image.jpg';
  }

  formatDate(date?: Date): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleDateString('en-US', { year: 'numeric', month: 'numeric', day: '2-digit' });
  }

  getCurrentImage(): { url: string; altText?: string } | undefined {
    if (!this.project) return undefined;
    if (this.selectedIndex === 0) return this.project.mainImage || undefined;
    const index = this.selectedIndex - 1;
    if (!this.project.galleryImages || index < 0 || index >= this.project.galleryImages.length) return this.project.mainImage || undefined;
    return this.project.galleryImages[index] || this.project.mainImage || undefined;
  }

  selectImage(i: number): void {
    this.selectedIndex = i;
  }

  formatDimensions(): string {
    const d = this.project?.dimensions as any;
    if (!d) return this.translate.instant('WORK.DIMENSIONS') + ': ' + this.translate.instant('COMMON.NOT_SET');
    const x = Number(d.x || 0);
    const y = Number(d.y || 0);
    const z = Number(d.z || 0);
    if (x === 0 && y === 0 && z === 0) return this.translate.instant('WORK.DIMENSIONS') + ': ' + this.translate.instant('COMMON.NOT_SET');
    if (z === 0) return `${x} × ${y}`;
    return `${x} × ${y} × ${z}`;
  }

  formatTime(durationInDays?: number): string {
    if (!durationInDays) return '0';
    const years = Math.floor(durationInDays / 365);
    const remainingDaysAfterYears = durationInDays % 365;
    const months = Math.floor(remainingDaysAfterYears / 30);
    const days = Math.floor(remainingDaysAfterYears % 30);

    const parts: string[] = [];
    if (years > 0) parts.push(`${years} ${this.translate.instant(years === 1 ? 'COMMON.TIME.YEAR' : 'COMMON.TIME.YEARS')}`);
    if (months > 0) parts.push(`${months} ${this.translate.instant(months === 1 ? 'COMMON.TIME.MONTH' : 'COMMON.TIME.MONTHS')}`);
    if (days > 0 || parts.length === 0) parts.push(`${days} ${this.translate.instant(days === 1 ? 'COMMON.TIME.DAY' : 'COMMON.TIME.DAYS')}`);

    return parts.join(' ');
  }
}


