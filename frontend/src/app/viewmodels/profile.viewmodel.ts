import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IUser } from '../models/user.model';
import { BaseViewModel } from './base.viewmodel';
import { CurrentUserViewModel } from './current-user.viewmodel';

/**
 * ViewModel страницы профиля: показывает данные текущего пользователя.
 */
@Injectable()
export class ProfileViewModel extends BaseViewModel {
  readonly user$: Observable<IUser | null>;

  constructor(private currentUser: CurrentUserViewModel) {
    super();
    this.user$ = currentUser.user$;
  }

  get user(): IUser | null {
    return this.currentUser.user;
  }

  get fullName(): string {
    return this.currentUser.fullName;
  }

  get initials(): string {
    return this.currentUser.initials;
  }

  /**
   * Загружает профиль текущего пользователя (ID = 1).
   * Использует общий кэш, поэтому данные совпадают с сайдбаром и приветствием.
   */
  async loadProfileAsync(): Promise<void> {
    this.setLoading(true);
    this.clearError();

    try {
      await this.currentUser.loadAsync();
      if (this.currentUser.error) {
        this.setError(this.currentUser.error);
      }
    } finally {
      this.setLoading(false);
    }
  }
}
