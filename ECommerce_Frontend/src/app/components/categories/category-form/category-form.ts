
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { CategoryService } from '../../../services/category.service';
import {
  CategoryCreate,
  CategoryUpdate
} from '../../../models/category.model';

@Component({
  selector: 'app-category-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './category-form.html',
  styleUrl: './category-form.css'
})
export class CategoryForm implements OnInit {

  private categoryService = inject(CategoryService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  categoryId: number | null = null;

  categoryName = '';
  description = '';
  isActive = true;

  isEditMode = false;
  isSubmitting = false;
  errorMessage = '';

  ngOnInit(): void {

    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.categoryId = Number(id);
      this.isEditMode = true;
      this.loadCategory();
    }

  }

  loadCategory(): void {

    if (this.categoryId === null) {
      return;
    }

    this.categoryService.getById(this.categoryId).subscribe({

      next: (category) => {

        this.categoryName = category.categoryName;
        this.description = category.description ?? '';
        this.isActive = category.isActive;

      },

      error: (error) => {

        console.error('Error loading category:', error);

        this.errorMessage = 'Unable to load category details.';

      }

    });

  }

  saveCategory(): void {

    if (!this.categoryName.trim()) {
      this.errorMessage = 'Category name is required.';
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    if (this.isEditMode && this.categoryId !== null) {

      const category: CategoryUpdate = {
        categoryName: this.categoryName.trim(),
        description: this.description.trim() || null,
        isActive: this.isActive
      };

      this.categoryService.update(this.categoryId, category).subscribe({

        next: () => {
          this.router.navigate(['/categories']);
        },

        error: (error) => {

          console.error('Error updating category:', error);

          this.errorMessage =
            error.error?.message ?? 'Unable to update category.';

          this.isSubmitting = false;

        }

      });

    } else {

      const category: CategoryCreate = {
        categoryName: this.categoryName.trim(),
        description: this.description.trim() || null
      };

      this.categoryService.create(category).subscribe({

        next: () => {
          this.router.navigate(['/categories']);
        },

        error: (error) => {

          console.error('Error creating category:', error);

          this.errorMessage =
            error.error?.message ?? 'Unable to create category.';

          this.isSubmitting = false;

        }

      });

    }

  }

  cancel(): void {
    this.router.navigate(['/categories']);
  }

}
