import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

  // Auth (public)
  {
    path: 'auth',
    loadComponent: () => import('./features/auth/login').then(m => m.LoginComponent)
  },

  // Protected routes wrapped in shell layout
  {
    path: '',
    loadComponent: () => import('./layout/shell').then(m => m.ShellComponent),
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () => import('./features/dashboard').then(m => m.DashboardComponent)
      },
      {
        path: 'products',
        loadComponent: () => import('./features/products/product-list').then(m => m.ProductList)
      },
      {
        path: 'categories',
        loadComponent: () => import('./features/categories/category-list').then(m => m.CategoryList)
      },
      {
        path: 'suppliers',
        loadComponent: () => import('./features/suppliers/supplier-list').then(m => m.SupplierList)
      },
      {
        path: 'inventory',
        loadComponent: () => import('./features/inventory/inventory-list').then(m => m.InventoryList)
      }
    ]
  },

  { path: '**', redirectTo: 'dashboard' }
];
