import { Injectable, OnDestroy } from '@angular/core';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { IUser } from '../models/user.model';
import { IProduct } from '../models/product.model';
import { UserService } from '../services/user.service';
import { ProductService } from '../services/product.service';
import { BaseViewModel } from './base.viewmodel';

export interface IDashboardStats {
  // Общее число пользователей.
  totalUsers: number;
  // Число пользователей с активным статусом.
  activeUsers: number;
  // Общее число товаров.
  totalProducts: number;
  // Число товаров, доступных на складе.
  productsInStock: number;
}

@Injectable()
// Готовит агрегированные данные, необходимые обзорной панели.
export class DashboardViewModel extends BaseViewModel implements OnDestroy {
  // Subject хранит статистику и рассылает новые значения компонентам.
  private _statsSubject = new BehaviorSubject<IDashboardStats>({
    totalUsers: 0,
    activeUsers: 0,
    totalProducts: 0,
    productsInStock: 0
  });
  // Отдельные Subject содержат последние записи для карточек на панели.
  private _recentUsersSubject = new BehaviorSubject<IUser[]>([]);
  private _recentProductsSubject = new BehaviorSubject<IProduct[]>([]);
  private _destroy$ = new Subject<void>();

  // Observable-интерфейсы не дают компонентам изменять внутреннее состояние.
  readonly stats$: Observable<IDashboardStats> = this._statsSubject.asObservable();
  readonly recentUsers$: Observable<IUser[]> = this._recentUsersSubject.asObservable();
  readonly recentProducts$: Observable<IProduct[]> = this._recentProductsSubject.asObservable();

  constructor(
    // Сервисы предоставляют исходные списки пользователей и товаров.
    private userService: UserService,
    private productService: ProductService
  ) {
    super();
  }

  get stats(): IDashboardStats {
    return this._statsSubject.value;
  }

  get recentUsers(): IUser[] {
    return this._recentUsersSubject.value;
  }

  get recentProducts(): IProduct[] {
    return this._recentProductsSubject.value;
  }

  // Загружает оба набора параллельно и вычисляет сводные показатели.
  async loadDashboardDataAsync(): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const [usersResponse, productsResponse] = await Promise.all([
        this.userService.getUsersAsync().toPromise(),
        this.productService.getProductsAsync().toPromise()
      ]);

      if (usersResponse?.success && productsResponse?.success) {
        // Берём содержимое страниц, чтобы посчитать метрики.
        const users = usersResponse.data.items;
        const products = productsResponse.data.items;

        // Формируем агрегаты и сохраняем первые пять записей как последние.
        const stats: IDashboardStats = {
          totalUsers: users.length,
          activeUsers: users.filter(u => u.isActive).length,
          totalProducts: products.length,
          productsInStock: products.filter(p => p.inStock).length
        };

        this._statsSubject.next(stats);
        this._recentUsersSubject.next(users.slice(0, 5));
        this._recentProductsSubject.next(products.slice(0, 5));
      }
    } catch (error: any) {
      // Ошибку передаём базовой ViewModel для отображения в UI.
      this.setError(error.message || 'Ошибка загрузки данных дашборда');
    } finally {
      this.setLoading(false);
    }
  }

  // Повторная загрузка использует тот же единый сценарий получения данных.
  async refreshDataAsync(): Promise<void> {
    await this.loadDashboardDataAsync();
  }

  // Завершает Subject при уничтожении ViewModel.
  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }
}
