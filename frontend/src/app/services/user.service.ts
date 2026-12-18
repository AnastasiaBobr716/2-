import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError } from 'rxjs';
import { IUser, IUserCreateRequest, IUserUpdateRequest } from '../models/user.model';
import { IApiResponse, IPaginatedResponse } from '../models/api-response.model';
import { BaseApiService } from './base-api.service';

/**
 * Сервис пользователей. Работает с реальным HTTP API.
 */
@Injectable({
  providedIn: 'root'
})
export class UserService extends BaseApiService {
  constructor(http: HttpClient) {
    super(http);
  }

  /**
   * Возвращает страницу пользователей.
   */
  getUsersAsync(page = 1, pageSize = 10, search?: string): Observable<IApiResponse<IPaginatedResponse<IUser>>> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    if (search) {
      params = params.set('search', search);
    }

    return this.http
      .get<IApiResponse<IPaginatedResponse<IUser>>>(`${this.apiUrl}/users`, { params })
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Возвращает пользователя по идентификатору.
   */
  getUserByIdAsync(id: number): Observable<IApiResponse<IUser>> {
    return this.http
      .get<IApiResponse<IUser>>(`${this.apiUrl}/users/${id}`)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Создаёт пользователя.
   */
  createUserAsync(request: IUserCreateRequest): Observable<IApiResponse<IUser>> {
    return this.http
      .post<IApiResponse<IUser>>(`${this.apiUrl}/users`, request)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Обновляет пользователя.
   */
  updateUserAsync(request: IUserUpdateRequest): Observable<IApiResponse<IUser>> {
    return this.http
      .put<IApiResponse<IUser>>(`${this.apiUrl}/users/${request.id}`, request)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Удаляет пользователя.
   */
  deleteUserAsync(id: number): Observable<IApiResponse<boolean>> {
    return this.http
      .delete<IApiResponse<boolean>>(`${this.apiUrl}/users/${id}`)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Ищет пользователей по строке.
   */
  searchUsersAsync(query: string): Observable<IApiResponse<IUser[]>> {
    const params = new HttpParams().set('search', query);

    return this.http
      .get<IApiResponse<IUser[]>>(`${this.apiUrl}/users`, { params })
      .pipe(catchError(error => this.handleError(error)));
  }
}
