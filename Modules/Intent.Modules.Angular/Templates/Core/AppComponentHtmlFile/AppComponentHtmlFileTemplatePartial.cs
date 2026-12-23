using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Html.Templates;
using Intent.Modules.Common.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Html.Templates.HtmlFileTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Core.AppComponentHtmlFile
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    partial class AppComponentHtmlFileTemplate : HtmlTemplateBase<object>
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Core.AppComponentHtmlFile";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
        public AppComponentHtmlFileTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
        }

        private string AppNamePascalCased => OutputTarget.ApplicationName().ToPascalCase();

        [IntentManaged(Mode.Fully, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new HtmlFileConfig(
                fileName: $"app.component",
                relativeLocation: "",
                OverwriteBehaviour.OverwriteDisabled
            );
        }

        public override bool CanRunTemplate()
        {
            // This template is only needed if there are no layouts defined in the UI modeller, or Layouts wrap
            // Pages: then it hosts the router outlet the areas render in
            return base.CanRunTemplate() &&
                (!ExecutionContext.MetadataManager.UserInterface(ExecutionContext.GetApplicationConfig().Id).GetLayoutModels().Any() ||
                 AngularAreas.IsAreaMode(ExecutionContext.MetadataManager.UserInterface(ExecutionContext.GetApplicationConfig().Id)));
        }

    }
}