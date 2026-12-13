
export interface Inventory {
  inventoryId: number;
  productId: number;
  productName: string;
  price: number;
  isActive: boolean;
  availableStock: number;
  reorderLevel: number;
  lastUpdated: string;
}

export interface LowStockInventory {
  productId: number;
  productName: string;
  availableStock: number;
  reorderLevel: number;
}

export interface StockAdjustment {
  operation: 'Add' | 'Reduce' | 'Set';
  quantity: number;
}
