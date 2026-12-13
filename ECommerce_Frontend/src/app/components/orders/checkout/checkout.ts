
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
  Validators
} from '@angular/forms';

import { Router } from '@angular/router';

import { CartService } from '../../../services/cart.service';
import { OrderService } from '../../../services/order.service';

import { Cart } from '../../../models/cart.model';
import { OrderResponse } from '../../../models/order.model';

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

  // Dependency Injection
  private fb = inject(FormBuilder);
  private cartService = inject(CartService);
  private orderService = inject(OrderService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  // Checkout Form
  checkoutForm!: FormGroup;

  // Cart and Order Data
  cart: Cart | null = null;
  order: OrderResponse | null = null;

  // UI State
  loading = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {

    // Initialize Checkout Form
    this.checkoutForm = this.fb.group({

      deliveryAddress: [
        '',
        [
          Validators.required,
          Validators.maxLength(500)
        ]
      ],

      paymentMethod: [
        'COD',
        Validators.required
      ]

    });

    // Load Customer Cart
    this.loadCart();
  }

  // Load Customer Shopping Cart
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
          error.error?.message ||
          'Unable to load your shopping cart. Please try again.';

        this.loading = false;

        this.cdr.detectChanges();
      }

    });
  }

  // Place Customer Order
  placeOrder(): void {

    this.errorMessage = '';
    this.successMessage = '';

    // Validate Form
    if (this.checkoutForm.invalid) {

      this.checkoutForm.markAllAsTouched();

      return;
    }

    // Validate Cart
    if (!this.cart || this.cart.items.length === 0) {

      this.errorMessage = 'Your shopping cart is empty.';

      return;
    }

    this.loading = true;

    const checkoutRequest = {
      deliveryAddress: this.checkoutForm.value.deliveryAddress.trim(),
      paymentMethod: this.checkoutForm.value.paymentMethod
    };

    // Call Backend Checkout API
    this.orderService.checkout(checkoutRequest).subscribe({

      next: (response) => {

        this.order = response;

        this.successMessage =
          'Your order has been placed successfully!';

        this.loading = false;

        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error('Checkout error:', error);

        this.errorMessage =
          error.error?.message ||
          'Checkout failed. Please try again.';

        this.loading = false;

        this.cdr.detectChanges();
      }

    });
  }

  // Navigate to Products
  goToProducts(): void {

    this.router.navigate(['/products']);
  }

}
