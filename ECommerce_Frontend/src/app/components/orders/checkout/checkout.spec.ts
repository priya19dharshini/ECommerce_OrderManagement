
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
        { provide: CartService, useValue: cartServiceMock },
        { provide: OrderService, useValue: orderServiceMock },
        { provide: Router, useValue: routerMock }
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
    expect(component.checkoutForm.get('deliveryAddress')).toBeTruthy();
    expect(component.checkoutForm.get('paymentMethod')).toBeTruthy();
    expect(component.checkoutForm.get('paymentMethod')?.value).toBe('COD');
  });

  // 3. Required Address Validation
  it('should mark delivery address as required', () => {
    const addressControl = component.checkoutForm.get('deliveryAddress');

    addressControl?.setValue('');

    expect(addressControl?.hasError('required')).toBe(true);
    expect(component.checkoutForm.invalid).toBe(true);
  });

  // 4. Maximum Address Length Validation
  it('should reject delivery address exceeding 500 characters', () => {
    const addressControl = component.checkoutForm.get('deliveryAddress');

    addressControl?.setValue('A'.repeat(501));

    expect(addressControl?.hasError('maxlength')).toBe(true);
  });

  // 5. Whitespace Address Validation
  it('should reject an address containing only whitespace', () => {
    const addressControl = component.checkoutForm.get('deliveryAddress');

    addressControl?.setValue('     ');

    expect(addressControl?.hasError('whitespace')).toBe(true);
    expect(component.checkoutForm.invalid).toBe(true);
  });

  // 6. Cart Loading Success
  it('should load cart successfully', () => {
    expect(component.cart).toEqual(mockCart);
    expect(component.loading).toBe(false);
    expect(cartServiceMock.getCart).toHaveBeenCalled();
  });

  // 7. Cart Loading Failure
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

  // 8. Empty Cart Validation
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

    expect(component.errorMessage).toBe('Your shopping cart is empty.');
    expect(orderServiceMock.checkout).not.toHaveBeenCalled();
  });

  // 9. Successful Order Placement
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

  // 10. Checkout API Failure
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

  // 11. Invalid Form Validation
  it('should not call checkout API when form is invalid', () => {
    component.checkoutForm.setValue({
      deliveryAddress: '',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.checkoutForm.invalid).toBe(true);
    expect(orderServiceMock.checkout).not.toHaveBeenCalled();
  });

  // 12. Trim Delivery Address
  it('should trim whitespace around the delivery address', () => {
    component.checkoutForm.setValue({
      deliveryAddress: '  Chennai, Tamil Nadu  ',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(orderServiceMock.checkout).toHaveBeenCalledWith({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });
  });

  // 13. Prevent Duplicate Checkout
  it('should not place the same order more than once', () => {
    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();
    component.placeOrder();

    expect(orderServiceMock.checkout).toHaveBeenCalledTimes(1);
  });

  // 14. Server Connection Error
  it('should display a connection error when server is unavailable', () => {
    orderServiceMock.checkout.mockReturnValue(
      throwError(() => ({ status: 0 }))
    );

    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe(
      'Unable to connect to the server. Please check your connection.'
    );
    expect(component.loading).toBe(false);
  });

  // 15. Unauthorized Error
  it('should display an authentication error for status 401', () => {
    orderServiceMock.checkout.mockReturnValue(
      throwError(() => ({ status: 401 }))
    );

    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe(
      'Your session has expired. Please log in again.'
    );
  });

  // 16. Forbidden Error
  it('should display an authorization error for status 403', () => {
    orderServiceMock.checkout.mockReturnValue(
      throwError(() => ({ status: 403 }))
    );

    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe(
      'You are not authorized to perform this action.'
    );
  });

  // 17. Stock Conflict Error
  it('should display a stock conflict message for status 409', () => {
    orderServiceMock.checkout.mockReturnValue(
      throwError(() => ({
        status: 409,
        error: {
          message: 'Inventory changed during checkout.'
        }
      }))
    );

    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe(
      'Inventory changed during checkout.'
    );
  });

  // 18. Validation Error
  it('should display a validation message for status 400', () => {
    orderServiceMock.checkout.mockReturnValue(
      throwError(() => ({
        status: 400,
        error: {
          message: 'Invalid checkout information.'
        }
      }))
    );

    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe(
      'Invalid checkout information.'
    );
  });

  // 19. Server Error
  it('should display a server error message for status 500', () => {
    orderServiceMock.checkout.mockReturnValue(
      throwError(() => ({ status: 500 }))
    );

    component.checkoutForm.setValue({
      deliveryAddress: 'Chennai, Tamil Nadu',
      paymentMethod: 'COD'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe(
      'A server error occurred. Please try again later.'
    );
  });

  // 20. Continue Shopping Navigation
  it('should navigate to products page', () => {
    component.goToProducts();

    expect(routerMock.navigate).toHaveBeenCalledWith(['/products']);
  });
});
