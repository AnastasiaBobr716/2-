import { Injectable, OnDestroy } from '@angular/core';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { IUser, IUserCreateRequest, IUserUpdateRequest } from '../models/user.model';
import { UserService } from '../services/user.service';
import { BaseViewModel } from './base.viewmodel';

@Injectable()
// Хранит состояние таблицы пользователей и выполняет её CRUD-операции.
export class UserListViewModel extends BaseViewModel implements OnDestroy {
  // Subject-ы предоставляют реактивный список и строку поиска.
  private _usersSubject = new BehaviorSubject<IUser[]>([]);
  private _searchQuerySubject = new BehaviorSubject<string>('');
  private _destroy$ = new Subject<void>();

  // Observable-ы доступны компоненту только для чтения.
  readonly users$: Observable<IUser[]> = this._usersSubject.asObservable();
  readonly searchQuery$: Observable<string> = this._searchQuerySubject.asObservable();

  constructor(private userService: UserService) {
    super();
  }

  get users(): IUser[] {
    return this._usersSubject.value;
  }

  get searchQuery(): string {
    return this._searchQuerySubject.value;
  }

  // Загружает текущий набор пользователей из сервиса.
  async loadUsersAsync(): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.userService.getUsersAsync().toPromise();
      if (response?.success) {
        this._usersSubject.next(response.data.items);
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка загрузки пользователей');
    } finally {
      this.setLoading(false);
    }
  }

  // Пустой запрос показывает исходный список, иначе выполняется фильтрация.
  async searchUsersAsync(query: string): Promise<void> {
    this._searchQuerySubject.next(query);
    if (!query.trim()) {
      await this.loadUsersAsync();
      return;
    }
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.userService.searchUsersAsync(query).toPromise();
      if (response?.success) {
        this._usersSubject.next(response.data);
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка поиска пользователей');
    } finally {
      this.setLoading(false);
    }
  }

  // Удаляет пользователя и после успеха загружает обновлённый список.
  async deleteUserAsync(id: number): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.userService.deleteUserAsync(id).toPromise();
      if (response?.success) {
        await this.loadUsersAsync();
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка удаления пользователя');
    } finally {
      this.setLoading(false);
    }
  }

  // Добавляет пользователя и синхронизирует список с сервисом.
  async createUserAsync(request: IUserCreateRequest): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.userService.createUserAsync(request).toPromise();
      if (response?.success) {
        await this.loadUsersAsync();
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка создания пользователя');
    } finally {
      this.setLoading(false);
    }
  }

  // Сохраняет изменённого пользователя и обновляет список.
  async updateUserAsync(request: IUserUpdateRequest): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.userService.updateUserAsync(request).toPromise();
      if (response?.success) {
        await this.loadUsersAsync();
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка обновления пользователя');
    } finally {
      this.setLoading(false);
    }
  }

  // Завершает Subject-ы, освобождая реактивное состояние компонента.
  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }
}
