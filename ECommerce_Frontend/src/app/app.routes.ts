
import { Routes } from '@angular/router';

import { CategoryList } from './components/categories/category-list/category-list';
import { CategoryForm } from './components/categories/category-form/category-form';

import { ProductList } from './components/products/product-list/product-list';
import { ProductForm } from './components/products/product-form/product-form';
import { ProductDetails } from './components/products/product-details/product-details';

import { Cart } from './components/cart/cart/cart';

import { Checkout } from './components/orders/checkout/checkout';
import { OrderHistory } from './components/orders/order-history/order-history';
import { OrderDetails } from './components/orders/order-details/order-details';

import { Register } from './components/auth/register/register';
import { Login } from './components/auth/login/login';

import { Dashboard } from './components/admin/dashboard/dashboard';
import { AdminOrders } from './components/admin/orders/admin-orders';
import { InventoryComponent } from './components/admin/inventory/inventory';

import { authGuard } from './guards/auth-guard';
import { roleGuard } from './guards/role-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'register', pathMatch: 'full' },

  // Public routes
  { path: 'register', component: Register },
  { path: 'login', component: Login },

  // Protected Category routes
  {
    path: 'categories',
    component: CategoryList,
    canActivate: [authGuard]
  },
  {
    path: 'categories/add',
    component: CategoryForm,
    canActivate: [authGuard]
  },
  {
    path: 'categories/edit/:id',
    component: CategoryForm,
    canActivate: [authGuard]
  },

  // Protected Product routes
  {
    path: 'products',
    component: ProductList,
    canActivate: [authGuard]
  },
  {
    path: 'products/add',
    component: ProductForm,
    canActivate: [authGuard]
  },
  {
    path: 'products/edit/:id',
    component: ProductForm,
    canActivate: [authGuard]
  },
  {
    path: 'products/details/:id',
    component: ProductDetails,
    canActivate: [authGuard]
  },

  // Customer-only Shopping Cart
  {
    path: 'cart',
    component: Cart,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Customer' }
  },

  // Customer-only Checkout
  {
    path: 'checkout',
    component: Checkout,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Customer' }
  },

  // Customer-only Order History
  {
    path: 'orders',
    component: OrderHistory,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Customer' }
  },
  {
    path: 'orders/:id',
    component: OrderDetails,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Customer' }
  },

  // Admin-only Dashboard
  {
    path: 'admin/dashboard',
    component: Dashboard,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' }
  },

  // Admin-only Order Management
  {
    path: 'admin/orders',
    component: AdminOrders,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' }
  },

  // Admin-only Inventory Management
  {
    path: 'admin/inventory',
    component: InventoryComponent,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' }
  },

  // Wildcard route
  { path: '**', redirectTo: 'register' }
];
