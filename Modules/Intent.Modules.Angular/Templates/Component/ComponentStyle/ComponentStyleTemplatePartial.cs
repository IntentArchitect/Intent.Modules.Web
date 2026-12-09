using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.Types.Api;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.ProjectItemTemplate.Partial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Component.ComponentStyle
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    partial class ComponentStyleTemplate : IntentTemplateBase<IUIElementModel>
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Component.ComponentStyleTemplate";

        private string _content = string.Empty;

        [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
        public ComponentStyleTemplate(IOutputTarget outputTarget, IUIElementModel model = null) : base(TemplateId, outputTarget, model)
        {
        }

        public string ComponentName
        {
            get
            {
                if (Model.InternalElement.Name.EndsWith("Component", StringComparison.InvariantCultureIgnoreCase))
                {
                    return Model.InternalElement.Name.Substring(0, Model.InternalElement.Name.Length - "Component".Length);
                }
                return Model.InternalElement.Name;
            }
        }

        public void SetContent(string content)
        {
            _content = content;
        }

        [IntentManaged(Mode.Merge, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TemplateFileConfig(
                fileName: $"{ComponentName.ToKebabCase()}.component",
                relativeLocation: $"{string.Join("/", Model.GetParentFolderNames().Select(f => f.ToKebabCase()))}/{ComponentName.ToKebabCase()}",
                fileExtension: "scss",
                overwriteBehaviour: OverwriteBehaviour.OverwriteDisabled
            )
            .WithAISummary("Implementation of the styling for the " + Model.InternalElement.Name + " component/page.")
            .WithAIContext(
                """
                - Search for and use any appropriate skills when implementing or modifying this file. If you find a qualifying skill, you MUST follow its instructions, unless specifically instructed otherwise.
                - Treat 'use an applicable skill' as a hard requirement; do not proceed with implementation until you’ve either used a skill or explicitly confirmed with the user no skill applies.
                """);
        }
    }
}