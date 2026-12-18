using System.Collections.Generic;
using Intent.Modules.Angular.Authentication.Templates.AuthConfig;
using Intent.Modules.Angular.Authentication.Templates.AuthGuard;
using Intent.Modules.Angular.Authentication.Templates.AuthInterceptor;
using Intent.Modules.Angular.Authentication.Templates.AuthService;
using Intent.Modules.Angular.Authentication.Templates.HasRoleDirective;
using Intent.Modules.Angular.Authentication.Templates.JwtTokenStore;
using Intent.Modules.Common.Templates;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: DefaultIntentManaged(Mode.Fully, Targets = Targets.Usings)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.TemplateExtensions", Version = "1.0")]

namespace Intent.Modules.Angular.Authentication.Templates
{
    public static class TemplateExtensions
    {
        public static string GetAuthConfigTemplateName(this IIntentTemplate template)
        {
            return template.GetTypeName(AuthConfigTemplate.TemplateId);
        }

        public static string GetAuthGuardTemplateName(this IIntentTemplate template)
        {
            return template.GetTypeName(AuthGuardTemplate.TemplateId);
        }

        public static string GetAuthInterceptorTemplateName(this IIntentTemplate template)
        {
            return template.GetTypeName(AuthInterceptorTemplate.TemplateId);
        }

        public static string GetAuthServiceTemplateName(this IIntentTemplate template)
        {
            return template.GetTypeName(AuthServiceTemplate.TemplateId);
        }

        public static string GetHasRoleDirectiveTemplateName(this IIntentTemplate template)
        {
            return template.GetTypeName(HasRoleDirectiveTemplate.TemplateId);
        }

        public static string GetJwtTokenStoreTemplateName(this IIntentTemplate template)
        {
            return template.GetTypeName(JwtTokenStoreTemplate.TemplateId);
        }

    }
}