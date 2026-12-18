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

        private static string GetSider(LayoutModel layout)
        {
            // A Page whose route has parameters can't be a menu entry: there is nothing to fill them with.
            var links = layout.InternalElement.AssociatedElements
                .Where(end => end.IsNavigationTargetEndModel() && end.TypeReference?.Element?.IsPageModel() == true)
                .Where(end => !end.TypeReference.Element.AsPageModel().GetAngularRoute().Contains('{'))
                .Select(end =>
                {
                    var page = end.TypeReference.Element.AsPageModel();
                    var title = page.HasPage() ? page.GetPage().Title() : null;
                    var label = !string.IsNullOrWhiteSpace(title) ? title : page.Name.ToSentenceCase();
                    return $"""    <li><a routerLink="/{page.GetAngularRoute().TrimStart('/')}" routerLinkActive="active">{label}</a></li>""";
                })
                .ToList();
            if (links.Count == 0)
            {
                links.Add("""    <li><a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Home</a></li>""");
            }

            return $"""
                <nav class="layout-sider">
                  <ul>
                {string.Join(System.Environment.NewLine, links)}
                  </ul>
                </nav>
                """;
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
