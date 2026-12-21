using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Authentication.Api;
using Intent.Modules.Angular.Authentication.Templates.AuthService;
using Intent.Modules.Angular.HttpClients.Templates.HttpServiceProxy;
using Intent.Modules.Angular.Templates.Component.ComponentHtml;
using Intent.Modules.Angular.Templates.Component.ComponentStyle;
using Intent.Modules.Angular.Templates.Component.ComponentTypeScript;
using Intent.Modules.Angular.Templates.Component.LayoutRegionHtml;
using Intent.Modules.Angular.Templates.Component.LayoutRegionTypeScript;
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
    /// Seeds the account Pages the Security stereotype created, and the Profile region's user menu:
    /// <list type="bullet">
    /// <item>HTML and styles are once-off (Intent.Angular's templates never overwrite them), so they are written when
    /// the page is first generated and then belong to the developer.</item>
    /// <item>The code-behind members are generated on every run, and each method carries <c>@IntentIgnoreBody()</c>,
    /// so an edited body is kept.</item>
    /// </list>
    /// The markup uses Angular Material when Intent.Angular.Components.Material is installed, and plain HTML otherwise.
    /// It runs after Intent.Angular's and Material's sample content (Order 2000), which it replaces for these files.
    /// </summary>
    [IntentManaged(Mode.Merge)]
    public class AuthPageDefaultContentExtension : FactoryExtensionBase
    {
        public override string Id => "Intent.Angular.Authentication.AuthPageDefaultContentExtension";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 2000;

        private const string MaterialModuleId = "Intent.Angular.Components.Material";

        /// <summary>Looked up without tracking a dependency, which would import the template's class name as well.</summary>
        private static readonly TemplateDiscoveryOptions NoTracking = new() { TrackDependency = false, ThrowIfNotFound = false };

        /// <summary>
        /// The TypeScript builder indents a multi-line statement's first line only, so the others are indented here to
        /// sit under it.
        /// </summary>
        private static string IndentContinuation(string text, string indent)
        {
            var lines = text.Replace("\r\n", "\n").Split('\n');
            return string.Join(Environment.NewLine, lines.Select((line, i) => i == 0 || line.Length == 0 ? line : indent + line));
        }

        [IntentManaged(Mode.Ignore)]
        protected override void OnAfterTemplateRegistrations(IApplication application)
        {
            var mode = application.GetAuthenticationMode();
            if (mode == AuthenticationMode.None)
            {
                return;
            }

            var material = application.InstalledModules.Any(m => m.ModuleId == MaterialModuleId);
            var pages = application.GetAccountPages();
            string RouteOf(string pageId) => pages.TryGetValue(pageId, out var p) ? "/" + p.GetAngularRoute().TrimStart('/') : null;

            var htmlTemplates = application.FindTemplateInstances<ComponentHtmlTemplate>(ComponentHtmlTemplate.TemplateId).ToList();
            var styleTemplates = application.FindTemplateInstances<ComponentStyleTemplate>(ComponentStyleTemplate.TemplateId).ToList();
            var tsTemplates = application.FindTemplateInstances<ComponentTypeScriptTemplate>(ComponentTypeScriptTemplate.TemplateId).ToList();
            var identityApi = IdentityApi.Find(application);
            var identityApiTemplate = identityApi?.GetTemplate(application);
            var identityApiNames = identityApi?.GetNames(application) ?? IdentityApi.DefaultNames;
            var proxyTemplates = application.FindTemplateInstances(HttpServiceProxyTemplate.TemplateId).OfType<HttpServiceProxyTemplate>().ToList();
            var backendRefresh = proxyTemplates.Any(t => t.Model.Endpoints.Any(endpoint =>
                endpoint.InternalElement.Name == "Refresh" && AngularAuthentication.IsIdentityServiceOperation(endpoint.InternalElement)));
            if (mode == AuthenticationMode.Jwt && identityApiTemplate is null && !backendRefresh)
            {
                Logging.Log.Warning("Intent.Angular.Authentication: the IdentityApi Proxy that Bearer Token (JWT) models in the Account folder is missing, so AuthService can't renew the session: a signed-in user is signed out when the access token expires and on every page reload. Restore the Proxy (Intent.Angular.Authentication finds it by its angular-auth-proxy-id metadata), or, when your backend is Intent.AspNetCore.IdentityService, add a Call Service Operation to its Refresh operation (for example from the Login Page) so AuthService renews through its generated service.");
            }

            WarnWhenRedirectTargetsAreMissing(application, mode);

            foreach (var (pageId, page) in pages)
            {
                var (pageNames, pageClientTemplate) = identityApiTemplate is null
                    ? BackendIdentityClient(page, proxyTemplates) ?? (identityApiNames, null)
                    : (identityApiNames, (ITemplate)identityApiTemplate);
                var content = AccountPageContent.For(pageId, mode, RouteOf, pageNames);
                if (content is null)
                {
                    continue;
                }

                htmlTemplates.FirstOrDefault(t => t.Model.Id == page.Id)?.SetContent(content.Html(material));
                styleTemplates.FirstOrDefault(t => t.Model.Id == page.Id)?.SetContent(AccountPageContent.Style);

                var tsTemplate = tsTemplates.FirstOrDefault(t => t.Model.Id == page.Id);
                if (tsTemplate is not null)
                {
                    ConfigureCodeBehind(tsTemplate, content, material, pageNames, pageClientTemplate);
                }
            }

            WarnWhenUserMenuHasNowhereToRender(application);
            SeedProfileMenus(application, mode, material, RouteOf(AngularAuthentication.JwtRegisterPageId));
        }

        /// <summary>
        /// Without the IdentityApi Proxy, an account Page that calls Intent.AspNetCore.IdentityService's operation
        /// directly is seeded and typed against the service Intent.Angular.HttpClients generates for that backend Service.
        /// Its methods have the names the Proxy's would (both are named after the same operations), so the seeded bodies
        /// work unchanged. Null when the Page calls no such operation, or its service isn't generated.
        /// </summary>
        private static (IdentityApiNames Names, ITemplate Template)? BackendIdentityClient(PageModel page, IReadOnlyList<HttpServiceProxyTemplate> proxyTemplates)
        {
            var operationIds = page.GetCalledOperations()
                .Where(AngularAuthentication.IsIdentityServiceOperation)
                .Select(operation => operation.Id)
                .ToHashSet();
            if (operationIds.Count == 0)
            {
                return null;
            }

            var template = proxyTemplates.FirstOrDefault(t => t.Model.Endpoints.Any(endpoint => operationIds.Contains(endpoint.InternalElement.Id)));
            return template is null ? null : (new IdentityApiNames(template.ClassName, IdentityApi.DefaultNames.MethodOf), template);
        }

        /// <summary>
        /// The guard and AuthService redirect to the Login and AccessDenied Pages. When a developer deletes them, say where
        /// users end up instead of letting the redirect silently target a route no Page has.
        /// </summary>
        private static void WarnWhenRedirectTargetsAreMissing(IApplication application, AuthenticationMode mode)
        {
            if (mode == AuthenticationMode.Jwt && application.FindLoginPage() is null)
            {
                Logging.Log.Warning("Intent.Angular.Authentication: no Page signs users in, so the guard sends signed-out users to /account/login, which no Page has. Keep the Login Page the Security stereotype created, or add a Call Service Operation from your own sign-in Page (or one of its Component Operations) to the IdentityApi Proxy's Login operation.");
            }

            if (application.FindAccessDeniedPage() is null)
            {
                Logging.Log.Warning("Intent.Angular.Authentication: there is no AccessDenied Page, so the guard returns users without a required role to the application's root. Keep the AccessDenied Page the Security stereotype created, or model your own Page at /account/access-denied.");
            }
        }

        /// <summary>
        /// The user menu is seeded into a Layout's Profile region, which Intent.Angular renders inside the Header
        /// region. Without a Layout that has both, signing in works but nothing on screen offers it, so say how to fix it.
        /// </summary>
        private static void WarnWhenUserMenuHasNowhereToRender(IApplication application)
        {
            var layouts = application.MetadataManager.UserInterface(application).GetLayoutModels().ToList();
            if (layouts.Any(layout => LayoutRegions.Of(layout, LayoutRegions.Profile) is not null && LayoutRegions.Of(layout, LayoutRegions.Header) is not null))
            {
                return;
            }

            var target = layouts.Count == 1 ? $"the '{layouts[0].Name}' Layout" : "the application's main Layout";
            var missing = layouts.Count == 1
                ? string.Join(" and ", new[] { LayoutRegions.Header, LayoutRegions.Profile }.Where(name => LayoutRegions.Of(layouts[0], name) is null))
                : $"{LayoutRegions.Header} and {LayoutRegions.Profile}";
            Logging.Log.Warning(layouts.Count == 0
                ? "Intent.Angular.Authentication: the sign-in / sign-out menu has nowhere to render. Add a Layout with Header and Profile Regions in the User Interface designer."
                : $"Intent.Angular.Authentication: the sign-in / sign-out menu has nowhere to render. Add {missing} Region{(missing.Contains(" and ") ? "s" : string.Empty)} to {target} in the User Interface designer (the Profile region renders inside the Header). A Layout whose HTML was already generated doesn't place new region components by itself: the angular-app-menu skill wires them in.");
        }

        /// <summary>The template that generates AuthService, whether or not the Identity API is modelled.</summary>
        private static ITemplate GetAuthServiceTemplate(IIntentTemplate template) =>
            template.GetTemplate<ITemplate>(AuthServiceTemplate.TemplateId, NoTracking);

        private static void ConfigureCodeBehind(ComponentTypeScriptTemplate template, AccountPageContent content, bool material, IdentityApiNames identityApiNames, ITemplate identityApiTemplate)
        {
            foreach (var (name, moduleSpecifier) in content.ComponentImports(material))
            {
                template.AddComponentImport(name, moduleSpecifier);
            }

            if (content.Members.Count == 0)
            {
                return;
            }

            template.TypescriptFile.AfterBuild(file =>
            {
                var @class = file.Classes.First();
                if (content.UsesAuthService && GetAuthServiceTemplate(template) is { } authService)
                {
                    file.AddImport("AuthService", template.GetRelativePath(authService));
                }

                if (content.UsesIdentityApi && identityApiTemplate is not null)
                {
                    file.AddImport(identityApiNames.ClassName, template.GetRelativePath(identityApiTemplate));
                }

                foreach (var (name, moduleSpecifier) in content.CodeImports)
                {
                    file.AddImport(name, moduleSpecifier);
                }

                foreach (var member in content.Members)
                {
                    // A method the model already declares (every new Page gets an ngOnInit operation) takes the
                    // seeded body, handed over to the developer like any other seeded method.
                    var existingMethod = member.IsMethod ? @class.Methods.FirstOrDefault(m => m.Name == member.Name) : null;
                    if (existingMethod is not null)
                    {
                        existingMethod.Decorators.RemoveAll(d => d.Name is "IntentMerge" or "@IntentMerge" or "IntentIgnoreBody");
                        existingMethod.AddDecorator("IntentIgnoreBody");
                        existingMethod.Statements.Clear();
                        existingMethod.AddStatement(IndentContinuation(member.Body, "    "));
                        continue;
                    }

                    if (@class.Fields.Any(f => f.Name == member.Name) || @class.Methods.Any(m => m.Name == member.Name))
                    {
                        continue;
                    }

                    if (member.IsMethod)
                    {
                        @class.AddMethod(member.Name, "void", method =>
                        {
                            method.AddDecorator("IntentIgnoreBody");
                            method.AddStatement(IndentContinuation(member.Body, "    "));
                        });
                    }
                    else
                    {
                        @class.AddField(member.Name, member.Type, field =>
                        {
                            if (member.IsPrivateReadOnly)
                            {
                                field.PrivateReadOnly();
                            }

                            field.WithValue(IndentContinuation(member.Body, "  "));
                        });
                    }
                }
            }, 2000);
        }

        /// <summary>
        /// The user menu in each Layout's Profile region: the user's name with Sign out, or Sign in (and Register in JWT
        /// mode). Once-off, like the region's other files.
        /// </summary>
        private static void SeedProfileMenus(IApplication application, AuthenticationMode mode, bool material, string registerRoute)
        {
            var regionHtml = application.FindTemplateInstances<LayoutRegionHtmlTemplate>(LayoutRegionHtmlTemplate.TemplateId)
                .Where(t => string.Equals(t.Model.Name, LayoutRegions.Profile, StringComparison.OrdinalIgnoreCase))
                .ToList();
            var regionTs = application.FindTemplateInstances<LayoutRegionTypeScriptTemplate>(LayoutRegionTypeScriptTemplate.TemplateId)
                .Where(t => string.Equals(t.Model.Name, LayoutRegions.Profile, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var showRegister = mode == AuthenticationMode.Jwt && registerRoute is not null;
            foreach (var html in regionHtml)
            {
                html.SetContent(ProfileMenuContent.Html(material, showRegister ? registerRoute : null));
            }

            foreach (var ts in regionTs)
            {
                foreach (var (name, moduleSpecifier) in ProfileMenuContent.ComponentImports(material, showRegister))
                {
                    ts.AddComponentImport(name, moduleSpecifier);
                }

                ts.TypescriptFile.AfterBuild(file =>
                {
                    var @class = file.Classes.First();
                    if (GetAuthServiceTemplate(ts) is { } authService)
                    {
                        file.AddImport("AuthService", ts.GetRelativePath(authService));
                    }

                    file.AddImport("inject", "@angular/core");
                    file.AddImport("Router", "@angular/router");
                    @class.AddField("auth", "AuthService", field => field.WithValue("inject(AuthService)"));
                    @class.AddField("router", "Router", field =>
                    {
                        field.PrivateReadOnly();
                        field.WithValue("inject(Router)");
                    });
                    @class.AddMethod("login", "void", method => method.AddStatement("this.auth.redirectToLogin(this.router.url);"));
                    @class.AddMethod("logout", "void", method => method.AddStatement("this.auth.logout();"));
                }, 2000);
            }
        }
    }

}
