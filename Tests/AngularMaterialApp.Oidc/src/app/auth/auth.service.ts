import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { OidcSecurityService } from 'angular-auth-oidc-client';
import { Observable, catchError, map, of, shareReplay, tap } from 'rxjs';

export interface AuthUser {
  name: string;
  email: string | null;
  roles: string[];
}

const ROLE_CLAIMS = ['role', 'roles', 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

/** The payload of a JWT, or null when the token is not a JWT (ASP.NET Core Identity's bearer tokens are opaque). */
export function decodeJwt(token: string | null | undefined): Record<string, unknown> | null {
  const parts = token?.split('.') ?? [];
  if (parts.length !== 3) {
    return null;
  }
  try {
    const base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/');
    const padded = base64.padEnd(base64.length + (4 - (base64.length % 4)) % 4, '=');
    const json = decodeURIComponent(atob(padded).split('').map(c => '%' + c.charCodeAt(0).toString(16).padStart(2, '0')).join(''));
    return JSON.parse(json) as Record<string, unknown>;
  } catch {
    return null;
  }
}

export function readRoles(...claimSets: (Record<string, unknown> | null | undefined)[]): string[] {
  const roles = new Set<string>();
  for (const claims of claimSets) {
    for (const key of ROLE_CLAIMS) {
      const value = claims?.[key];
      (Array.isArray(value) ? value : value ? [value] : []).forEach(role => roles.add(String(role)));
    }
  }
  return [...roles];
}

function readString(claims: Record<string, unknown> | null | undefined, ...keys: string[]): string | null {
  for (const key of keys) {
    const value = claims?.[key];
    if (typeof value === 'string' && value) {
      return value;
    }
  }
  return null;
}

const RETURN_URL_KEY = 'auth.returnUrl';

/**
 * Signs users in at an OpenID Connect provider with the Authorization Code flow and PKCE (angular-auth-oidc-client,
 * configured in auth.config.ts from environment.auth). The provider returns to the app root, which then navigates
 * back to the page the user started from. Roles come from the user info and, when it is a JWT, the access token.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly oidc = inject(OidcSecurityService);
  private readonly router = inject(Router);
  private readonly ready$: Observable<boolean>;

  readonly user = signal<AuthUser | null>(null);
  readonly isAuthenticated = computed(() => this.user() !== null);
  readonly roles = computed(() => this.user()?.roles ?? []);

  constructor() {
    this.ready$ = this.oidc.checkAuth().pipe(
      tap(result => {
        this.user.set(result.isAuthenticated ? this.toUser(result.userData, result.accessToken) : null);
        const returnUrl = sessionStorage.getItem(RETURN_URL_KEY);
        if (result.isAuthenticated && returnUrl) {
          sessionStorage.removeItem(RETURN_URL_KEY);
          this.router.navigateByUrl(returnUrl);
        }
      }),
      map(result => result.isAuthenticated),
      catchError(() => of(false)),
      shareReplay(1));
    this.ready$.subscribe();
  }

  /** Emits once the provider's response (or the stored session) has been checked. */
  whenReady(): Observable<boolean> {
    return this.ready$.pipe(map(() => this.isAuthenticated()));
  }

  getAccessToken(): Observable<string | null> {
    return this.oidc.getAccessToken().pipe(map(token => token || null));
  }

  /** Redirects to the provider's sign-in page, returning to `returnUrl` afterwards. */
  login(returnUrl?: string): void {
    sessionStorage.setItem(RETURN_URL_KEY, returnUrl || '/');
    this.oidc.authorize();
  }

  /** Renews the session (refresh token or silent renew). Emits false when the provider wants the user to sign in again. */
  refresh(): Observable<boolean> {
    return this.oidc.forceRefreshSession().pipe(
      map(result => {
        this.user.set(result.isAuthenticated ? this.toUser(result.userData, result.accessToken) : null);
        return result.isAuthenticated;
      }),
      catchError(() => of(false)));
  }

  /** True when the user is signed in and has any of `roles`, or any role is enough when none are given. */
  hasRole(...roles: string[]): boolean {
    if (!this.isAuthenticated()) {
      return false;
    }
    const mine = this.roles();
    return roles.length === 0 || roles.some(role => mine.includes(role));
  }

  logout(): void {
    this.user.set(null);
    this.oidc.logoff().subscribe();
  }

  private toUser(userData: Record<string, unknown> | null | undefined, accessToken: string | null | undefined): AuthUser {
    const tokenClaims = decodeJwt(accessToken);
    return {
      name: readString(userData, 'name', 'preferred_username', 'email') ?? readString(tokenClaims, 'name', 'preferred_username', 'sub') ?? 'User',
      email: readString(userData, 'email') ?? readString(tokenClaims, 'email'),
      roles: readRoles(userData, tokenClaims)
    };
  }
}
