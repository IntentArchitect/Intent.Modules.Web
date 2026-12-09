using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Templates.Component.LayoutComponentHtml;
using Intent.Modules.Angular.Templates.Component.LayoutRegionTypeScript;
using Intent.Modules.Angular.Templates.Shared.IntentDecorators;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.Types.Api;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Component.LayoutComponentTypescript
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class LayoutComponentTypescriptTemplate : TypeScriptTemplateBase<Intent.Modelers.UI.Api.LayoutModel>, ITypescriptFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Component.LayoutComponentTypescript";

        private List<string> _additionalImports = new();

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public LayoutComponentTypescriptTemplate(IOutputTarget outputTarget, Intent.Modelers.UI.Api.LayoutModel model) : base(TemplateId, outputTarget, model)
        {
            AddImport("Component", "@angular/core");
            AddImport("OnInit", "@angular/core");

            AddTypeSource("Intent.Angular.HttpClients.DtoContract");
            AddTypeSource("Intent.Angular.HttpClients.PagedResult");
            AddTypeSource("Intent.Angular.HttpClients.HttpServiceProxy");
            AddTypeSource("Intent.Application.Dtos.DtoModel");
            AddTypeSource(TemplateId);

            AddImport("RouterOutlet", "@angular/router");
            AddImport("RouterLink", "@angular/router");

            TypescriptFile = new TypescriptFile(this.GetFolderPath(), this)
                .AddClass($"{LayoutName}Layout", @class =>
                {
                    @class.Export();
                    @class.AddDecorator("IntentMerge");



                }).AfterBuild(file =>
                {
                    var intentDecoratorTemplate = GetTemplate<TypeScriptTemplateBase<object>>(IntentDecoratorsTemplate.TemplateId);
                    file.AddImport("IntentIgnoreBody", this.GetRelativePath(intentDecoratorTemplate));
                    file.AddImport("IntentMerge", this.GetRelativePath(intentDecoratorTemplate));

                    var @class = file.Classes.First(c => c.Name == $"{LayoutName}Layout");
                    AddReferencedRegionComponents(file);
                    _additionalImports.Insert(0, "RouterLink");
                    _additionalImports.Insert(0, "RouterOutlet");

                    @class.AddDecorator("Component", component =>
                    {
                        var obj = new TypescriptVariableObject
                        {
                            Indentation = TypescriptFile.Indentation
                        };
                        obj.AddField("selector", $"'app-{LayoutName.ToKebabCase().ToLower()}'");
                        obj.AddField("standalone", "true");
                        obj.AddField("templateUrl", $"'{LayoutName.ToKebabCase()}.component.html'");
                        obj.AddField("styleUrls", $"['{LayoutName.ToKebabCase()}.component.scss']");
                        obj.AddField("imports", @$"[
    {string.Join(@",    
    ", _additionalImports)},
  ]");
                        component.AddArgument(obj.GetText(""));
                    });
                });
        }

        [IntentManaged(Mode.Fully)]
        public TypescriptFile TypescriptFile { get; }

        public string LayoutName
        {
            get
            {
                if (Model.Name.EndsWith("Layout", StringComparison.InvariantCultureIgnoreCase))
                {
                    return Model.Name.Substring(0, Model.Name.Length - "Layout".Length);
                }
                return Model.Name;
            }
        }

        [IntentManaged(Mode.Merge, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                overwriteBehaviour: OverwriteBehaviour.Always,
                fileName: $"{LayoutName.ToKebabCase()}.component",
                relativeLocation: $"{string.Join("/", Model.GetParentFolderNames().Select(f => f.ToKebabCase()))}/{LayoutName.ToKebabCase()}",
                className: $"{LayoutName}Layout"
            );
        }

        [IntentManaged(Mode.Fully)]
        public override string TransformText()
        {
            return TypescriptFile.ToString();
        }

        public void AddImports(string imports)
        {
            _additionalImports.Add(imports);
        }

        /// <summary>
        /// Imports the Layout's region components (see <see cref="LayoutRegionTypeScriptTemplate"/>) that its HTML
        /// uses. The layout HTML is once-off, so this reads the file on disk when there is one and the HTML about to
        /// be created otherwise: an existing layout whose HTML doesn't place a region yet doesn't import it.
        /// </summary>
        private void AddReferencedRegionComponents(TypescriptFile file)
        {
            var regions = Api.LayoutRegions.GeneratedOf(Model).ToList();
            if (regions.Count == 0 ||
                !TryGetTemplate<LayoutComponentHtmlTemplate>(LayoutComponentHtmlTemplate.TemplateId, Model, out var htmlTemplate))
            {
                return;
            }

            var html = htmlTemplate.TryGetExistingFileContent(out var existing) ? existing : htmlTemplate.TransformText();
            foreach (var region in regions)
            {
                // Check the HTML before looking the region's template up: looking it up makes it a dependency of this
                // file, which imports it whether or not the layout uses it (a Profile sits in the Header, not here).
                if (!html.Contains($"<{Api.LayoutRegions.Selector(region)}", StringComparison.Ordinal) ||
                    !TryGetTemplate<LayoutRegionTypeScriptTemplate>(LayoutRegionTypeScriptTemplate.TemplateId, region, out var regionTemplate))
                {
                    continue;
                }

                file.AddImport(regionTemplate.ClassName, this.GetRelativePath(regionTemplate));
                if (!_additionalImports.Contains(regionTemplate.ClassName))
                {
                    _additionalImports.Add(regionTemplate.ClassName);
                }
            }
        }
    }
}
