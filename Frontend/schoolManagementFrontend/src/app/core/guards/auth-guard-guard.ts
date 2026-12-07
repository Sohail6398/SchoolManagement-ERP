import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth-service';

/**
 * 1. Global Auth Guard
 * Ensures the user is logged in before letting them view any portal page.
 */
export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isUserLoggedIn()) {

    const userRole = authService.getUserRole();
    if(route.data['roles'] && route.data['roles'].indexOf(userRole)===-1){
      console.warn("Access denied - User role is not authorized");
      router.navigate(['/login']);
      return false
    }
    return true;
  }

  // Redirect to login and save the attempted URL for later redirection
  return router.navigate(['/login']);
};

