
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, tap } from 'rxjs';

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

  // Shared cart state
  private cartSubject = new BehaviorSubject<Cart | null>(null);

  // Observable for components to subscribe to cart changes
  cart$ = this.cartSubject.asObservable();

  // Get current cart state
  getCurrentCart(): Cart | null {
    return this.cartSubject.value;
  }

  // Get customer's cart
  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Add product to cart
  addItem(item: AddCartItem): Observable<Cart> {
    return this.http.post<Cart>(
      `${this.apiUrl}/items`,
      item
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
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
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Remove product from cart
  removeItem(productId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/items/${productId}`
    ).pipe(
      tap(() => {
        const currentCart = this.cartSubject.value;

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

          this.cartSubject.next(updatedCart);
        }
      })
    );
  }
}
