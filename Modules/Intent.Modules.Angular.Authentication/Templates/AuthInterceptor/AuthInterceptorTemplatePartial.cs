using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modules.Angular.Authentication.Api;
using Intent.Modules.Angular.HttpClients.Templates.HttpServiceProxy;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.Templates.AuthInterceptor
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class AuthInterceptorTemplate : TypeScriptTemplateBase<object>
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Authentication.AuthInterceptor";

        private readonly List<string> _authorizedBaseUrlExpressions = [];

        [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
        public AuthInterceptorTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
        }

        public override bool CanRunTemplate() => base.CanRunTemplate() && this.GetAuthenticationMode() != AuthenticationMode.None;

        /// <summary>
        /// A TypeScript expression for an API base URL whose requests carry the bearer token. Fed by
        /// <c>AuthorizedUrlsExtension</c> from Intent.Angular.HttpClients' proxy template metadata.
        /// </summary>
        public void AddAuthorizedBaseUrl(string expression)
        {
            if (!string.IsNullOrWhiteSpace(expression) && !_authorizedBaseUrlExpressions.Contains(expression))
            {
                _authorizedBaseUrlExpressions.Add(expression);
            }
        }

        private IReadOnlyList<string> AuthorizedBaseUrlExpressions => _authorizedBaseUrlExpressions.OrderBy(x => x, StringComparer.Ordinal).ToList();

        /// <summary>
        /// TypeScript expressions for the URLs of the Identity API's calls in Bearer Token (JWT) mode: those of the
        /// IdentityApi Proxy's operations, at its service's base URL, built as Intent.Angular.HttpClients builds them.
        /// They never carry the token or trigger a refresh, even when they share a secured base URL (a Proxy connected to
        /// the backend's operations does): a wrong password's 401 is the answer, not an expired session, and a failed
        /// refresh must not refresh again. An operation with a route parameter has no fixed URL and isn't listed; the
        /// Identity API has none. Pages may also call Intent.AspNetCore.IdentityService's operations directly (with or
        /// without the Proxy), so the anonymous endpoints of any service whose operations carry its Identity Service
        /// Handler stereotype are listed too.
        /// </summary>
        private IReadOnlyList<string> IdentityUrlExpressions
        {
            get
            {
                if (this.GetAuthenticationMode() != AuthenticationMode.Jwt)
                {
                    return [];
                }

                var identityApiTemplate = IdentityApi.Find(ExecutionContext)?.GetTemplate(ExecutionContext);
                var expressions = new List<string>();
                foreach (var template in ExecutionContext.FindTemplateInstances(HttpServiceProxyTemplate.TemplateId).OfType<HttpServiceProxyTemplate>())
                {
                    if (!template.GetMetadata().CustomMetadata.TryGetValue(HttpServiceProxyTemplate.BaseUrlExpressionMetadataKey, out var baseUrl))
                    {
                        continue;
                    }

                    var endpoints = template == identityApiTemplate
                        ? template.Model.Endpoints
                        : template.Model.Endpoints.Where(endpoint => AngularAuthentication.IsIdentityServiceOperation(endpoint.InternalElement)
                                                                     && !endpoint.RequiresAuthorization
                                                                     && !(endpoint.SecuredByDefault && !endpoint.AllowAnonymous));
                    expressions.AddRange(endpoints
                        .Select(endpoint => endpoint.Route ?? string.Empty)
                        .Where(route => !route.Contains('{'))
                        .Select(route => $"`${{{baseUrl}}}{route}`"));
                }

                return expressions.Distinct().ToList();
            }
        }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: $"authInterceptor",
                fileName: $"auth.interceptor");
        }
    }
}
