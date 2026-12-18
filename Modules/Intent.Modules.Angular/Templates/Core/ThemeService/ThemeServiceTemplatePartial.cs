using System;
using System.Collections.Generic;
using Intent.Engine;
using Intent.Modules.Angular.Settings;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Core.ThemeService
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class ThemeServiceTemplate : TypeScriptTemplateBase<object>
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Core.ThemeService";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
        public ThemeServiceTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
        }

        /// <summary>Generated when the Angular setting Enable Theme Toggle is on.</summary>
        public override bool CanRunTemplate() => base.CanRunTemplate() && ExecutionContext.Settings.GetAngularSettings().EnableThemeToggle();

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: $"ThemeService",
                fileName: $"theme.service");
        }
    }
}