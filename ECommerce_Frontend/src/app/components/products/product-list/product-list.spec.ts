
import { TestBed, ComponentFixture } from '@angular/core/testing';
import {
  describe,
  it,
  expect,
  beforeEach,
  vi,
  afterEach
} from 'vitest';

import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';

import { ProductList } from './product-list';

import { ProductService } from '../../../services/product.service';
import { CategoryService } from '../../../services/category.service';
import { TokenService } from '../../../services/token.service';

import { Product } from '../../../models/product.model';
import { Category } from '../../../models/category.model';

describe('ProductList', () => {

  let component: ProductList;
  let fixture: ComponentFixture<ProductList>;

  let productServiceMock: any;
  let categoryServiceMock: any;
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

  const mockCategories: Category[] = [
    {
      categoryId: 1,
      categoryName: 'Cosmetics',
      description: 'Cosmetic products',
      isActive: true
    },
    {
      categoryId: 2,
      categoryName: 'Electronics',
      description: 'Electronic products',
      isActive: true
    },
    {
      categoryId: 3,
      categoryName: 'Inactive Category',
      description: 'Inactive category',
      isActive: false
    }
  ];

  const mockPagedResponse = {
    items: mockProducts,
    totalCount: 2,
    page: 1,
    pageSize: 10,
    totalPages: 1
  };

  beforeEach(async () => {

    productServiceMock = {
      search: vi.fn().mockReturnValue(of(mockPagedResponse)),
      delete: vi.fn().mockReturnValue(of(undefined))
    };

    categoryServiceMock = {
      getAll: vi.fn().mockReturnValue(of(mockCategories))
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
          provide: CategoryService,
          useValue: categoryServiceMock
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

  afterEach(() => {
    vi.restoreAllMocks();
  });

  // 1. Component creation
  it('should create the component', () => {

    expect(component).toBeTruthy();

  });

  // 2. Load products successfully
  it('should load products successfully', () => {

    fixture.detectChanges();

    expect(productServiceMock.search).toHaveBeenCalled();

    expect(component.products).toEqual(mockProducts);
    expect(component.products.length).toBe(2);
    expect(component.totalCount).toBe(2);
    expect(component.totalPages).toBe(1);
    expect(component.isLoading).toBe(false);

  });

  // 3. Load categories successfully
  it('should load categories successfully', () => {

    fixture.detectChanges();

    expect(categoryServiceMock.getAll).toHaveBeenCalled();

    expect(component.categories).toEqual(
      mockCategories.filter(category => category.isActive)
    );

    expect(component.categories.length).toBe(2);

  });

  // 4. Exclude inactive categories
  it('should display only active categories', () => {

    fixture.detectChanges();

    expect(
      component.categories.some(
        category => !category.isActive
      )
    ).toBe(false);

  });

  // 5. Category API error
  it('should handle category loading errors', () => {

    const consoleSpy = vi.spyOn(console, 'error').mockImplementation(() => {});

    categoryServiceMock.getAll.mockReturnValue(
      throwError(() => new Error('Category API Error'))
    );

    component.loadCategories();

    expect(component.categories).toEqual([]);
    expect(consoleSpy).toHaveBeenCalled();

  });

  // 6. Search products with keyword
  it('should search products using search text', () => {

    component.searchText = 'Foundation';

    component.onSearch();

    expect(productServiceMock.search).toHaveBeenCalledWith(
      expect.objectContaining({
        search: 'Foundation',
        page: 1
      })
    );

    expect(component.products).toEqual(mockProducts);

  });

  // 7. Apply price filters
  it('should apply minimum and maximum price filters', () => {

    component.minPrice = 200;
    component.maxPrice = 700;

    component.onFilter();

    expect(productServiceMock.search).toHaveBeenCalledWith(
      expect.objectContaining({
        minPrice: 200,
        maxPrice: 700
      })
    );

  });

  // 8. Apply category filter
  it('should filter products by selected category', () => {

    component.categoryId = 1;

    component.onFilter();

    expect(productServiceMock.search).toHaveBeenCalledWith(
      expect.objectContaining({
        categoryId: 1,
        page: 1
      })
    );

  });

  // 9. Change sorting
  it('should search products with selected sorting', () => {

    component.sortBy = 'Price';
    component.sortOrder = 'desc';

    component.onSortChange();

    expect(productServiceMock.search).toHaveBeenCalledWith(
      expect.objectContaining({
        sortBy: 'Price',
        sortOrder: 'desc'
      })
    );

  });

  // 10. Pagination
  
it('should move to the next page', () => {

  component.totalPages = 3;

  // Mock the API response for page 2
  productServiceMock.search.mockReturnValueOnce(
    of({
      ...mockPagedResponse,
      page: 2
    })
  );

  component.goToPage(2);

  expect(component.currentPage).toBe(2);

  expect(productServiceMock.search).toHaveBeenCalledWith(
    expect.objectContaining({
      page: 2
    })
  );

});


  // 11. Clear filters
  it('should clear all filters including category', () => {

    component.searchText = 'Foundation';
    component.categoryId = 1;
    component.minPrice = 200;
    component.maxPrice = 700;
    component.currentPage = 2;

    component.clearFilters();

    expect(component.searchText).toBe('');
    expect(component.categoryId).toBeNull();
    expect(component.minPrice).toBeNull();
    expect(component.maxPrice).toBeNull();

    expect(component.sortBy).toBe('ProductName');
    expect(component.sortOrder).toBe('asc');

    expect(component.currentPage).toBe(1);

    expect(productServiceMock.search).toHaveBeenCalled();

  });

  // 12. Search API error
  it('should show an error when searching products fails', () => {

    productServiceMock.search.mockReturnValue(
      throwError(() => new Error('API Error'))
    );

    component.searchProducts();

    expect(component.products.length).toBe(0);
    expect(component.errorMessage).toBe(
      'Unable to load products. Please try again.'
    );
    expect(component.isLoading).toBe(false);

  });

  // 13. Delete product successfully
  it('should delete a product when confirmation is accepted', () => {

    vi.spyOn(window, 'confirm').mockReturnValue(true);

    fixture.detectChanges();

    productServiceMock.search.mockClear();

    component.deleteProduct(1);

    expect(productServiceMock.delete).toHaveBeenCalledWith(1);
    expect(productServiceMock.search).toHaveBeenCalledTimes(1);

  });

  // 14. Cancel product deletion
  it('should not delete a product when confirmation is cancelled', () => {

    vi.spyOn(window, 'confirm').mockReturnValue(false);

    component.deleteProduct(1);

    expect(productServiceMock.delete).not.toHaveBeenCalled();

  });

  // 15. Delete API error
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
