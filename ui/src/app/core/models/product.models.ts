export interface ProductResponse {
  id: string;
  name: string;
  description?: string;
  sku: string;
  purchasePrice: number;
  sellingPrice: number;
  categoryId: string;
  categoryName?: string;
  supplierId?: string;
  supplierName?: string;
  reorderLevel: number;
  isActive: boolean;
  currentStock?: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateProductRequest {
  name: string;
  description?: string;
  sku: string;
  purchasePrice: number;
  sellingPrice: number;
  categoryId: string;
  supplierId?: string;
  reorderLevel: number;
}

export interface UpdateProductRequest {
  name: string;
  description?: string;
  purchasePrice: number;
  sellingPrice: number;
  categoryId: string;
  supplierId?: string;
  reorderLevel: number;
  isActive: boolean;
}
