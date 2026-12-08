
export interface Category {
  categoryId: number;
  categoryName: string;
  description: string | null;
  isActive: boolean;
}

export interface CategoryCreate {
  categoryName: string;
  description: string | null;
}

export interface CategoryUpdate {
  categoryName: string;
  description: string | null;
  isActive: boolean;
}
