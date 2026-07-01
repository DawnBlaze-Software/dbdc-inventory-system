export interface SupplierResponse {
  id: string;
  name: string;
  contactEmail?: string;
  contactPhone?: string;
  address?: string;
  createdAt: string;
}

export interface CreateSupplierRequest {
  name: string;
  contactEmail?: string;
  contactPhone?: string;
  address?: string;
}
