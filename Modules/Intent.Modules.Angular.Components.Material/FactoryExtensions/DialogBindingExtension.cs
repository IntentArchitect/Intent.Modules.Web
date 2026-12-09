using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Angular.Templates.Component.ComponentTypeScript;
using Intent.Modules.Common;
using Intent.Modules.Common.Plugins;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Builder;
using Intent.Modules.Modelers.UI.Api;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.Angular.Components.Material.FactoryExtensions
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class DialogBindingExtension : FactoryExtensionBase
    {
        public override string Id => "Intent.Angular.Components.Material.DialogBindingExtension";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 0;

        protected override void OnAfterTemplateRegistrations(IApplication application)
        {
            // Screens opened with MatDialog: every Dialog, and a Component a Show Dialog association targets. The second
            // covers 1.x models that opened a plain Component as a dialog without the Dialog stereotype, which the
            // Modelers.UI 2.0 migration leaves as a Component. In 1.x every non-page Component was treated as a dialog;
            // an embedded Component that is never opened as one no longer gets dialog injection.
            var componentTemplates = application.FindTemplateInstances<ComponentTypeScriptTemplate>(ComponentTypeScriptTemplate.TemplateId)
                .Where(t => IsOpenedAsDialog(t.Model));

            // this is done here, as each component library handles passing data to a dialog differently
            foreach (var ct in componentTemplates)
            {
                var addDialogDataExtraction = ct.Model.GetProperties().Any(p => p.HasRouteParameter() || p.HasBindable());

                if (addDialogDataExtraction)
                {
                    ct.TypescriptFile.AfterBuild(file =>
                    {
                        if (!file.Template.TryGetModel<IUIElementModel>(out var model))
                        {
                            return;
                        }

                        var ctor = file.Classes.First(c => c.Constructors.Count != 0).Constructors.First();
                        if (!ctor.Parameters.Any(p => p.Name == "data"))
                        {
                            file.AddImport("Inject", "@angular/core");
                            file.AddImport("MatDialogModule", "@angular/material/dialog");
                            file.AddImport("MatDialogRef", "@angular/material/dialog");
                            file.AddImport("MAT_DIALOG_DATA", "@angular/material/dialog");

                            var paramNameTypes = model.GetProperties().Where(p => p.HasBindable() || p.HasRouteParameter())
                                .Select(p => $"{p.Name.ToCamelCase(true)}: {file.Template.GetTypeName(p.TypeReference)}{(p.TypeReference.IsNullable ? " | null" : "")}");

                            ctor.AddParameter("data", $"{{ {string.Join(", ", paramNameTypes)} }}", param =>
                            {
                                param.WithFieldAssignment();
                                param.AddDecorator("Inject", decor =>
                                {
                                    decor.AddStatement("MAT_DIALOG_DATA");
                                });
                            });
                        }

                        if (!ctor.Parameters.Any(p => p.Name == "dialogRef"))
                        {
                            ctor.AddParameter("dialogRef", $"MatDialogRef<{ctor.Class.Name}>", param =>
                            {
                                param.WithPrivateFieldAssignment();
                            });
                        }

                        var initMethod = ctor.Class.Methods.FirstOrDefault(m => m.Name == "ngOnInit");
                        if (initMethod != null)
                        {
                            foreach (var prop in model.GetProperties().Where(p => p.HasBindable() || p.HasRouteParameter()))
                            {
                                if (!prop.TypeReference.IsNullable)
                                {
                                    initMethod.AddStatement(@$"if(!this.data?.{prop.Name.ToCamelCase(true)}) {{
      throw new Error(""Expected '{prop.Name.ToCamelCase(true)}' not supplied"");
    }}");
                                }

                                initMethod.AddStatement($"this.{prop.Name.ToCamelCase(true)} = this.data.{prop.Name.ToCamelCase(true)}");
                            }
                        }
                    }, 2000);
                }
            }
        }

        private static bool IsOpenedAsDialog(IUIElementModel model)
        {
            return model switch
            {
                DialogModel => true,
                // AssociatedElements on the target holds the association's source end
                ComponentModel component => component.InternalElement.AssociatedElements.Any(end => end.IsShowDialogSourceEndModel()),
                _ => false
            };
        }

    }
}