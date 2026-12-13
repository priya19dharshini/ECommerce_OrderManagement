
export interface CheckoutRequest {
  deliveryAddress: string;
  paymentMethod: string;
}

export interface OrderItemResponse {
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
}

export interface OrderResponse {
  orderId: number;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  deliveryAddress: string;
  paymentMethod: string;
  paymentStatus: string;
  items: OrderItemResponse[];
}
