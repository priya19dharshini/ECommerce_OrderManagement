
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { CartService } from './cart.service';
import { Cart } from '../models/cart.model';

describe('CartService - Signals', () => {

  let service: CartService;
  let httpMock: HttpTestingController;

  
const mockCart: Cart = {
  cartId: 1,
  userId: 2,
  totalItems: 3,
  totalAmount: 1500,
  items: [
    {
      cartItemId: 1,
      productId: 1,
      productName: 'Laptop',
      quantity: 2,
      unitPrice: 500,
      subtotal: 1000,
      availableStock: 10
    },
    {
      cartItemId: 2,
      productId: 2,
      productName: 'Mouse',
      quantity: 1,
      unitPrice: 500,
      subtotal: 500,
      availableStock: 20
    }
  ]
};


  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CartService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should initialize cart as null', () => {
    expect(service.cart()).toBeNull();
  });

  it('should initialize total items as zero', () => {
    expect(service.totalItems()).toBe(0);
  });

  it('should initialize total amount as zero', () => {
    expect(service.totalAmount()).toBe(0);
  });

  it('should update cart state after loading cart', () => {
    service.getCart().subscribe();

    const request = httpMock.expectOne(
      `${service['apiUrl']}`
    );

    expect(request.request.method).toBe('GET');

    request.flush(mockCart);

    expect(service.cart()).toEqual(mockCart);
    expect(service.totalItems()).toBe(3);
    expect(service.totalAmount()).toBe(1500);
  });

  it('should update cart state after adding an item', () => {
    service.addItem({
      productId: 1,
      quantity: 2
    }).subscribe();

    const request = httpMock.expectOne(
      `${service['apiUrl']}/items`
    );

    expect(request.request.method).toBe('POST');

    request.flush(mockCart);

    expect(service.cart()).toEqual(mockCart);
    expect(service.totalItems()).toBe(3);
    expect(service.totalAmount()).toBe(1500);
  });

  it('should update cart state after updating item quantity', () => {
    service.updateItem(1, { quantity: 3 }).subscribe();

    const updatedCart: Cart = {
      ...mockCart,
      totalItems: 4,
      totalAmount: 2000,
      items: [
        {
          ...mockCart.items[0],
          quantity: 3,
          subtotal: 1500
        },
        mockCart.items[1]
      ]
    };

    const request = httpMock.expectOne(
      `${service['apiUrl']}/items/1`
    );

    expect(request.request.method).toBe('PUT');

    request.flush(updatedCart);

    expect(service.cart()).toEqual(updatedCart);
    expect(service.totalItems()).toBe(4);
    expect(service.totalAmount()).toBe(2000);
  });

  it('should update cart state after removing an item', () => {
    service.getCart().subscribe();

    const getRequest = httpMock.expectOne(
      `${service['apiUrl']}`
    );

    getRequest.flush(mockCart);

    service.removeItem(1).subscribe();

    const deleteRequest = httpMock.expectOne(
      `${service['apiUrl']}/items/1`
    );

    expect(deleteRequest.request.method).toBe('DELETE');

    deleteRequest.flush(null);

    expect(service.cart()?.items.length).toBe(1);
    expect(service.totalItems()).toBe(1);
    expect(service.totalAmount()).toBe(500);
  });

});
