
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Dashboard } from './dashboard';
import { DashboardService } from '../../../services/dashboard.service';
import { of, throwError } from 'rxjs';
import { DashboardSummary, SalesStatistics } from '../../../models/dashboard.model';

describe('Dashboard', () => {
  let component: Dashboard;
  let fixture: ComponentFixture<Dashboard>;
  let dashboardService: {
    getDashboardSummary: ReturnType<typeof vi.fn>;
    getSalesStatistics: ReturnType<typeof vi.fn>;
  };

  const mockSummary: DashboardSummary = {
    totalSales: 50000,
    totalOrders: 10,
    totalProducts: 20,
    totalCustomers: 8
  };

  const mockStatistics: SalesStatistics = {
    orderStatusSummary: [
      { orderStatus: 'Paid', orderCount: 5 },
      { orderStatus: 'Cancelled', orderCount: 2 }
    ],
    productSales: [
      {
        productId: 1,
        productName: 'Laptop',
        totalQuantitySold: 5,
        totalRevenue: 250000
      }
    ]
  };

  beforeEach(async () => {
    dashboardService = {
      getDashboardSummary: vi.fn(),
      getSalesStatistics: vi.fn()
    };

    dashboardService.getDashboardSummary.mockReturnValue(of(mockSummary));
    dashboardService.getSalesStatistics.mockReturnValue(of(mockStatistics));

    await TestBed.configureTestingModule({
      imports: [Dashboard],
      providers: [
        {
          provide: DashboardService,
          useValue: dashboardService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Dashboard);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load dashboard summary successfully', () => {
    fixture.detectChanges();

    expect(component.summary).toEqual(mockSummary);
    expect(dashboardService.getDashboardSummary).toHaveBeenCalledOnce();
  });

  it('should load sales statistics successfully', () => {
    fixture.detectChanges();

    expect(component.statistics).toEqual(mockStatistics);
    expect(dashboardService.getSalesStatistics).toHaveBeenCalledOnce();
  });

  it('should stop loading after successful API responses', () => {
    fixture.detectChanges();

    expect(component.isLoading).toBe(false);
  });

  it('should display dashboard summary values', () => {
    fixture.detectChanges();

    const page = fixture.nativeElement as HTMLElement;

    expect(page.textContent).toContain('Total Sales');
    expect(page.textContent).toContain('Total Orders');
    expect(page.textContent).toContain('Total Products');
    expect(page.textContent).toContain('Total Customers');
  });

  it('should handle dashboard summary API error', () => {
    dashboardService.getDashboardSummary.mockReturnValue(
      throwError(() => new Error('API error'))
    );

    fixture.detectChanges();

    expect(component.errorMessage).toBe(
      'Unable to load dashboard summary.'
    );
    expect(component.isLoading).toBe(false);
  });

  it('should handle sales statistics API error', () => {
    dashboardService.getSalesStatistics.mockReturnValue(
      throwError(() => new Error('API error'))
    );

    fixture.detectChanges();

    expect(component.errorMessage).toBe(
      'Unable to load sales statistics.'
    );
    expect(component.isLoading).toBe(false);
  });
});
