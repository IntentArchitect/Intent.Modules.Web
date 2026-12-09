using System.Linq;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Typescript.Mapping;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Templates;

namespace Intent.Modules.Angular.Api.Mappings;

public class CallServiceOperationMappingResolver : IMappingTypeResolver
{
    private readonly ITypescriptTemplate _template;

    public CallServiceOperationMappingResolver(ITypescriptTemplate template)
    {
        _template = template;
    }

    public ITypescriptMapping? ResolveMappings(MappingModel mappingModel)
    {
        if (mappingModel.Model.SpecializationType is "Operation" or "Component Operation")
        {
            return new MethodInvocationMapping(mappingModel, _template);
        }

        //if (mappingModel.Mapping?.MappingTypeId == "720f119b-39b3-4f11-8d96-27fa82d1f4e2" // Invocation Mapping
        //    && mappingModel.Model.SpecializationType is "Event Emitter")
        //{
        //    //return new RazorEventEmitterInvocationMapping(mappingModel, _template);
        //}

        const string httpSettingsDefinitionId = "b4581ed2-42ec-4ae2-83dd-dcdd5f0837b6";
        const string dtoFieldTypeId = "7baed1fd-469b-4980-8fd9-4cefb8331eb2";

        if (mappingModel.Model.SpecializationType is "Command" or "Query" &&
            ((IElement)mappingModel.Model).HasStereotype(httpSettingsDefinitionId))
        {
            return ((IElement)mappingModel.Model).ChildElements.Count(x => x.SpecializationTypeId is dtoFieldTypeId) == 1
                ? new SingleFieldMapping(mappingModel, _template)
                : new ObjectInitializationMapping(mappingModel, _template);
        }
        
        // Modelers.UI 2.0 renamed Model Definition to Contract, so match the Contract's type id rather than a name.
        if ((mappingModel.Model.TypeReference?.Element?.SpecializationType is "Command" or "DTO" ||
            mappingModel.Model.TypeReference?.Element?.SpecializationTypeId == ContractModel.SpecializationTypeId) &&
            mappingModel.Model.SpecializationType is not "Event Emitter")
        {
            // A property of the screen itself (Page, Dialog or Component) is assigned as a whole object.
            return UIElementModels.IsScreen((mappingModel.Model as IElement)?.ParentElement) ?
                new ObjectInitializationMapping(mappingModel, _template) :
                new PropertyObjectInitializationMapping(mappingModel, _template);
        }

        return null;
    }

    private class SingleFieldMapping(MappingModel model, ITypescriptTemplate template) : TypescriptMappingBase(model, template)
    {
        public override TypescriptStatement GetSourceStatement(bool? targetIsNullable = null)
        {
            if (Children.Any())
            {
                var child = Children.First();
                return child.GetSourceStatement();
            }
            return new TypescriptStatement("default");
        }
    }
}
