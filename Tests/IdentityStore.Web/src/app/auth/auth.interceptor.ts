import { HttpErrorResponse, HttpInterceptorFn, HttpRequest, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError, filter, takeUntil, tap } from 'rxjs';
import { environment } from './../../environments/environment';
import { AuthService } from './auth.service';

/**
 * The base URLs whose requests carry the bearer token: those of service proxies that call secured endpoints.
 * Requests to any other URL (other APIs, the identity provider) are sent without it.
 */
const authorizedBaseUrls: string[] = [
  environment.identityStoreApiServiceConfig.services?.identityService?.baseUrl ?? environment.identityStoreApiServiceConfig.baseUrl,
  environment.identityStoreApiServiceConfig.services?.notesService?.baseUrl ?? environment.identityStoreApiServiceConfig.baseUrl
].filter((url): url is string => !!url);

/**
 * The Identity API's anonymous calls (sign-in, refresh, registration and the like). They never carry the token or
 * trigger a refresh: a 401 from sign-in is a wrong password, and a failed refresh must not refresh again.
 */
const identityUrls: string[] = [
  `${environment.identityApiConfig.services?.identityApi?.baseUrl ?? environment.identityApiConfig.baseUrl}confirmEmail`,
  `${environment.identityApiConfig.services?.identityApi?.baseUrl ?? environment.identityApiConfig.baseUrl}forgotPassword`,
  `${environment.identityApiConfig.services?.identityApi?.baseUrl ?? environment.identityApiConfig.baseUrl}login`,
  `${environment.identityApiConfig.services?.identityApi?.baseUrl ?? environment.identityApiConfig.baseUrl}refresh`,
  `${environment.identityApiConfig.services?.identityApi?.baseUrl ?? environment.identityApiConfig.baseUrl}register`,
  `${environment.identityApiConfig.services?.identityApi?.baseUrl ?? environment.identityApiConfig.baseUrl}resendConfirmationEmail`,
  `${environment.identityApiConfig.services?.identityApi?.baseUrl ?? environment.identityApiConfig.baseUrl}resetPassword`,
  `${environment.identityStoreApiServiceConfig.services?.identityService?.baseUrl ?? environment.identityStoreApiServiceConfig.baseUrl}login`
];

function isAuthorized(url: string): boolean {
  return !identityUrls.includes(url.split('?')[0]) && authorizedBaseUrls.some(baseUrl => url.startsWith(baseUrl));
}

function withToken(request: HttpRequest<unknown>, token: string | null): HttpRequest<unknown> {
  return token ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : request;
}

/**
 * Adds the bearer token to requests for the authorized base URLs. On a 401 it renews the session once and retries;
 * when the session can't be renewed it sends the user to sign in.
 */
export const authInterceptor: HttpInterceptorFn = (request, next) => {
  if (!isAuthorized(request.url)) {
    return next(request);
  }

  const auth = inject(AuthService);
  const router = inject(Router);
  let answered = false;
  return auth.getAccessToken().pipe(
    switchMap(token => next(withToken(request, token))),
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse) || error.status !== 401) {
        return throwError(() => error);
      }
      return auth.refreshSession().pipe(
        switchMap(refreshed => {
          if (!refreshed) {
            auth.redirectToLogin(router.url);
            return throwError(() => error);
          }
          return auth.getAccessToken().pipe(switchMap(token => next(withToken(request, token))));
        }));
    }),
    // Someone has signed in while this was unanswered: drop it, so that nothing sends it again with their
    // token. An answered one is left alone, as its own pipe may be what signed in.
    tap(event => { answered ||= event instanceof HttpResponse; }),
    takeUntil(auth.signedIn$.pipe(filter(() => !answered))));
};