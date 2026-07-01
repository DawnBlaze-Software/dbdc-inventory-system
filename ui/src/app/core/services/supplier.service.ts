import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { CreateSupplierRequest, SupplierResponse } from '../models/supplier.models';

@Injectable({ providedIn: 'root' })
export class SupplierService {
  private readonly apiUrl = `${environment.apiUrl}/suppliers`;

  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<SupplierResponse[]>(this.apiUrl);
  }

  getById(id: string) {
    return this.http.get<SupplierResponse>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateSupplierRequest) {
    return this.http.post<SupplierResponse>(this.apiUrl, request);
  }

  update(id: string, request: CreateSupplierRequest) {
    return this.http.put<SupplierResponse>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
