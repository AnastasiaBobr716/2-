import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { IApiError } from '../models/api-response.model';
import { environment } from '../../environments/environment';

/**
 * Базовый сервис для работы с HTTP API.
 * Содержит общую логику формирования URL и обработки ошибок.
 */
@Injectable({
  providedIn: 'root'
})
export abstract class BaseApiService {
  protected readonly apiUrl = environment.apiUrl;

  constructor(protected readonly http: HttpClient) {}

  /**
   * Преобразует ошибку HttpClient в единый формат IApiError.
   */
  protected handleError(error: HttpErrorResponse): Observable<never> {
    let apiError: IApiError;

    if (error.status === 0) {
      apiError = {
        code: 'NETWORK_ERROR',
        message: 'Нет соединения с сервером. Проверьте, запущен ли бэкенд.'
      };
    } else {
      const serverMessage = error.error?.message;
      apiError = {
        code: error.error?.code ?? `HTTP_${error.status}`,
        message: serverMessage || error.message || 'Произошла неизвестная ошибка'
      };
    }

    return throwError(() => apiError);
  }
}
