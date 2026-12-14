using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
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
