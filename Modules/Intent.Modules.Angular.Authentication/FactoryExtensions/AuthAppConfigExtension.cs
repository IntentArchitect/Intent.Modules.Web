using Intent.Engine;
using Intent.Modules.Angular.Authentication.Api;
using Intent.Modules.Angular.Authentication.Templates.AuthConfig;
using Intent.Modules.Angular.Authentication.Templates.AuthInterceptor;
using Intent.Modules.Angular.Settings;
using Intent.Modules.Common;
using Intent.Modules.Common.Plugins;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.FactoryExtensions
{
    /// <summary>
    /// Wires authentication into <c>app.config.ts</c> through Intent.Angular's extension points: the interceptor goes
    /// into <c>provideHttpClient(withInterceptors([...]))</c>, and OpenID Connect adds <c>provideAuth(authConfig)</c>
    /// and the <c>angular-auth-oidc-client</c> package for the app's Angular version.
    /// </summary>
    [IntentManaged(Mode.Merge)]
    public class AuthAppConfigExtension : FactoryExtensionBase
    {
        public override string Id => "Intent.Angular.Authentication.AuthAppConfigExtension";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 0;

        [IntentManaged(Mode.Ignore)]
        protected override void OnAfterTemplateRegistrations(IApplication application)
        {
            var mode = application.GetAuthenticationMode();
            if (mode == AuthenticationMode.None)
            {
                return;
            }

            application.EventDispatcher.Publish(HttpClientFeatureRequestEvent.ForInterceptor(
                "authInterceptor",
                AngularImport.FromTemplate("authInterceptor", AuthInterceptorTemplate.TemplateId)));

            if (mode != AuthenticationMode.Oidc)
            {
                return;
            }

            application.EventDispatcher.Publish(new ProviderRequestEvent(
                "provideAuth(authConfig)",
                [
                    AngularImport.FromModule("provideAuth", "angular-auth-oidc-client"),
                    AngularImport.FromTemplate("authConfig", AuthConfigTemplate.TemplateId)
                ]));

            // angular-auth-oidc-client's major version follows Angular's.
            var version = application.Settings.GetAngularSettings().AngularVersion().AsEnum() switch
            {
                AngularSettings.AngularVersionOptionsEnum._19 => "^19.0.0",
                AngularSettings.AngularVersionOptionsEnum._20 => "^20.0.0",
                _ => "^21.0.0"
            };
            application.EventDispatcher.Publish(new NpmPackageDependency("angular-auth-oidc-client", version));
        }
    }
}
