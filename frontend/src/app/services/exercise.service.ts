import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError } from 'rxjs';
import { IExercise, IExerciseCreateRequest, IExerciseUpdateRequest } from '../models/exercise.model';
import { IApiResponse, IPaginatedResponse } from '../models/api-response.model';
import { BaseApiService } from './base-api.service';

/**
 * Сервис упражнений. Работает с реальным HTTP API.
 */
@Injectable({
  providedIn: 'root'
})
export class ExerciseService extends BaseApiService {
  constructor(http: HttpClient) {
    super(http);
  }

  /**
   * Возвращает страницу упражнений.
   */
  getExercisesAsync(page = 1, pageSize = 50, search?: string): Observable<IApiResponse<IPaginatedResponse<IExercise>>> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    if (search) {
      params = params.set('search', search);
    }

    return this.http
      .get<IApiResponse<IPaginatedResponse<IExercise>>>(`${this.apiUrl}/exercises`, { params })
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Возвращает упражнение по идентификатору.
   */
  getExerciseByIdAsync(id: number): Observable<IApiResponse<IExercise>> {
    return this.http
      .get<IApiResponse<IExercise>>(`${this.apiUrl}/exercises/${id}`)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Создаёт упражнение.
   */
  createExerciseAsync(request: IExerciseCreateRequest): Observable<IApiResponse<IExercise>> {
    return this.http
      .post<IApiResponse<IExercise>>(`${this.apiUrl}/exercises`, request)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Обновляет упражнение.
   */
  updateExerciseAsync(request: IExerciseUpdateRequest): Observable<IApiResponse<IExercise>> {
    return this.http
      .put<IApiResponse<IExercise>>(`${this.apiUrl}/exercises/${request.id}`, request)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Удаляет упражнение.
   */
  deleteExerciseAsync(id: number): Observable<IApiResponse<boolean>> {
    return this.http
      .delete<IApiResponse<boolean>>(`${this.apiUrl}/exercises/${id}`)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Переключает статус выполнения упражнения (доменная операция на бэкенде).
   */
  toggleExerciseCompleteAsync(id: number): Observable<IApiResponse<IExercise>> {
    return this.http
      .patch<IApiResponse<IExercise>>(`${this.apiUrl}/exercises/${id}/toggle-complete`, {})
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Ищет упражнения по строке.
   */
  searchExercisesAsync(query: string): Observable<IApiResponse<IExercise[]>> {
    const params = new HttpParams().set('search', query);

    return this.http
      .get<IApiResponse<IExercise[]>>(`${this.apiUrl}/exercises`, { params })
      .pipe(catchError(error => this.handleError(error)));
  }
}
