using System;
using System.Collections.Generic;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Core.AreaProviders
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class AreaProvidersTemplate : TypeScriptTemplateBase<Intent.Modelers.UI.Api.LayoutModel>, ITypescriptFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Core.AreaProviders";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public AreaProvidersTemplate(IOutputTarget outputTarget, Intent.Modelers.UI.Api.LayoutModel model) : base(TemplateId, outputTarget, model)
        {
            // A statement, not a variable: the builder prints an empty array across two lines.
            TypescriptFile = new TypescriptFile(this.GetFolderPath(), this)
                .AddImport("EnvironmentProviders", "@angular/core")
                .AddImport("Provider", "@angular/core");
            TypescriptFile.AddStatement(new TypescriptStatement($"export const {ProvidersVariableName}: (Provider | EnvironmentProviders)[] = [];"));
        }

        /// <summary>The exported providers constant, e.g. <c>adminAreaProviders</c> for <c>AdminLayout</c>.</summary>
        public string ProvidersVariableName => $"{LayoutRegions.LayoutName(Model).ToCamelCase(true)}AreaProviders";

        [IntentManaged(Mode.Fully)]
        public TypescriptFile TypescriptFile { get; }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: ProvidersVariableName,
                fileName: $"{LayoutRegions.LayoutName(Model).ToKebabCase()}.providers",
                relativeLocation: "routes",
                overwriteBehaviour: OverwriteBehaviour.OverwriteDisabled);
        }

        [IntentManaged(Mode.Fully)]
        public override string TransformText()
        {
            return TypescriptFile.ToString();
        }
    }
}
