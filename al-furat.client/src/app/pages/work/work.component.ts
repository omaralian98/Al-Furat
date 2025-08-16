import { Component, OnInit } from '@angular/core';
import { WorkProject } from '../../models/WorkProject';

interface WorkCategory {
  id: string;
  name: string;
  description: string;
  projectCount: number;
}

@Component({
  selector: 'app-work',
  standalone: false,
  templateUrl: './work.component.html',
  styleUrl: './work.component.css'
})
export class WorkComponent implements OnInit {
  projects: WorkProject[] = [];
  categories: WorkCategory[] = [];
  featuredProjects: WorkProject[] = [];
  selectedCategory: string = 'all';

  ngOnInit(): void {
    this.loadProjects();
    this.loadFeaturedProjects();
  }


  private loadProjects(): void {
  }

  private loadFeaturedProjects(): void {
    this.featuredProjects = this.projects.filter(project => project.isFeatured);
  }

  formatDate(date: Date | undefined): string {
    if (!date) return '';
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long'
    });
  }

  filterByCategory(categoryId: string): void {
    this.selectedCategory = categoryId;
  }

  get filteredProjects(): WorkProject[] {
    if (this.selectedCategory === 'all') {
      return this.projects;
    }
    return this.projects.filter(project => project.category === this.selectedCategory);
  }

  getMainImageUrl(project: WorkProject): string {
    return project.mainImage?.url || '../../../assets/images/work/default-project-image.jpg';
  }

  getMainImageAlt(project: WorkProject): string {
    return project.mainImage?.altText || project.title;
  }
}
