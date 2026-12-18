using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using Intent.Engine;
using Intent.Modules.Angular.NpmPackages;
using Intent.Modules.Angular.Settings;
using Intent.Modules.Angular.Templates.Core.AppRoutes;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Events;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Core.AppConfig
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class AppConfigTemplate : TypeScriptTemplateBase<object>, ITypescriptFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Core.AppConfig";

        private readonly List<ServiceConfigurationRequestEvent> _serviceConfigurations = [];

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public AppConfigTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
            this.AddCoreDependencies();

            ExecutionContext.EventDispatcher.Subscribe<ServiceConfigurationRequestEvent>(HandleServiceConfigurationRequest);
            ExecutionContext.EventDispatcher.Subscribe<ProviderRequestEvent>(_providerRequests.Add);
            ExecutionContext.EventDispatcher.Subscribe<HttpClientFeatureRequestEvent>(_httpClientFeatureRequests.Add);

            TypescriptFile = new TypescriptFile(this.GetFolderPath(), this)
                .AddImport("ApplicationConfig", "@angular/core")
                .AddImport("provideZoneChangeDetection", "@angular/core")
                
                .AddVariable("appConfig", "ApplicationConfig", config =>
                {
                    config.Export().Const();
                    config.WithObjectValue(obj =>
                    {
                        obj.AddField("providers", BuildProvidersArray());
                    });
                }).AfterBuild(file =>
                {
                    var routeTemplate = GetTemplate<TypeScriptTemplateBase<object>>(AppRoutesTemplate.TemplateId, new TemplateDiscoveryOptions { TrackDependency = false });
                    file.AddImport("routes", this.GetRelativePath(routeTemplate));

                    var configVar = file.Variables.First(v => v.Name == "appConfig");
                    var configVarValue = (TypescriptVariableObject)configVar.Value;
                    var providersField = (TypescriptVariableField)configVarValue.Fields.First(f => f.Name == "providers");
                    var providersFieldValue = (TypescriptVariableArray)providersField.Value;

                    bool HasProvider(string expression) => providersFieldValue.Items.Any(i => i.Value.GetText("") == expression);

                    // A bare provideHttpClient() request is folded into the one provideHttpClient(...) call that
                    // carries the requested features, so HttpClient is provided once.
                    var httpClientAdded = false;
                    void AddHttpClient()
                    {
                        if (httpClientAdded)
                        {
                            return;
                        }

                        httpClientAdded = true;
                        providersFieldValue.AddValue(BuildProvideHttpClientExpression(file));
                        file.AddImport(ProvideHttpClient, AngularCommonHttp);
                    }

                    foreach (var serviceConfig in _serviceConfigurations)
                    {
                        if (serviceConfig.ImportBinding == ProvideHttpClient && serviceConfig.ModuleSpecifier == AngularCommonHttp)
                        {
                            AddHttpClient();
                            continue;
                        }

                        if (!HasProvider($"{serviceConfig.ImportBinding}()"))
                        {
                            providersFieldValue.AddValue($"{serviceConfig.ImportBinding}()");
                            file.AddImport(serviceConfig.ImportBinding, serviceConfig.ModuleSpecifier);
                        }
                    }

                    if (_httpClientFeatureRequests.Count > 0)
                    {
                        AddHttpClient();
                    }

                    foreach (var request in _providerRequests.OrderBy(x => x.Order))
                    {
                        if (HasProvider(request.Expression))
                        {
                            continue;
                        }

                        providersFieldValue.AddValue(request.Expression);
                        AddImports(file, request.Imports);
                    }
                });
        }

        private const string ProvideHttpClient = "provideHttpClient";
        private const string AngularCommonHttp = "@angular/common/http";

        private readonly List<ProviderRequestEvent> _providerRequests = [];
        private readonly List<HttpClientFeatureRequestEvent> _httpClientFeatureRequests = [];

        /// <summary>
        /// <c>provideHttpClient(...)</c> with every requested feature, interceptors merged into one
        /// <c>withInterceptors([...])</c> that comes first, so they also see requests made by the other features.
        /// </summary>
        private string BuildProvideHttpClientExpression(TypescriptFile file)
        {
            var ordered = _httpClientFeatureRequests.OrderBy(x => x.Order).ToList();
            var features = new List<string>();

            var interceptors = ordered.Where(x => x.Interceptor is not null).Select(x => x.Interceptor!).Distinct().ToList();
            if (interceptors.Count > 0)
            {
                features.Add($"withInterceptors([{string.Join(", ", interceptors)}])");
                file.AddImport("withInterceptors", AngularCommonHttp);
            }

            foreach (var feature in ordered.Where(x => x.Feature is not null).Select(x => x.Feature!).Distinct())
            {
                features.Add(feature);
            }

            foreach (var request in ordered)
            {
                AddImports(file, request.Imports);
            }

            return $"{ProvideHttpClient}({string.Join(", ", features)})";
        }

        private void AddImports(TypescriptFile file, IEnumerable<AngularImport> imports)
        {
            foreach (var import in imports)
            {
                if (import.ModuleSpecifier is not null)
                {
                    file.AddImport(import.Name, import.ModuleSpecifier);
                    continue;
                }

                // Not tracked as a dependency: that would also import the template's class name, which for a
                // function or constant export (authInterceptor) is not what the file exports.
                var options = new TemplateDiscoveryOptions { TrackDependency = false, ThrowIfNotFound = false };
                var template = import.TemplateModel is null
                    ? GetTemplate<ITemplate>(import.TemplateId!, options)
                    : GetTemplate<ITemplate>(import.TemplateId!, import.TemplateModel, options);
                if (template is not null)
                {
                    file.AddImport(import.Name, this.GetRelativePath(template));
                }
            }
        }

        private TypescriptVariableArray BuildProvidersArray()
        {
            var providersArray = new TypescriptVariableArray
            {
                Indentation = TypescriptFile.Indentation
            };

            var angularVersion = ExecutionContext.Settings.GetAngularSettings().AngularVersion().AsEnum();

            providersArray.AddValue("provideRouter(routes)");
            AddImport("provideRouter", "@angular/router");

            switch (angularVersion)
            {
                case AngularSettings.AngularVersionOptionsEnum._19:
                    providersArray.AddValue("provideZoneChangeDetection({ eventCoalescing: true })");
                    AddImport("provideZoneChangeDetection", "@angular/core");
                    break;

                case AngularSettings.AngularVersionOptionsEnum._20:
                    providersArray.AddValue("provideBrowserGlobalErrorListeners()");
                    providersArray.AddValue("provideZoneChangeDetection({ eventCoalescing: true })");
                    AddImport("provideZoneChangeDetection", "@angular/core");
                    AddImport("provideBrowserGlobalErrorListeners", "@angular/core");
                    break;

                case AngularSettings.AngularVersionOptionsEnum._21:
                    providersArray.AddValue("provideBrowserGlobalErrorListeners()");
                    providersArray.AddValue("provideZoneChangeDetection({ eventCoalescing: true })");
                    AddImport("provideBrowserGlobalErrorListeners", "@angular/core");
                    AddImport("provideZoneChangeDetection", "@angular/core");
                    break;

                default:
                    providersArray.AddValue("provideZoneChangeDetection({ eventCoalescing: true })");
                    break;
            }

            return providersArray;
        }

        public override void BeforeTemplateExecution()
        {
            this.AddCorePackagesScripts();
            this.AddCorePackagesEntries();

            base.BeforeTemplateExecution();
        }

        public void HandleServiceConfigurationRequest(ServiceConfigurationRequestEvent @event)
        {
            _serviceConfigurations.Add(@event);
        }

        [IntentManaged(Mode.Fully)]
        public TypescriptFile TypescriptFile { get; }

        [IntentManaged(Mode.Merge, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TemplateFileConfig(
                overwriteBehaviour: OverwriteBehaviour.Always,
                codeGenType: CodeGenType.Basic,
                fileName: "app.config",
                fileExtension: "ts",
                relativeLocation: ""
            );
        }

        [IntentManaged(Mode.Fully)]
        public override string TransformText()
        {
            return TypescriptFile.ToString();
        }
    }
}