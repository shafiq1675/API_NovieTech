import { Routes } from '@angular/router';

export const ERP_ROUTES: Routes = [
  {
    path: 'hrm',
    loadChildren: () => import('./modules/hrm/hrm.routing').then(m => m.HRM_ROUTES)
  },
  {
    path: 'inventory',
    loadChildren: () => import('./modules/inventory/inventory.routing').then(m => m.INVENTORY_ROUTES)
  },
  {
    path: 'sales',
    loadChildren: () => import('./modules/sales/sales.routing').then(m => m.SALES_ROUTES)
  },
  {
    path: 'customer',
    loadChildren: () => import('./modules/customer/customer.routing').then(m => m.CUSTOMER_ROUTES)
  },
  {
    path: 'accounting',
    loadChildren: () => import('./modules/accounting/accounting.routing').then(m => m.ACCOUNTING_ROUTES)
  },
  {
    path: 'user-management',
    loadChildren: () => import('./modules/user-management/user-management.routing').then(m => m.USER_MANAGEMENT_ROUTES)
  }
];
