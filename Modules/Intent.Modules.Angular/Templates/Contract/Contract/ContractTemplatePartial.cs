using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.Types.Api;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Contract.Contract
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class ContractTemplate : TypeScriptTemplateBase<Intent.Modelers.UI.Api.ContractModel>, ITypescriptFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Contract.Contract";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public ContractTemplate(IOutputTarget outputTarget, Intent.Modelers.UI.Api.ContractModel model) : base(TemplateId, outputTarget, model)
        {
            // A Modelers.UI 2.0 Contract in a folder or the package (not nested in a Page, Dialog or Component) gets a
            // file of its own, as in Intent.Blazor. A Contract has properties only, so it is an interface. Screens and
            // Intent.Angular.HttpClients' Proxy services resolve it by adding this template as a type source.
            AddTypeSource("Intent.Angular.HttpClients.EnumContract");
            AddTypeSource("Intent.Angular.HttpClients.DtoContract");
            AddTypeSource("Intent.Angular.HttpClients.PagedResult");
            AddTypeSource("Intent.Application.Dtos.DtoModel");
            AddTypeSource(TemplateId);

            TypescriptFile = new TypescriptFile(this.GetFolderPath(), this)
                .AddInterface(Model.Name, @interface =>
                {
                    @interface.Export();
                    foreach (var property in Model.Properties)
                    {
                        var fieldType = GetTypeName(property.TypeReference);
                        if (property.TypeReference.IsNullable)
                        {
                            fieldType = $"{fieldType} | null";
                        }

                        @interface.AddField(property.Name.ToCamelCase(true), fieldType);
                    }
                });
        }

        [IntentManaged(Mode.Fully)]
        public TypescriptFile TypescriptFile { get; }

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: Model.Name,
                fileName: Model.Name.ToKebabCase(),
                relativeLocation: string.Join("/", Model.GetParentFolderNames().Select(f => f.ToKebabCase())));
        }

        [IntentManaged(Mode.Fully)]
        public override string TransformText()
        {
            return TypescriptFile.ToString();
        }
    }
}
