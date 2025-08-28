import { Component, OnInit } from '@angular/core';
import { WorkProjectService } from '../../../services/work-project.service';
import { WorkProject } from '../../../models/WorkProject';

@Component({
  selector: 'app-dashboard-work-projects',
  templateUrl: './dashboard-work-projects.component.html',
  styleUrls: ['./dashboard-work-projects.component.css', '../dashboard.component.css'],
  standalone: false
})
export class DashboardWorkProjectsComponent implements OnInit {
  workProjects: WorkProject[] = [];
  isLoading = true;
  showAddForm = false;
  editingProject: WorkProject | null = null;

  newProject: Partial<WorkProject> = {
    title: '',
    description: '',
    technique: '',
    materials: '',
    location: '',
    client: '',
    dimensions: '',
    durationInDays: 0
  };

  constructor(private workProjectService: WorkProjectService) {}

  ngOnInit(): void {
    this.loadWorkProjects();
  }

  loadWorkProjects(): void {
    this.isLoading = true;
    this.workProjectService.getWorkProjects().subscribe({
      next: (projects) => {
        this.workProjects = projects.items;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading work projects:', error);
        this.isLoading = false;
      }
    });
  }

  showAddProjectForm(): void {
    this.showAddForm = true;
    this.editingProject = null;
    this.resetForm();
  }

  showEditProjectForm(project: WorkProject): void {
    this.editingProject = { ...project };
    this.newProject = { ...project };
    this.showAddForm = true;
  }

  cancelForm(): void {
    this.showAddForm = false;
    this.editingProject = null;
    this.resetForm();
  }

  saveProject(): void {
    if (this.editingProject) {
      this.updateProject();
    } else {
      this.createProject();
    }
  }

  createProject(): void {
    const project = this.newProject as WorkProject;
    this.workProjectService.createWorkProject(project).subscribe({
      next: (createdProject) => {
        this.workProjects.push(createdProject);
        this.showAddForm = false;
        this.resetForm();
      },
      error: (error) => {
        console.error('Error creating work project:', error);
      }
    });
  }

  updateProject(): void {
    if (!this.editingProject) return;

    const project = { ...this.editingProject, ...this.newProject };
    this.workProjectService.updateWorkProject(project).subscribe({
      next: (updatedProject) => {
        const index = this.workProjects.findIndex(p => p.id === updatedProject.id);
        if (index !== -1) {
          this.workProjects[index] = updatedProject;
        }
        this.showAddForm = false;
        this.editingProject = null;
        this.resetForm();
      },
      error: (error) => {
        console.error('Error updating work project:', error);
      }
    });
  }

  deleteProject(projectId: number): void {
    if (confirm('Are you sure you want to delete this project?')) {
      this.workProjectService.deleteWorkProject(projectId).subscribe({
        next: () => {
          this.workProjects = this.workProjects.filter(p => p.id !== projectId);
        },
        error: (error) => {
          console.error('Error deleting work project:', error);
        }
      });
    }
  }

  private resetForm(): void {
    this.newProject = {
      title: '',
      description: '',
      technique: '',
      materials: '',
      location: '',
      client: '',
      dimensions: '',
      durationInDays: 0
    };
  }
}
