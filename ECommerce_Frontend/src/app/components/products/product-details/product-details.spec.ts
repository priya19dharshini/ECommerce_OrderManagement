
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { ProductDetails } from './product-details';
import { ProductService } from '../../../services/product.service';

describe('ProductDetails', () => {
  let component: ProductDetails;
  let fixture: ComponentFixture<ProductDetails>;
  let productServiceMock: any;

  beforeEach(async () => {
    productServiceMock = {
      getById: vi.fn().mockReturnValue(of({
        productId: 1,
        productName: 'Foundation',
        description: 'Matte finish foundation',
        price: 699,
        categoryId: 1,
        categoryName: 'Cosmetics',
        isActive: true
      }))
    };

    await TestBed.configureTestingModule({
      imports: [ProductDetails],
      providers: [
        provideRouter([
          { path: 'products/details/:id', component: ProductDetails }
        ]),
        {
          provide: ProductService,
          useValue: productServiceMock
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductDetails);
    component = fixture.componentInstance;

    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
