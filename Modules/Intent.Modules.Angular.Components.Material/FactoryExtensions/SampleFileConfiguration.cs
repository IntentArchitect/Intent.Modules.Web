using System;
using System.Linq;
using System.Text.RegularExpressions;
using Intent.Engine;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Settings;
using Intent.Modules.Angular.Templates.Component.ComponentStyle;
using Intent.Modules.Angular.Templates.Component.LayoutComponentHtml;
using Intent.Modules.Angular.Templates.Component.LayoutComponentStyle;
using Intent.Modules.Angular.Templates.Component.LayoutComponentTypescript;
using Intent.Modules.Angular.Templates.Core.Main;
using Intent.Modules.Angular.Templates.Core.StylesDotScssFile;
using Intent.Modules.Common;
using Intent.Modules.Common.Html.Templates;
using Intent.Modules.Common.Plugins;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;
using static System.Net.Mime.MediaTypeNames;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.Angular.Components.Material.FactoryExtensions
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class SampleFileConfiguration : FactoryExtensionBase
    {
        public override string Id => "Intent.Angular.Components.Material.SampleFileConfiguration";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 1000;

        protected override void OnAfterTemplateRegistrations(IApplication application)
        {
            UpdateLayoutHtml(application);
            UpdateLayoutStyle(application);
            UpdateLayoutTypescript(application);

            UpdateCoreStyles(application);

            UpdateSampleDefaults(application);
        }

        private static void UpdateLayoutHtml(IApplication application)
        {
            var layoutTemplates = application.FindTemplateInstances<LayoutComponentHtmlTemplate>(LayoutComponentHtmlTemplate.TemplateId).ToList();

            // A Layout with Header, Sider or Footer Regions gets the toolbar/sidenav shell hosting their components,
            // as Intent.Blazor.Components.MudBlazor does for its layout.
            foreach (var template in layoutTemplates.Where(t => HasShellRegions(t.Model)))
            {
                template.SetContent(GetRegionShellHtml(template.Model));
            }

            if (layoutTemplates.Any(t => IsSampleMainLayout(t.LayoutName, t.Model)))
            {
                var mainTemplate = layoutTemplates.First(t => IsSampleMainLayout(t.LayoutName, t.Model));
                mainTemplate.SetContent(MainLayoutDefaultHtml);
            }
        }

        private static void UpdateLayoutStyle(IApplication application)
        {
            var layoutTemplates = application.FindTemplateInstances<LayoutComponentStyleTemplate>(LayoutComponentStyleTemplate.TemplateId).ToList();

            foreach (var template in layoutTemplates.Where(t => HasShellRegions(t.Model)))
            {
                template.SetContent(RegionShellStyle);
            }

            if (layoutTemplates.Any(t => IsSampleMainLayout(t.LayoutName, t.Model)))
            {
                var mainTemplate = layoutTemplates.First(t => IsSampleMainLayout(t.LayoutName, t.Model));
                mainTemplate.SetContent(MainLayoutDefaulStyle);
            }
        }

        /// <summary>
        /// The Material modules a layout's HTML can use, in the order they are imported, each with the markup that
        /// needs it.
        /// </summary>
        private static readonly (Regex Usage, string Module, string Path)[] LayoutMaterialModules =
        {
            (new Regex(@"<mat-sidenav\b", RegexOptions.Compiled), "MatSidenavModule", "@angular/material/sidenav"),
            (new Regex(@"<mat-toolbar\b", RegexOptions.Compiled), "MatToolbarModule", "@angular/material/toolbar"),
            (new Regex(@"<mat-icon\b", RegexOptions.Compiled), "MatIconModule", "@angular/material/icon"),
            (new Regex(@"\bmat-(?:icon-|raised-|flat-|stroked-|mini-)?(?:button|fab)\b", RegexOptions.Compiled), "MatButtonModule", "@angular/material/button"),
            (new Regex(@"<mat-(?:nav-|action-|selection-)?list\b|\bmat-list-item\b", RegexOptions.Compiled), "MatListModule", "@angular/material/list"),
        };

        /// <summary>
        /// Imports the Material modules each layout's HTML uses. The layout HTML is once-off, so this reads the file
        /// on disk when there is one and the HTML about to be created otherwise. Deciding from the model instead
        /// broke upgraded layouts: an old Main layout's HTML uses mat-nav-list, but once its 1.x regions became
        /// Regions it no longer counted as the sample layout and lost MatListModule.
        /// </summary>
        private static void UpdateLayoutTypescript(IApplication application)
        {
            var htmlTemplates = application.FindTemplateInstances<LayoutComponentHtmlTemplate>(LayoutComponentHtmlTemplate.TemplateId).ToList();

            foreach (var template in application.FindTemplateInstances<LayoutComponentTypescriptTemplate>(LayoutComponentTypescriptTemplate.TemplateId))
            {
                var htmlTemplate = htmlTemplates.FirstOrDefault(t => t.Model.Id == template.Model.Id);
                if (htmlTemplate is null)
                {
                    continue;
                }

                var html = htmlTemplate.TryGetExistingFileContent(out var existing) ? existing : htmlTemplate.TransformText();
                foreach (var (usage, module, path) in LayoutMaterialModules.Where(m => m.Usage.IsMatch(html)))
                {
                    template.TypescriptFile.AddImport(module, path);
                    template.AddImports(module);
                }
            }
        }

        /// <summary>The inline sample shell is for a Main layout with no regions of its own to host.</summary>
        private static bool IsSampleMainLayout(string layoutName, LayoutModel layout)
        {
            return layoutName.Equals("main", StringComparison.CurrentCultureIgnoreCase) && !HasShellRegions(layout);
        }

        private static bool HasShellRegions(LayoutModel layout)
        {
            return LayoutRegions.Of(layout, LayoutRegions.Header) is not null
                || LayoutRegions.Of(layout, LayoutRegions.Sider) is not null
                || LayoutRegions.Of(layout, LayoutRegions.Footer) is not null;
        }

        private static string GetRegionShellHtml(LayoutModel layout)
        {
            string Tag(string regionName, string indent, string cssClass = null)
            {
                var region = LayoutRegions.Of(layout, regionName);
                if (region is null)
                {
                    return string.Empty;
                }

                var selector = LayoutRegions.Selector(region);
                var classAttribute = cssClass is null ? string.Empty : $@" class=""{cssClass}""";
                return $"{indent}<{selector}{classAttribute}></{selector}>{Environment.NewLine}";
            }

            var hasSider = LayoutRegions.Of(layout, LayoutRegions.Sider) is not null;
            var menuButton = hasSider
                ? @"  <button mat-icon-button (click)=""drawer.toggle()"" aria-label=""Toggle menu"">
    <mat-icon>menu</mat-icon>
  </button>
"
                : string.Empty;
            var sidenav = hasSider
                ? $@"  <mat-sidenav #drawer mode=""side"" opened class=""app-sidebar"">
{Tag(LayoutRegions.Sider, "    ")}  </mat-sidenav>

"
                : string.Empty;

            return $@"<mat-toolbar color=""primary"" class=""app-header"">
{menuButton}{Tag(LayoutRegions.Header, "  ", "app-header-region")}</mat-toolbar>

<mat-sidenav-container class=""app-layout"">
{sidenav}  <mat-sidenav-content class=""app-content"">
    <router-outlet></router-outlet>
{Tag(LayoutRegions.Footer, "    ")}  </mat-sidenav-content>
</mat-sidenav-container>
";
        }

        private const string RegionShellStyle = @"// Default Layout Styles. This can overridden or modified as needed manually or using AI

:host {
  display: flex;
  flex-direction: column;
  height: 100vh;
  overflow: hidden;
}

.app-header {
  flex: 0 0 auto;
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.app-header-region {
  flex: 1 1 auto;
}

.app-layout {
  flex: 1 1 auto;
}

.app-sidebar {
  width: 240px;
}

.app-content {
  display: flex;
  flex-direction: column;
  min-height: 100%;
}
";

        private static void UpdateCoreStyles(IApplication application)
        {
            var stylesTemplate = application.FindTemplateInstance<StylesDotScssFileTemplate>(StylesDotScssFileTemplate.TemplateId);
            if (stylesTemplate is null)
            {
                // Use Custom Stylesheets: the application provides its own styles.scss.
                return;
            }

            var content = CoreStyleDefaultContent;
            if (application.Settings.GetAngularSettings().EnableThemeToggle())
            {
                // The ThemeService sets data-theme="dark" on <html> (and color-scheme), switching Material's colours.
                content = content.TrimEnd() + Environment.NewLine + Environment.NewLine + """
                    // Dark theme, applied when the ThemeService sets data-theme="dark" on <html>.
                    $my-dark-theme: mat.m2-define-dark-theme((
                      color: (primary: $my-primary, accent: $my-accent)
                    ));

                    html[data-theme='dark'] {
                      color-scheme: dark;
                      @include mat.all-component-colors($my-dark-theme);
                    }

                    """;
            }

            stylesTemplate.SetContent(content);
        }

        private static void UpdateSampleDefaults(IApplication application)
        {
            var sampleComponentNames = new[]
            {
                "home",
                "examplepage"
            };

            application.FindTemplateInstances<ComponentStyleTemplate>(ComponentStyleTemplate.TemplateId)
                .Where(t => sampleComponentNames.Contains(t.ComponentName.ToLower()))
                .ToList()
                .ForEach(t =>
                {
                    t.SetContent(GetTemplateStyleContent(t.ComponentName.ToLower()));
                });
        }

        private static string GetTemplateStyleContent(string componentName) => componentName switch
        {
            "home" => HomeDefaultStyle,
            "examplepage" => ExamplePageDefaultStyle,
            _ => string.Empty
        };

        private const string MainLayoutDefaultHtml = @"
<mat-toolbar color=""primary"" class=""app-header"">
  <button mat-icon-button (click)=""drawer.toggle()"" aria-label=""Toggle menu"">
    <mat-icon>menu</mat-icon>
  </button>
  <a routerLink=""/"" class=""home-link"" mat-button>
    <mat-icon>home</mat-icon>
    <span>Home</span>
  </a>
</mat-toolbar>

<mat-sidenav-container class=""app-layout"">
  <mat-sidenav #drawer mode=""side"" opened class=""app-sidebar"">
    <mat-nav-list>
      <a mat-list-item routerLink=""/example-page/ModeledRoute"" routerLinkActive=""active"">
        <mat-icon matListItemIcon>text_rotation_none</mat-icon>
        <span matListItemTitle>Example Page</span>
      </a>
    </mat-nav-list>
  </mat-sidenav>

  <mat-sidenav-content class=""app-content"">
    <router-outlet></router-outlet>
  </mat-sidenav-content>
</mat-sidenav-container>";

        private const string MainLayoutDefaulStyle = @"// Default Layout Styles. This can overridden or modified as needed manually or using AI

@use '../../../theme' as theme;

:host {
  display: block;
  height: 100vh;
  overflow: hidden;
}

.app-header {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  height: 64px;
  z-index: 1001;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15);
  background: linear-gradient(135deg, #{theme.$primary-color} 0%, #{theme.$primary-light} 100%) !important;
  display: flex;
  align-items: center;
  padding: 0 1rem;
  gap: 0.75rem;
}

.menu-toggle {
  cursor: pointer;
  padding: 0.5rem;
  display: flex;
  align-items: center;
  color: white;
  
  svg {
    display: block;
  }
}

.sidebar-toggle {
  display: none;
}

.home-link {
  color: white;
  text-decoration: none;
  padding: 0.5rem 1rem;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  border-radius: 4px;
  transition: background-color 0.2s;
  
  &:hover {
    background-color: rgba(255, 255, 255, 0.1);
  }

  span {
    font-size: 1.1rem;
    font-weight: 600;
  }
}

.app-layout {
  height: 100vh;
  padding-top: 64px;
  display: flex;
}

.app-sidebar {
  width: 260px;
  background: linear-gradient(180deg, rgba(theme.$primary-color, 0.03) 0%, rgba(theme.$primary-light, 0.05) 100%);
  border-right: 2px solid rgba(theme.$primary-color, 0.2);
  overflow-y: auto;
  overflow-x: hidden;
  z-index: 1000;
  margin-top: 64px;
  height: calc(100% - 64px);

  mat-nav-list {
    padding-top: 1rem;
  }
}

.sidebar-nav {
  padding-top: 1.5rem;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 0.75rem 1.5rem;
  margin: 0.125rem 1rem;
  border-radius: 8px;
  color: #555;
  text-decoration: none;
  font-weight: 500;
  font-size: 1rem;
  transition: all 0.2s;

  svg {
    color: #666;
    flex-shrink: 0;
  }

  &:hover {
    background-color: rgba(theme.$primary-color, 0.08);
    color: #{theme.$primary-color};

    svg {
      color: #{theme.$primary-color};
    }
  }

  &.active {
    background-color: rgba(theme.$primary-color, 0.12);
    color: #{theme.$primary-color};
    font-weight: 600;

    svg {
      color: #{theme.$primary-color};
    }
  }
}

.app-content {
  flex: 1;
  height: 100%;
  overflow: auto;
}

@media (max-width: 768px) {
  .app-sidebar {
    position: fixed;
    left: -260px;
    top: 64px;
    height: calc(100vh - 64px);
    z-index: 1000;
    transition: left 0.3s;
  }

  .sidebar-toggle:checked ~ .app-layout .app-sidebar {
    left: 0;
  }
}";

        private const string HomeDefaultStyle = @"// Default Home Component Styles. This can overridden or modified as needed manually or using AI
@use '../../../theme' as *;

:host {
  display: block;
  height: 100%;
  overflow: hidden;
}

.home-container {
  @include page-container;
}

// Override icon badge with accent color
.icon-badge {
  background: $accent-gradient;
  box-shadow: 0 8px 20px rgba($accent-color, 0.3);
}

// Override info-display to use accent color
.info-display {
  background: linear-gradient(135deg, rgba($accent-color, 0.08) 0%, rgba($accent-light, 0.12) 100%);
  border-left: 4px solid $accent-color;
}

// Component-specific description override
.description {
  font-size: 1.2rem;
  color: $text-primary;

  strong {
    color: #2c2c2c;
    font-weight: 700;
  }
}

.docs-button {
  display: inline-flex;
  align-items: center;
  gap: $spacing-xs;
  background: $primary-gradient;
  color: white;
  padding: $spacing-sm $spacing-lg;
  border-radius: $radius-lg;
  font-size: 1.1rem;
  font-weight: 600;
  text-decoration: none;
  transition: all $transition-normal ease;
  box-shadow: $shadow-primary-md;

  svg {
    flex-shrink: 0;
  }

  &:hover {
    transform: translateY(-2px);
    box-shadow: $shadow-primary-lg;
    background: $primary-gradient-dark;
  }

  &:active {
    transform: translateY(0);
  }
}";

        private const string ExamplePageDefaultStyle = @"// Default Home Component Styles. This can overridden or modified as needed manually or using AI
// Default Example Component Styles. This can overridden or modified as needed manually or using AI
@use '../../../theme' as *;

:host {
  display: block;
  height: 100%;
  overflow: hidden;
}

.example-container {
  @include page-container;
}

// Override icon badge with accent color (same as home page)
.icon-badge {
  background: $accent-gradient;
  box-shadow: 0 8px 20px rgba($accent-color, 0.3);
}

// Component-specific param display
.param-display {
  @include info-display;
  flex-wrap: wrap;
  gap: 0.5rem;
  background: linear-gradient(135deg, rgba($accent-color, 0.08) 0%, rgba($accent-light, 0.12) 100%);
  border-left: 4px solid $accent-color;
}

.param-label {
  font-weight: 600;
  color: $primary-color;
  font-size: 1.1rem;
}

.param-value {
  font-size: 1.5rem;
  font-weight: 700;
  color: $primary-light;
  font-family: 'Courier New', monospace;
  background: white;
  padding: $spacing-xs $spacing-md;
  border-radius: $radius-md;
  box-shadow: $shadow-sm;
}";

        private const string CoreStyleDefaultContent = @"// You can add global styles to this file, and also import other style files 

@use '@angular/material' as mat;
@use './theme' as *;

// Self-hosted fonts: Material Icons for <mat-icon>, Roboto for Material's typography
@use 'material-icons/iconfont/filled';
@use '@fontsource/roboto/300' as roboto-300;
@use '@fontsource/roboto/400' as roboto-400;
@use '@fontsource/roboto/500' as roboto-500;
@use '@fontsource/roboto/700' as roboto-700;

// Include Material core styles
@include mat.core();

// Include theme styles for all components
@include mat.all-component-themes($my-theme);

body { 
  margin: 0;
  overflow: hidden;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', 'Oxygen', 'Ubuntu', 'Cantarell', 'Fira Sans', 'Droid Sans', 'Helvetica Neue', sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
}

// Common page component styles
.page-container {
  @include page-container;
}

.content-wrapper {
  width: 100%;
  max-width: 800px;
  text-align: center;
  flex-shrink: 1;
  min-height: 0;
}

.icon-badge {
  width: 80px;
  height: 80px;
  background: $primary-gradient;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 0 auto $spacing-xl;
  color: white;
  box-shadow: $shadow-primary;
}

.page-title {
  font-size: 2.5rem;
  font-weight: 700;
  color: $primary-color;
  margin: 0 0 $spacing-xl 0;
  text-align: center;
  line-height: 1.2;

  @media (max-width: 768px) {
    font-size: 2rem;
  }
}

.description {
  font-size: 1.1rem;
  color: $text-secondary;
  line-height: 1.8;
  margin-bottom: $spacing-xl;
  text-align: center;

  strong {
    font-weight: 600;
    color: $primary-color;
  }

  code {
    background: #f5f5f5;
    padding: 0.2rem $spacing-xs;
    border-radius: $radius-sm;
    color: $primary-color;
    font-family: 'Courier New', monospace;
    font-size: 0.95em;
  }
}

.info-box {
  background: #fff8e1;
  border-left: 4px solid #ffc107;
  padding: $spacing-lg;
  border-radius: $radius-lg;
  color: $text-muted;

  strong {
    color: #f57c00;
    display: block;
    margin-bottom: $spacing-xs;
    font-size: 1.1rem;
  }

  p {
    margin: 0;
    line-height: 1.6;
  }

  code {
    background: rgba(0, 0, 0, 0.05);
    padding: 0.2rem 0.4rem;
    border-radius: 3px;
    font-family: 'Courier New', monospace;
    font-size: 0.9em;
  }
}

.info-display {
  @include info-display;
}

// Common card container styles
.card-container {
  display: flex;
  justify-content: center;
  padding: 24px;
}

.card-content {
  width: 100%;
  max-width: 960px;
  display: flex;
  flex-direction: column;
  gap: 16px;
  padding: 24px;
}

// Common error message styles
.error-message {
  color: $warn-color;
  background-color: $warn-light;
  border-radius: $radius-sm;
  padding: 8px 12px;
  font-size: 14px;
}

// Common loading overlay styles
.loading-overlay {
  position: absolute;
  inset: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: rgba(255, 255, 255, 0.7);
}

// Common no results / empty state styles
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 32px 16px;
  color: rgba(0, 0, 0, 0.54);

  mat-icon {
    font-size: 40px;
    width: 40px;
    height: 40px;
  }
}

// Common table container styles
.table-container {
  position: relative;
  overflow: auto;
  border-radius: $radius-sm;

  &.loading {
    pointer-events: none;
    opacity: 0.8;
  }
}

// Utility classes
.pa-4 { padding: 1.5rem !important; }
.mb-4 { margin-bottom: 1.5rem !important; }
.mr-1 { margin-right: 0.25rem !important; }
.mr-2 { margin-right: 0.5rem !important; }
.my-4 { margin-top: 1rem !important; margin-bottom: 1rem !important; }
.w-100 { width: 100%; }
.text-white { color: white; }
.font-weight-bold { font-weight: 600; }
.opacity-90 { opacity: 0.9; }

// Gradient header card
.ux-gradient-primary {
  background: linear-gradient(135deg, #{$primary-color} 0%, #{$primary-light} 100%);
  color: white;
  border: none;
  box-shadow: 0 4px 12px rgba(25, 118, 210, 0.3);
}

// Fade in animation
@keyframes fadeInUp {
  from {
    opacity: 0;
    transform: translateY(20px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.ux-fade-in-up {
  animation: fadeInUp 0.5s ease-out forwards;
}

// Header content styling
.header-content {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.title-row {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  
  mat-icon {
    font-size: 32px;
    width: 32px;
    height: 32px;
  }
}

.subtitle-row {
  font-size: 1rem;
  line-height: 1.5;
}

// Button row
.button-row {
  display: flex;
  gap: 0.5rem;
  flex-wrap: wrap;
  align-items: center;
}

// Status chips
.chip-success {
  background-color: #c8e6c9 !important;
  color: #2e7d32 !important;
}

.chip-error {
  background-color: #ffcdd2 !important;
  color: #c62828 !important;
}

// Loading container
.loading-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 3rem;
  color: rgba(0, 0, 0, 0.54);
}

.mt-2 { margin-top: 0.5rem !important; }";

    }
}