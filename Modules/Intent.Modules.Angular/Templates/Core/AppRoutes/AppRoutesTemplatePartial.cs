using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Exceptions;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Templates.Component.ComponentTypeScript;
using Intent.Modules.Angular.Templates.Component.LayoutComponentTypescript;
using Intent.Modules.Angular.Templates.Core.AreaProviders;
using Intent.Modules.Angular.Templates.Core.AreaRoutes;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;
using Intent.Utils;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplatePartial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Core.AppRoutes
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public partial class AppRoutesTemplate : TypeScriptTemplateBase<object>, ITypescriptFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Core.AppRoutes";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully, Body = Mode.Ignore)]
        public AppRoutesTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
            ExecutionContext.EventDispatcher.Subscribe<ComponentCreatedEvent>(HandleComponenetCreatedEvent);

            var userInterface = ExecutionContext.MetadataManager.UserInterface(ExecutionContext.GetApplicationConfig().Id);
            _areas = AngularAreas.GetAreas(userInterface);
            _areaByPageId = _areas.SelectMany(area => area.Pages.Select(page => (page.Id, Area: area))).ToDictionary(x => x.Id, x => x.Area);

            if (_areas.Count > 0)
            {
                // Before areas the first Layout wrapped every Page, so the first area quietly takes it off the others.
                foreach (var layout in userInterface.GetLayoutModels().Where(layout => _areas.All(area => area.Layout.Id != layout.Id)))
                {
                    Logging.Log.Warning($"Intent.Angular: the Layout '{layout.Name}' wraps no Pages, so nothing renders inside it. Once a Layout wraps Pages, each Page renders in the Layout in its own folder or the nearest folder above it, and a Page with none renders with no Layout. Move '{layout.Name}' into the folder of the Pages it should wrap, or delete it.");
                }
            }

            TypescriptFile = new TypescriptFile(this.GetFolderPath(), this)
                .AddImport("Routes", "@angular/router")
                .AddVariable("routes", "Routes", @var =>
                {
                    var.Export().Const();
                    var.WithArrayValue();
                });

            if (_areas.Count > 0)
            {
                // Every template exists by now, so the Layouts' and the area files' paths are known.
                TypescriptFile.OnBuild(_ => AddAreaRoutes());
            }
        }

        private void HandleComponenetCreatedEvent(ComponentCreatedEvent @event)
        {
            TypescriptVariableObject route = null;

            if (_areaByPageId.TryGetValue(@event.Model.Id, out var area))
            {
                // The Page is a child of its Layout's route, in the area's own routes file, and loads lazily on its own
                // the first time it is opened. Not a dependency of either template, or it would be imported and load
                // eagerly.
                var componentTemplate = this.GetTemplate<ComponentTypeScriptTemplate>(ComponentTypeScriptTemplate.TemplateId, @event.Model, Untracked);
                var areaRoutes = GetAreaRoutesTemplate(area);
                route = areaRoutes.AddRoute(area.GetChildPath(@event.Model));
                route.AddField("loadComponent", $"() => import('{areaRoutes.GetRelativePath(componentTemplate)}').then(m => m.{@event.ComponentName})");
            }
            else
            {
                var componentTemplate = this.GetTemplate<ComponentTypeScriptTemplate>(ComponentTypeScriptTemplate.TemplateId, @event.Model);

                // should definitely be an array
                if (TypescriptFile.Variables.FirstOrDefault(v => v.Name == "routes")?.Value is not TypescriptVariableArray array)
                {
                    return;
                }

                var path = AngularAreas.ToAngularPath(@event.Route);
                array.AddObject(obj =>
                {
                    obj.WithFieldsSeparated(TypescriptCodeSeparatorType.None);
                    obj.AddField("path", $"'{path}'");
                    route = obj;
                });
                TypescriptFile.AddImport(@event.ComponentName, this.GetRelativePath(componentTemplate));
                _sortKeyByRoute[route] = AngularRouteOrder.Rank(path) == 2 ? (3, 0) : (0, AngularRouteOrder.Rank(path));
                route.AddField("component", @event.ComponentName);
            }

            _routesByPageId[@event.Model.Id] = (@event.Model, route);
            foreach (var decorator in _routeDecorators)
            {
                decorator(@event.Model, route);
            }
        }

        private void AddAreaRoutes()
        {
            var array = (TypescriptVariableArray)TypescriptFile.Variables.Single(v => v.Name == "routes").Value;

            // Pages in different areas end up in different files, where Angular can't tell they clash: only the first
            // would ever show.
            var clash = ExecutionContext.MetadataManager.UserInterface(ExecutionContext.GetApplicationConfig().Id)
                .GetPageModels()
                .GroupBy(AngularAreas.GetAngularPath)
                .FirstOrDefault(group => group.Count() > 1);
            if (clash != null)
            {
                var pages = clash.ToList();
                throw new ElementException(pages[1].InternalElement,
                    $"\"{pages[0].Name}\" and \"{pages[1].Name}\" both have the Route /{clash.Key}, so only one of them can show. Change one of their Routes.");
            }

            foreach (var area in _areas)
            {
                var layoutTemplate = this.GetTemplate<ITypescriptFileBuilderTemplate>(LayoutComponentTypescriptTemplate.TemplateId, area.Layout, Untracked);
                var layoutClass = layoutTemplate.TypescriptFile.Classes.First().Name;
                var areaRoutes = GetAreaRoutesTemplate(area);
                var areaProviders = this.GetTemplate<AreaProvidersTemplate>(AreaProvidersTemplate.TemplateId, area.Layout, Untracked);

                TypescriptFile.AddImport(areaProviders.ProvidersVariableName, this.GetRelativePath(areaProviders));

                TypescriptVariableObject route = null;
                array.AddObject(obj =>
                {
                    obj.WithFieldsSeparated(TypescriptCodeSeparatorType.None);
                    obj.AddField("path", $"'{area.Prefix}'");
                    obj.AddField("loadComponent", $"() => import('{this.GetRelativePath(layoutTemplate)}').then(m => m.{layoutClass})");
                    obj.AddField("loadChildren", $"() => import('{this.GetRelativePath(areaRoutes)}').then(m => m.{areaRoutes.RoutesVariableName})");
                    obj.AddField("providers", areaProviders.ProvidersVariableName);
                    route = obj;
                });

                // Angular matches an area's route even when none of its children matches the URL of the prefix alone,
                // and shows the Layout empty. Without a Page there, only match URLs that go past the prefix, so that
                // one falls through to the Page not found like any other unknown URL.
                if (!area.HasPageAtPrefix)
                {
                    route.AddField("canMatch", $"[(_route, segments) => segments.length > {area.PrefixSegmentCount}]");
                }

                // Areas with a prefix, the longest first, then pathless ones, the one holding the catch-all last.
                _sortKeyByRoute[route] = area.Prefix.Length > 0
                    ? (1, -area.PrefixSegmentCount)
                    : (2, area.Pages.Any(page => AngularAreas.GetAngularPath(page) == "**") ? 1 : 0);

                foreach (var decorator in _areaRouteDecorators)
                {
                    decorator(area, route);
                }
            }
        }

        private AreaRoutesTemplate GetAreaRoutesTemplate(AreaModel area) =>
            this.GetTemplate<AreaRoutesTemplate>(AreaRoutesTemplate.TemplateId, area.Layout, Untracked);

        // The Layouts, area routes and Pages in areas load lazily, so they must not be dependencies: a TypeScript
        // template imports its dependencies.
        private static readonly TemplateDiscoveryOptions Untracked = new() { TrackDependency = false };

        private readonly IReadOnlyList<AreaModel> _areas;
        private readonly Dictionary<string, AreaModel> _areaByPageId;
        private readonly Dictionary<string, (PageModel Page, TypescriptVariableObject Route)> _routesByPageId = new();
        private readonly List<Action<PageModel, TypescriptVariableObject>> _routeDecorators = [];
        private readonly List<Action<AreaModel, TypescriptVariableObject>> _areaRouteDecorators = [];

        // Where each route of app.routes.ts goes once Layouts wrap Pages: (group, order within the group).
        private readonly Dictionary<TypescriptVariableValue, (int Group, int Order)> _sortKeyByRoute = new();

        /// <summary>
        /// The route object generated for <paramref name="page"/>, or null when it has none (yet). It is in
        /// <c>app.routes.ts</c>, or in its area's routes file when a Layout wraps the Page. One object per Page, with
        /// <c>path</c> and either <c>component</c>, or <c>loadComponent</c> when a Layout wraps the Page.
        /// </summary>
        public TypescriptVariableObject? GetRouteFor(PageModel page) =>
            _routesByPageId.TryGetValue(page.Id, out var route) ? route.Route : null;

        /// <summary>
        /// Runs <paramref name="decorator"/> on every Page's route object, those already built and those built later,
        /// so a factory extension can add fields such as <c>canActivate</c> and <c>data</c> whatever the order
        /// templates are built in. Import what the added fields need with <see cref="AddImportForRoute"/>: a Page a
        /// Layout wraps has its route in its area's routes file.
        /// </summary>
        public void AddRouteDecorator(Action<PageModel, TypescriptVariableObject> decorator)
        {
            _routeDecorators.Add(decorator);
            foreach (var (page, route) in _routesByPageId.Values)
            {
                decorator(page, route);
            }
        }

        /// <summary>
        /// Runs <paramref name="decorator"/> on the route of every Layout that wraps Pages, in <c>app.routes.ts</c>, so a
        /// factory extension can add fields such as <c>canActivate</c> that apply to all of the Layout's Pages. The
        /// routes are built with the file, after every factory extension has registered. Import what the added fields
        /// need into this template's <see cref="TypescriptFile"/>.
        /// </summary>
        public void AddAreaRouteDecorator(Action<AreaModel, TypescriptVariableObject> decorator)
        {
            _areaRouteDecorators.Add(decorator);
        }

        /// <summary>
        /// Imports <paramref name="name"/> from <paramref name="source"/> into the file that holds
        /// <paramref name="page"/>'s route: <c>app.routes.ts</c>, or its area's routes file.
        /// </summary>
        public void AddImportForRoute(PageModel page, string name, ITemplate source)
        {
            if (_areaByPageId.TryGetValue(page.Id, out var area))
            {
                var areaRoutes = GetAreaRoutesTemplate(area);
                areaRoutes.TypescriptFile.AddImport(name, areaRoutes.GetRelativePath(source));
                return;
            }

            TypescriptFile.AddImport(name, this.GetRelativePath(source));
        }

        [IntentManaged(Mode.Fully)]
        public TypescriptFile TypescriptFile { get; }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TemplateFileConfig(
                fileName: $"app.routes",
                fileExtension: "ts"
            );
        }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            // With no Layout wrapping a Page the routes stay in the order the Pages were generated, as they always have:
            // ADO-2605 tracks putting the catch-all last there too.
            if (_areas.Count > 0)
            {
                // Angular takes the first route that matches: Pages with no Layout (their empty path after the rest),
                // then the areas, then a catch-all Page with no Layout, so it can't hide an area.
                var array = (TypescriptVariableArray)TypescriptFile.Variables.Single(v => v.Name == "routes").Value;
                var ordered = array.Items.OrderBy(item => _sortKeyByRoute.GetValueOrDefault(item)).ToList();
                array.Items.Clear();
                array.Items.AddRange(ordered);
            }

            return TypescriptFile.ToString();
        }
    }
}
