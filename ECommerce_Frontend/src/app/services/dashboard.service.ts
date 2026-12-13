
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  DashboardSummary,
  SalesStatistics
} from '../models/dashboard.model';

import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/admin/dashboard`;

  getDashboardSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(
      `${this.apiUrl}/summary`
    );
  }

  getSalesStatistics(): Observable<SalesStatistics> {
    return this.http.get<SalesStatistics>(
      `${this.apiUrl}/sales-statistics`
    );
  }
}
