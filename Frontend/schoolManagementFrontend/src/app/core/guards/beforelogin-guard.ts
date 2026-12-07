import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth-service';

export const beforeloginGuard: CanActivateFn = (route, state) => {
  const authService: AuthService = inject(AuthService);
  const router = inject(Router)
  if(!authService.isUserLoggedIn()) {
    return true;
  }
  router.navigate(['/dashboard']);
  return false;
};
