using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Settings;
using Intent.Modules.Angular.Templates.Core.ThemeService;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Component.LayoutRegionTypeScript
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class LayoutRegionTypeScriptTemplate : TypeScriptTemplateBase<Intent.Modelers.UI.Api.RegionModel>, ITypescriptFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Component.LayoutRegionTypeScript";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public LayoutRegionTypeScriptTemplate(IOutputTarget outputTarget, Intent.Modelers.UI.Api.RegionModel model) : base(TemplateId, outputTarget, model)
        {
            // A once-off component for a Layout's Header, Sider, Footer or Profile Region, following Intent.Blazor's
            // layout regions. It is scaffolded once and then belongs to the developer; the layout HTML composes it
            // around its <router-outlet>.
            AddImport("Component", "@angular/core");

            TypescriptFile = new TypescriptFile(this.GetFolderPath(), this)
                .AddClass(ClassName, @class =>
                {
                    @class.Export();
                }).AfterBuild(file =>
                {
                    var imports = new List<string>();
                    var regionName = LayoutRegions.CanonicalName(Model);
                    if (regionName == LayoutRegions.Sider)
                    {
                        file.AddImport("RouterLink", "@angular/router");
                        file.AddImport("RouterLinkActive", "@angular/router");
                        imports.Add("RouterLink");
                        imports.Add("RouterLinkActive");
                    }

                    if (regionName == LayoutRegions.Header &&
                        LayoutRegions.Of(LayoutRegions.LayoutOf(Model), LayoutRegions.Profile) is { } profile &&
                        TryGetTemplate<LayoutRegionTypeScriptTemplate>(TemplateId, profile, out var profileTemplate))
                    {
                        file.AddImport(profileTemplate.ClassName, this.GetRelativePath(profileTemplate));
                        imports.Add(profileTemplate.ClassName);
                    }

                    if (regionName == LayoutRegions.Header &&
                        ExecutionContext.Settings.GetAngularSettings().EnableThemeToggle() &&
                        GetTemplate<ITemplate>(ThemeServiceTemplate.TemplateId, new TemplateDiscoveryOptions { TrackDependency = false, ThrowIfNotFound = false }) is { } themeService)
                    {
                        file.AddImport("inject", "@angular/core");
                        file.AddImport("ThemeService", this.GetRelativePath(themeService));
                        file.Classes.First(c => c.Name == ClassName).AddField("theme", "ThemeService", field => field.WithValue("inject(ThemeService)"));
                    }

                    foreach (var (name, moduleSpecifier) in _componentImports)
                    {
                        file.AddImport(name, moduleSpecifier);
                        if (!imports.Contains(name))
                        {
                            imports.Add(name);
                        }
                    }

                    var @class = file.Classes.First(c => c.Name == ClassName);
                    @class.AddDecorator("Component", component =>
                    {
                        var obj = new TypescriptVariableObject
                        {
                            Indentation = TypescriptFile.Indentation
                        };
                        obj.AddField("selector", $"'{Selector}'");
                        obj.AddField("standalone", "true");
                        obj.AddField("imports", $"[{string.Join(", ", imports)}]");
                        obj.AddField("templateUrl", $"'{LayoutRegions.FileName(Model)}.html'");
                        obj.AddField("styleUrls", $"['{LayoutRegions.FileName(Model)}.scss']");
                        component.AddArgument(obj.GetText(""));
                    });
                });
        }

        private readonly List<(string Name, string ModuleSpecifier)> _componentImports = [];

        /// <summary>
        /// Adds a standalone import to the region component's <c>imports</c>, for a module that seeds the region's
        /// markup (such as Intent.Angular.Authentication's user menu in the Profile region). The file is once-off, so
        /// this only has an effect when it is first created.
        /// </summary>
        public void AddComponentImport(string name, string moduleSpecifier)
        {
            if (!_componentImports.Any(x => x.Name == name))
            {
                _componentImports.Add((name, moduleSpecifier));
            }
        }

        public string ClassName => LayoutRegions.ComponentClassName(Model);

        public string Selector => LayoutRegions.Selector(Model);

        [IntentManaged(Mode.Fully)]
        public TypescriptFile TypescriptFile { get; }

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                overwriteBehaviour: OverwriteBehaviour.OverwriteDisabled,
                fileName: LayoutRegions.FileName(Model),
                relativeLocation: LayoutRegions.RelativeLocation(Model),
                className: ClassName);
        }

        [IntentManaged(Mode.Fully)]
        public override string TransformText()
        {
            return TypescriptFile.ToString();
        }
    }
}
