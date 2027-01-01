import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, of, Subject, defer } from 'rxjs';
import { catchError, finalize, map, shareReplay, tap } from 'rxjs/operators';
import { IdentityApi } from './../service-proxies/account/identity-api/identity-api';
import { JwtTokenStore } from './jwt-token-store';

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

/** The tokens the Identity API's login and refresh return. */
export interface AuthTokens {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
}

/**
 * The signed-in user's session, for the Authentication chosen on the User Interface package's Security stereotype:
 * Bearer Token (JWT) or Single Sign-On (OpenID Connect). The Intent.Angular.Authentication README describes how each
 * signs in, renews and keeps the session.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly identityApi = inject(IdentityApi);
  private readonly router = inject(Router);
  private readonly tokenStore = inject(JwtTokenStore);
  private refreshing$: Observable<boolean> | null = null;
  private refreshingToken: string | null = null;
  private readonly ready$: Observable<boolean>;

  readonly user = signal<AuthUser | null>(null);
  readonly isAuthenticated = computed(() => this.user() !== null);
  readonly roles = computed(() => this.user()?.roles ?? []);

  private readonly signedIn = new Subject<void>();

  /** Emits on each sign-in (a renewal isn't one). The interceptor then cancels the requests still out. */
  readonly signedIn$ = this.signedIn.asObservable();

  constructor() {
    // Shows the stored user straight away, then restores the session from the refresh token; without one, the
    // stored user is cleared. (The signal starts as null in every mode so that switching modes merges.)
    this.user.set(this.tokenStore.user);
    // Built on first use, for whoever is signed in by then; with an access token there is nothing to restore.
    this.ready$ = defer(() => this.tokenStore.accessToken ? of(true) : this.refreshSession()).pipe(shareReplay(1));
  }

  /** Emits once the session restored on start-up (if any) is known. */
  whenReady(): Observable<boolean> {
    return this.ready$.pipe(map(() => this.isAuthenticated()));
  }

  /** The current access token, or null when there is none (the interceptor then lets a 401 trigger a refresh). */
  getAccessToken(): Observable<string | null> {
    return of(this.tokenStore.accessToken);
  }

  /** Sends the user to the login page, returning to `returnUrl` afterwards. */
  redirectToLogin(returnUrl?: string): void {
    this.router.navigate(['/account/login'], { queryParams: returnUrl ? { returnUrl } : {} });
  }

  /**
   * Signs the user in with the tokens the Identity API's login returned. `email` names the user when the access
   * token isn't a JWT (ASP.NET Core Identity's bearer tokens are opaque).
   */
  startSession(tokens: AuthTokens, email: string | null): void {
    this.applyTokens(tokens, email);
    // After the tokens, so that nothing reacting to a cancelled request still gets the old ones.
    this.signedIn.next();
  }

  /**
   * Exchanges the refresh token for new tokens. Concurrent callers share one request. When there is no refresh
   * token, or the exchange fails, the user is signed out.
   */
  refreshSession(): Observable<boolean> {
    const refreshToken = this.tokenStore.refreshToken;
    if (!refreshToken) {
      this.clearSession();
      return of(false);
    }
    if (!this.refreshing$ || this.refreshingToken !== refreshToken) {
      this.refreshingToken = refreshToken;
      this.refreshing$ = this.identityApi.refresh({ refreshToken }).pipe(
        tap(tokens => {
          // Signed out, or signed in again, while the request was out: the answer no longer applies.
          if (this.tokenStore.refreshToken === refreshToken) {
            this.applyTokens(tokens, this.user()?.email ?? null);
          }
        }),
        map(() => this.isAuthenticated()),
        catchError(() => {
          if (this.tokenStore.refreshToken === refreshToken) {
            this.clearSession();
          }
          return of(this.isAuthenticated());
        }),
        finalize(() => {
          if (this.refreshingToken === refreshToken) {
            this.refreshing$ = null;
          }
        }),
        shareReplay(1));
    }
    return this.refreshing$;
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
    this.clearSession();
    this.router.navigateByUrl('/');
  }

  private applyTokens(tokens: AuthTokens, email: string | null): void {
    const claims = decodeJwt(tokens.accessToken);
    const user: AuthUser = {
      name: readString(claims, 'name', 'unique_name', 'preferred_username', 'email') ?? email ?? 'User',
      email: readString(claims, 'email') ?? email,
      roles: readRoles(claims)
    };
    this.tokenStore.store(tokens.accessToken, tokens.refreshToken, tokens.expiresIn, user);
    this.user.set(user);
  }

  private clearSession(): void {
    this.tokenStore.clear();
    this.user.set(null);
  }
}