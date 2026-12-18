import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

/**
 * AuthGuard: пропускает только залогиненных пользователей.
 * Если не залогинен — редирект на /login.
 */
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isLoggedIn()) {
    return true;
  }

  // Асинхронно проверяем сессию через /api/auth/me, затем редиректим при необходимости.
  // Для простоты здесь синхронная проверка сигнала; полная проверка идёт в интерцепторе (401).
  router.navigate(['/login']);
  return false;
};
