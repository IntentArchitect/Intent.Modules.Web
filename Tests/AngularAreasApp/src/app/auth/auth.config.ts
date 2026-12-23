import { LogLevel, PassedInitialConfig } from 'angular-auth-oidc-client';
import { environment } from './../../environments/environment';

/**
 * angular-auth-oidc-client configuration: Authorization Code with PKCE for a public client, renewing tokens with
 * a refresh token. The provider must allow this app's origin (CORS) and its redirect URL.
 */
export const authConfig: PassedInitialConfig = {
  config: {
    authority: environment.auth.authority,
    clientId: environment.auth.clientId,
    scope: environment.auth.scope,
    redirectUrl: environment.auth.redirectUrl || window.location.origin,
    postLogoutRedirectUri: window.location.origin,
    responseType: 'code',
    silentRenew: true,
    useRefreshToken: true,
    renewTimeBeforeTokenExpiresInSeconds: 30,
    secureRoutes: [],
    logLevel: LogLevel.Warn
  }
};
