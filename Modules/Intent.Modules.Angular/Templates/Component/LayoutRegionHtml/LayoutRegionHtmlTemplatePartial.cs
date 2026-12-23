using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Settings;
using Intent.Modules.Common;
using Intent.Modules.Common.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.ProjectItemTemplate.Partial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Component.LayoutRegionHtml
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    partial class LayoutRegionHtmlTemplate : IntentTemplateBase<RegionModel>
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.Component.LayoutRegionHtmlTemplate";

        [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
        public LayoutRegionHtmlTemplate(IOutputTarget outputTarget, RegionModel model) : base(TemplateId, outputTarget, model)
        {
        }

        /// <summary>
        /// The once-off HTML of a Layout's Header, Sider, Footer or Profile Region component. The Header shows the app
        /// name (and the Profile Region when the Layout has one), the Sider lists the Layout's Navigation targets, and
        /// the Footer and Profile are placeholders.
        /// </summary>
        private string _content;

        /// <summary>
        /// Replaces the default content, for a module that seeds the region's markup (such as
        /// Intent.Angular.Authentication's user menu in the Profile region). The file is once-off, so this only has
        /// an effect when it is first created.
        /// </summary>
        public void SetContent(string content)
        {
            _content = content;
        }

        private readonly List<Func<PageModel, IEnumerable<string>>> _menuEntryConditions = [];

        /// <summary>
        /// Limits who sees the Sider's menu entries, for a module such as Intent.Angular.Authentication.
        /// <paramref name="conditions"/> gets the Page an entry links to and returns the structural directive attributes
        /// (e.g. <c>*appHasRole="'Admin'"</c>) that must all pass for the entry to show. The module also has to import
        /// the directive into the region component. The file is once-off, so this only has an effect when it is first
        /// created.
        /// </summary>
        public void AddMenuEntryCondition(Func<PageModel, IEnumerable<string>> conditions)
        {
            _menuEntryConditions.Add(conditions);
        }

        /// <summary>The Pages the menu entries of a Sider link to. Empty for the other regions.</summary>
        public IReadOnlyList<PageModel> GetMenuPages()
        {
            return LayoutRegions.CanonicalName(Model) == LayoutRegions.Sider
                ? GetMenuEntries(LayoutRegions.LayoutOf(Model)).Where(entry => entry.Page is not null).Select(entry => entry.Page).ToList()
                : [];
        }

        private string GetContent()
        {
            if (_content is not null)
            {
                return _content;
            }

            var layout = LayoutRegions.LayoutOf(Model);
            return LayoutRegions.CanonicalName(Model) switch
            {
                LayoutRegions.Header => GetHeader(layout),
                LayoutRegions.Sider => GetSider(layout),
                LayoutRegions.Footer => """
                    <footer class="layout-footer">
                      <!-- Footer content -->
                    </footer>
                    """,
                LayoutRegions.Profile => """
                    <div class="layout-profile">
                      <!-- Profile menu -->
                    </div>
                    """,
                _ => string.Empty
            };
        }

        private string GetHeader(LayoutModel layout)
        {
            var profile = LayoutRegions.Of(layout, LayoutRegions.Profile);
            var profileLine = profile is not null
                ? $"{System.Environment.NewLine}  <{LayoutRegions.Selector(profile)}></{LayoutRegions.Selector(profile)}>"
                : string.Empty;
            // The ThemeService (Angular Settings: Enable Theme Toggle) switches between light and dark.
            var themeToggle = ExecutionContext.Settings.GetAngularSettings().EnableThemeToggle()
                ? System.Environment.NewLine + """  <button type="button" class="theme-toggle" (click)="theme.toggle()" [attr.aria-label]="theme.isDark() ? 'Switch to light theme' : 'Switch to dark theme'">{{ theme.isDark() ? '☀' : '☾' }}</button>"""
                : string.Empty;
            return $"""
                <header class="layout-header">
                  <span class="app-name">{ExecutionContext.GetApplicationConfig().Name}</span>{themeToggle}{profileLine}
                </header>
                """;
        }

        private string GetSider(LayoutModel layout)
        {
            var entries = GetMenuEntries(layout);
            var items = entries.Select(entry =>
            {
                // The root route is a prefix of every URL, and a Page listed above other entries (an area's home) is a
                // prefix of theirs: unless its path has to match exactly, it would stay highlighted on those Pages too.
                var exact = entry.Route.Length == 0 || entries.Any(other => other.Route.StartsWith($"{entry.Route}/", StringComparison.Ordinal))
                    ? " [routerLinkActiveOptions]=\"{ paths: 'exact', queryParams: 'ignored', matrixParams: 'ignored', fragment: 'ignored' }\""
                    : string.Empty;
                var link = $"""<a routerLink="/{entry.Route}" routerLinkActive="active"{exact}>{entry.Label}</a>""";
                return GetMenuItem(entry.Page, link);
            });

            return $"""
                <nav class="layout-sider">
                  <ul>
                {string.Join(System.Environment.NewLine, items)}
                  </ul>
                </nav>
                """;
        }

        private List<(PageModel Page, string Route, string Label)> GetMenuEntries(LayoutModel layout)
        {
            // A Page whose route has parameters can't be a menu entry: there is nothing to fill them with.
            var entries = layout.InternalElement.AssociatedElements
                .Where(end => end.IsNavigationTargetEndModel() && end.TypeReference?.Element?.IsPageModel() == true)
                .Where(end => !end.TypeReference.Element.AsPageModel().GetAngularRoute().Contains('{'))
                .Select(end =>
                {
                    var page = end.TypeReference.Element.AsPageModel();
                    var title = page.HasPage() ? page.GetPage().Title() : null;
                    var label = !string.IsNullOrWhiteSpace(title) ? title : page.Name.ToSentenceCase();
                    return (Page: page, Route: page.GetAngularRoute().TrimStart('/'), Label: label);
                })
                .ToList();
            if (entries.Count == 0)
            {
                var home = ExecutionContext.MetadataManager.UserInterface(ExecutionContext.GetApplicationConfig().Id)
                    .GetPageModels()
                    .FirstOrDefault(page => page.GetAngularRoute().TrimStart('/').Length == 0);
                entries.Add((home, string.Empty, "Home"));
            }

            return entries;
        }

        /// <summary>
        /// A menu entry's list item, carrying its conditions. An element takes only one structural directive, so each
        /// further condition wraps it in an <c>ng-container</c>.
        /// </summary>
        private string GetMenuItem(PageModel page, string link)
        {
            IReadOnlyList<string> conditions = page is null
                ? []
                : _menuEntryConditions.SelectMany(condition => condition(page)).Distinct().ToList();
            var attribute = conditions.Count > 0 ? $" {conditions[^1]}" : string.Empty;
            List<string> lines = [$"<li{attribute}>{link}</li>"];
            for (var i = conditions.Count - 2; i >= 0; i--)
            {
                lines = [$"<ng-container {conditions[i]}>", .. lines.Select(line => $"  {line}"), "</ng-container>"];
            }

            return string.Join(System.Environment.NewLine, lines.Select(line => $"    {line}"));
        }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            return new TemplateFileConfig(
                fileName: LayoutRegions.FileName(Model),
                fileExtension: "html",
                relativeLocation: LayoutRegions.RelativeLocation(Model),
                overwriteBehaviour: OverwriteBehaviour.OverwriteDisabled
            );
        }
    }
}
