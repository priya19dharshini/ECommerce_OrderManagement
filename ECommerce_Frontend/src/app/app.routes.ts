import { Routes } from '@angular/router';
import { Home } from './features/home/home';
import { Placeholder } from './shared/components/placeholder/placeholder';

export const routes: Routes = [
  {
    path: '',
    component: Home
  },
  {
    path: 'placeholder',
    component: Placeholder
  },
  {
    path: '**',
    redirectTo: ''
  }
];