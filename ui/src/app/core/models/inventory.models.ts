export type TransactionType = 'Received' | 'Issued' | 'Adjusted';

export interface StockItemResponse {
  id: string;
  productId: string;
  productName: string;
  productSKU: string;
  quantity: number;
  reorderLevel: number;
  isLowStock: boolean;
  location?: string;
}

export interface StockTransactionResponse {
  id: string;
  productId: string;
  productName: string;
  type: number;
  typeName: TransactionType;
  quantity: number;
  reference?: string;
  notes?: string;
  createdByUserId: string;
  createdAt: string;
}

export interface CreateStockTransactionRequest {
  productId: string;
  type: number;  // 1=Received, 2=Issued, 3=Adjusted
  quantity: number;
  reference?: string;
  notes?: string;
}
