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

namespace Intent.Modules.Angular.Authentication.Templates.JwtTokenStore
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class JwtTokenStoreTemplate : TypeScriptTemplateBase<object>
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Authentication.JwtTokenStore";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
        public JwtTokenStoreTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
        }

        public override bool CanRunTemplate() => base.CanRunTemplate() && this.GetAuthenticationMode() == AuthenticationMode.Jwt;

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: $"JwtTokenStore",
                fileName: $"jwt-token-store");
        }
    }
}
