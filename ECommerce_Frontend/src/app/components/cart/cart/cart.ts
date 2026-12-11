
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { CartService } from '../../../services/cart.service';
import { Cart as CartModel } from '../../../models/cart.model';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {

  private cartService = inject(CartService);
  private cdr = inject(ChangeDetectorRef);

  cart: CartModel | null = null;

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCart();
  }

  // Load customer's shopping cart
  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.getCart().subscribe({
      next: (response) => {
        this.cart = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Error loading cart:', error);

        this.errorMessage =
          error.error?.message ||
          'Unable to load your shopping cart.';

        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // Update product quantity
  updateQuantity(productId: number, quantity: number): void {

    if (!Number.isInteger(quantity) || quantity < 1) {
      this.errorMessage = 'Quantity must be at least 1.';
      return;
    }

    const item = this.cart?.items.find(
      cartItem => cartItem.productId === productId
    );

    if (!item) {
      return;
    }

    if (quantity > item.availableStock) {
      this.errorMessage =
        `Only ${item.availableStock} units are available.`;
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.updateItem(
      productId,
      { quantity }
    ).subscribe({
      next: (response) => {
        this.cart = response;
        this.successMessage =
          'Cart quantity updated successfully.';

        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Error updating cart:', error);

        this.errorMessage =
          error.error?.message ||
          error.error?.title ||
          'Unable to update cart quantity.';

        this.cdr.detectChanges();
      }
    });
  }

  // Remove product from cart
  removeItem(productId: number): void {

    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.removeItem(productId).subscribe({
      next: () => {
        this.cart = this.cartService.getCurrentCart();

        this.successMessage =
          'Product removed from cart successfully.';

        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Error removing cart item:', error);

        this.errorMessage =
          error.error?.message ||
          'Unable to remove product from cart.';

        this.cdr.detectChanges();
      }
    });
  }
}
