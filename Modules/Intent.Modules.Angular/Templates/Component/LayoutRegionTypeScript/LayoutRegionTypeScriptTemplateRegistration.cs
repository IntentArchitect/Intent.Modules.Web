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

namespace Intent.Modules.Angular.Templates.Component.LayoutRegionTypeScript
{
    [IntentManaged(Mode.Merge, Body = Mode.Merge, Signature = Mode.Fully)]
    public class LayoutRegionTypeScriptTemplateRegistration : FilePerModelTemplateRegistration<RegionModel>
    {
        private readonly IMetadataManager _metadataManager;

        public LayoutRegionTypeScriptTemplateRegistration(IMetadataManager metadataManager)
        {
            _metadataManager = metadataManager;
        }

        public override string TemplateId => LayoutRegionTypeScriptTemplate.TemplateId;

        [IntentManaged(Mode.Fully)]
        public override ITemplate CreateTemplateInstance(IOutputTarget outputTarget, RegionModel model)
        {
            return new LayoutRegionTypeScriptTemplate(outputTarget, model);
        }

        [IntentManaged(Mode.Merge, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override IEnumerable<RegionModel> GetModels(IApplication application)
        {
            // Only a Layout's Header, Sider, Footer and Profile Regions get a component. The Body is the layout's
            // router outlet, and a Region on a Page, Dialog or Component generates nothing, as in Intent.Blazor.
            return Api.LayoutRegions.Named(_metadataManager.UserInterface(application), Api.LayoutRegions.Header, Api.LayoutRegions.Sider, Api.LayoutRegions.Footer, Api.LayoutRegions.Profile);
        }
    }
}