
import { Routes } from '@angular/router';
import { CategoryList } from './components/categories/category-list/category-list';
import { CategoryForm } from './components/categories/category-form/category-form';
import { ProductList } from './components/products/product-list/product-list';
import { ProductForm } from './components/products/product-form/product-form';

export const routes: Routes = [
  { path: '', redirectTo: 'categories', pathMatch: 'full' },

  { path: 'categories', component: CategoryList },
  { path: 'categories/add', component: CategoryForm },
  { path: 'categories/edit/:id', component: CategoryForm },

  { path: 'products', component: ProductList },
  { path: 'products/add', component: ProductForm },
  { path: 'products/edit/:id', component: ProductForm },

  { path: '**', redirectTo: 'categories' }
];