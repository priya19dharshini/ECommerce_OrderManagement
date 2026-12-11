
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';

import {
  Product,
  ProductCreate,
  ProductUpdate
} from '../models/product.model';

// Search request parameters
export interface ProductQuery {
  search?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: 'ProductName' | 'Price';
  sortOrder?: 'asc' | 'desc';
  page?: number;
  pageSize?: number;
}

// Paginated search response
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/products`;

  // Get all products
  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }

  // Get product by ID
  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  // Search, filter, sort and paginate products
  search(query: ProductQuery): Observable<PagedResult<Product>> {

    let params = new HttpParams();

    if (query.search) {
      params = params.set('Search', query.search);
    }

    if (query.categoryId !== undefined) {
      params = params.set('CategoryId', query.categoryId);
    }

    if (query.minPrice !== undefined) {
      params = params.set('MinPrice', query.minPrice);
    }

    if (query.maxPrice !== undefined) {
      params = params.set('MaxPrice', query.maxPrice);
    }

    if (query.sortBy) {
      params = params.set('SortBy', query.sortBy);
    }

    if (query.sortOrder) {
      params = params.set('SortOrder', query.sortOrder);
    }

    if (query.page !== undefined) {
      params = params.set('Page', query.page);
    }

    if (query.pageSize !== undefined) {
      params = params.set('PageSize', query.pageSize);
    }

    return this.http.get<PagedResult<Product>>(
      this.apiUrl,
      { params }
    );
  }

  // Create product
  create(product: ProductCreate): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, product);
  }

  // Update product
  update(id: number, product: ProductUpdate): Observable<Product> {
    return this.http.put<Product>(`${this.apiUrl}/${id}`, product);
  }

  // Delete product
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
