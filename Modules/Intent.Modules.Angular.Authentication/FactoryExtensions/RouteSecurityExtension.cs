using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Authentication.Api;
using Intent.Modules.Angular.Authentication.Templates.AuthGuard;
using Intent.Modules.Angular.Templates.Core.AppRoutes;
using Intent.Modules.Common;
using Intent.Modules.Common.Plugins;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;
using Intent.Utils;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.FactoryExtensions
{
    /// <summary>
    /// Guards the route of every Secured Page, using Modelers.UI's effective security (the Page, its folders and its
    /// package; the first Unsecured stops the walk). A Secured Page gets <c>canActivate: [authGuard]</c>, and
    /// <c>data: { roles }</c> when its requirements name roles. Unsecured and unspecified Pages are left open.
    /// </summary>
    [IntentManaged(Mode.Merge)]
    public class RouteSecurityExtension : FactoryExtensionBase
    {
        public override string Id => "Intent.Angular.Authentication.RouteSecurityExtension";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 0;

        [IntentManaged(Mode.Ignore)]
        protected override void OnAfterTemplateRegistrations(IApplication application)
        {
            if (application.GetAuthenticationMode() == AuthenticationMode.None)
            {
                return;
            }

            var routesTemplate = application.FindTemplateInstance<AppRoutesTemplate>(AppRoutesTemplate.TemplateId);
            if (routesTemplate is null)
            {
                return;
            }

            routesTemplate.AddRouteDecorator((page, route) => Decorate(routesTemplate, page, route));
        }

        private static void Decorate(AppRoutesTemplate routesTemplate, PageModel page, TypescriptVariableObject route)
        {
            var security = page.InternalElement.GetSecurity();
            if (!security.IsSecured)
            {
                return;
            }

            if (routesTemplate.GetTemplate<ITemplate>(AuthGuardTemplate.TemplateId, new TemplateDiscoveryOptions { TrackDependency = false, ThrowIfNotFound = false }) is { } guardTemplate)
            {
                routesTemplate.TypescriptFile.AddImport("authGuard", routesTemplate.GetRelativePath(guardTemplate));
            }

            route.AddField("canActivate", "[authGuard]");

            // Each Secured stereotype is one requirement (any of its roles), and all of them must be met.
            var roleRequirements = security.Requirements
                .Where(requirement => requirement.Roles.Any())
                .Select(requirement => $"[{string.Join(", ", requirement.Roles.Select(role => $"'{role.Replace("'", "\\'")}'"))}]")
                .ToList();
            if (roleRequirements.Count == 1)
            {
                route.AddField("data", $"{{ roles: {roleRequirements[0]} }}");
            }
            else if (roleRequirements.Count > 1)
            {
                route.AddField("data", $"{{ roles: [{string.Join(", ", roleRequirements)}] }}");
            }

            // A policy is evaluated by the server only: the browser has no policy definitions to check it against.
            foreach (var requirement in security.Requirements.Where(requirement => !string.IsNullOrWhiteSpace(requirement.Policy)))
            {
                Logging.Log.Warning($"Page '{page.Name}' requires the policy '{requirement.Policy}'. Angular route guards can't evaluate policies, so its route only requires a signed-in user{(roleRequirements.Count > 0 ? " with the modelled roles" : string.Empty)}; the API must enforce the policy.");
            }
        }
    }
}
