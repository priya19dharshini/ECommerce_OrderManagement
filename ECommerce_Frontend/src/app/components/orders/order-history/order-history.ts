
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { OrderService } from '../../../services/order.service';
import { OrderResponse } from '../../../models/order.model';

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './order-history.html',
  styleUrl: './order-history.css'
})
export class OrderHistory implements OnInit {

  private orderService = inject(OrderService);
  private cdr = inject(ChangeDetectorRef);

  orders: OrderResponse[] = [];

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadOrderHistory();
  }

  loadOrderHistory(): void {
    this.loading = true;
    this.errorMessage = '';

    this.cdr.detectChanges();

    this.orderService.getOrderHistory().subscribe({

      next: (response) => {
        this.orders = response;
        this.loading = false;

        this.cdr.detectChanges();

        console.log('Order history loaded:', this.orders);
      },

      error: (error) => {
        console.error('Order history error:', error);

        this.loading = false;

        if (error.status === 401 || error.status === 403) {
          this.errorMessage = 'Please log in to view your orders.';
        } else {
          this.errorMessage =
            'Unable to load your order history. Please try again.';
        }

        this.cdr.detectChanges();
      }

    });
  }
}
