
import {
  Injectable,
  inject,
  signal,
  computed,
  effect
} from '@angular/core';

import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { environment } from '../../environments/environment';

import {
  Cart,
  AddCartItem,
  UpdateCartItem
} from '../models/cart.model';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/cart`;

  // Shared cart state using Angular Signal
  private cartState = signal<Cart | null>(null);

  // Read-only cart state for components
  cart = this.cartState.asReadonly();

  // Derived state: total number of cart items
  totalItems = computed(() =>
    this.cartState()?.totalItems ?? 0
  );

  // Derived state: total cart amount
  totalAmount = computed(() =>
    this.cartState()?.totalAmount ?? 0
  );

  // Effect: Monitor cart state changes
  constructor() {
    effect(() => {
      const currentCart = this.cartState();

      console.log('Cart state changed:', currentCart);
    });
  }

  // Get current cart state
  getCurrentCart(): Cart | null {
    return this.cartState();
  }

  // Get customer's cart
  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl).pipe(
      tap(cart => this.cartState.set(cart))
    );
  }

  // Add product to cart
  addItem(item: AddCartItem): Observable<Cart> {
    return this.http.post<Cart>(
      `${this.apiUrl}/items`,
      item
    ).pipe(
      tap(cart => this.cartState.set(cart))
    );
  }

  // Update cart item quantity
  updateItem(
    productId: number,
    item: UpdateCartItem
  ): Observable<Cart> {
    return this.http.put<Cart>(
      `${this.apiUrl}/items/${productId}`,
      item
    ).pipe(
      tap(cart => this.cartState.set(cart))
    );
  }

  // Remove product from cart
  removeItem(productId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/items/${productId}`
    ).pipe(
      tap(() => {
        const currentCart = this.cartState();

        if (currentCart) {
          const updatedItems = currentCart.items.filter(
            item => item.productId !== productId
          );

          const updatedCart: Cart = {
            ...currentCart,
            items: updatedItems,
            totalItems: updatedItems.reduce(
              (total, item) => total + item.quantity, 0
            ),
            totalAmount: updatedItems.reduce(
              (total, item) => total + item.subtotal, 0
            )
          };

          this.cartState.set(updatedCart);
        }
      })
    );
  }
}
