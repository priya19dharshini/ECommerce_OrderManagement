
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';

import { ProductForm } from './product-form';
import { ProductService } from '../../../services/product.service';
import { CategoryService } from '../../../services/category.service';

describe('ProductForm', () => {
  let component: ProductForm;
  let fixture: ComponentFixture<ProductForm>;

  let productServiceMock: {
    getAll: ReturnType<typeof vi.fn>;
    getById: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };

  let categoryServiceMock: {
    getAll: ReturnType<typeof vi.fn>;
  };

  let routeId: string | null = null;

  beforeEach(async () => {
    routeId = null;

    productServiceMock = {
      getAll: vi.fn(),
      getById: vi.fn(),
      create: vi.fn().mockReturnValue(of({})),
      update: vi.fn().mockReturnValue(of({})),
      delete: vi.fn()
    };

    categoryServiceMock = {
      getAll: vi.fn().mockReturnValue(
        of([
          {
            categoryId: 1,
            categoryName: 'Electronics',
            description: 'Electronic products',
            isActive: true
          },
          {
            categoryId: 2,
            categoryName: 'Clothing',
            description: 'Clothing products',
            isActive: true
          }
        ])
      )
    };

    await TestBed.configureTestingModule({
      imports: [ProductForm],
      providers: [
  {
    provide: Router,
    useValue: {
      navigate: vi.fn().mockResolvedValue(true)
    }
  },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              paramMap: {
                get: (key: string) => key === 'id' ? routeId : null
              }
            }
          }
        },
        {
          provide: ProductService,
          useValue: productServiceMock
        },
        {
          provide: CategoryService,
          useValue: categoryServiceMock
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductForm);
    component = fixture.componentInstance;

    fixture.detectChanges();
    await fixture.whenStable();
  });

  // 1. Component creation
  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  // 2. Load active categories
  it('should load active categories successfully', () => {
    expect(component.categories.length).toBe(2);
    expect(component.categories[0].categoryName).toBe('Electronics');
  });

  // 3. Category loading error
  it('should handle category loading error', () => {
    const consoleSpy = vi.spyOn(console, 'error')
      .mockImplementation(() => {});

    categoryServiceMock.getAll.mockReturnValue(
      throwError(() => new Error('API Error'))
    );

    component.loadCategories();

    expect(component.errorMessage).toBe(
      'Unable to load categories.'
    );

    expect(component.categories.length).toBe(2);

    consoleSpy.mockRestore();
  });

  // 4. Product name validation
  it('should show an error when product name is empty', () => {
    component.product.productName = '   ';

    component.saveProduct();

    expect(component.errorMessage).toBe(
      'Product name is required.'
    );

    expect(productServiceMock.create).not.toHaveBeenCalled();
  });

  // 5. Price validation
  it('should show an error when price is zero or negative', () => {
    component.product.productName = 'Laptop';
    component.product.price = 0;
    component.product.categoryId = 1;

    component.saveProduct();

    expect(component.errorMessage).toBe(
      'Price must be greater than zero.'
    );

    expect(productServiceMock.create).not.toHaveBeenCalled();
  });

  // 6. Category validation
  it('should show an error when category is not selected', () => {
    component.product.productName = 'Laptop';
    component.product.price = 50000;
    component.product.categoryId = 0;

    component.saveProduct();

    expect(component.errorMessage).toBe(
      'Please select a category.'
    );

    expect(productServiceMock.create).not.toHaveBeenCalled();
  });

  // 7. Successful product creation
  it('should create a product successfully', () => {
    component.product = {
      productName: '  Laptop  ',
      description: 'Gaming Laptop',
      price: 50000,
      categoryId: 1,
      isActive: true
    };

    component.saveProduct();

    expect(productServiceMock.create).toHaveBeenCalledWith({
      productName: 'Laptop',
      description: 'Gaming Laptop',
      price: 50000,
      categoryId: 1
    });
  });

  // 8. Product creation API error
  it('should handle product creation API error', () => {
    const consoleSpy = vi.spyOn(console, 'error')
      .mockImplementation(() => {});

    productServiceMock.create.mockReturnValue(
      throwError(() => new Error('API Error'))
    );

    component.product = {
      productName: 'Laptop',
      description: 'Gaming Laptop',
      price: 50000,
      categoryId: 1,
      isActive: true
    };

    component.saveProduct();

    expect(component.errorMessage).toBe(
      'Unable to create product.'
    );

    consoleSpy.mockRestore();
  });

  // 9. Successful product update
  it('should update a product successfully', () => {
    component.isEditMode = true;
    component.productId = 10;

    component.product = {
      productName: '  Updated Laptop  ',
      description: 'Updated description',
      price: 60000,
      categoryId: 1,
      isActive: false
    };

    component.saveProduct();

    expect(productServiceMock.update).toHaveBeenCalledWith(
      10,
      {
        productName: 'Updated Laptop',
        description: 'Updated description',
        price: 60000,
        categoryId: 1,
        isActive: false
      }
    );
  });

  // 10. Product update API error
  it('should handle product update API error', () => {
    const consoleSpy = vi.spyOn(console, 'error')
      .mockImplementation(() => {});

    productServiceMock.update.mockReturnValue(
      throwError(() => new Error('API Error'))
    );

    component.isEditMode = true;
    component.productId = 10;

    component.product = {
      productName: 'Updated Laptop',
      description: 'Updated description',
      price: 60000,
      categoryId: 1,
      isActive: true
    };

    component.saveProduct();

    expect(component.errorMessage).toBe(
      'Unable to update product.'
    );

    consoleSpy.mockRestore();
  });

  // 11. Cancel navigation
  it('should navigate to products when cancel is called', () => {
    const router = TestBed.inject(Router);

    const navigateSpy = vi.spyOn(router, 'navigate');

    component.cancel();

    expect(navigateSpy).toHaveBeenCalledWith(['/products']);
  });
});
