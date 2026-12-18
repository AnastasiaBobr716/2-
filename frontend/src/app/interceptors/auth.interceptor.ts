import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

/**
 * HttpInterceptor функционального стиля (Angular 17+).
 * 1) withCredentials: true — браузер шлёт HttpOnly-cookie с каждым запросом.
 * 2) При 401 — сбрасывает состояние и редиректит на /login.
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  // Пробрасываем cookie во все запросы к API.
  const authReq = req.clone({ withCredentials: true });

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        auth.isLoggedIn.set(false);
        auth.currentUser.set(null);
        // Редирект на страницу логина (только если не уже там).
        if (router.url !== '/login') {
          router.navigate(['/login']);
        }
      }
      return throwError(() => error);
    })
  );
};
