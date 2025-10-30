import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from  '../services/auth.service';

export const authgGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const authAuthser = inject(AuthService);
  const loggedIn = authAuthser.isLoggedIn();

  if (loggedIn) {
    return true;
  } else {
    router.navigate(['/login']);
    return false;
  }
};
