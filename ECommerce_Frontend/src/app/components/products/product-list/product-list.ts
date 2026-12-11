
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { Product } from '../../../models/product.model';
import { ProductService } from '../../../services/product.service';
import { TokenService } from '../../../services/token.service';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList implements OnInit {

  private productService = inject(ProductService);
  private tokenService = inject(TokenService);
  private cdr = inject(ChangeDetectorRef);

  // Check logged-in user's role
  isAdmin = this.tokenService.isAdmin();

  products: Product[] = [];
  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productService.getAll().subscribe({
      next: (response) => {
        this.products = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Error loading products:', error);
        this.errorMessage = 'Unable to load products. Please try again.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  deleteProduct(id: number): void {

    // Only Admin can delete products
    if (!this.isAdmin) {
      return;
    }

    const confirmed = confirm(
      'Are you sure you want to delete this product?'
    );

    if (!confirmed) {
      return;
    }

    this.productService.delete(id).subscribe({
      next: () => {
        this.loadProducts();
      },

      error: (error) => {
        console.error('Error deleting product:', error);
        this.errorMessage = 'Unable to delete product.';
        this.cdr.detectChanges();
      }
    });
  }
}
