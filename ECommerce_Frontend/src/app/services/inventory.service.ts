
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';

import {
  Inventory,
  LowStockInventory,
  StockAdjustment
} from '../models/inventory.model';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {

  private http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/admin/inventory`;

  getAll(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(this.apiUrl);
  }

  getByProductId(productId: number): Observable<Inventory> {
    return this.http.get<Inventory>(`${this.apiUrl}/${productId}`);
  }

  getLowStock(): Observable<LowStockInventory[]> {
    return this.http.get<LowStockInventory[]>(
      `${this.apiUrl}/low-stock`
    );
  }

  adjustStock(
    productId: number,
    request: StockAdjustment
  ): Observable<Inventory> {
    return this.http.put<Inventory>(
      `${this.apiUrl}/${productId}/adjust`,
      request
    );
  }
}
