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

namespace Intent.Modules.Angular.Templates.Core.AreaRoutes
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class AreaRoutesTemplate : TypeScriptTemplateBase<Intent.Modelers.UI.Api.LayoutModel>, ITypescriptFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Core.AreaRoutes";

        // Where each route goes among its siblings, see AngularRouteOrder. Routes added another way count as normal.
        private readonly Dictionary<TypescriptVariableValue, int> _rankByRoute = new();

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public AreaRoutesTemplate(IOutputTarget outputTarget, Intent.Modelers.UI.Api.LayoutModel model) : base(TemplateId, outputTarget, model)
        {
            TypescriptFile = new TypescriptFile(this.GetFolderPath(), this)
                .AddImport("Routes", "@angular/router")
                .AddVariable(RoutesVariableName, "Routes", @var =>
                {
                    @var.Export().Const();
                    @var.WithArrayValue();
                });
        }

        /// <summary>The exported routes constant, e.g. <c>adminRoutes</c> for <c>AdminLayout</c>.</summary>
        public string RoutesVariableName => $"{LayoutRegions.LayoutName(Model).ToCamelCase(true)}Routes";

        /// <summary>
        /// Adds a child route at <paramref name="childPath"/> (relative to the area's prefix) and returns it, for the
        /// caller to add its <c>loadComponent</c> and any other fields. Imports those fields need go on this template's
        /// <see cref="TypescriptFile"/>.
        /// </summary>
        public TypescriptVariableObject AddRoute(string childPath)
        {
            var routes = (TypescriptVariableArray)TypescriptFile.Variables.Single(v => v.Name == RoutesVariableName).Value;
            TypescriptVariableObject route = null;
            routes.AddObject(obj =>
            {
                obj.WithFieldsSeparated(TypescriptCodeSeparatorType.None);
                obj.AddField("path", $"'{childPath}'");
                route = obj;
            });
            _rankByRoute[route] = AngularRouteOrder.Rank(childPath);
            return route;
        }

        [IntentManaged(Mode.Fully)]
        public TypescriptFile TypescriptFile { get; }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TypeScriptFileConfig(
                className: RoutesVariableName,
                fileName: $"{LayoutRegions.LayoutName(Model).ToKebabCase()}.routes",
                relativeLocation: "routes");
        }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            // Every Page has added its route by now (each does so before templates execute). The empty path and the
            // catch-all go last, the catch-all very last, so neither hides a sibling.
            var routes = (TypescriptVariableArray)TypescriptFile.Variables.Single(v => v.Name == RoutesVariableName).Value;
            var ordered = routes.Items.OrderBy(item => _rankByRoute.GetValueOrDefault(item)).ToList();
            routes.Items.Clear();
            routes.Items.AddRange(ordered);

            return TypescriptFile.ToString();
        }
    }
}
