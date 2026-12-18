using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modules.Angular.Settings;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.ProjectItemTemplate.Partial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Core.StylesDotScssFile
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    partial class StylesDotScssFileTemplate : IntentTemplateBase<object>
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Core.StylesDotScssFileTemplate";

        private string _content = string.Empty;

        [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
        public StylesDotScssFileTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
        }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TemplateFileConfig(
                fileName: $"styles",
                fileExtension: "scss",
                overwriteBehaviour: OverwriteBehaviour.OverwriteDisabled
            );
        }

        /// <summary>Not generated when the application uses its own stylesheets (Angular Settings: Use Custom Stylesheets).</summary>
        public override bool CanRunTemplate() => base.CanRunTemplate() && !ExecutionContext.Settings.GetAngularSettings().UseCustomStylesheets();

        public void SetContent(string content)
        {
            _content = content;
        }
    }
}