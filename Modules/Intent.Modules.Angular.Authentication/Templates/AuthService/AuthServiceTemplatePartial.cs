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

namespace Intent.Modules.Angular.Authentication.Templates.AuthService
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class AuthServiceTemplate : TypeScriptTemplateBase<object>
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Authentication.AuthService";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
        public AuthServiceTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
        }

        private AuthenticationMode AuthMode => this.GetAuthenticationMode();

        public override bool CanRunTemplate() => base.CanRunTemplate() && AuthMode != AuthenticationMode.None;

        /// <summary>
        /// The service whose Refresh operation renews the session (JWT): its class name, its import path from this file,
        /// and the name of the method generated for Refresh. The IdentityApi Proxy's, else (the Proxy deleted) the service
        /// Intent.Angular.HttpClients generates for Intent.AspNetCore.IdentityService when a Page calls its Refresh
        /// operation. Null when there is neither; the session then can't be renewed (AuthPageDefaultContentExtension warns).
        /// </summary>
        private (string ClassName, string ImportPath, string RefreshMethod)? IdentityApiService()
        {
            var identityApi = IdentityApi.Find(ExecutionContext);
            var template = identityApi?.GetTemplate(ExecutionContext);
            var refresh = identityApi?.GetMethodName(IdentityApi.Refresh);
            if (template is not null && refresh is not null)
            {
                return (template.ClassName, this.GetRelativePath(template), refresh);
            }

            if (AuthMode != AuthenticationMode.Jwt || identityApi is not null)
            {
                return null;
            }

            var backend = ExecutionContext.FindTemplateInstances(HttpServiceProxyTemplate.TemplateId)
                .OfType<HttpServiceProxyTemplate>()
                .Select(t => (Template: t, Refresh: t.Model.Endpoints.FirstOrDefault(endpoint =>
                    endpoint.InternalElement.Name == "Refresh" && AngularAuthentication.IsIdentityServiceOperation(endpoint.InternalElement))))
                .FirstOrDefault(candidate => candidate.Refresh is not null);
            return backend.Template is null
                ? null
                : (backend.Template.ClassName, this.GetRelativePath(backend.Template), backend.Refresh.InternalElement.Name.ToCamelCase(true));
        }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: $"AuthService",
                fileName: $"auth.service");
        }
    }
}
