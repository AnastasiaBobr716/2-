import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { IUser } from '../models/user.model';
import { UserService } from '../services/user.service';
import { BaseViewModel } from './base.viewmodel';

/**
 * Глобальное состояние текущего пользователя.
 * Один запрос на всё приложение: сайдбар, приветствие и профиль видят одни и те же данные.
 */
@Injectable({
  providedIn: 'root'
})
export class CurrentUserViewModel extends BaseViewModel {
  private readonly userId = 1;
  private _userSubject = new BehaviorSubject<IUser | null>(null);
  private _loadPromise: Promise<void> | null = null;

  readonly user$: Observable<IUser | null> = this._userSubject.asObservable();

  constructor(private userService: UserService) {
    super();
  }

  get user(): IUser | null {
    return this._userSubject.value;
  }

  get fullName(): string {
    const user = this.user;
    return user ? `${user.firstName} ${user.lastName}` : '';
  }

  get initials(): string {
    const user = this.user;
    if (!user) {
      return '';
    }
    return `${user.firstName.charAt(0)}${user.lastName.charAt(0)}`.toUpperCase();
  }

  /**
   * Загружает текущего пользователя один раз и кэширует результат.
   */
  async loadAsync(): Promise<void> {
    if (this._userSubject.value) {
      return;
    }

    if (!this._loadPromise) {
      this._loadPromise = this.fetchAsync();
    }

    await this._loadPromise;
  }

  private async fetchAsync(): Promise<void> {
    this.setLoading(true);
    this.clearError();

    try {
      const response = await this.userService.getUserByIdAsync(this.userId).toPromise();
      if (response?.success) {
        this._userSubject.next(response.data);
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка загрузки пользователя');
    } finally {
      this.setLoading(false);
      this._loadPromise = null;
    }
  }
}
