
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { ProductService } from '../../../services/product.service';
import { CategoryService } from '../../../services/category.service';
import { Product, ProductCreate, ProductUpdate } from '../../../models/product.model';
import { Category } from '../../../models/category.model';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css'
})
export class ProductForm implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  productId: number | null = null;
  isEditMode = false;
  isLoading = false;
  errorMessage = '';

  categories: Category[] = [];

  product: ProductCreate & { isActive: boolean } = {
    productName: '',
    description: '',
    price: 0,
    categoryId: 0,
    isActive: true
  };

  ngOnInit(): void {
    this.loadCategories();

    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.productId = Number(id);
      this.isEditMode = true;
      this.loadProduct(this.productId);
    }
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (response) => {
        this.categories = response.filter(category => category.isActive);
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.errorMessage = 'Unable to load categories.';
        this.cdr.detectChanges();
      }
    });
  }

  loadProduct(id: number): void {
    this.isLoading = true;

    this.productService.getById(id).subscribe({
      next: (response: Product) => {
        this.product = {
          productName: response.productName,
          description: response.description,
          price: response.price,
          categoryId: response.categoryId,
          isActive: response.isActive
        };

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

  saveProduct(): void {
    this.errorMessage = '';

    if (!this.product.productName.trim()) {
      this.errorMessage = 'Product name is required.';
      return;
    }

    if (this.product.price <= 0) {
      this.errorMessage = 'Price must be greater than zero.';
      return;
    }

    if (this.product.categoryId <= 0) {
      this.errorMessage = 'Please select a category.';
      return;
    }

    if (this.isEditMode && this.productId !== null) {
      const updateData: ProductUpdate = {
        ...this.product,
        productName: this.product.productName.trim()
      };

      this.productService.update(this.productId, updateData).subscribe({
        next: () => this.router.navigate(['/products']),
        error: (error) => {
          console.error('Error updating product:', error);
          this.errorMessage = 'Unable to update product.';
          this.cdr.detectChanges();
        }
      });

    } else {
      const createData: ProductCreate = {
        productName: this.product.productName.trim(),
        description: this.product.description,
        price: this.product.price,
        categoryId: this.product.categoryId
      };

      this.productService.create(createData).subscribe({
        next: () => this.router.navigate(['/products']),
        error: (error) => {
          console.error('Error creating product:', error);
          this.errorMessage = 'Unable to create product.';
          this.cdr.detectChanges();
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/products']);
  }
}
