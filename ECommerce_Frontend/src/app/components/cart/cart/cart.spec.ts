
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';

import { Cart } from './cart';
import { CartService } from '../../../services/cart.service';
import { Cart as CartModel } from '../../../models/cart.model';

describe('Cart', () => {

  let component: Cart;
  let fixture: ComponentFixture<Cart>;

  const mockCart: CartModel = {
    cartId: 1,
    userId: 2,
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

  let cartState: ReturnType<typeof signal<CartModel | null>>;

  let cartServiceMock: {
    cart: ReturnType<typeof cartState.asReadonly>;
    totalItems: ReturnType<typeof signal<number>>;
    totalAmount: ReturnType<typeof signal<number>>;
    getCart: ReturnType<typeof vi.fn>;
    updateItem: ReturnType<typeof vi.fn>;
    removeItem: ReturnType<typeof vi.fn>;
    getCurrentCart: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {

    cartState = signal<CartModel | null>(mockCart);

    cartServiceMock = {
      cart: cartState.asReadonly(),
      totalItems: signal(2),
      totalAmount: signal(1398),

      getCart: vi.fn().mockImplementation(() => {
        cartState.set(mockCart);
        return of(mockCart);
      }),

      updateItem: vi.fn().mockImplementation(() => {
        cartState.set(mockCart);
        return of(mockCart);
      }),

      removeItem: vi.fn().mockImplementation(() => {
        const currentCart = cartState();

        if (currentCart) {
          const updatedItems = currentCart.items.filter(
            item => item.productId !== 1
          );

          cartState.set({
            ...currentCart,
            items: updatedItems,
            totalItems: 0,
            totalAmount: 0
          });
        }

        return of(undefined);
      }),

      getCurrentCart: vi.fn().mockReturnValue(mockCart)
    };

    await TestBed.configureTestingModule({
      imports: [Cart],
      providers: [
        provideRouter([]),
        {
          provide: CartService,
          useValue: cartServiceMock
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Cart);
    component = fixture.componentInstance;

    fixture.detectChanges();
    await fixture.whenStable();
  });

  // Component creation
  it('should create', () => {
    expect(component).toBeTruthy();
  });

  // Load cart
  it('should load cart successfully', () => {
    expect(cartServiceMock.getCart).toHaveBeenCalled();

    expect(component.cart()).toEqual(mockCart);
    expect(component.isLoading).toBe(false);
  });

  // Update quantity
  it('should update cart quantity successfully', () => {
    component.updateQuantity(1, 3);

    expect(cartServiceMock.updateItem).toHaveBeenCalledWith(
      1,
      { quantity: 3 }
    );

    expect(component.cart()).toEqual(mockCart);

    expect(component.successMessage).toBe(
      'Cart quantity updated successfully.'
    );
  });

  // Invalid quantity
  it('should reject quantity less than 1', () => {
    component.updateQuantity(1, 0);

    expect(cartServiceMock.updateItem).not.toHaveBeenCalled();

    expect(component.errorMessage).toBe(
      'Quantity must be at least 1.'
    );
  });

  // Invalid stock quantity
  it('should reject quantity greater than available stock', () => {
    component.updateQuantity(1, 11);

    expect(cartServiceMock.updateItem).not.toHaveBeenCalled();

    expect(component.errorMessage).toBe(
      'Only 10 units are available.'
    );
  });

  // Remove item
  it('should remove cart item successfully', () => {
    component.removeItem(1);

    expect(cartServiceMock.removeItem).toHaveBeenCalledWith(1);

    expect(component.cart()?.items.length).toBe(0);

    expect(component.successMessage).toBe(
      'Product removed from cart successfully.'
    );
  });

  // Cart loading error
  it('should handle cart loading error', () => {
    cartServiceMock.getCart.mockReturnValue(
      throwError(() => ({
        error: { message: 'Unable to load cart' }
      }))
    );

    const consoleSpy = vi
      .spyOn(console, 'error')
      .mockImplementation(() => {});

    component.loadCart();

    expect(component.errorMessage).toBe('Unable to load cart');
    expect(component.isLoading).toBe(false);

    consoleSpy.mockRestore();
  });

  // Update error
  it('should handle quantity update error', () => {
    cartServiceMock.updateItem.mockReturnValue(
      throwError(() => ({
        error: { message: 'Insufficient stock' }
      }))
    );

    const consoleSpy = vi
      .spyOn(console, 'error')
      .mockImplementation(() => {});

    component.updateQuantity(1, 3);

    expect(component.errorMessage).toBe('Insufficient stock');

    consoleSpy.mockRestore();
  });

  // Remove error
  it('should handle remove item error', () => {
    cartServiceMock.removeItem.mockReturnValue(
      throwError(() => ({
        error: { message: 'Unable to remove item' }
      }))
    );

    const consoleSpy = vi
      .spyOn(console, 'error')
      .mockImplementation(() => {});

    component.removeItem(1);

    expect(component.errorMessage).toBe('Unable to remove item');

    consoleSpy.mockRestore();
  });

});
