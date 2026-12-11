
import { TestBed, ComponentFixture } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';

import { ProductList } from './product-list';
import { ProductService } from '../../../services/product.service';
import { TokenService } from '../../../services/token.service';
import { Product } from '../../../models/product.model';

describe('ProductList', () => {

  let component: ProductList;
  let fixture: ComponentFixture<ProductList>;
  let productServiceMock: any;
  let tokenServiceMock: any;

  const mockProducts: Product[] = [
    {
      productId: 1,
      productName: 'Foundation',
      description: 'Matte finish foundation',
      price: 699,
      categoryId: 1,
      categoryName: 'Cosmetics',
      isActive: true
    },
    {
      productId: 2,
      productName: 'Face Wash',
      description: 'Daily face wash',
      price: 250,
      categoryId: 1,
      categoryName: 'Cosmetics',
      isActive: true
    }
  ];

  beforeEach(async () => {

    productServiceMock = {
      getAll: vi.fn().mockReturnValue(of(mockProducts)),
      delete: vi.fn().mockReturnValue(of(undefined))
    };

    tokenServiceMock = {
      isAdmin: vi.fn().mockReturnValue(true)
    };

    await TestBed.configureTestingModule({
      imports: [ProductList],
      providers: [
        provideRouter([]),
        {
          provide: ProductService,
          useValue: productServiceMock
        },
        {
          provide: TokenService,
          useValue: tokenServiceMock
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductList);
    component = fixture.componentInstance;
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load products successfully', () => {

    fixture.detectChanges();

    expect(component.products).toEqual(mockProducts);
    expect(component.products.length).toBe(2);
    expect(component.isLoading).toBe(false);

  });

  it('should show an error when loading products fails', () => {

    productServiceMock.getAll.mockReturnValue(
      throwError(() => new Error('API Error'))
    );

    component.loadProducts();

    expect(component.products.length).toBe(0);
    expect(component.errorMessage).toBe(
      'Unable to load products. Please try again.'
    );
    expect(component.isLoading).toBe(false);

  });

  it('should delete a product when confirmation is accepted', () => {

    vi.spyOn(window, 'confirm').mockReturnValue(true);

    fixture.detectChanges();

    component.deleteProduct(1);

    expect(productServiceMock.delete).toHaveBeenCalledWith(1);
    expect(productServiceMock.getAll).toHaveBeenCalledTimes(2);

  });

  it('should not delete a product when confirmation is cancelled', () => {

    vi.spyOn(window, 'confirm').mockReturnValue(false);

    component.deleteProduct(1);

    expect(productServiceMock.delete).not.toHaveBeenCalled();

  });

  it('should show an error when product deletion fails', () => {

    vi.spyOn(window, 'confirm').mockReturnValue(true);

    productServiceMock.delete.mockReturnValue(
      throwError(() => new Error('Delete failed'))
    );

    component.deleteProduct(1);

    expect(component.errorMessage).toBe(
      'Unable to delete product.'
    );

  });

});
