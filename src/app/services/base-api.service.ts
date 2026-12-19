import { Injectable } from '@angular/core';
import { Observable, of, delay, throwError } from 'rxjs';
import { IApiResponse, IApiError } from '../models/api-response.model';

@Injectable({
  providedIn: 'root'
})
// Общие вспомогательные операции для сервисов, имитирующих API.
export abstract class BaseApiService {
  // Задержка делает локальные ответы похожими на сетевые запросы.
  protected mockDelay = 500;

  // Формирует единый успешный ответ с меткой времени.
  protected createSuccessResponse<T>(data: T, message = 'Success'): IApiResponse<T> {
    return {
      data,
      success: true,
      message,
      timestamp: new Date()
    };
  }

  // Создаёт структурированную ошибку, необязательно с подробностями.
  protected createErrorResponse(code: string, message: string, details?: string): IApiError {
    return { code, message, details };
  }

  // Возвращает значение как Observable после искусственной сетевой задержки.
  protected simulateNetworkDelay<T>(result: T): Observable<T> {
    return of(result).pipe(delay(this.mockDelay));
  }

  // Завершает Observable ошибкой после той же задержки, что и успешные ответы.
  protected simulateError<T>(error: IApiError): Observable<T> {
    return throwError(() => error).pipe(delay(this.mockDelay));
  }
}
