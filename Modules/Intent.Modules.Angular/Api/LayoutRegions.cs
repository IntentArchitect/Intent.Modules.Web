using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.Types.Api;

namespace Intent.Modules.Angular.Api;

/// <summary>
/// Modelers.UI 2.0 replaced the fixed Layout Header/Sider/Body/Footer/Profile Menu element types with one generic
/// <see cref="RegionModel"/>, a user-named placement point. Which region a Layout's child is, is therefore a NAME
/// rather than a type, and these are the names this module's layout region templates generate for. Modelers.UI's
/// upgrade migration retypes each old region in place without renaming it, so a migrated application keeps them.
/// <para>
/// Renaming a region in the designer stops its template matching, and its output disappears rather than failing.
/// That is the cost of the 2.0 model, matching Intent.Blazor.
/// </para>
/// </summary>
public static class LayoutRegions
{
    public const string Header = "Header";
    public const string Sider = "Sider";
    public const string Body = "Body";
    public const string Footer = "Footer";
    public const string Profile = "Profile";

    /// <summary>The region names that get a component of their own. The Body is the layout's router outlet.</summary>
    public static readonly IReadOnlyList<string> Generated = [Header, Sider, Footer, Profile];

    /// <summary>
    /// The Regions named <paramref name="regionName"/> that belong to a Layout. Pages, Dialogs and Components host
    /// Regions too, and those are not layout regions whatever they are called.
    /// </summary>
    public static IEnumerable<RegionModel> Named(IDesigner designer, params string[] regionNames)
    {
        return designer.GetLayoutModels()
            .SelectMany(layout => layout.Regions)
            .Where(region => regionNames.Any(name => string.Equals(region.Name, name, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    /// <summary>One Layout's Region named <paramref name="regionName"/>, or null when it has none.</summary>
    public static RegionModel Of(LayoutModel layout, string regionName)
    {
        return layout.Regions
            .FirstOrDefault(region => string.Equals(region.Name, regionName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The Layout a layout region belongs to.</summary>
    public static LayoutModel LayoutOf(RegionModel region)
    {
        return region.InternalElement.ParentElement.AsLayoutModel();
    }

    /// <summary>The canonical region name (e.g. <c>Header</c>) for a region, whatever its casing in the model.</summary>
    public static string CanonicalName(RegionModel region)
    {
        return Generated.FirstOrDefault(name => string.Equals(region.Name, name, StringComparison.OrdinalIgnoreCase)) ?? region.Name;
    }

    /// <summary>A Layout's name without a trailing <c>Layout</c>, as the layout templates name its files and class.</summary>
    public static string LayoutName(LayoutModel layout)
    {
        return layout.Name.EndsWith("Layout", StringComparison.InvariantCultureIgnoreCase)
            ? layout.Name[..^"Layout".Length]
            : layout.Name;
    }

    /// <summary>The region component's class name, e.g. <c>MainHeaderComponent</c>.</summary>
    public static string ComponentClassName(RegionModel region)
    {
        return $"{LayoutName(LayoutOf(region))}{CanonicalName(region)}Component";
    }

    /// <summary>The region component's file name without extension, e.g. <c>main-header.component</c>.</summary>
    public static string FileName(RegionModel region)
    {
        return $"{LayoutName(LayoutOf(region)).ToKebabCase()}-{CanonicalName(region).ToKebabCase()}.component";
    }

    /// <summary>The region component's selector, e.g. <c>app-main-header</c>.</summary>
    public static string Selector(RegionModel region)
    {
        return $"app-{LayoutName(LayoutOf(region)).ToKebabCase().ToLower()}-{CanonicalName(region).ToKebabCase().ToLower()}";
    }

    /// <summary>The layout's own folder, where its region components are generated alongside it.</summary>
    public static string RelativeLocation(RegionModel region)
    {
        var layout = LayoutOf(region);
        return $"{string.Join("/", layout.GetParentFolderNames().Select(f => f.ToKebabCase()))}/{LayoutName(layout).ToKebabCase()}";
    }

    /// <summary>The generated regions a Layout has, in a stable order.</summary>
    public static IEnumerable<RegionModel> GeneratedOf(LayoutModel layout)
    {
        return Generated.Select(name => Of(layout, name)).Where(region => region is not null).ToList();
    }
}
