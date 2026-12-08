
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';

import { CategoryForm } from './category-form';
import { CategoryService } from '../../../services/category.service';

describe('CategoryForm', () => {

  let component: CategoryForm;
  let fixture: ComponentFixture<CategoryForm>;

  let mockCategoryService: any;

  beforeEach(async () => {

    mockCategoryService = {
      getById: () => of({
        categoryId: 1,
        categoryName: 'Cosmetics',
        description: 'Truth worthy cosmetics',
        isActive: true
      }),
      create: () => of({}),
      update: () => of({})
    };

    await TestBed.configureTestingModule({
      imports: [CategoryForm],
      providers: [
        provideRouter([]),
        {
          provide: CategoryService,
          useValue: mockCategoryService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryForm);
    component = fixture.componentInstance;

  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

});
