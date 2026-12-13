
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { AdminOrderService } from '../../../services/admin-order.service';

import {
  AdminOrder,
  AdminOrderDetails,
  OrderStatus
} from '../../../models/admin-order.model';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-orders.html',
  styleUrl: './admin-orders.css'
})
export class AdminOrders implements OnInit {

  private adminOrderService = inject(AdminOrderService);
  private cdr = inject(ChangeDetectorRef);

  orders: AdminOrder[] = [];

  selectedOrder: AdminOrderDetails | null = null;

  selectedStatus = '';
  filterStatus = '';

  isLoading = false;
  isDetailsLoading = false;
  isUpdating = false;

  errorMessage = '';
  successMessage = '';

  readonly orderStatuses: OrderStatus[] = [
    'Pending',
    'Paid',
    'Processing',
    'Shipped',
    'Delivered',
    'Cancelled'
  ];

  ngOnInit(): void {
    this.loadOrders();
  }

  // Load all orders or filter orders by status.
  loadOrders(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.adminOrderService.getAllOrders(
      this.filterStatus || undefined
    ).subscribe({
      next: (response) => {
        this.orders = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Admin Orders Error:', error);

        this.errorMessage = 'Unable to load orders.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // Apply order status filter.
  filterOrders(): void {
    this.loadOrders();
  }

  // Get complete details of an order.
  viewOrderDetails(orderId: number): void {
    this.isDetailsLoading = true;
    this.selectedOrder = null;
    this.errorMessage = '';

    this.adminOrderService.getOrderDetails(orderId).subscribe({
      next: (response) => {
        this.selectedOrder = response;
        this.isDetailsLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Order Details Error:', error);

        this.errorMessage = 'Unable to load order details.';
        this.isDetailsLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // Close order details.
  closeOrderDetails(): void {
    this.selectedOrder = null;
  }

  // Available forward status transitions.
  getAvailableStatuses(currentStatus: string): OrderStatus[] {
    const transitions: Record<string, OrderStatus[]> = {
      Pending: ['Paid'],
      Paid: ['Processing'],
      Processing: ['Shipped'],
      Shipped: ['Delivered'],
      Delivered: [],
      Cancelled: []
    };

    return transitions[currentStatus] ?? [];
  }

  // Update order status.
  updateOrderStatus(orderId: number, newStatus: string): void {

    if (!newStatus) {
      this.errorMessage = 'Please select an order status.';
      return;
    }

    this.isUpdating = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.adminOrderService.updateOrderStatus(
      orderId,
      { orderStatus: newStatus }
    ).subscribe({
      next: () => {
        this.successMessage = 'Order status updated successfully.';
        this.isUpdating = false;

        this.loadOrders();

        if (this.selectedOrder?.orderId === orderId) {
          this.viewOrderDetails(orderId);
        }

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Update Order Status Error:', error);

        this.errorMessage =
          error.error?.message || 'Unable to update order status.';

        this.isUpdating = false;
        this.cdr.detectChanges();
      }
    });
  }
}
