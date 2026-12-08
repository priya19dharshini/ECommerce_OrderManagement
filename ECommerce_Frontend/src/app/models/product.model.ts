
export interface Product {
  productId: number;
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  categoryName: string;
  isActive: boolean;
}

export interface ProductCreate {
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
}

export interface ProductUpdate {
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  isActive: boolean;
}
