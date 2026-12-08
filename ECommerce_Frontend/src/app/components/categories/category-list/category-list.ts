import { FormsModule } from '@angular/forms';
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { Category } from '../../../models/category.model';
import { CategoryService } from '../../../services/category.service';

@Component({
  selector: 'app-category-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './category-list.html',
  styleUrl: './category-list.css'
})
export class CategoryList implements OnInit {

  private categoryService = inject(CategoryService);
  private cdr = inject(ChangeDetectorRef);

  categories: Category[] = [];
  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {

    this.isLoading = true;
    this.errorMessage = '';

    this.categoryService.getAll().subscribe({

      next: (data: Category[]) => {

        console.log('Categories received:', data);

        this.categories = data;
        this.isLoading = false;

        this.cdr.markForCheck();

      },

      error: (error) => {

        console.error('Error loading categories:', error);

        this.errorMessage =
          error.error?.message ?? 'Unable to load categories.';

        this.isLoading = false;

        this.cdr.markForCheck();

      }

    });
  }

  deleteCategory(id: number): void {

    const confirmed = confirm(
      'Are you sure you want to delete this category?'
    );

    if (!confirmed) {
      return;
    }

    this.categoryService.delete(id).subscribe({

      next: () => {
        this.loadCategories();
      },

      error: (error) => {

        console.error('Error deleting category:', error);

        this.errorMessage =
          error.error?.message ?? 'Unable to delete category.';

        this.cdr.markForCheck();

      }

    });
    
  }
}
