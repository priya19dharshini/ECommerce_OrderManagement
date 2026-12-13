
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';

import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
  AbstractControl,
  ValidationErrors
} from '@angular/forms';

import { Router } from '@angular/router';

import { CartService } from '../../../services/cart.service';
import { OrderService } from '../../../services/order.service';

import { Cart } from '../../../models/cart.model';
import { OrderResponse } from '../../../models/order.model';

// Custom validator: rejects empty or whitespace-only values
function noWhitespaceValidator(
  control: AbstractControl
): ValidationErrors | null {
  const value = control.value;

  if (typeof value !== 'string') {
    return null;
  }

  return value.trim().length > 0 ? null : { whitespace: true };
}

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout implements OnInit {

  private fb = inject(FormBuilder);
  private cartService = inject(CartService);
  private orderService = inject(OrderService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  checkoutForm!: FormGroup;

  cart: Cart | null = null;
  order: OrderResponse | null = null;

  loading = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.checkoutForm = this.fb.group({
      deliveryAddress: [
        '',
        [
          Validators.required,
          Validators.maxLength(500),
          noWhitespaceValidator
        ]
      ],

      paymentMethod: [
        'COD',
        Validators.required
      ]
    });

    this.loadCart();
  }

  loadCart(): void {
    this.loading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: (cart) => {
        this.cart = cart;
        this.loading = false;
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Error loading cart:', error);

        this.errorMessage =
          this.getErrorMessage(error, 'Unable to load your shopping cart. Please try again.');

        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  placeOrder(): void {
    if (this.loading || this.order) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    if (!this.cart || this.cart.items.length === 0) {
      this.errorMessage = 'Your shopping cart is empty.';
      return;
    }

    const deliveryAddress =
      this.checkoutForm.value.deliveryAddress.trim();

    if (!deliveryAddress) {
      this.checkoutForm.get('deliveryAddress')?.setErrors({
        whitespace: true
      });
      return;
    }

    this.loading = true;

    const checkoutRequest = {
      deliveryAddress,
      paymentMethod: this.checkoutForm.value.paymentMethod
    };

    this.orderService.checkout(checkoutRequest).subscribe({
      next: (response) => {
        this.order = response;
        this.successMessage = 'Your order has been placed successfully!';
        this.loading = false;
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Checkout error:', error);

        this.errorMessage = this.getErrorMessage(
          error,
          'Checkout failed. Please try again.'
        );

        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  private getErrorMessage(error: any, fallback: string): string {
    const status = error?.status;

    if (status === 0) {
      return 'Unable to connect to the server. Please check your connection.';
    }

    if (status === 401) {
      return 'Your session has expired. Please log in again.';
    }

    if (status === 403) {
      return 'You are not authorized to perform this action.';
    }

    if (status === 409) {
      return error?.error?.message ||
        'Product stock has changed. Please review your cart and try again.';
    }

    if (status === 400) {
      return error?.error?.message ||
        'Please check your checkout information.';
    }

    if (status >= 500) {
      return 'A server error occurred. Please try again later.';
    }

    return error?.error?.message || fallback;
  }

  goToProducts(): void {
    this.router.navigate(['/products']);
  }
}
