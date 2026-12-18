using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Exceptions;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Api.Mappings;
using Intent.Modules.Angular.Templates.Contract.Contract;
using Intent.Modules.Angular.Templates.Shared.IntentDecorators;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeResolution;
using Intent.Modules.Common.Types.Api;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.Typescript.Mapping;
using Intent.Modules.Common.Typescript.Mapping.Resolvers;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Component.ComponentTypeScript
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class ComponentTypeScriptTemplate : TypeScriptTemplateBase<IUIElementModel>, ITypescriptFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Component.ComponentTypeScript";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public ComponentTypeScriptTemplate(IOutputTarget outputTarget, IUIElementModel model = null) : base(TemplateId, outputTarget, model)
        {
            AddImport("Component", "@angular/core");
            AddImport("OnInit", "@angular/core");

            AddTypeSource("Intent.Angular.HttpClients.EnumContract");
            AddTypeSource("Intent.Angular.HttpClients.DtoContract");
            AddTypeSource("Intent.Angular.HttpClients.PagedResult");
            AddTypeSource("Intent.Angular.HttpClients.HttpServiceProxy");
            AddTypeSource("Intent.Application.Dtos.DtoModel");
            AddTypeSource(ContractTemplate.TemplateId);
            AddTypeSource(TemplateId);

            TypescriptFile = new TypescriptFile(this.GetFolderPath(), this)
                .IntentManagedMerge();

            AddContracts(model);

            TypescriptFile.AddClass($"{ComponentName}Component", @class =>
            {
                @class.Export();
                @class.AddDecorator("IntentMerge");
                @class.AddDecorator("Component", component =>
                {
                    // TODO Clean this up
                    var obj = new TypescriptVariableObject
                    {
                        Indentation = TypescriptFile.Indentation
                    };
                    obj.AddField("selector", $"'app-{ComponentName.ToKebabCase().ToLower()}'");
                    obj.AddField("standalone", "true");
                    if (_componentImports.Count > 0)
                    {
                        foreach (var (name, moduleSpecifier) in _componentImports)
                        {
                            TypescriptFile.AddImport(name, moduleSpecifier);
                        }

                        obj.AddField("imports", $"[{string.Join(", ", _componentImports.Select(x => x.Name))}]");
                    }
                    obj.AddField("templateUrl", $"'{ComponentName.ToKebabCase()}.component.html'");
                    obj.AddField("styleUrls", $"['{ComponentName.ToKebabCase()}.component.scss']");

                    component.AddArgument(obj.GetText(""));
                });

                if (model.GetOperations().Any(o => o.Name == "ngOnInit"))
                {
                    @class.ImplementsInterface("OnInit");
                }

                @class.AddConstructor(ctor =>
                {
                    ctor.IntentManagedMerge();
                });

                foreach (var operation in model.GetOperations())
                {
                    @class.AddMethod(operation.Name.ToCamelCase(true), GetOperationReturnType(operation), method =>
                    {
                        method.AddDecorator("@IntentMerge");

                        foreach (var param in operation.Parameters)
                        {
                            var paramName = $"{param.Name.ToCamelCase(true)}";
                            var paramType = $"{GetTypeName(param.TypeReference)}{(param.TypeReference.IsNullable ? " | null" : "")}";

                            method.AddParameter(paramName, paramType, p =>
                            {
                                p.WithDefaultValue(param.Value);
                            });
                        }

                        if (operation.Name == "ngOnInit")
                        {
                            ConfigureOnInitOperation(@class, method);
                        }

                        TypescriptFile.AfterBuild(file =>
                        {
                            if (TryGenerateOperationBody(@class, method, operation) || TryHandOverBody(@class, method, operation))
                            {
                                return;
                            }

                            var mappingManager = CreateMappingManager();
                            mappingManager.SetFromReplacement(operation, null);

                            // TryHandOverBody has established that every action is an Invocation or a backend call
                            // with the mapping it needs.
                            foreach (var action in operation.GetProcessingActions())
                            {
                                if (action.IsInvocationModel())
                                {
                                    var mappedEnd = GetInvocationMappedEnd(action)!;
                                    var invocation = mappingManager.GenerateSourceStatementForMapping(action.Mappings.Single(), mappedEnd);
                                    method.AddStatement(invocation);
                                    continue;
                                }

                                if (action.IsCallServiceOperationActionTargetEndModel())
                                {
                                    var serviceCall = action.AsCallServiceOperationActionTargetEndModel();
                                    var parentElement = ((IElement)serviceCall.Element).ParentElement;
                                    var invocationMapping = serviceCall.GetMapInvocationMapping()!;
                                    var targetElement = (IElement)invocationMapping.TargetElement;

                                    const string commandSpecializationTypeId = "ccf14eb6-3a55-4d81-b5b9-d27311c70cb9";
                                    const string querySpecializationTypeId = "e71b0662-e29d-4db2-868b-8a12464b25d0";
                                    const string dtoFieldTypeId = "7baed1fd-469b-4980-8fd9-4cefb8331eb2";
                                    const string httpSettingsDefinitionId = "b4581ed2-42ec-4ae2-83dd-dcdd5f0837b6";

                                    string? serviceName = null;
                                    TypescriptStatement? invocation = null;

                                    serviceName = parentElement is not null ? @class.InjectServiceProperty(this, GetTypeName(parentElement)) :
                                        @class.InjectServiceProperty(this, GetTypeName(serviceCall.Package.AsTypeReference()));

                                    @class.InjectServiceUtilityFields(method.Name);
                                    this.AddImport("finalize", "rxjs");

                                    method.InjectVariableInitStatements();
                                    method.InjectNullGuardChecks(Model, invocationMapping);

                                    if (targetElement.SpecializationTypeId is commandSpecializationTypeId or querySpecializationTypeId)
                                    {
                                        if (!targetElement.HasStereotype(httpSettingsDefinitionId))
                                        {
                                            throw new ElementException(action, "Target CQRS request is not exposed with HTTP");
                                        }

                                        var nameOfMethodToInvoke = (this
                                            .GetAllTypeInfo(parentElement.AsTypeReference()?.Element is null ? serviceCall.Package.AsTypeReference() : parentElement.AsTypeReference())
                                            .Select(x => x.Template)
                                            .OfType<ITypescriptTemplate>()
                                            .FirstOrDefault(x => x.RootCodeContext.TryGetReferenceForModel(targetElement.Id, out _))
                                            ?.RootCodeContext.GetReferenceForModel(targetElement.Id).Name) ?? throw new FriendlyException("Unable to resolve the service type for the service call to `" + targetElement.DisplayText + "`. Try installing a module to realize this service (e.g. `Intent.Angular.HttpClients`)");

                                        var arguments = new List<TypescriptStatement>();
                                        if (targetElement.ChildElements.Any(x => x.SpecializationTypeId is dtoFieldTypeId))
                                        {
                                            arguments.Add(mappingManager.GenerateCreationStatement(invocationMapping));
                                        }

                                        invocation = new TypescriptStatement($"{nameOfMethodToInvoke}({string.Join(',', arguments)})");
                                    }
                                    else // Operations
                                    {
                                        invocation = mappingManager.GenerateUpdateStatements(invocationMapping).First();
                                    }

                                    method.AddStatements(TypescriptFileExtensions.GetCallServiceOperation(serviceCall, mappingManager, serviceName, invocation, method.Name, _serviceErrorStatements));
                                    ApplyServiceErrorClassConfigurations(@class);

                                    continue;
                                }
                            }
                        });
                    });
                }

                foreach (var navigation in model.InternalElement.AssociatedElements.Where(e => e.IsNavigationEndModel() && e.IsNavigable))
                {
                    var navigationModel = navigation.AsNavigationEndModel();
                    if (!navigationModel.Element.IsPageModel())
                    {
                        var target = (IElement)navigationModel.Element;
                        throw new ElementException(target, $"A Navigation from `{model.InternalElement.Name}` targets `{target.Name}`, which is a {target.SpecializationType}. Navigation must target a Page: open a Dialog with Show Dialog, and place a Component with Composition.");
                    }

                    var toComponent = navigationModel.Element.AsPageModel();

                    @class.AddMethod(navigation.Name?.ToCamelCase(true) ?? $"navigateTo{toComponent.Name}", "void", method =>
                    {
                        var parameters = toComponent.Properties.Where(x => x.HasRouteParameter() || x.HasQueryParameter());
                        var routeManager = new RouteManager(toComponent.GetAngularRoute(), [.. parameters]);

                        InjectRouter(@class);

                        method.AddStatement(routeManager.GetRouteInvocationText(this, method));
                    });
                }
            }).AfterBuild(file =>
            {
                foreach (var model in Model.GetProperties())
                {
                    var fieldType = GetTypeName(model.TypeReference);
                    if (model.TypeReference.IsNullable)
                    {
                        fieldType = $"{fieldType} | null";
                    }

                    var @class = file.Classes.FirstOrDefault(c => c.Name == $"{ComponentName}Component");
                    @class.AddField(model.Name.ToCamelCase(true), fieldType, @field =>
                    {
                        if ((model.HasRouteParameter() || model.HasQueryParameter()) && !model.TypeReference.IsNullable)
                        {
                            field.DefinitelyAssigned();
                        }

                        if (model.TypeReference.IsNullable && string.IsNullOrWhiteSpace(model.Value))
                        {
                            @field.WithValue("null");
                        }

                        if (!string.IsNullOrWhiteSpace(model.Value))
                        {
                            field.WithValue(model.Value);
                        }

                        // TODO cater for default value and add back in IsDefinitelyAssigned
                        if (!model.TypeReference.IsNullable)// && !field.IsDefinitelyAssigned)
                        {
                            field.WithDefaultValue(this, model.TypeReference);
                        }

                    });
                }

                var intentDecoratorTemplate = GetTemplate<TypeScriptTemplateBase<object>>(IntentDecoratorsTemplate.TemplateId);
                file.AddImport("IntentIgnoreBody", this.GetRelativePath(intentDecoratorTemplate));
                file.AddImport("IntentMerge", this.GetRelativePath(intentDecoratorTemplate));
            }, 1000); // this build needs to happen AFTER the "Intent.Angular.HttpClients.DtoContract" template, otherwise PagedResults cannot be resolved
        }

        private readonly List<(string Name, string ModuleSpecifier)> _componentImports = [];
        private readonly List<string> _serviceErrorStatements = [];
        private readonly List<Action<TypescriptClass>> _serviceErrorClassConfigurations = [];
        private bool _serviceErrorClassConfigured;

        /// <summary>
        /// Adds a statement to the <c>error</c> handler of every service call this template generates, after the
        /// <c>serviceErrors</c> entry is set. The statement can use <c>message</c> (the error's message) and <c>err</c>.
        /// <paramref name="configureClass"/> runs once, on the first generated call, to add what the statement needs
        /// (for example Intent.Angular.Components.Material injects <c>MatSnackBar</c>).
        /// </summary>
        public void AddServiceErrorHandler(string statement, Action<TypescriptClass> configureClass = null)
        {
            _serviceErrorStatements.Add(statement);
            if (configureClass is not null)
            {
                _serviceErrorClassConfigurations.Add(configureClass);
            }
        }

        private void ApplyServiceErrorClassConfigurations(TypescriptClass @class)
        {
            if (_serviceErrorClassConfigured)
            {
                return;
            }

            _serviceErrorClassConfigured = true;
            foreach (var configure in _serviceErrorClassConfigurations)
            {
                configure(@class);
            }
        }

        /// <summary>
        /// Adds a standalone import (a component, directive or NgModule such as <c>ReactiveFormsModule</c>) to the
        /// <c>@Component</c> decorator's <c>imports</c>, for a module that writes the component's markup, such as
        /// Intent.Angular.Authentication's account pages. Call it before the file is built (for example from a
        /// factory extension's <c>OnAfterTemplateRegistrations</c>). Without any, no <c>imports</c> is written.
        /// </summary>
        public void AddComponentImport(string name, string moduleSpecifier)
        {
            if (!_componentImports.Any(x => x.Name == name))
            {
                _componentImports.Add((name, moduleSpecifier));
            }
        }

        public TypescriptClassMappingManager CreateMappingManager()
        {
            var template = (ITypescriptTemplate)this;

            var mappingManager = new TypescriptClassMappingManager(template);
            mappingManager.AddMappingResolver(new CallServiceOperationMappingResolver(template));
            mappingManager.AddMappingResolver(new TypescriptBindingMappingResolver(template));
            mappingManager.AddMappingResolver(new TypeConvertingMappingResolver(template));
            mappingManager.SetFromReplacement(Model, "this");
            mappingManager.SetToReplacement(Model, "this");
            return mappingManager;
        }

        /// <summary>
        /// A Contract nested in the screen is generated inside its file, as an interface: a Contract has properties
        /// only. A Contract in a folder or the package gets a file of its own from the Contract template.
        /// </summary>
        private void AddContracts(IUIElementModel model)
        {
            foreach (var contract in model.GetContracts())
            {
                TypescriptFile.AddInterface(contract.Name, @interface =>
                {
                    foreach (var propertyModel in contract.Properties)
                    {
                        var fieldType = GetTypeName(propertyModel.TypeReference);
                        if (propertyModel.TypeReference.IsNullable)
                        {
                            fieldType = $"{fieldType} | null";
                        }

                        @interface.AddField(propertyModel.Name.ToCamelCase(true), fieldType);
                    }
                });
            }
        }

        /// <summary>
        /// An operation's body is generated whole or not at all, as in Intent.Blazor. When any of its actions can't be
        /// generated, or it returns a value, the body is handed over to the developer or AI instead. Emitting only the
        /// parts that can be generated would leave a body that does some of what the model says, or that doesn't
        /// compile. It is handed over when the operation:
        /// <list type="bullet">
        /// <item>invokes another operation with no Invocation mapping to build the call from;</item>
        /// <item>calls a Modelers.UI 2.0 Proxy Operation;</item>
        /// <item>calls a backend operation with no Invocation mapping, the normal case in a 2.0 model, whose designer
        /// rules leave field mappings to code;</item>
        /// <item>navigates or shows a dialog, which this module doesn't generate inside an operation;</item>
        /// <item>returns a value, which a generated body never does: its service calls subscribe rather than
        /// return.</item>
        /// </list>
        /// A mapping that exists is trusted, as in Intent.Blazor, even if it leaves fields unmapped.
        /// <para>
        /// The services the body needs are injected: a Proxy's service (from Intent.Angular.HttpClients, resolved by
        /// the Proxy's id), the service of every backend operation it calls, and <c>Router</c> when it navigates. An
        /// operation that calls a service also keeps <c>isLoading</c> and <c>serviceErrors.{method}Error</c>. The
        /// method gets <c>@IntentIgnoreBody()</c>, and its body starts empty (apart from <c>ngOnInit</c>'s reading of
        /// route and query parameters), or throwing when the operation returns a value. Once handed over,
        /// <c>@IntentIgnoreBody()</c> keeps the body even if the model later changes.
        /// </para>
        /// <para>
        /// A method already in the file keeps its body instead: the weaver keeps its decorator from the file (usually
        /// <c>@IntentMerge()</c> on a body that was generated), so the body is read back from the file and written
        /// again on every run.
        /// </para>
        /// </summary>
        private bool TryHandOverBody(TypescriptClass @class, TypescriptMethod method, ComponentOperationModel operation)
        {
            var actions = operation.GetProcessingActions();
            var calls = actions
                .Where(action => action.IsCallServiceOperationActionTargetEndModel())
                .Select(action => action.AsCallServiceOperationActionTargetEndModel())
                .ToList();
            var proxyCalls = calls.Where(IsProxyCall).ToList();
            var backendCalls = calls.Where(call => !IsProxyCall(call)).ToList();
            var navigates = actions.Any(action => action.IsNavigationTargetEndModel());

            var isComplete = !actions.Any(action => action.IsInvocationModel() && GetInvocationMappedEnd(action) is null)
                             && proxyCalls.Count == 0
                             && backendCalls.All(call => call.GetMapInvocationMapping() is not null)
                             && !navigates
                             && !actions.Any(action => action.IsShowDialogTargetEndModel())
                             && operation.ReturnType is null;
            if (isComplete)
            {
                return false;
            }

            foreach (var proxyId in proxyCalls.Select(call => ((IElement)call.Element).ParentElement?.Id).Where(id => id is not null).Distinct())
            {
                if (TryGetTypeName(HttpServiceProxyTemplateId, proxyId, out var proxyServiceName))
                {
                    @class.InjectServiceProperty(this, proxyServiceName);
                }
            }

            // The same service a generated call would use: the backend operation's parent (its service, or the
            // folder an implicit proxy groups a Command or Query by), else its package.
            foreach (var call in backendCalls)
            {
                var parentElement = ((IElement)call.Element)?.ParentElement;
                var serviceType = parentElement is not null
                    ? GetTypeName(parentElement)
                    : GetTypeName(call.Package.AsTypeReference());
                @class.InjectServiceProperty(this, serviceType);
            }

            // The members a generated service call uses (isLoading, serviceErrors.{method}Error, finalize) are kept
            // too. A body that was generated before it was handed over, such as an upgraded 1.x operation that also
            // shows a dialog, still uses them, and its HTML may show the error.
            if (calls.Count > 0)
            {
                @class.InjectServiceUtilityFields(method.Name);
                this.AddImport("finalize", "rxjs");
            }

            if (navigates)
            {
                InjectRouter(@class);
            }

            // The only statements already in the body are ngOnInit's reads of route and query parameters, which
            // compile and which the hand-written body still needs. Nothing an action generates has been added yet.
            method.Decorators.RemoveAll(decorator => decorator.Name is "IntentMerge" or "IntentIgnoreBody");
            method.AddDecorator("IntentIgnoreBody");

            // The weaver keeps the decorator on disk, so a method whose body was generated keeps @IntentMerge() and
            // would take this empty body in place of its own. Writing its current body back keeps it, and keeps it
            // on every later run, as Intent.Blazor keeps a body it hands over.
            if (TryGetExistingFileContent(out var existingContent) &&
                TypescriptMethodBodyReader.TryGetMethodBody(existingContent, @class.Name, method.Name, out var existingBody) &&
                !string.IsNullOrWhiteSpace(existingBody))
            {
                method.Statements.Clear();
                method.AddStatement(ToStatementText(existingBody));
                return true;
            }

            if (operation.ReturnType is not null)
            {
                method.AddStatement("throw new Error('Not implemented');");
            }

            return true;
        }

        /// <summary>
        /// A body read from the file as one statement. The builder indents a statement's first line, so that line's
        /// indentation is removed; the others keep theirs, as the multi-line statements this template writes do.
        /// </summary>
        private static string ToStatementText(string body)
        {
            var lines = body.Replace("\r\n", "\n").Split('\n').ToList();
            while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[0]))
            {
                lines.RemoveAt(0);
            }

            lines[0] = lines[0].TrimStart();
            return string.Join("\n", lines).TrimEnd();
        }

        private static bool IsProxyCall(CallServiceOperationActionTargetEndModel call) =>
            call.Element?.SpecializationTypeId == ProxyOperationModel.SpecializationTypeId;

        /// <summary>The end of an Invocation's one mapping that the call is built from, or null when there is none.</summary>
        private static IElementToElementMappedEnd? GetInvocationMappedEnd(IElement invocation) =>
            invocation.Mappings.Count() == 1
                ? invocation.Mappings.Single().MappedEnds.FirstOrDefault(x => x.SourceElement?.Id == invocation.Id)
                : null;

        private void InjectRouter(TypescriptClass @class)
        {
            this.AddImport("Router", "@angular/router");
            var ctor = @class.Constructors.First();
            if (!ctor.Parameters.Any(p => p.Name == "router"))
            {
                ctor.AddParameter("router", this.UseType("Router", "@angular/router"), param =>
                {
                    param.WithPrivateFieldAssignment();
                });
            }
        }

        /// <summary>The Intent.Angular.HttpClients template that generates a Proxy's service. Referenced by id so this module takes no dependency on it.</summary>
        private const string HttpServiceProxyTemplateId = "Intent.Angular.HttpClients.HttpServiceProxy";

        private void ConfigureOnInitOperation(TypescriptClass @class, TypescriptMethod method)
        {
            var addRouteExtraction = Model is PageModel && Model.GetProperties().Any(p => p.HasRouteParameter() || p.HasQueryParameter());

            if (addRouteExtraction)
            {
                var ctor = @class.Constructors.First();
                if (!ctor.Parameters.Any(p => p.Name == "route"))
                {
                    ctor.AddParameter("route", this.UseType("ActivatedRoute", "@angular/router"), param =>
                    {
                        param.WithPrivateFieldAssignment();
                    });
                }
            }

            if (addRouteExtraction)
            {
                foreach (var prop in Model.GetProperties().Where(p => p.HasRouteParameter() || p.HasQueryParameter()))
                {
                    // set some defaults
                    var propertyNullable = false;
                    var assignmentPrefix = "const ";
                    if (prop.TypeReference.IsNullable)
                    {
                        propertyNullable = true;
                        assignmentPrefix = "this.";
                    }

                    // if nullable, we can assign the value straight
                    if (prop.HasRouteParameter())
                    {
                        method.AddStatement($"{assignmentPrefix}{prop.Name.ToCamelCase(true)} = this.route.snapshot.paramMap.get('{prop.Name.ToCamelCase(true)}');");
                    }

                    if (prop.HasQueryParameter())
                    {
                        method.AddStatement($"{assignmentPrefix}{prop.Name.ToCamelCase(true)} = this.route.snapshot.queryParamMap.get('{prop.Name.ToCamelCase(true)}');");
                    }

                    // if nullable, assigned and move onto next one
                    if (propertyNullable)
                    {
                        continue;
                    }

                    // otherwise we need to add the check and throw error if not supplied
                    method.AddStatement(@$"if (!{prop.Name.ToCamelCase(true)}) {{
      throw new Error(""Expected '{prop.Name.ToCamelCase(true)}' not supplied"");
    }}");
                    method.AddStatement($"this.{prop.Name.ToCamelCase(true)} = {prop.Name.ToCamelCase(true)};");
                }
            }


        }

        public override void BeforeTemplateExecution()
        {
            if (Model is PageModel page)
            {
                ExecutionContext.EventDispatcher.Publish(new ComponentCreatedEvent($"{ComponentName}Component", $"app-{ComponentName.ToKebabCase().ToLower()}",
                    page.GetAngularRoute(), page));
            }

            base.BeforeTemplateExecution();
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

        [IntentManaged(Mode.Fully)]
        public TypescriptFile TypescriptFile { get; }

        [IntentManaged(Mode.Merge, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                overwriteBehaviour: OverwriteBehaviour.Always,
                fileName: $"{ComponentName.ToKebabCase()}.component",
                relativeLocation: $"{string.Join("/", Model.GetParentFolderNames().Select(f => f.ToKebabCase()))}/{ComponentName.ToKebabCase()}",
                className: $"{ComponentName}Component"
            )
                .WithAISummary("Implementation of the typescript codebehind for the " + Model.InternalElement.Name + " component/page.")
                .WithAIContext(
                    """
                - Search for and use any appropriate skills when implementing or modiying this file. If you find a qualifying skill, you MUST follow its instructions, unless specifically instructed otherwise.
                - Treat 'use an applicable skill' as a hard requirement; do not proceed with implementation until you’ve either used a skill or explicitly confirmed no skill applies.
                """);
        }

        [IntentManaged(Mode.Fully)]
        public override string TransformText()
        {
            return TypescriptFile.ToString();
        }
    }
}
