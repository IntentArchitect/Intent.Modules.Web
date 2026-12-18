using System;
using System.Collections.Generic;
using Intent.Engine;
using Intent.Modules.Angular.Authentication.Api;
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

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: $"AuthService",
                fileName: $"auth.service");
        }
    }
}
