using Intent.Engine;
using Intent.Modules.Angular.Authentication.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Plugins;
using Intent.Modules.Common.TypeScript.Events;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.FactoryExtensions
{
    /// <summary>
    /// Adds <c>environment.auth</c>. Its value is written once, like every environment entry: the developer fills in
    /// the real URLs and client id, and later runs keep them.
    /// </summary>
    [IntentManaged(Mode.Merge)]
    public class AuthEnvironmentExtension : FactoryExtensionBase
    {
        public override string Id => "Intent.Angular.Authentication.AuthEnvironmentExtension";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 0;

        [IntentManaged(Mode.Ignore)]
        protected override void OnAfterTemplateRegistrations(IApplication application)
        {
            switch (application.GetAuthenticationMode())
            {
                case AuthenticationMode.Jwt:
                    application.EventDispatcher.Publish(new EnvironmentRegistrationRequestEvent
                    {
                        EnvironmentName = "auth",
                        TypeName = "AuthEnvironmentConfig",
                        Comment = "sign-in against an ASP.NET Core Identity API (MapIdentityApi)",
                        Kind = EnvironmentTypeKind.Interface,
                        Fields =
                        [
                            new EnvironmentFieldDescriptor { Name = "apiBaseUrl", Type = "string", IsOptional = false }
                        ],
                        DefaultValue = @"{
    apiBaseUrl: 'https://localhost:5001/'
  }"
                    });
                    break;
                case AuthenticationMode.Oidc:
                    application.EventDispatcher.Publish(new EnvironmentRegistrationRequestEvent
                    {
                        EnvironmentName = "auth",
                        TypeName = "AuthEnvironmentConfig",
                        Comment = "sign-in at an OpenID Connect provider (Authorization Code with PKCE)",
                        Kind = EnvironmentTypeKind.Interface,
                        Fields =
                        [
                            new EnvironmentFieldDescriptor { Name = "authority", Type = "string", IsOptional = false },
                            new EnvironmentFieldDescriptor { Name = "clientId", Type = "string", IsOptional = false },
                            new EnvironmentFieldDescriptor { Name = "scope", Type = "string", IsOptional = false },
                            new EnvironmentFieldDescriptor { Name = "redirectUrl", Type = "string", IsOptional = true }
                        ],
                        DefaultValue = @"{
    authority: 'https://localhost:5001',
    clientId: 'angular-client',
    scope: 'openid profile email offline_access'
  }"
                    });
                    break;
            }
        }
    }
}
