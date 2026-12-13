
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { OrderService } from '../../../services/order.service';
import { OrderResponse } from '../../../models/order.model';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetails implements OnInit {

  private orderService = inject(OrderService);
  private route = inject(ActivatedRoute);
  private cdr = inject(ChangeDetectorRef);

  order: OrderResponse | null = null;
  loading = false;
  errorMessage = '';

  cancelling = false;
  successMessage = '';
  cancellationError = '';

  ngOnInit(): void {
    const orderId = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(orderId) || orderId <= 0) {
      this.errorMessage = 'Invalid order ID.';
      return;
    }

    this.loadOrderDetails(orderId);
  }

  loadOrderDetails(orderId: number): void {
    this.loading = true;
    this.errorMessage = '';

    this.cdr.detectChanges();

    this.orderService.getOrderDetails(orderId).subscribe({

      next: (response) => {
        this.order = response;
        this.loading = false;

        this.cdr.detectChanges();

        console.log('Order details loaded:', this.order);
      },

      error: (error) => {
        console.error('Order details error:', error);

        this.loading = false;

        if (error.status === 404) {
          this.errorMessage = 'Order not found.';
        } else if (error.status === 401 || error.status === 403) {
          this.errorMessage = 'Please log in to view this order.';
        } else {
          this.errorMessage =
            'Unable to load order details. Please try again.';
        }

        this.cdr.detectChanges();
      }

    });
  }

  get canCancelOrder(): boolean {
    return this.order?.orderStatus === 'Pending' ||
           this.order?.orderStatus === 'Paid';
  }

  cancelOrder(): void {

    if (!this.order || !this.canCancelOrder || this.cancelling) {
      return;
    }

    const confirmed = window.confirm(
      `Are you sure you want to cancel Order #${this.order.orderId}?`
    );

    if (!confirmed) {
      return;
    }

    this.cancelling = true;
    this.successMessage = '';
    this.cancellationError = '';

    this.orderService.cancelOrder(this.order.orderId).subscribe({

      next: (response) => {
        this.cancelling = false;
        this.successMessage =
          response.message || 'Order cancelled successfully.';

        this.loadOrderDetails(this.order!.orderId);

        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Order cancellation error:', error);

        this.cancelling = false;

        if (error.status === 404) {
          this.cancellationError = 'Order not found.';
        } else if (error.status === 409) {
          this.cancellationError =
            error.error?.message ||
            'This order cannot be cancelled.';
        } else if (error.status === 401 || error.status === 403) {
          this.cancellationError =
            'You are not authorized to cancel this order.';
        } else {
          this.cancellationError =
            error.error?.message ||
            'Unable to cancel the order. Please try again.';
        }

        this.cdr.detectChanges();
      }

    });
  }
}
