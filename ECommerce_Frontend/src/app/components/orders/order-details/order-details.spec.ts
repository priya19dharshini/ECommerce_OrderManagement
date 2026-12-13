
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { OrderDetails } from './order-details';
import { OrderService } from '../../../services/order.service';
import { OrderResponse } from '../../../models/order.model';

describe('OrderDetails', () => {
  let component: OrderDetails;
  let fixture: ComponentFixture<OrderDetails>;

  const mockOrder: OrderResponse = {
    orderId: 1,
    orderDate: '2026-12-13',
    totalAmount: 1500,
    orderStatus: 'Paid',
    deliveryAddress: 'Chennai, Tamil Nadu',
    paymentMethod: 'COD',
    paymentStatus: 'Success',
    items: [
      {
        productId: 1,
        productName: 'Test Product',
        quantity: 2,
        unitPrice: 750,
        subtotal: 1500
      }
    ]
  };

  const orderServiceMock = {
    getOrderDetails: vi.fn()
  };

  const routeMock = {
    snapshot: {
      paramMap: {
        get: vi.fn()
      }
    }
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    routeMock.snapshot.paramMap.get.mockReturnValue('1');
    orderServiceMock.getOrderDetails.mockReturnValue(of(mockOrder));

    await TestBed.configureTestingModule({
      imports: [OrderDetails],
      providers: [
        { provide: OrderService, useValue: orderServiceMock },
        { provide: ActivatedRoute, useValue: routeMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(OrderDetails);
    component = fixture.componentInstance;
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load order details successfully', () => {
    fixture.detectChanges();

    expect(orderServiceMock.getOrderDetails).toHaveBeenCalledWith(1);
    expect(component.order).toEqual(mockOrder);
    expect(component.loading).toBe(false);
  });

  it('should display the order information', () => {
    fixture.detectChanges();

    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('ORDER ID');
    expect(element.textContent).toContain('#1');
    expect(element.textContent).toContain('Test Product');
    expect(element.textContent).toContain('Chennai, Tamil Nadu');
  });

  it('should handle invalid order ID', () => {
    routeMock.snapshot.paramMap.get.mockReturnValue('abc');

    fixture.detectChanges();

    expect(component.errorMessage).toBe('Invalid order ID.');
    expect(orderServiceMock.getOrderDetails).not.toHaveBeenCalled();
  });

  it('should handle order not found', () => {
    orderServiceMock.getOrderDetails.mockReturnValue(
      throwError(() => ({ status: 404 }))
    );

    fixture.detectChanges();

    expect(component.errorMessage).toBe('Order not found.');
    expect(component.loading).toBe(false);
  });

  it('should handle unauthorized access', () => {
    orderServiceMock.getOrderDetails.mockReturnValue(
      throwError(() => ({ status: 401 }))
    );

    fixture.detectChanges();

    expect(component.errorMessage).toBe(
      'Please log in to view this order.'
    );
  });

  it('should handle server errors', () => {
    orderServiceMock.getOrderDetails.mockReturnValue(
      throwError(() => ({ status: 500 }))
    );

    fixture.detectChanges();

    expect(component.errorMessage).toBe(
      'Unable to load order details. Please try again.'
    );
  });
});
