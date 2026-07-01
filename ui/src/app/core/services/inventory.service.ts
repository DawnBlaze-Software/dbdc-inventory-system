import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { PaginatedResult, PaginationRequest } from '../models/common.models';
import {
  CreateStockTransactionRequest,
  StockItemResponse,
  StockTransactionResponse
} from '../models/inventory.models';

@Injectable({ providedIn: 'root' })
export class InventoryService {
  private readonly apiUrl = `${environment.apiUrl}/inventory`;

  constructor(private http: HttpClient) {}

  getAllStock() {
    return this.http.get<StockItemResponse[]>(`${this.apiUrl}/stock`);
  }

  getLowStock() {
    return this.http.get<StockItemResponse[]>(`${this.apiUrl}/stock/low`);
  }

  getStockByProduct(productId: string) {
    return this.http.get<StockItemResponse>(`${this.apiUrl}/stock/product/${productId}`);
  }

  processTransaction(request: CreateStockTransactionRequest) {
    return this.http.post<StockTransactionResponse>(`${this.apiUrl}/transactions`, request);
  }

  getTransactions(pagination: PaginationRequest = {}, productId?: string) {
    let params = new HttpParams()
      .set('page', pagination.page ?? 1)
      .set('pageSize', pagination.pageSize ?? 20);
    if (productId) params = params.set('productId', productId);
    return this.http.get<PaginatedResult<StockTransactionResponse>>(
      `${this.apiUrl}/transactions`, { params }
    );
  }
}
