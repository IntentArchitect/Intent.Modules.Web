using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Registrations;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TemplateRegistration.FilePerModel", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Component.ComponentTypeScript
{
    [IntentManaged(Mode.Merge, Body = Mode.Merge, Signature = Mode.Fully)]
    public class ComponentTypeScriptTemplateRegistration : FilePerModelTemplateRegistration<IUIElementModel>
    {
        private readonly IMetadataManager _metadataManager;

        public ComponentTypeScriptTemplateRegistration(IMetadataManager metadataManager)
        {
            _metadataManager = metadataManager;
        }

        public override string TemplateId => ComponentTypeScriptTemplate.TemplateId;

        [IntentManaged(Mode.Fully)]
        public override ITemplate CreateTemplateInstance(IOutputTarget outputTarget, IUIElementModel model)
        {
            return new ComponentTypeScriptTemplate(outputTarget, model);
        }

        [IntentManaged(Mode.Merge, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override IEnumerable<IUIElementModel> GetModels(IApplication application)
        {
            // Pages, Dialogs and Components all get the same files. In Modelers.UI 1.x Pages and Dialogs were Components;
            // in 2.0 GetComponentModels() returns plain Components only.
            return Api.UIElementModels.All(_metadataManager.UserInterface(application));
        }
    }
}