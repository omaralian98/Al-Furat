import {Injectable} from '@angular/core';
import {HttpParams} from '@angular/common/http';
import {Observable} from 'rxjs';
import {
  RegisterRequest,
  UpdateUser,
  User,
  QueryParameters,
  PagedResult
} from '../models';
import {} from '../models';
import {} from '../models';
import {ApiService} from './api.service';

@Injectable({providedIn: 'root'})
export class UserService extends ApiService{
  private readonly BaseUrl = '/users';

  register(request: RegisterRequest): Observable<User> {
    return this.post<User>(`${this.BaseUrl}/register`, request);
  }

  list(parameters?: QueryParameters): Observable<PagedResult<User>> {
    let params = new HttpParams();
    if (parameters?.pageNumber) params = params.set('pageNumber', parameters?.pageNumber.toString());
    if (parameters?.pageSize) params = params.set('pageSize', parameters?.pageSize.toString());
    if (parameters?.searchTerm) params = params.set('search', parameters.searchTerm);

    return this.get<PagedResult<User>>(this.BaseUrl, params);
  }

  getById(id: number): Observable<User> {
    return this.get<User>(`${this.BaseUrl}/${id}`);
  }

  updateUser(request: UpdateUser): Observable<User> {
    return this.put<User>(this.BaseUrl, request);
  }

  deleteUser(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }
}
