
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { Product } from '../../../models/product.model';
import { Category } from '../../../models/category.model';

import {
  ProductService,
  ProductQuery
} from '../../../services/product.service';

import { CategoryService } from '../../../services/category.service';
import { TokenService } from '../../../services/token.service';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private tokenService = inject(TokenService);
  private cdr = inject(ChangeDetectorRef);

  isAdmin = this.tokenService.isAdmin();

  products: Product[] = [];
  categories: Category[] = [];

  isLoading = false;
  errorMessage = '';

  // Search and filter properties
  searchText = '';
  categoryId: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;

  // Sorting properties
  sortBy: 'ProductName' | 'Price' = 'ProductName';
  sortOrder: 'asc' | 'desc' = 'asc';

  // Pagination properties
  currentPage = 1;
  pageSize = 10;
  totalCount = 0;
  totalPages = 0;

  ngOnInit(): void {
    this.loadCategories();
    this.searchProducts();
  }

  // Load categories for dropdown
  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (response) => {
        this.categories = response.filter(category => category.isActive);
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading categories:', error);
      }
    });
  }

  // Search, filter, sort and paginate products
  searchProducts(): void {

    this.isLoading = true;
    this.errorMessage = '';

    const query: ProductQuery = {
      search: this.searchText.trim() || undefined,
      categoryId: this.categoryId ?? undefined,
      minPrice: this.minPrice ?? undefined,
      maxPrice: this.maxPrice ?? undefined,
      sortBy: this.sortBy,
      sortOrder: this.sortOrder,
      page: this.currentPage,
      pageSize: this.pageSize
    };

    this.productService.search(query).subscribe({

      next: (response) => {

        this.products = response.items;
        this.totalCount = response.totalCount;
        this.currentPage = response.page;
        this.totalPages = response.totalPages;

        this.isLoading = false;
        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error('Error searching products:', error);

        this.errorMessage =
          'Unable to load products. Please try again.';

        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // Search button
  onSearch(): void {
    this.currentPage = 1;
    this.searchProducts();
  }

  // Filter button
  onFilter(): void {
    this.currentPage = 1;
    this.searchProducts();
  }

  // Sorting
  onSortChange(): void {
    this.currentPage = 1;
    this.searchProducts();
  }

  // Clear all filters
  clearFilters(): void {

    this.searchText = '';
    this.categoryId = null;
    this.minPrice = null;
    this.maxPrice = null;

    this.sortBy = 'ProductName';
    this.sortOrder = 'asc';

    this.currentPage = 1;

    this.searchProducts();
  }

  // Pagination
  goToPage(page: number): void {

    if (page < 1 || page > this.totalPages) {
      return;
    }

    this.currentPage = page;
    this.searchProducts();
  }

  // Delete product - Admin only
  deleteProduct(id: number): void {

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
        this.searchProducts();
      },

      error: (error) => {

        console.error('Error deleting product:', error);

        this.errorMessage = 'Unable to delete product.';

        this.cdr.detectChanges();
      }
    });
  }
}
