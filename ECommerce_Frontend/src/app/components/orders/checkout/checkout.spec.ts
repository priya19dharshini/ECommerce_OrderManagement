
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { Checkout } from './checkout';
import { CartService } from '../../../services/cart.service';
import { OrderService } from '../../../services/order.service';
import { Cart } from '../../../models/cart.model';
import { OrderResponse } from '../../../models/order.model';

describe('Checkout', () => {

  let component: Checkout;
  let fixture: ComponentFixture<Checkout>;

  let cartServiceMock: {
    getCart: ReturnType<typeof vi.fn>;
  };

  let orderServiceMock: {
    checkout: ReturnType<typeof vi.fn>;
  };

  let routerMock: {
    navigate: ReturnType<typeof vi.fn>;
  };

  const mockCart: Cart = {
    cartId: 1,
    userId: 1,
    totalItems: 2,
    totalAmount: 1398,
    items: [
      {
        cartItemId: 1,
        productId: 1,
        productName: 'Foundation',
        unitPrice: 699,
        quantity: 2,
        subtotal: 1398,
        availableStock: 10
      }
    ]
  };

  const mockOrder: OrderResponse = {
    orderId: 100,
    orderDate: '2026-12-13T10:00:00',
    totalAmount: 1398,
    orderStatus: 'Paid',
    deliveryAddress: 'Chennai, Tamil Nadu',
    paymentMethod: 'COD',
    paymentStatus: 'Success',
    items: [
      {
        productId: 1,
        productName: 'Foundation',
        quantity: 2,
        unitPrice: 699,
        subtotal: 1398
      }
    ]
  };

  beforeEach(async () => {

    cartServiceMock = {
      getCart: vi.fn().mockReturnValue(of(mockCart))
    };

    orderServiceMock = {
      checkout: vi.fn().mockReturnValue(of(mockOrder))
    };

    routerMock = {
      navigate: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [Checkout],
      providers: [
        {
          provide: CartService,
          useValue: cartServiceMock
        },
        {
          provide: OrderService,
          useValue: orderServiceMock
        },
        {
          provide: Router,
          useValue: routerMock
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Checkout);
    component = fixture.componentInstance;

    fixture.detectChanges();

    await fixture.whenStable();
  });

  // 1. Component Creation
  it('should create', () => {
    expect(component).toBeTruthy();
  });

  // 2. Form Initialization
  it('should initialize checkout form', () => {
    expect(component.checkoutForm).toBeTruthy();

    expect(
      component.checkoutForm.get('deliveryAddress')
    ).toBeTruthy();

    expect(
      component.checkoutForm.get('paymentMethod')
    ).toBeTruthy();

    expect(
      component.checkoutForm.get('paymentMethod')?.value
    ).toBe('COD');
  });

  // 3. Required Address Validation
  it('should mark delivery address as required', () => {
    const addressControl =
      component.checkoutForm.get('deliveryAddress');

    addressControl?.setValue('');

    expect(addressControl?.hasError('required')).toBe(true);
    expect(component.checkoutForm.invalid).toBe(true);
  });

  // 4. Maximum Address Length Validation
  it('should reject delivery address exceeding 500 characters', () => {
    const addressControl =
      component.checkoutForm.get('deliveryAddress');

    addressControl?.setValue('A'.repeat(501));

    expect(addressControl?.hasError('maxlength')).toBe(true);
  });

  // 5. Cart Loading Success
  it('should load cart successfully', () => {
    expect(component.cart).toEqual(mockCart);
    expect(component.loading).toBe(false);

    expect(cartServiceMock.getCart).toHaveBeenCalled();
  });

  // 6. Cart Loading Failure
  it('should display error when cart loading fails', () => {
    cartServiceMock.getCart.mockReturnValue(
      throwError(() => ({
        error: {
          message: 'Unable to load cart.'
        }
      }))
    );

    component.loadCart();

    expect(component.errorMessage).toBe('Unable to load cart.');
    expect(component.loading).toBe(false);
  });

  // 7. Empty Cart Validation
  it('should not place order when cart is empty', () => {
    component.cart = {
      ...mockCart,
      items: []
    };

    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe(
      'Your shopping cart is empty.'
    );

    expect(orderServiceMock.checkout).not.toHaveBeenCalled();
  });

  // 8. Successful Order Placement
  it('should place order successfully', () => {
    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(orderServiceMock.checkout).toHaveBeenCalledWith({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    expect(component.order).toEqual(mockOrder);

    expect(component.successMessage).toBe(
      'Your order has been placed successfully!'
    );

    expect(component.loading).toBe(false);
  });

  // 9. Checkout API Failure
  it('should display error when checkout fails', () => {
    orderServiceMock.checkout.mockReturnValue(
      throwError(() => ({
        error: {
          message: 'Insufficient stock.'
        }
      }))
    );

    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe('Insufficient stock.');
    expect(component.loading).toBe(false);
    expect(component.order).toBeNull();
  });

  // 10. Invalid Form Validation
  it('should not call checkout API when form is invalid', () => {
    component.checkoutForm.setValue({
      deliveryAddress: '',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.checkoutForm.invalid).toBe(true);

    expect(orderServiceMock.checkout).not.toHaveBeenCalled();
  });

  // 11. Continue Shopping Navigation
  it('should navigate to products page', () => {
    component.goToProducts();

    expect(routerMock.navigate).toHaveBeenCalledWith(['/products']);
  });

});
