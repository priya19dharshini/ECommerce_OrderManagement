
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { DashboardService } from '../../../services/dashboard.service';

import {
  DashboardSummary,
  SalesStatistics
} from '../../../models/dashboard.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {

  private dashboardService = inject(DashboardService);
  private cdr = inject(ChangeDetectorRef);

  summary: DashboardSummary | null = null;
  statistics: SalesStatistics | null = null;

  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.dashboardService.getDashboardSummary().subscribe({
      next: (response) => {
        console.log('Dashboard Summary:', response);

        this.summary = response;
        this.cdr.detectChanges();

        this.loadSalesStatistics();
      },
      error: (error) => {
        console.error('Dashboard Summary Error:', error);

        this.errorMessage = 'Unable to load dashboard summary.';
        this.isLoading = false;

        this.cdr.detectChanges();
      }
    });
  }

  loadSalesStatistics(): void {
    this.dashboardService.getSalesStatistics().subscribe({
      next: (response) => {
        console.log('Sales Statistics:', response);

        this.statistics = response;
        this.isLoading = false;

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Sales Statistics Error:', error);

        this.errorMessage = 'Unable to load sales statistics.';
        this.isLoading = false;

        this.cdr.detectChanges();
      }
    });
  }
}
