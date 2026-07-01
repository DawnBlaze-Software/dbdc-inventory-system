import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { CategoryResponse, CreateCategoryRequest } from '../models/category.models';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly apiUrl = `${environment.apiUrl}/categories`;

  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<CategoryResponse[]>(this.apiUrl);
  }

  getById(id: string) {
    return this.http.get<CategoryResponse>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateCategoryRequest) {
    return this.http.post<CategoryResponse>(this.apiUrl, request);
  }

  update(id: string, request: CreateCategoryRequest) {
    return this.http.put<CategoryResponse>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
