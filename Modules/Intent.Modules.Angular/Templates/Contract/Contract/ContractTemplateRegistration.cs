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

namespace Intent.Modules.Angular.Templates.Contract.Contract
{
    [IntentManaged(Mode.Merge, Body = Mode.Merge, Signature = Mode.Fully)]
    public class ContractTemplateRegistration : FilePerModelTemplateRegistration<ContractModel>
    {
        private readonly IMetadataManager _metadataManager;

        public ContractTemplateRegistration(IMetadataManager metadataManager)
        {
            _metadataManager = metadataManager;
        }

        public override string TemplateId => ContractTemplate.TemplateId;

        [IntentManaged(Mode.Fully)]
        public override ITemplate CreateTemplateInstance(IOutputTarget outputTarget, ContractModel model)
        {
            return new ContractTemplate(outputTarget, model);
        }

        [IntentManaged(Mode.Merge, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override IEnumerable<ContractModel> GetModels(IApplication application)
        {
            // A Contract nested in a Page, Dialog or Component is generated inside that screen's file.
            return _metadataManager.UserInterface(application).GetContractModels()
                .Where(contract => !Api.UIElementModels.IsScreen(contract.InternalElement.ParentElement));
        }
    }
}