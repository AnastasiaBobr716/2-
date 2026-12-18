import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable()
// Общие флаги загрузки и ошибки, используемые всеми ViewModel.
export abstract class BaseViewModel {
  // BehaviorSubject сразу предоставляет подписчику последнее состояние.
  private _isLoadingSubject = new BehaviorSubject<boolean>(false);
  private _errorSubject = new BehaviorSubject<string | null>(null);

  // Компоненты наблюдают состояние через Observable, не меняя его напрямую.
  readonly isLoading$: Observable<boolean> = this._isLoadingSubject.asObservable();
  readonly error$: Observable<string | null> = this._errorSubject.asObservable();

  get isLoading(): boolean {
    return this._isLoadingSubject.value;
  }

  get error(): string | null {
    return this._errorSubject.value;
  }

  // Публикует начало или завершение асинхронной операции.
  protected setLoading(loading: boolean): void {
    this._isLoadingSubject.next(loading);
  }

  // Сохраняет сообщение об ошибке для отображения в интерфейсе.
  protected setError(error: string | null): void {
    this._errorSubject.next(error);
  }

  // Сбрасывает ошибку перед следующей операцией.
  protected clearError(): void {
    this._errorSubject.next(null);
  }
}
