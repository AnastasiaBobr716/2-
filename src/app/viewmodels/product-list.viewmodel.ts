import { Injectable, OnDestroy } from '@angular/core';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { IProduct, IProductCreateRequest, IProductUpdateRequest } from '../models/product.model';
import { ProductService } from '../services/product.service';
import { BaseViewModel } from './base.viewmodel';

@Injectable()
// Управляет отображением, поиском и CRUD-операциями над товарами.
export class ProductListViewModel extends BaseViewModel implements OnDestroy {
  // Список и текст поиска хранятся отдельно, чтобы обновлять UI реактивно.
  private _productsSubject = new BehaviorSubject<IProduct[]>([]);
  private _searchQuerySubject = new BehaviorSubject<string>('');
  private _destroy$ = new Subject<void>();

  // Компонент получает только Observable-представление состояния.
  readonly products$: Observable<IProduct[]> = this._productsSubject.asObservable();
  readonly searchQuery$: Observable<string> = this._searchQuerySubject.asObservable();

  constructor(private productService: ProductService) {
    super();
  }

  get products(): IProduct[] {
    return this._productsSubject.value;
  }

  get searchQuery(): string {
    return this._searchQuerySubject.value;
  }

  // Загружает полный список товаров при входе на страницу.
  async loadProductsAsync(): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.productService.getProductsAsync().toPromise();
      if (response?.success) {
        this._productsSubject.next(response.data.items);
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка загрузки продуктов');
    } finally {
      this.setLoading(false);
    }
  }

  // Пустой запрос сбрасывает фильтр; непустой запускает поиск в сервисе.
  async searchProductsAsync(query: string): Promise<void> {
    this._searchQuerySubject.next(query);
    if (!query.trim()) {
      await this.loadProductsAsync();
      return;
    }
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.productService.searchProductsAsync(query).toPromise();
      if (response?.success) {
        this._productsSubject.next(response.data);
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка поиска продуктов');
    } finally {
      this.setLoading(false);
    }
  }

  // Удаляет товар и перечитывает список после успешного ответа.
  async deleteProductAsync(id: number): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.productService.deleteProductAsync(id).toPromise();
      if (response?.success) {
        await this.loadProductsAsync();
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка удаления продукта');
    } finally {
      this.setLoading(false);
    }
  }

  // Создаёт товар и обновляет отображаемый список.
  async createProductAsync(request: IProductCreateRequest): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.productService.createProductAsync(request).toPromise();
      if (response?.success) {
        await this.loadProductsAsync();
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка создания продукта');
    } finally {
      this.setLoading(false);
    }
  }

  // Сохраняет изменения товара и перечитывает актуальный список.
  async updateProductAsync(request: IProductUpdateRequest): Promise<void> {
    this.setLoading(true);
    this.clearError();
    try {
      const response = await this.productService.updateProductAsync(request).toPromise();
      if (response?.success) {
        await this.loadProductsAsync();
      }
    } catch (error: any) {
      this.setError(error.message || 'Ошибка обновления продукта');
    } finally {
      this.setLoading(false);
    }
  }

  // Освобождает внутренний поток завершения при уничтожении модели.
  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }
}
