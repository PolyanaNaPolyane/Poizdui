import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { AuthService } from './auth.service';

export const passengerGuard: CanActivateFn = () => {
  const auth = inject(AuthService);

  if (!auth.isLoggedIn) {
    return true;
  }

  const role = auth.getUserRole();
  if (role === 'Admin' || role === 'Moderator') {
    auth.redirectBasedOnRole();
    return false;
  }

  return true;
};
