import { Routes } from '@angular/router';

export const POS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/pos-terminal/pos-terminal.component').then(m => m.POSTerminalComponent)
  }
];
