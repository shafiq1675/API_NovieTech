import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';
import { RoleGuard } from './core/guards/role.guard';

export const appRoutes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'dashboard',
    canActivate: [AuthGuard],
    loadComponent: () => import('./dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'pos',
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['SalesUser', 'Cashier'] },
    loadChildren: () => import('./pos/pos.routing').then(m => m.POS_ROUTES)
  },
  {
    path: 'erp',
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Administrator', 'Manager', 'HROfficer', 'Accountant', 'InventoryManager'] },
    loadChildren: () => import('./erp/erp.routing').then(m => m.ERP_ROUTES)
  },
  {
    path: 'unauthorized',
    loadComponent: () => import('./auth/unauthorized/unauthorized.component').then(m => m.UnauthorizedComponent)
  },
  {
    path: '**',
    redirectTo: 'dashboard'
  }
];
