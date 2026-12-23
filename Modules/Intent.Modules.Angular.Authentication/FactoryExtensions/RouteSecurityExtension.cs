using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Exceptions;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Authentication.Api;
using Intent.Modules.Angular.Authentication.Templates.AuthGuard;
using Intent.Modules.Angular.Authentication.Templates.HasRoleDirective;
using Intent.Modules.Angular.Templates.Component.LayoutRegionHtml;
using Intent.Modules.Angular.Templates.Component.LayoutRegionTypeScript;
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
    /// package; the first Unsecured stops the walk). A guarded route gets <c>canActivate: [authGuard]</c>, and
    /// <c>data: { roles }</c> when its requirements name roles. Unsecured and unspecified Pages are left open. When a
    /// Layout wraps Pages, its own effective security guards its area route and each Page's route checks the rest.
    /// The links to guarded Pages in a Layout's Sider menu get <c>*appHasRole</c>, so they only show to users who can
    /// open them.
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

            SecureMenuEntries(application);

            var routesTemplate = application.FindTemplateInstance<AppRoutesTemplate>(AppRoutesTemplate.TemplateId);
            if (routesTemplate is null)
            {
                return;
            }

            routesTemplate.AddRouteDecorator((page, route) => DecoratePage(routesTemplate, page, route));
            routesTemplate.AddAreaRouteDecorator((area, route) => DecorateArea(routesTemplate, area, route));
        }

        /// <summary>
        /// Gives each Sider link to a guarded Page the <c>*appHasRole</c> its guards amount to, and imports the directive
        /// into the Sider component. Both files are once-off, so this shapes them when they are first generated.
        /// </summary>
        private static void SecureMenuEntries(IApplication application)
        {
            var componentTemplates = application.FindTemplateInstances<LayoutRegionTypeScriptTemplate>(LayoutRegionTypeScriptTemplate.TemplateId).ToList();
            foreach (var html in application.FindTemplateInstances<LayoutRegionHtmlTemplate>(LayoutRegionHtmlTemplate.TemplateId))
            {
                var component = componentTemplates.FirstOrDefault(t => t.Model.Id == html.Model.Id);
                var menuLayout = LayoutRegions.LayoutOf(html.Model);
                var directive = component?.GetTemplate<ITemplate>(HasRoleDirectiveTemplate.TemplateId, new TemplateDiscoveryOptions { TrackDependency = false, ThrowIfNotFound = false });
                if (directive is null || !html.GetMenuPages().Any(page => GetMenuEntryConditions(menuLayout, page).Count > 0))
                {
                    continue;
                }

                html.AddMenuEntryCondition(page => GetMenuEntryConditions(menuLayout, page));
                component.TypescriptFile.OnBuild(_ => component.AddComponentImport("HasRoleDirective", component.GetRelativePath(directive)));
            }
        }

        /// <summary>
        /// What must all pass for <paramref name="menuLayout"/>'s link to <paramref name="page"/> to show: the guards on
        /// the way to the Page. A Layout's own area guard is left out, since only someone who passed it sees its menu. A
        /// requirement without roles (or with only a policy, which the browser can't check) needs a signed-in user, which
        /// any role requirement already implies.
        /// </summary>
        private static IReadOnlyList<string> GetMenuEntryConditions(LayoutModel menuLayout, PageModel page)
        {
            var layout = page.GetWrappingLayout();
            var areaRequirements = layout is null || layout.Id == menuLayout.Id ? [] : layout.InternalElement.GetSecurity().Requirements;
            var requirements = areaRequirements.Concat(GetRouteRequirements(page, layout)).ToList();
            if (requirements.Count == 0)
            {
                return [];
            }

            var roleRequirements = requirements.Where(requirement => requirement.Roles.Any()).ToList();
            if (roleRequirements.Count == 0)
            {
                return ["*appHasRole=\"''\""];
            }

            // *appHasRole takes a single role as a string, and several (any of them) as an array.
            return roleRequirements
                .Select(requirement => requirement.Roles.Count() == 1 ? GetRoleList(requirement)[1..^1] : GetRoleList(requirement))
                .Distinct()
                .Select(roles => $"*appHasRole=\"{roles.Replace("&", "&amp;").Replace("\"", "&quot;")}\"")
                .ToList();
        }

        /// <summary>A requirement's roles as a TypeScript array literal.</summary>
        private static string GetRoleList(UISecurityRequirement requirement) =>
            $"[{string.Join(", ", requirement.Roles.Select(role => $"'{role.Replace("'", "\\'")}'"))}]";

        /// <summary>
        /// What a Page's own route checks: its requirements, less those the area route of the Layout wrapping it checks
        /// before any of its Pages.
        /// </summary>
        private static IReadOnlyList<UISecurityRequirement> GetRouteRequirements(PageModel page, LayoutModel layout)
        {
            var requirements = page.InternalElement.GetSecurity().Requirements;
            if (layout is null)
            {
                return requirements;
            }

            var checkedByArea = layout.InternalElement.GetSecurity().Requirements.Select(requirement => requirement.AppliedTo).ToHashSet();
            return requirements.Where(requirement => !checkedByArea.Contains(requirement.AppliedTo)).ToList();
        }

        private static void DecoratePage(AppRoutesTemplate routesTemplate, PageModel page, TypescriptVariableObject route)
        {
            var security = page.InternalElement.GetSecurity();
            var layout = page.GetWrappingLayout();
            if (layout is not null)
            {
                var areaSecurity = layout.InternalElement.GetSecurity();
                if (areaSecurity.IsSecured && security.IsUnsecured)
                {
                    var unsecuredBy = security.UnsecuredAt == page.InternalElement
                        ? "remove its Unsecured"
                        : $"remove the Unsecured from '{(security.UnsecuredAt as IElement)?.Name ?? (security.UnsecuredAt as IPackage)?.Name}'";
                    throw new ElementException(page.InternalElement,
                        $"Page '{page.Name}' is Unsecured, but the Layout '{layout.Name}' that wraps it is Secured, and its route guards every Page it wraps. Move '{page.Name}' out of the folders '{layout.Name}' wraps, or {unsecuredBy}.");
                }
            }

            var requirements = GetRouteRequirements(page, layout);
            if (requirements.Count == 0)
            {
                return;
            }

            if (GetGuardTemplate(routesTemplate) is { } guardTemplate)
            {
                routesTemplate.AddImportForRoute(page, "authGuard", guardTemplate);
            }

            Guard(route, requirements, $"Page '{page.Name}'");
        }

        private static void DecorateArea(AppRoutesTemplate routesTemplate, AreaModel area, TypescriptVariableObject route)
        {
            var security = area.Layout.InternalElement.GetSecurity();
            if (!security.IsSecured)
            {
                return;
            }

            if (GetGuardTemplate(routesTemplate) is { } guardTemplate)
            {
                routesTemplate.TypescriptFile.AddImport("authGuard", routesTemplate.GetRelativePath(guardTemplate));
            }

            Guard(route, security.Requirements, $"Layout '{area.Layout.Name}'");
        }

        private static ITemplate GetGuardTemplate(AppRoutesTemplate routesTemplate) =>
            routesTemplate.GetTemplate<ITemplate>(AuthGuardTemplate.TemplateId, new TemplateDiscoveryOptions { TrackDependency = false, ThrowIfNotFound = false });

        private static void Guard(TypescriptVariableObject route, IReadOnlyList<UISecurityRequirement> requirements, string guarded)
        {
            route.AddField("canActivate", "[authGuard]");

            // Each Secured stereotype is one requirement (any of its roles), and all of them must be met.
            var roleRequirements = requirements
                .Where(requirement => requirement.Roles.Any())
                .Select(GetRoleList)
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
            foreach (var requirement in requirements.Where(requirement => !string.IsNullOrWhiteSpace(requirement.Policy)))
            {
                Logging.Log.Warning($"{guarded} requires the policy '{requirement.Policy}'. Angular route guards can't evaluate policies, so its route only requires a signed-in user{(roleRequirements.Count > 0 ? " with the modelled roles" : string.Empty)}; the API must enforce the policy.");
            }
        }
    }
}
