import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { WorkProject } from '../models/WorkProject';
import { ApiService, PaginationParams } from './api.service';


@Injectable({
  providedIn: 'root'
})
export class WorkProjectService extends ApiService {

  private BaseUrl: string = "/WorkProjects";

  getWorkProjects(pagination?: PaginationParams): Observable<WorkProject[]> {
    let params = this.createHttpParams({...pagination });
    return this.get<WorkProject[]>(this.BaseUrl, params);
  }

  getWorkProjectById(id: number): Observable<WorkProject> {
    return this.get<WorkProject>(`${this.BaseUrl}/${id}`);
  }

  createWorkProject(workProject: Partial<WorkProject>): Observable<WorkProject> {
    return this.post<WorkProject>(this.BaseUrl, workProject);
  }

  updateWorkProject(workProject: Partial<WorkProject>): Observable<WorkProject> {
    return this.put<WorkProject>(`${this.BaseUrl}/${workProject.id}`, workProject);
  }

  deleteWorkProject(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }
} 
