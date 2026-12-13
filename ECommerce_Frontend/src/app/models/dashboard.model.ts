
export interface DashboardSummary {
  totalSales: number;
  totalOrders: number;
  totalProducts: number;
  totalCustomers: number;
}

export interface OrderStatusSummary {
  orderStatus: string;
  orderCount: number;
}

export interface ProductSales {
  productId: number;
  productName: string;
  totalQuantitySold: number;
  totalRevenue: number;
}

export interface SalesStatistics {
  orderStatusSummary: OrderStatusSummary[];
  productSales: ProductSales[];
}
