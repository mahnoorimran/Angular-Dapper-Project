import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../../features/login/service/auth.service';

export const AuthGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isLoggedIn()) {
    const requiredRoles = route.data['roles'] as string[];

    if (requiredRoles && !requiredRoles.includes(authService.getUserRole())) {
      // User is logged in but doesn't have the required role
      router.navigate(['/unauthorized']);
      return false;
    }

    return true; // User is logged in and has the required role
  } else {
    router.navigate(['/login']);
    return false; // Not logged in
  }
};
