
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';

import {
  AdminOrder,
  AdminOrderDetails,
  UpdateOrderStatus
} from '../models/admin-order.model';

@Injectable({
  providedIn: 'root'
})
export class AdminOrderService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/admin/orders`;

  // Get all orders or filter orders by status.
  getAllOrders(status?: string): Observable<AdminOrder[]> {

    let params = new HttpParams();

    if (status) {
      params = params.set('status', status);
    }

    return this.http.get<AdminOrder[]>(
      this.apiUrl,
      { params }
    );
  }

  // Get complete details of a specific order.
  getOrderDetails(orderId: number): Observable<AdminOrderDetails> {
    return this.http.get<AdminOrderDetails>(
      `${this.apiUrl}/${orderId}`
    );
  }

  // Update the status of an order.
  updateOrderStatus(
    orderId: number,
    request: UpdateOrderStatus
  ): Observable<{ message: string }> {

    return this.http.put<{ message: string }>(
      `${this.apiUrl}/${orderId}/status`,
      request
    );
  }
}
