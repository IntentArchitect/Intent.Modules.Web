import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, catchError, finalize, map, of, shareReplay } from 'rxjs';
import { environment } from './../../environments/environment';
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

/** ASP.NET Core Identity API (MapIdentityApi) token response. */
interface AccessTokenResponse {
  tokenType?: string;
  accessToken: string;
  expiresIn: number;
  refreshToken: string;
}

/**
 * Signs users in against an ASP.NET Core Identity API (/login, /refresh, /register, ...) at environment.auth.apiBaseUrl.
 * The access token is kept in memory and the refresh token in sessionStorage (see JwtTokenStore), so a reload
 * signs back in with the refresh token. Roles are read from the access token when it is a JWT.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly tokenStore = inject(JwtTokenStore);
  private readonly apiBaseUrl = environment.auth.apiBaseUrl.replace(/\/+$/, '');
  private refresh$: Observable<boolean> | null = null;
  private readonly ready$: Observable<boolean>;

  readonly user = signal<AuthUser | null>(this.tokenStore.user);
  readonly isAuthenticated = computed(() => this.user() !== null);
  readonly roles = computed(() => this.user()?.roles ?? []);

  constructor() {
    // Restores the session from the refresh token; without one, any user left in storage is cleared.
    this.ready$ = this.refresh().pipe(shareReplay(1));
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
  login(returnUrl?: string): void {
    this.router.navigate(['/account/login'], { queryParams: returnUrl ? { returnUrl } : {} });
  }

  signIn(email: string, password: string): Observable<void> {
    return this.http.post<AccessTokenResponse>(`${this.apiBaseUrl}/login`, { email, password })
      .pipe(map(response => this.store(response, email)));
  }

  register(email: string, password: string): Observable<void> {
    return this.http.post<void>(`${this.apiBaseUrl}/register`, { email, password });
  }

  forgotPassword(email: string): Observable<void> {
    return this.http.post<void>(`${this.apiBaseUrl}/forgotPassword`, { email });
  }

  resetPassword(email: string, resetCode: string, newPassword: string): Observable<void> {
    return this.http.post<void>(`${this.apiBaseUrl}/resetPassword`, { email, resetCode, newPassword });
  }

  confirmEmail(userId: string, code: string, changedEmail?: string | null): Observable<void> {
    let params = new HttpParams().set('userId', userId).set('code', code);
    if (changedEmail) {
      params = params.set('changedEmail', changedEmail);
    }
    return this.http.get<void>(`${this.apiBaseUrl}/confirmEmail`, { params });
  }

  resendConfirmationEmail(email: string): Observable<void> {
    return this.http.post<void>(`${this.apiBaseUrl}/resendConfirmationEmail`, { email });
  }

  /**
   * Exchanges the refresh token for new tokens. Concurrent callers share one request. When there is no refresh
   * token, or the exchange fails, the user is signed out.
   */
  refresh(): Observable<boolean> {
    const refreshToken = this.tokenStore.refreshToken;
    if (!refreshToken) {
      this.clear();
      return of(false);
    }
    if (!this.refresh$) {
      this.refresh$ = this.http.post<AccessTokenResponse>(`${this.apiBaseUrl}/refresh`, { refreshToken }).pipe(
        map(response => {
          this.store(response, this.user()?.email ?? null);
          return true;
        }),
        catchError(() => {
          this.clear();
          return of(false);
        }),
        finalize(() => this.refresh$ = null),
        shareReplay(1));
    }
    return this.refresh$;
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
    this.clear();
    this.router.navigateByUrl('/');
  }

  private store(response: AccessTokenResponse, email: string | null): void {
    const claims = decodeJwt(response.accessToken);
    const user: AuthUser = {
      name: readString(claims, 'name', 'unique_name', 'preferred_username', 'email') ?? email ?? 'User',
      email: readString(claims, 'email') ?? email,
      roles: readRoles(claims)
    };
    this.tokenStore.store(response.accessToken, response.refreshToken, response.expiresIn, user);
    this.user.set(user);
  }

  private clear(): void {
    this.tokenStore.clear();
    this.user.set(null);
  }
}
