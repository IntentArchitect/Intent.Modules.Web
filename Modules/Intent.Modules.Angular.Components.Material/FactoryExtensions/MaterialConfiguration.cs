using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Intent.Engine;
using Intent.Eventing;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Components.Material.Settings;
using Intent.Modules.Angular.Settings;
using Intent.Modules.Angular.Templates.Component.ComponentTypeScript;
using Intent.Modules.Angular.Templates.Core.AngularDotJsonFile;
using Intent.Modules.Angular.Templates.Core.ThemeDotScssFile;
using Intent.Modules.Common;
using Intent.Modules.Common.FileBuilders.DataFileBuilder;
using Intent.Modules.Common.Plugins;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Events;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;
using static System.Net.Mime.MediaTypeNames;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.Angular.Components.Material.FactoryExtensions
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class MaterialConfiguration : FactoryExtensionBase
    {
        public override string Id => "Intent.Angular.Components.Material.MaterialConfiguration";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 0;

        /// <summary>
        /// This is an example override which would extend the
        /// <see cref="ExecutionLifeCycleSteps.AfterTemplateRegistrations"/> phase of the Software Factory execution.
        /// See <see cref="FactoryExtensionBase"/> for all available overrides.
        /// </summary>
        /// <remarks>
        /// It is safe to update or delete this method.
        /// </remarks>
        protected override void OnAfterTemplateRegistrations(IApplication application)
        {
            PublishMaterialPackageDependencies(application);

            application.EventDispatcher.Publish(new NpmPackageDependency("material-icons", "^1.13.14"));
            application.EventDispatcher.Publish(new NpmPackageDependency("@fontsource/roboto", "^5.3.1"));
            AddFontStyles(application);

            application.EventDispatcher.Publish(new ServiceConfigurationRequestEvent("provideAnimations", "@angular/platform-browser/animations"));

            AddServiceErrorSnackBars(application);

            // only set all the content themes if both colors are not custom
            if (application.Settings.GetAngularSettings().PrimaryColor().AsEnum() != AngularSettingsExtensions.PrimaryColorOptionsEnum.Custom &&
                application.Settings.GetAngularSettings().AccentColor().AsEnum() != AngularSettingsExtensions.AccentColorOptionsEnum.Custom)
            {
                var themeTemplate = application.FindTemplateInstance<ThemeDotScssFileTemplate>(TemplateDependency.OnTemplate(ThemeDotScssFileTemplate.TemplateId));
                SetThemeContent(themeTemplate, application);
            }
        }

        /// <summary>
        /// The fonts are self-hosted from the npm packages above, with no fonts.googleapis.com links in index.html:
        /// Material Icons renders <c>&lt;mat-icon&gt;</c> ligatures and Roboto is Material's typography. Their stylesheets
        /// go in angular.json's build styles, which are regenerated on every run, so applications that install Material
        /// later, and those that use custom stylesheets, get them too. styles.scss is written only once, so it can't.
        /// </summary>
        private static void AddFontStyles(IApplication application)
        {
            string[] fontStyles =
            [
                "material-icons/iconfont/filled.css",
                "@fontsource/roboto/300.css",
                "@fontsource/roboto/400.css",
                "@fontsource/roboto/500.css",
                "@fontsource/roboto/700.css"
            ];

            var angularJson = application.FindTemplateInstance<AngularDotJsonFileTemplate>(AngularDotJsonFileTemplate.TemplateId);
            angularJson?.DataFile.AfterBuild(file =>
            {
                foreach (var project in GetValue(file.RootObject, "projects") is IDataFileObjectValue projects ? projects.Values : [])
                {
                    var options = GetValue(GetValue(GetValue(project, "architect"), "build"), "options");
                    if (GetValue(options, "styles") is not IDataFileArrayValue styles)
                    {
                        continue;
                    }

                    // Ahead of the application's own styles, so they can override the fonts.
                    for (var i = 0; i < fontStyles.Length; i++)
                    {
                        styles.WithValue(fontStyles[i], i);
                    }
                }
            });
        }

        // Not IDataFileObjectValue.TryGetValue: it returns false for a key that exists (ADO-2614).
        private static IDataFileValue GetValue(IDataFileValue parent, string key)
        {
            return parent is IDataFileObjectValue @object && @object.ContainsKey(key) ? @object[key] : null;
        }

        /// <summary>
        /// Shows a failed service call in a snack bar, as Intent.Blazor.Components.MudBlazor's Snackbar does around awaited
        /// calls. Only components whose service-call bodies are generated get it: a hand-written body handles its own
        /// errors.
        /// </summary>
        private static void AddServiceErrorSnackBars(IApplication application)
        {
            foreach (var template in application.FindTemplateInstances<ComponentTypeScriptTemplate>(ComponentTypeScriptTemplate.TemplateId))
            {
                template.ShowDialogBodyBuilder = BuildShowDialogBody;
                template.AddServiceErrorHandler(
                    "this.snackBar.open(message, 'Dismiss', { duration: 5000 });",
                    @class =>
                    {
                        template.TypescriptFile.AddImport("MatSnackBar", "@angular/material/snack-bar");
                        template.TypescriptFile.AddImport("inject", "@angular/core");
                        if (!@class.Fields.Any(f => f.Name == "snackBar"))
                        {
                            @class.AddField("snackBar", "MatSnackBar", field =>
                            {
                                field.PrivateReadOnly();
                                field.WithValue("inject(MatSnackBar)");
                            });
                        }
                    });
            }
        }

        /// <summary>
        /// The body of an operation whose only action is a Show Dialog: <c>matDialog.open(XComponent, { data })</c>, the
        /// dialog's inputs (its Bindable and Route Parameter Properties, which DialogBindingExtension reads from
        /// MAT_DIALOG_DATA) filled by name. A required input that can't be resolved hands the body over instead.
        /// </summary>
        private static bool BuildShowDialogBody(ShowDialogBodyRequest request)
        {
            var dialogTemplate = request.Template.ExecutionContext
                .FindTemplateInstances<ComponentTypeScriptTemplate>(ComponentTypeScriptTemplate.TemplateId)
                .FirstOrDefault(t => t.Model.Id == request.Dialog.Id);
            if (dialogTemplate is null)
            {
                return false;
            }

            var data = new List<string>();
            foreach (var property in dialogTemplate.Model.GetProperties().Where(p => p.HasBindable() || p.HasRouteParameter()))
            {
                var value = request.ResolveValue(property.Name);
                if (value is null)
                {
                    if (!property.TypeReference.IsNullable)
                    {
                        return false;
                    }

                    value = "null";
                }

                data.Add($"{property.Name.ToCamelCase(true)}: {value}");
            }

            var dialogClass = $"{dialogTemplate.ComponentName}Component";
            var file = request.Template.TypescriptFile;
            file.AddImport("MatDialog", "@angular/material/dialog");
            file.AddImport(dialogClass, request.Template.GetRelativePath(dialogTemplate));

            // A MatDialog the component already injects is used; otherwise one is added.
            // The constructor is merge-managed, so a MatDialog parameter the developer added is only in the file on
            // disk. Only constructor parameters count: a matDialog field is this builder's own and is added again below.
            string existingMember = null;
            if (request.Template.TryGetExistingFileContent(out var existing))
            {
                var match = System.Text.RegularExpressions.Regex.Match(existing, @"constructor\s*\([^)]*?(?:private|public|protected)\s+(?:readonly\s+)?(\w+)\s*:\s*MatDialog\b(?!Ref)");
                existingMember = match.Success ? match.Groups[1].Value : null;
            }

            var dialogMember = request.Class.Constructors.FirstOrDefault()?.Parameters.FirstOrDefault(p => p.Type == "MatDialog")?.Name
                               ?? request.Class.Fields.FirstOrDefault(f => f.Type == "MatDialog")?.Name
                               ?? existingMember;
            if (dialogMember is null)
            {
                dialogMember = "matDialog";
                file.AddImport("inject", "@angular/core");
                request.Class.AddField(dialogMember, "MatDialog", field =>
                {
                    field.PrivateReadOnly();
                    field.WithValue("inject(MatDialog)");
                });
            }

            var options = data.Count > 0 ? $", {{ data: {{ {string.Join(", ", data)} }} }}" : string.Empty;
            request.Method.AddStatement($"this.{dialogMember}.open({dialogClass}{options});");
            return true;
        }

        private static void PublishMaterialPackageDependencies(IApplication application)
        {
            var angularVersion = application.Settings.GetAngularSettings().GetSetting("3dc81a7d-43f2-44bc-8900-da60ceb75059")?.Value;

            switch (angularVersion)
            {
                case "19":
                    application.EventDispatcher.Publish(new NpmPackageDependency("@angular/animations", "^19.2.0"));
                    application.EventDispatcher.Publish(new NpmPackageDependency("@angular/material", "^19.0.0"));
                    break;

                case "20":
                    application.EventDispatcher.Publish(new NpmPackageDependency("@angular/animations", "^20.3.0"));
                    application.EventDispatcher.Publish(new NpmPackageDependency("@angular/material", "^20.0.0"));
                    break;

                case "21":
                    application.EventDispatcher.Publish(new NpmPackageDependency("@angular/animations", "^21.0.0"));
                    application.EventDispatcher.Publish(new NpmPackageDependency("@angular/material", "^21.0.0"));
                    break;
            }
        }

        private static void SetThemeContent(ThemeDotScssFileTemplate template, IApplication application)
        {
            // Parse and replace the existing content
            var primaryColor = application.Settings.GetAngularSettings().PrimaryColor().Value;
            var accentColor = application.Settings.GetAngularSettings().AccentColor().Value;

            // A new app gets ThemeDefaultStyle and an existing one keeps its own content; either way only the
            // palette lines are set to the selected colours. (ThemeDefaultStyle has literal braces, so it must
            // not go through string.Format.)
            var content = template.TryGetExistingFileContent(out var existingFileContent)
                ? existingFileContent
                : ThemeDefaultStyle;
            template.SetContent(UpdatePaletteReferences(content, primaryColor, accentColor));
        }

        private static string UpdatePaletteReferences(string content, string primaryColor, string accentColor)
        {
            // Replace $my-primary palette reference
            content = FactoryRegex.PrimaryPaletteRegex().Replace(content, $"$my-primary: mat.m2-define-palette(mat.$m2-{primaryColor}-palette);");

            // Replace $my-accent palette reference
            content = FactoryRegex.AccentPaletteRegex().Replace(content, $"$my-accent: mat.m2-define-palette(mat.$m2-{accentColor}-palette);");

            return content;
        }

        private const string ThemeDefaultStyle = @"// Theme Variables - Material palette, Colors, Gradients, Shadows, Design Tokens and shared mixins
// This file must not emit any CSS: component styles `@use` it (never styles.scss), so anything
// it outputs would be duplicated into every component.
@use '@angular/material' as mat;

// Define your Material theme
$my-primary: mat.m2-define-palette(mat.$m2-blue-palette);
$my-accent: mat.m2-define-palette(mat.$m2-deep-orange-palette);
$my-warn: mat.m2-define-palette(mat.$m2-red-palette);

$my-theme: mat.m2-define-light-theme((
  color: (
    primary: $my-primary,
    accent: $my-accent,
    warn: $my-warn,
  ),
  typography: mat.m2-define-typography-config(),
  density: 0,
));

// Extract colors from Material theme
$primary-color: mat.m2-get-color-from-palette($my-primary, 500);
$primary-dark: mat.m2-get-color-from-palette($my-primary, 700);
$primary-light: mat.m2-get-color-from-palette($my-primary, 300);
$accent-color: mat.m2-get-color-from-palette($my-accent, 500);
$accent-dark: mat.m2-get-color-from-palette($my-accent, 700);
$accent-light: mat.m2-get-color-from-palette($my-accent, 300);
$warn-color: mat.m2-get-color-from-palette($my-warn, 500);
$warn-light: mat.m2-get-color-from-palette($my-warn, 50);

// Success and Text Colors
$success-color: #00c853;
$success-dark: #00a040;
$text-primary: #333;
$text-secondary: #555;
$text-muted: #666;

// Gradients
$background-gradient: linear-gradient(135deg, #f5f5f5 0%, #e3f2fd 100%);
$primary-gradient: linear-gradient(135deg, #{$primary-color} 0%, #{$primary-light} 100%);
$primary-gradient-dark: linear-gradient(135deg, #{$primary-dark} 0%, #{$primary-color} 100%);
$accent-gradient: linear-gradient(135deg, #{$accent-color} 0%, #{$accent-light} 100%);
$accent-gradient-dark: linear-gradient(135deg, #{$accent-dark} 0%, #{$accent-color} 100%);
$success-gradient: linear-gradient(135deg, #00c853 0%, #69f0ae 100%);
$success-gradient-dark: linear-gradient(135deg, #00a040 0%, #00c853 100%);
$info-gradient: linear-gradient(135deg, #e3f2fd 0%, #bbdefb 100%);
$sidebar-gradient: linear-gradient(180deg, rgba(25, 118, 210, 0.03) 0%, rgba(66, 165, 245, 0.05) 100%);

// Shadows
$shadow-sm: 0 2px 8px rgba(0, 0, 0, 0.1);
$shadow-md: 0 2px 8px rgba(0, 0, 0, 0.15);
$shadow-primary: 0 8px 20px rgba(25, 118, 210, 0.3);
$shadow-primary-md: 0 4px 12px rgba(25, 118, 210, 0.3);
$shadow-primary-lg: 0 6px 16px rgba(25, 118, 210, 0.4);
$shadow-accent-md: 0 4px 12px rgba(124, 77, 255, 0.3);
$shadow-accent-lg: 0 6px 16px rgba(124, 77, 255, 0.4);
$shadow-success-md: 0 4px 12px rgba(0, 200, 83, 0.3);
$shadow-success-lg: 0 6px 16px rgba(0, 200, 83, 0.4);

// Border radius
$radius-sm: 4px;
$radius-md: 6px;
$radius-lg: 8px;

// Transitions
$transition-fast: 0.2s;
$transition-normal: 0.3s;

// Spacing
$spacing-xs: 0.5rem;
$spacing-sm: 0.75rem;
$spacing-md: 1rem;
$spacing-lg: 1.5rem;
$spacing-xl: 2rem;
$spacing-2xl: 3rem;

// Shared mixins - `@include` these from component styles instead of `@extend`ing global classes
@mixin page-container {
  height: 100%;
  display: flex;
  align-items: flex-start;
  justify-content: center;
  background: $background-gradient;
  padding: 3rem 2rem 0;
  overflow: hidden;
}

@mixin info-display {
  background: $info-gradient;
  border-left: 4px solid $primary-light;
  padding: $spacing-lg;
  border-radius: $radius-lg;
  margin-bottom: $spacing-xl;
  display: flex;
  align-items: center;
  justify-content: center;
}
";


    }
}
