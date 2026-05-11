import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const adminGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const user = authService.getUser();
  const isAdmin = user?.role === 'Admin' || user?.Role === 'Admin';

  if (authService.isLoggedIn() && isAdmin) {
    return true;
  }

  router.navigate(['/']);
  return false;
};
