
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../../services/product.service';
import { Product } from '../../../models/product.model';
import { TokenService } from '../../../services/token.service';
import { CartService } from '../../../services/cart.service';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails implements OnInit {

  private tokenService = inject(TokenService);
  private cartService = inject(CartService);

  isAdmin = this.tokenService.isAdmin();
  isCustomer = this.tokenService.isCustomer();

  product: Product | null = null;

  quantity = 1;
  isAddingToCart = false;

  successMessage = '';
  cartErrorMessage = '';

  isLoading = false;
  errorMessage = '';

  constructor(
    private productService: ProductService,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!id || id <= 0) {
      this.errorMessage = 'Invalid product ID.';
      return;
    }

    this.loadProduct(id);
  }

  loadProduct(id: number): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productService.getById(id).subscribe({
      next: (response) => {
        this.product = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Error loading product:', error);
        this.errorMessage = 'Unable to load product details.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  addToCart(): void {
    if (!this.product || !this.isCustomer || this.isAddingToCart) {
      return;
    }

    if (!Number.isInteger(this.quantity) || this.quantity < 1) {
      this.cartErrorMessage = 'Please enter a valid quantity.';
      return;
    }

    this.isAddingToCart = true;
    this.successMessage = '';
    this.cartErrorMessage = '';

    this.cartService.addItem({
      productId: this.product.productId,
      quantity: this.quantity
    }).subscribe({
      next: () => {
        this.successMessage = 'Product added to cart successfully!';
        this.isAddingToCart = false;
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Error adding product to cart:', error);

        this.cartErrorMessage =
          error.error?.message ||
          error.error?.title ||
          'Unable to add product to cart. Please try again.';

        this.isAddingToCart = false;
        this.cdr.detectChanges();
      }
    });
  }
}
