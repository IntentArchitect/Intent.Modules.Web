import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { AuthService } from './auth.service';

/**
 * The roles a route requires, from its data.roles: string[] is one requirement (any of the roles), and
 * string[][] is several requirements that must all be met. Generated from the Page's Secured stereotypes.
 */
function requirementsOf(roles: unknown): string[][] {
  if (!Array.isArray(roles) || roles.length === 0) {
    return [];
  }
  return Array.isArray(roles[0]) ? (roles as string[][]) : [roles as string[]];
}

/**
 * Guards a Secured Page: a signed-out user is sent to sign in, returning to the page afterwards, and a signed-in
 * user without a required role is sent to the access denied page.
 */
export const authGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  return auth.whenReady().pipe(map(isAuthenticated => {
    if (!isAuthenticated) {
      // The provider's sign-in page returns to the app, which then navigates back to state.url.
      auth.redirectToLogin(state.url);
      return false;
    }
    const unmet = requirementsOf(route.data?.['roles']).some(anyOf => !auth.hasRole(...anyOf));
    return unmet ? router.createUrlTree(['/account/access-denied']) : true;
  }));
};