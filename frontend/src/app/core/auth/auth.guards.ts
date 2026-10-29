import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

/** Pages under /app need a signed-in user; others are sent to /login and come back afterwards. */
export const authGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  return auth.isAuthenticated()
    ? true
    : inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
};

/** The login page is only for signed-out users. */
export const guestGuard: CanActivateFn = () =>
  inject(AuthService).isAuthenticated() ? inject(Router).createUrlTree(['/app/dashboard']) : true;

/**
 * Route data: { permissions: ['Villagers.View'] }. The user needs at least one of them.
 * The API checks the same permissions on every request; this guard only gives a friendly page.
 */
export const permissionGuard: CanActivateFn = (route) => {
  const required = (route.data['permissions'] as string[] | undefined) ?? [];
  return required.length === 0 || inject(AuthService).hasAnyPermission(required)
    ? true
    : inject(Router).createUrlTree(['/app/forbidden']);
};
