
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';

import {
  CheckoutRequest,
  OrderResponse
} from '../models/order.model';

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/orders`;

  // Checkout and place an order.
  checkout(request: CheckoutRequest): Observable<OrderResponse> {
    return this.http.post<OrderResponse>(
      `${this.apiUrl}/checkout`,
      request
    );
  }

  // Get order history of the logged-in customer.
  getOrderHistory(): Observable<OrderResponse[]> {
    return this.http.get<OrderResponse[]>(
      this.apiUrl
    );
  }

  // Get details of a specific order.
  getOrderDetails(orderId: number): Observable<OrderResponse> {
    return this.http.get<OrderResponse>(
      `${this.apiUrl}/${orderId}`
    );
  }

  cancelOrder(orderId: number): Observable<{ message: string }> {
  return this.http.post<{ message: string }>(
    `${this.apiUrl}/${orderId}/cancel`,
    {}
  );
}
}
