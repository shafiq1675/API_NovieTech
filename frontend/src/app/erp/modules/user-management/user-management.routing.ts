import { Routes } from '@angular/router';

export const USER_MANAGEMENT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('../../../shared/components/placeholder/placeholder.component').then(m => m.PlaceholderComponent)
  }
];
