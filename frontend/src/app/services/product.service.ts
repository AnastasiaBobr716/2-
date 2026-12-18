import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError } from 'rxjs';
import { IProduct, IProductCreateRequest, IProductUpdateRequest } from '../models/product.model';
import { IApiResponse, IPaginatedResponse } from '../models/api-response.model';
import { BaseApiService } from './base-api.service';

/**
 * Сервис продуктов. Работает с реальным HTTP API.
 */
@Injectable({
  providedIn: 'root'
})
export class ProductService extends BaseApiService {
  constructor(http: HttpClient) {
    super(http);
  }

  /**
   * Возвращает страницу продуктов.
   */
  getProductsAsync(page = 1, pageSize = 10, search?: string): Observable<IApiResponse<IPaginatedResponse<IProduct>>> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    if (search) {
      params = params.set('search', search);
    }

    return this.http
      .get<IApiResponse<IPaginatedResponse<IProduct>>>(`${this.apiUrl}/products`, { params })
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Возвращает продукт по идентификатору.
   */
  getProductByIdAsync(id: number): Observable<IApiResponse<IProduct>> {
    return this.http
      .get<IApiResponse<IProduct>>(`${this.apiUrl}/products/${id}`)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Создаёт продукт.
   */
  createProductAsync(request: IProductCreateRequest): Observable<IApiResponse<IProduct>> {
    return this.http
      .post<IApiResponse<IProduct>>(`${this.apiUrl}/products`, request)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Обновляет продукт.
   */
  updateProductAsync(request: IProductUpdateRequest): Observable<IApiResponse<IProduct>> {
    return this.http
      .put<IApiResponse<IProduct>>(`${this.apiUrl}/products/${request.id}`, request)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Удаляет продукт.
   */
  deleteProductAsync(id: number): Observable<IApiResponse<boolean>> {
    return this.http
      .delete<IApiResponse<boolean>>(`${this.apiUrl}/products/${id}`)
      .pipe(catchError(error => this.handleError(error)));
  }

  /**
   * Ищет продукты по строке.
   */
  searchProductsAsync(query: string): Observable<IApiResponse<IProduct[]>> {
    const params = new HttpParams().set('search', query);

    return this.http
      .get<IApiResponse<IProduct[]>>(`${this.apiUrl}/products`, { params })
      .pipe(catchError(error => this.handleError(error)));
  }
}
