
export interface AddCartItem {
  productId: number;
  quantity: number;
}

export interface UpdateCartItem {
  quantity: number;
}

export interface CartItem {
  cartItemId: number;
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  subtotal: number;
  availableStock: number;
}

export interface Cart {
  cartId: number;
  userId: number;
  items: CartItem[];
  totalItems: number;
  totalAmount: number;
}
