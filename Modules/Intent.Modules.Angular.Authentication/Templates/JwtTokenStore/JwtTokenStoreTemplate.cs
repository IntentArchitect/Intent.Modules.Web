using System;
using System.Collections.Generic;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplateStringInterpolation", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.Templates.JwtTokenStore
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class JwtTokenStoreTemplate
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            return """
                import { Injectable } from '@angular/core';
                import type { AuthUser } from './auth.service';

                const REFRESH_TOKEN_KEY = 'auth.refreshToken';
                const USER_KEY = 'auth.user';

                /**
                 * Where the JWT mode keeps its tokens. A SPA has no server cookie to hide them in, so:
                 * - the access token lives in memory only, and is gone on reload;
                 * - the refresh token and the user's name and roles live in sessionStorage, which survives a reload and is
                 *   cleared when the tab closes. Any script running in the page (XSS) can read sessionStorage.
                 */
                @Injectable({ providedIn: 'root' })
                export class JwtTokenStore {
                  private token: string | null = null;
                  private expiresAt = 0;

                  /** The access token while it is valid, with a 30 second margin, else null. */
                  get accessToken(): string | null {
                    return this.token && Date.now() < this.expiresAt - 30_000 ? this.token : null;
                  }

                  get refreshToken(): string | null {
                    return sessionStorage.getItem(REFRESH_TOKEN_KEY);
                  }

                  get user(): AuthUser | null {
                    const json = sessionStorage.getItem(USER_KEY);
                    try {
                      return json ? JSON.parse(json) as AuthUser : null;
                    } catch {
                      return null;
                    }
                  }

                  store(accessToken: string, refreshToken: string, expiresInSeconds: number, user: AuthUser): void {
                    this.token = accessToken;
                    this.expiresAt = Date.now() + expiresInSeconds * 1000;
                    sessionStorage.setItem(REFRESH_TOKEN_KEY, refreshToken);
                    sessionStorage.setItem(USER_KEY, JSON.stringify(user));
                  }

                  clear(): void {
                    this.token = null;
                    this.expiresAt = 0;
                    sessionStorage.removeItem(REFRESH_TOKEN_KEY);
                    sessionStorage.removeItem(USER_KEY);
                  }
                }

                """;
        }
    }
}
