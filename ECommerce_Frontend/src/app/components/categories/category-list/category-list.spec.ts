
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';

import { CategoryList } from './category-list';
import { CategoryService } from '../../../services/category.service';

describe('CategoryList', () => {

  let component: CategoryList;
  let fixture: ComponentFixture<CategoryList>;
  let mockCategoryService: any;

  const mockCategories = [
    {
      categoryId: 1,
      categoryName: 'Cosmetics',
      description: 'Truth worthy cosmetics',
      isActive: true
    },
    {
      categoryId: 2,
      categoryName: 'Dress',
      description: 'Modern and Traditional dress',
      isActive: true
    }
  ];

  beforeEach(async () => {

    mockCategoryService = {
      getAll: () => of(mockCategories),
      delete: () => of(undefined)
    };

    await TestBed.configureTestingModule({
      imports: [CategoryList],
      providers: [
        provideRouter([]),
        {
          provide: CategoryService,
          useValue: mockCategoryService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryList);
    component = fixture.componentInstance;

  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load categories successfully', () => {

    component.loadCategories();

    expect(component.categories.length).toBe(2);
    expect(component.categories[0].categoryName).toBe('Cosmetics');
    expect(component.isLoading).toBe(false);

  });

  it('should handle category loading error', () => {

    mockCategoryService.getAll = () =>
      throwError(() => new Error('API error'));

    component.loadCategories();

    expect(component.errorMessage).toBe(
      'Unable to load categories.'
    );

    expect(component.isLoading).toBe(false);

  });

});
