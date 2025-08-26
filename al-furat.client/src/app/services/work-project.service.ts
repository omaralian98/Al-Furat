import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { WorkProject } from '../models';
import { ApiService } from './api.service';
import {QueryParameters} from '../models/QueryParameters';
import {PagedResult} from '../models/PagedResult';


@Injectable({
  providedIn: 'root'
})
export class WorkProjectService extends ApiService {

  private BaseUrl: string = "/WorkProjects";

  getWorkProjects(param?: QueryParameters): Observable<PagedResult<WorkProject>> {
    let params = this.createHttpParams({...param });
    return this.get<PagedResult<WorkProject>>(this.BaseUrl, params);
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
