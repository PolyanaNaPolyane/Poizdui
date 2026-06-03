import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { AuthService } from './auth.service';

export const rolesGuard: CanActivateFn = (route) => {
  const auth = inject(AuthService);
  const expectedRoles = route.data?.['expectedRoles'] as string[];

  if (!expectedRoles || expectedRoles.length === 0) {
    return true;
  }

  if (auth.hasAnyRole(expectedRoles)) {
    return true;
  }

  auth.redirectBasedOnRole();
  return false;
};