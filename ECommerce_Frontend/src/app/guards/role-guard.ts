
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { TokenService } from '../services/token.service';

export const roleGuard: CanActivateFn = (route) => {
  const tokenService = inject(TokenService);
  const router = inject(Router);

  const requiredRole = route.data['role'];
  const userRole = tokenService.getRole();

  if (userRole === requiredRole) {
    return true;
  }

  if (userRole === 'Customer') {
    return router.createUrlTree(['/products']);
  }

  return router.createUrlTree(['/login']);
};
