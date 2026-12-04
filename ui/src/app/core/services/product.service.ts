import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { PaginatedResult, PaginationRequest } from '../models/common.models';
import { CreateProductRequest, ProductResponse, UpdateProductRequest } from '../models/product.models';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly apiUrl = `${environment.apiUrl}/products`;

  constructor(private http: HttpClient) {}

  getAll(pagination: PaginationRequest = {}) {
    const params = new HttpParams()
      .set('page', pagination.page ?? 1)
      .set('pageSize', pagination.pageSize ?? 10)
      .set('search', pagination.search ?? '');
    return this.http.get<PaginatedResult<ProductResponse>>(this.apiUrl, { params });
  }

  getById(id: string) {
    return this.http.get<ProductResponse>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateProductRequest) {
    return this.http.post<ProductResponse>(this.apiUrl, request);
  }

  update(id: string, request: UpdateProductRequest) {
    return this.http.put<ProductResponse>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
