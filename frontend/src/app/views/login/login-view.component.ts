import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

/**
 * Страница логина: форма email + пароль.
 * При успехе редирект на /dashboard.
 */
@Component({
  selector: 'app-login-view',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="login-card">
      <h2>Вход в repit</h2>

      <label>
        Email
        <input type="email" name="email" [(ngModel)]="email" placeholder="admin&#64;repit.local" autocomplete="email" />
      </label>

      <label>
        Пароль
        <input type="password" name="password" [(ngModel)]="password" placeholder="••••••••" autocomplete="current-password" />
      </label>

      @if (error()) {
        <div class="error">{{ error() }}</div>
      }

      <button type="submit" (click)="submit()" [disabled]="loading()">
        {{ loading() ? 'Вход...' : 'Войти' }}
      </button>

      <p class="hint">Демо-доступ: admin&#64;repit.local / admin123</p>
    </div>
  `,
  styles: [`
    .login-card {
      max-width: 380px; margin: 80px auto; padding: 32px;
      border-radius: 16px; background: #fff;
      box-shadow: 0 1px 3px rgba(0,0,0,0.08);
      display: flex; flex-direction: column; gap: 16px;
    }
    h2 { margin: 0; text-align: center; color: #1e293b; }
    label { display: flex; flex-direction: column; gap: 6px; color: #64748b; font-size: 14px; }
    input { padding: 10px 12px; border: 1px solid #e2e8f0; border-radius: 8px; font-size: 15px; }
    button { padding: 12px; background: #3B82F6; color: #fff; border: none; border-radius: 8px;
             font-size: 15px; cursor: pointer; }
    button:disabled { opacity: 0.6; cursor: not-allowed; }
    .error { color: #dc2626; font-size: 14px; text-align: center; }
    .hint { color: #94a3b8; font-size: 12px; text-align: center; margin: 0; }
  `]
})
export class LoginViewComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  email = 'admin@repit.local';
  password = '';
  loading = signal(false);
  error = signal<string | null>(null);

  submit(): void {
    if (!this.email || !this.password) {
      this.error.set('Введите email и пароль.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.auth.login(this.email, this.password).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success) {
          this.router.navigate(['/dashboard']);
        } else {
          this.error.set(res.message ?? 'Не удалось войти.');
        }
      },
      error: err => {
        this.loading.set(false);
        this.error.set(err?.error?.message ?? err?.message ?? 'Неверный email или пароль.');
      }
    });
  }
}
