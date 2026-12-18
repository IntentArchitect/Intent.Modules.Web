using System.Linq;
using Intent.Engine;
using Intent.Modules.Angular.Authentication.Api;
using Intent.Modules.Angular.Authentication.Templates.AuthInterceptor;
using Intent.Modules.Common;
using Intent.Modules.Common.Plugins;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.FactoryExtensions
{
    /// <summary>
    /// Feeds the interceptor the base URLs of the service proxies that call secured endpoints. Intent.Angular.HttpClients
    /// writes <c>requires-authorization</c> and <c>base-url-expression</c> into each proxy template's file metadata;
    /// this module reads them by template id and takes no dependency on HttpClients, so an app can have authentication
    /// and no proxies (Intent.Blazor.Authentication's rule). Without the metadata the list is empty.
    /// </summary>
    [IntentManaged(Mode.Merge)]
    public class AuthorizedUrlsExtension : FactoryExtensionBase
    {
        public override string Id => "Intent.Angular.Authentication.AuthorizedUrlsExtension";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 0;

        private const string HttpServiceProxyTemplateId = "Intent.Angular.HttpClients.HttpServiceProxy";
        private const string RequiresAuthorizationMetadataKey = "requires-authorization";
        private const string BaseUrlExpressionMetadataKey = "base-url-expression";

        [IntentManaged(Mode.Ignore)]
        protected override void OnBeforeTemplateExecution(IApplication application)
        {
            if (application.GetAuthenticationMode() == AuthenticationMode.None)
            {
                return;
            }

            var interceptor = application.FindTemplateInstance<AuthInterceptorTemplate>(AuthInterceptorTemplate.TemplateId);
            if (interceptor is null)
            {
                return;
            }

            foreach (var proxy in application.FindTemplateInstances<ITemplate>(HttpServiceProxyTemplateId))
            {
                var metadata = proxy.GetMetadata()?.CustomMetadata;
                if (metadata is null ||
                    !metadata.TryGetValue(RequiresAuthorizationMetadataKey, out var requiresAuthorization) ||
                    requiresAuthorization != "true" ||
                    !metadata.TryGetValue(BaseUrlExpressionMetadataKey, out var baseUrlExpression))
                {
                    continue;
                }

                interceptor.AddAuthorizedBaseUrl(baseUrlExpression);
            }
        }
    }
}
