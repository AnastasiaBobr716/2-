import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, catchError, of } from 'rxjs';
import { IUser } from '../models/user.model';
import { IApiResponse } from '../models/api-response.model';
import { environment } from '../../environments/environment';

/**
 * AuthService: управление аутентификацией на фронтенде.
 * Токен НЕ хранится в JS — он в HttpOnly-cookie, выставляемом бэком.
 * Фронт только знает состояние isLoggedIn и профиль текущего пользователя.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = environment.apiUrl;

  /** Сигнал: залогинен ли пользователь. */
  readonly isLoggedIn = signal<boolean>(false);

  /** Сигнал: текущий пользователь (null если не залогинен). */
  readonly currentUser = signal<IUser | null>(null);

  /** Вычисляемый: роль текущего пользователя. */
  readonly role = computed(() => this.currentUser()?.role ?? null);

  constructor(private readonly http: HttpClient) {
    // При старте приложения проверяем, есть ли валидная сессия.
    // Откладываем запрос на микрозадачу, чтобы не возникла циклическая
    // зависимость с authInterceptor (он инжектит AuthService).
    queueMicrotask(() => this.refreshMe().subscribe());
  }

  /**
   * Вход: POST /api/auth/login с email и паролем.
   * Бэк выставляет HttpOnly-cookie access_token.
   * withCredentials:true обязателен — иначе cookie не сохранится.
   */
  login(email: string, password: string): Observable<IApiResponse<IUser>> {
    return this.http
      .post<IApiResponse<IUser>>(
        `${this.apiUrl}/auth/login`,
        { email, password },
        { withCredentials: true }
      )
      .pipe(
        tap(res => {
          if (res.success && res.data) {
            this.currentUser.set(res.data);
            this.isLoggedIn.set(true);
          }
        })
      );
  }

  /** Выход: POST /api/auth/logout очищает cookie. */
  logout(): Observable<IApiResponse<boolean>> {
    return this.http
      .post<IApiResponse<boolean>>(`${this.apiUrl}/auth/logout`, {}, { withCredentials: true })
      .pipe(
        tap(() => {
          this.currentUser.set(null);
          this.isLoggedIn.set(false);
        })
      );
  }

  /** Получить текущего пользователя из /api/auth/me (проверка сессии). */
  refreshMe(): Observable<IApiResponse<IUser> | null> {
    return this.http
      .get<IApiResponse<IUser>>(`${this.apiUrl}/auth/me`, { withCredentials: true })
      .pipe(
        tap(res => {
          if (res?.success && res.data) {
            this.currentUser.set(res.data);
            this.isLoggedIn.set(true);
          }
        }),
        catchError(() => {
          this.currentUser.set(null);
          this.isLoggedIn.set(false);
          return of(null);
        })
      );
  }
}
