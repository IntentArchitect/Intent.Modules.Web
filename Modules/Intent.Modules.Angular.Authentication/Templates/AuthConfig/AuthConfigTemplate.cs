using System;
using System.Collections.Generic;
using Intent.Modules.Angular.Authentication.Api;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplateStringInterpolation", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.Templates.AuthConfig
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class AuthConfigTemplate
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            return $$"""
                import { LogLevel, PassedInitialConfig } from 'angular-auth-oidc-client';
                import { environment } from '{{this.EnvironmentImportPath()}}';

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

                """;
        }
    }
}
