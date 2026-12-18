using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Exceptions;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeResolution;
using Intent.Modules.Common.Types.Api;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;

namespace Intent.Modules.Angular.Templates.Component.ComponentTypeScript
{
    /// <summary>
    /// What a component library module (Intent.Angular.Components.Material) needs to generate the body of an operation
    /// that only shows a Dialog. <see cref="ResolveValue"/> finds a value for one of the Dialog's inputs by name: an
    /// operation parameter, else a field of the component, else null.
    /// </summary>
    public record ShowDialogBodyRequest(
        ComponentTypeScriptTemplate Template,
        TypescriptClass Class,
        TypescriptMethod Method,
        ComponentOperationModel Operation,
        IElement Dialog,
        Func<string, string> ResolveValue);

    [IntentIgnore]
    public partial class ComponentTypeScriptTemplate
    {
        /// <summary>
        /// Generates the body of an operation whose only action is a Show Dialog, or returns false to hand it over to
        /// the developer. Set by a component library module, since how a dialog is opened depends on the library;
        /// without one, such bodies are handed over.
        /// </summary>
        public Func<ShowDialogBodyRequest, bool> ShowDialogBodyBuilder { get; set; }

        /// <summary>
        /// Generates the bodies Intent.Blazor generates beyond service calls, when the operation does just one thing:
        /// <list type="bullet">
        /// <item>navigates to a Page: <c>router.navigate</c>, filling its route and query parameters by name from the
        /// operation's parameters or the component's fields, and dropping query parameters that are null;</item>
        /// <item>shows a Dialog, through <see cref="ShowDialogBodyBuilder"/>;</item>
        /// <item>returns what its one backend call returns: the call's <c>Observable</c>, passed through.</item>
        /// </list>
        /// Anything else, or a parameter that can't be resolved, falls back to handing the body over, as before.
        /// </summary>
        private bool TryGenerateOperationBody(TypescriptClass @class, TypescriptMethod method, ComponentOperationModel operation)
        {
            var actions = GetActions(operation);
            if (actions.Count != 1)
            {
                return false;
            }

            var action = actions[0];
            if (operation.ReturnType is null && action.IsNavigationTargetEndModel())
            {
                return TryGenerateNavigation(@class, method, operation, action.TypeReference?.Element as IElement);
            }

            if (operation.ReturnType is null && action.IsShowDialogTargetEndModel() && ShowDialogBodyBuilder is not null &&
                action.TypeReference?.Element is IElement dialog)
            {
                return ShowDialogBodyBuilder(new ShowDialogBodyRequest(this, @class, method, operation, dialog, name => ResolveValue(operation, name)));
            }

            if (IsPassthroughOperation(operation))
            {
                return TryGeneratePassthrough(@class, method, operation, action.AsCallServiceOperationActionTargetEndModel());
            }

            return false;
        }

        /// <summary>The operation's actions, without its Parameters (GetProcessingActions also returns child elements).</summary>
        private static List<IElement> GetActions(ComponentOperationModel operation) =>
            operation.GetProcessingActions()
                .Where(a => a.IsInvocationModel() || a.IsCallServiceOperationActionTargetEndModel() || a.IsNavigationTargetEndModel() || a.IsShowDialogTargetEndModel())
                .ToList();

        /// <summary>A value for <paramref name="name"/>:the operation's parameter of that name, else the component's field, else null.</summary>
        private string ResolveValue(ComponentOperationModel operation, string name)
        {
            var parameter = operation.Parameters.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            if (parameter is not null)
            {
                return parameter.Name.ToCamelCase(true);
            }

            var property = Model.GetProperties().FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            return property is not null ? $"this.{property.Name.ToCamelCase(true)}" : null;
        }

        private bool TryGenerateNavigation(TypescriptClass @class, TypescriptMethod method, ComponentOperationModel operation, IElement target)
        {
            if (target is null || !target.IsPageModel())
            {
                return false;
            }

            var page = target.AsPageModel();
            var properties = page.Properties.Where(p => p.HasRouteParameter() || p.HasQueryParameter()).ToList();

            var segments = new List<string>();
            foreach (var segment in page.GetAngularRoute().Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                if (segment.StartsWith('{') && segment.EndsWith('}'))
                {
                    var name = segment.Trim('{', '}').Split(':')[0];
                    var value = ResolveValue(operation, name);
                    if (value is null)
                    {
                        return false;
                    }

                    segments.Add(value);
                    continue;
                }

                segments.Add($"'{segment}'");
            }

            if (segments.Count == 0)
            {
                segments.Add("'/'");
            }
            else if (segments[0].StartsWith('\''))
            {
                segments[0] = $"'/{segments[0].Trim('\'')}'";
            }
            else
            {
                segments.Insert(0, "'/'");
            }

            var queryValues = new List<string>();
            foreach (var property in properties.Where(p => p.HasQueryParameter()))
            {
                var value = ResolveValue(operation, property.Name);
                if (value is null)
                {
                    if (!property.TypeReference.IsNullable)
                    {
                        return false;
                    }

                    continue;
                }

                queryValues.Add($"{property.Name.ToCamelCase(true)}: {value}");
            }

            InjectRouter(@class);
            var invocation = $"this.router.navigate([{string.Join(", ", segments)}]";
            if (queryValues.Count > 0)
            {
                // A query parameter that is null or undefined is left off the URL.
                invocation += $", {{ queryParams: Object.fromEntries(Object.entries({{ {string.Join(", ", queryValues)} }}).filter(([, value]) => value != null)) }}";
            }

            method.AddStatement(invocation + ");");
            return true;
        }

        /// <summary>
        /// The operation returns what its one backend call returns, and that call is built from an Invocation mapping:
        /// its method returns the call's Observable.
        /// </summary>
        private bool IsPassthroughOperation(ComponentOperationModel operation)
        {
            if (operation.ReturnType?.Element is null)
            {
                return false;
            }

            var actions = GetActions(operation);
            if (actions.Count != 1 || !actions[0].IsCallServiceOperationActionTargetEndModel())
            {
                return false;
            }

            var call = actions[0].AsCallServiceOperationActionTargetEndModel();
            if (IsProxyCall(call) || call.GetMapInvocationMapping() is null)
            {
                return false;
            }

            var returned = ((IElement)call.Element)?.TypeReference;
            return returned?.Element is not null &&
                   returned.Element.Id == operation.ReturnType.Element.Id &&
                   returned.IsCollection == operation.ReturnType.IsCollection;
        }

        /// <summary>The method's return type: the call's Observable for a passthrough, else the modelled return type.</summary>
        private string GetOperationReturnType(ComponentOperationModel operation)
        {
            if (operation.ReturnType is null)
            {
                return "void";
            }

            var type = GetTypeName(operation.ReturnType);
            if (!IsPassthroughOperation(operation))
            {
                return type;
            }

            AddImport("Observable", "rxjs");
            return $"Observable<{type}>";
        }

        private bool TryGeneratePassthrough(TypescriptClass @class, TypescriptMethod method, ComponentOperationModel operation, CallServiceOperationActionTargetEndModel serviceCall)
        {
            var mappingManager = CreateMappingManager();
            mappingManager.SetFromReplacement(operation, null);

            var parentElement = ((IElement)serviceCall.Element).ParentElement;
            var invocationMapping = serviceCall.GetMapInvocationMapping();
            var targetElement = (IElement)invocationMapping.TargetElement;
            var serviceName = parentElement is not null
                ? @class.InjectServiceProperty(this, GetTypeName(parentElement))
                : @class.InjectServiceProperty(this, GetTypeName(serviceCall.Package.AsTypeReference()));

            TypescriptStatement invocation;
            if (targetElement.SpecializationTypeId is CommandSpecializationTypeId or QuerySpecializationTypeId)
            {
                var nameOfMethodToInvoke = this
                    .GetAllTypeInfo(parentElement.AsTypeReference()?.Element is null ? serviceCall.Package.AsTypeReference() : parentElement.AsTypeReference())
                    .Select(x => x.Template)
                    .OfType<ITypescriptTemplate>()
                    .FirstOrDefault(x => x.RootCodeContext.TryGetReferenceForModel(targetElement.Id, out _))
                    ?.RootCodeContext.GetReferenceForModel(targetElement.Id).Name;
                if (nameOfMethodToInvoke is null)
                {
                    return false;
                }

                var arguments = targetElement.ChildElements.Any(x => x.SpecializationTypeId is DtoFieldTypeId)
                    ? mappingManager.GenerateCreationStatement(invocationMapping).ToString()
                    : string.Empty;
                invocation = new TypescriptStatement($"{nameOfMethodToInvoke}({arguments})");
            }
            else
            {
                invocation = mappingManager.GenerateUpdateStatements(invocationMapping).First();
            }

            method.AddStatement($"return this.{serviceName}.{invocation};");
            return true;
        }

        private const string CommandSpecializationTypeId = "ccf14eb6-3a55-4d81-b5b9-d27311c70cb9";
        private const string QuerySpecializationTypeId = "e71b0662-e29d-4db2-868b-8a12464b25d0";
        private const string DtoFieldTypeId = "7baed1fd-469b-4980-8fd9-4cefb8331eb2";
    }
}
