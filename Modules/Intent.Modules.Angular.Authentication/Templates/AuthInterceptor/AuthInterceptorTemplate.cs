using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Modules.Angular.Authentication.Api;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplateStringInterpolation", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.Templates.AuthInterceptor
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class AuthInterceptorTemplate
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            var urls = AuthorizedBaseUrlExpressions;
            var identityUrls = IdentityUrlExpressions;
            var environmentImport = urls.Count > 0 || identityUrls.Count > 0
                ? $"{Environment.NewLine}import {{ environment }} from '{this.EnvironmentImportPath()}';"
                : string.Empty;
            // An empty array literal is typed never[], which the filter's type predicate rejects, so the filter is only
            // emitted when there are environment values to filter.
            var urlList = urls.Count > 0
                ? $"[{Environment.NewLine}{string.Join("," + Environment.NewLine, urls.Select(url => $"  {url}"))}{Environment.NewLine}].filter((url): url is string => !!url)"
                : $"[{Environment.NewLine}  // No service proxy calls a secured endpoint.{Environment.NewLine}]";
            var identityUrlList = identityUrls.Count > 0
                ? $"[{Environment.NewLine}{string.Join("," + Environment.NewLine, identityUrls.Select(url => $"  {url}"))}{Environment.NewLine}]"
                : "[]";

            // Only with Bearer Token (JWT) can another user sign in while a request is out: OpenID Connect leaves the page.
            var jwt = this.GetAuthenticationMode() == AuthenticationMode.Jwt;
            var rxjsImport = jwt ? "catchError, filter, switchMap, takeUntil, tap, throwError" : "catchError, switchMap, throwError";
            var responseImport = jwt ? ", HttpResponse" : string.Empty;
            var answered = jwt ? $"{Environment.NewLine}  let answered = false;" : string.Empty;
            // Last in the pipe: a cancelled request completes without an error, so no retry or timeout resends it. An answered
            // one is left alone, because a custom sign-in may call startSession from its own request's pipe.
            var cancelOnSignIn = jwt
                ? """
                  ,
                      // Someone has signed in while this was unanswered: drop it, so that nothing sends it again with their
                      // token. An answered one is left alone, as its own pipe may be what signed in.
                      tap(event => { answered ||= event instanceof HttpResponse; }),
                      takeUntil(auth.signedIn$.pipe(filter(() => !answered)))
                  """
                : string.Empty;

            return $$"""
                import { HttpErrorResponse, HttpInterceptorFn, HttpRequest{{responseImport}} } from '@angular/common/http';
                import { inject } from '@angular/core';
                import { Router } from '@angular/router';
                import { {{rxjsImport}} } from 'rxjs';{{environmentImport}}
                import { AuthService } from './auth.service';

                /**
                 * The base URLs whose requests carry the bearer token: those of service proxies that call secured endpoints.
                 * Requests to any other URL (other APIs, the identity provider) are sent without it.
                 */
                const authorizedBaseUrls: string[] = {{urlList}};

                /**
                 * The Identity API's anonymous calls (sign-in, refresh, registration and the like). They never carry the token or
                 * trigger a refresh: a 401 from sign-in is a wrong password, and a failed refresh must not refresh again.
                 */
                const identityUrls: string[] = {{identityUrlList}};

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
                  const router = inject(Router);{{answered}}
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
                    }){{cancelOnSignIn}});
                };

                """;
        }
    }
}
