using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modules.Angular.Authentication.Api;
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

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: $"authInterceptor",
                fileName: $"auth.interceptor");
        }
    }
}
