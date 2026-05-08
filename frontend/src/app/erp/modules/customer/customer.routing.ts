import { Routes } from '@angular/router';

export const CUSTOMER_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('../../../shared/components/placeholder/placeholder.component').then(m => m.PlaceholderComponent)
  }
];
