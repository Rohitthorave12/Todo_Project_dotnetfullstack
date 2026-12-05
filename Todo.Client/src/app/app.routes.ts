import { Routes } from '@angular/router';
import { authGuard } from './auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'todos', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () => import('./auth.component').then(m => m.AuthComponent),
    data: { register: false }
  },
  {
    path: 'register',
    loadComponent: () => import('./auth.component').then(m => m.AuthComponent),
    data: { register: true }
  },
  {
    path: 'todos',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/todos/todos.component').then(m => m.TodosComponent)
  },
  {
    path: 'users',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/users/users.component').then(m => m.UsersComponent)
  },
  {
    path: 'categories',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/categories/categories.component').then(m => m.CategoriesComponent)
  },
  { path: '**', redirectTo: 'todos' }
];
