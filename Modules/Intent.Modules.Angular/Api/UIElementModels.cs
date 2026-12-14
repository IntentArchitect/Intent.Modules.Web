using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.Types.Api;

namespace Intent.Modules.Angular.Api;

/// <summary>
/// Modelers.UI 2.0 made a screen its own Page, Dialog or Component element instead of a Component carrying a
/// <c>Page</c> or <c>Dialog</c> stereotype. The component templates generate the same three files for all of them,
/// so they hold their model as <see cref="IUIElementModel"/>. That interface declares no members, so these helpers
/// read the Properties, Operations and Contracts every screen type has from the concrete type.
/// </summary>
public static class UIElementModels
{
    /// <summary>
    /// Every screen the component templates generate for: the Pages, Dialogs and Components. In 1.x
    /// <c>GetComponentModels()</c> returned all of them, because Pages and Dialogs were Components. In 2.0 it returns
    /// plain Components only, so a template registered over it would stop generating every Page and Dialog.
    /// </summary>
    public static IEnumerable<IUIElementModel> All(IDesigner designer)
    {
        return designer.GetPageModels().Cast<IUIElementModel>()
            .Concat(designer.GetDialogModels())
            .Concat(designer.GetComponentModels())
            .ToList();
    }

    /// <summary>Whether the element is a screen: a Page, Dialog or Component.</summary>
    public static bool IsScreen(IElement element)
    {
        return element?.SpecializationTypeId is PageModel.SpecializationTypeId
            or DialogModel.SpecializationTypeId
            or ComponentModel.SpecializationTypeId;
    }

    public static IList<PropertyModel> GetProperties(this IUIElementModel model) => model switch
    {
        PageModel page => page.Properties,
        DialogModel dialog => dialog.Properties,
        ComponentModel component => component.Properties,
        _ => []
    };

    public static IList<ComponentOperationModel> GetOperations(this IUIElementModel model) => model switch
    {
        PageModel page => page.Operations,
        DialogModel dialog => dialog.Operations,
        ComponentModel component => component.Operations,
        LayoutModel layout => layout.Operations,
        _ => []
    };

    public static IList<ContractModel> GetContracts(this IUIElementModel model) => model switch
    {
        PageModel page => page.Contracts,
        DialogModel dialog => dialog.Contracts,
        ComponentModel component => component.Contracts,
        _ => []
    };

    /// <summary>
    /// The folder names above the screen, outermost first. <see cref="IUIElementModel"/> isn't an
    /// <c>IHasFolder</c>, so this walks the element's parents instead.
    /// </summary>
    public static IList<string> GetParentFolderNames(this IUIElementModel model)
    {
        var names = new List<string>();
        var parent = model.InternalElement.ParentElement;
        while (parent != null)
        {
            if (parent.SpecializationTypeId == FolderModel.SpecializationTypeId)
            {
                names.Insert(0, parent.Name);
            }

            parent = parent.ParentElement;
        }

        return names;
    }

    /// <summary>
    /// The route a Page is registered at and navigated to. Modelers.UI 2.0 no longer gives a new Page a default
    /// Route, so an empty one falls back to the Page's name in kebab-case.
    /// </summary>
    public static string GetAngularRoute(this PageModel page)
    {
        var route = page.HasPage() ? page.GetPage().Route() : null;
        return string.IsNullOrWhiteSpace(route) ? page.Name.ToKebabCase() : route;
    }
}
