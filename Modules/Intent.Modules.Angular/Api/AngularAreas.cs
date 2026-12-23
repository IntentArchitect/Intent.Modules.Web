using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Intent.Exceptions;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Common.Templates;
using Intent.Modules.Common.Types.Api;

namespace Intent.Modules.Angular.Api;

/// <summary>
/// A Layout that wraps Pages: the Pages in the Layout's folder and the folders below it. The app routes these
/// Pages as children of a route that renders the Layout, at the leading path segments their Routes all share.
/// </summary>
public class AreaModel
{
    internal AreaModel(LayoutModel layout, string prefix, IReadOnlyList<PageModel> pages)
    {
        Layout = layout;
        Prefix = prefix;
        Pages = pages;
    }

    /// <summary>The Layout the area's Pages render in.</summary>
    public LayoutModel Layout { get; }

    /// <summary>
    /// The path of the area's route in Angular's format (no leading <c>/</c>, <c>:param</c> parameters): the leading
    /// segments every Page's Route shares, up to but not including the first route parameter, so each parameter stays
    /// on the Page's own route. Empty when they share none, or when a Page's Route is empty or <c>**</c>.
    /// </summary>
    public string Prefix { get; }

    /// <summary>The Pages the Layout wraps, in model order.</summary>
    public IReadOnlyList<PageModel> Pages { get; }

    /// <summary>The Layout's name without a trailing <c>Layout</c>, e.g. <c>Admin</c> for <c>AdminLayout</c>.</summary>
    public string Name => LayoutRegions.LayoutName(Layout);

    /// <summary>The number of segments in <see cref="Prefix"/>; 0 when the area is pathless.</summary>
    public int PrefixSegmentCount => Prefix.Length == 0 ? 0 : Prefix.Split('/').Length;

    /// <summary>
    /// True when a Page's Route is the prefix itself, or a catch-all, so the URL of the prefix alone shows a Page.
    /// </summary>
    public bool HasPageAtPrefix => Pages.Any(page => GetChildPath(page) is "" or "**");

    /// <summary>
    /// A Page's path relative to <see cref="Prefix"/>: <c>''</c> when its Route is the prefix itself, and its whole
    /// path when the area is pathless.
    /// </summary>
    public string GetChildPath(PageModel page)
    {
        var path = AngularAreas.GetAngularPath(page);
        if (Prefix.Length == 0)
        {
            return path;
        }

        return path.Length == Prefix.Length ? string.Empty : path[(Prefix.Length + 1)..];
    }
}

/// <summary>
/// The folder convention that nests Pages under Layouts (ADO-2596). A Page's Layout is the one in its own folder,
/// or else in the nearest folder above it that has one. When no Page has a Layout, the app routes every Page flat,
/// as it always has; when at least one does, the app is in area mode.
/// </summary>
public static class AngularAreas
{
    /// <summary>The path Angular registers a route at for <paramref name="route"/>: no leading <c>/</c>, and <c>{id}</c> as <c>:id</c>.</summary>
    public static string ToAngularPath(string route)
    {
        if (string.IsNullOrWhiteSpace(route))
        {
            return route;
        }

        var formattedRoute = route.StartsWith('/') ? route[1..] : route;

        return RouteParameterRegex.Replace(formattedRoute, match =>
        {
            var paramNameOnly = match.Groups[1].Value.Split(":").First();
            return $":{paramNameOnly.ToCamelCase(true)}";
        });
    }

    /// <summary>The Page's route path in Angular's format, see <see cref="ToAngularPath"/>.</summary>
    public static string GetAngularPath(PageModel page) => ToAngularPath(page.GetAngularRoute()) ?? string.Empty;

    /// <summary>
    /// The Layout that wraps <paramref name="page"/>: the one in the Page's folder, or else in the nearest folder
    /// above it that has one. Null when no folder above the Page has a Layout.
    /// </summary>
    public static LayoutModel GetWrappingLayout(this PageModel page)
    {
        for (var parent = page.InternalElement.ParentElement; parent != null; parent = parent.ParentElement)
        {
            if (parent.SpecializationTypeId != FolderModel.SpecializationTypeId)
            {
                continue;
            }

            var layouts = parent.ChildElements.Where(x => x.SpecializationTypeId == LayoutModel.SpecializationTypeId).ToList();
            if (layouts.Count > 1)
            {
                throw new ElementException(layouts[1], $"Only one Layout can wrap the Pages in the \"{parent.Name}\" folder. Move \"{layouts[0].Name}\" or \"{layouts[1].Name}\" into a folder of its own.");
            }

            if (layouts.Count == 1)
            {
                return layouts[0].AsLayoutModel();
            }
        }

        return null;
    }

    /// <summary>
    /// Every Layout that wraps at least one Page, in model order. Empty when no Page has a Layout, in which case the
    /// app routes its Pages flat, exactly as it did before areas.
    /// </summary>
    public static IReadOnlyList<AreaModel> GetAreas(IDesigner designer)
    {
        var areas = designer.GetPageModels()
            .Select(page => (Page: page, Layout: page.GetWrappingLayout()))
            .Where(x => x.Layout != null)
            .GroupBy(x => x.Layout.Id)
            .Select(group => CreateArea(group.First().Layout, group.Select(x => x.Page).ToList()))
            .ToList();

        var clash = areas.GroupBy(area => area.Name.ToKebabCase()).FirstOrDefault(group => group.Count() > 1);
        if (clash != null)
        {
            var layouts = clash.ToList();
            throw new ElementException(layouts[1].Layout.InternalElement,
                $"The Layouts \"{layouts[0].Layout.Name}\" and \"{layouts[1].Layout.Name}\" both wrap Pages and would generate the same routes/{clash.Key}.routes.ts. Rename one of them.");
        }

        return areas;
    }

    /// <summary>True when some Layout wraps a Page, so the app routes its Pages in areas.</summary>
    public static bool IsAreaMode(IDesigner designer) => designer.GetPageModels().Any(page => page.GetWrappingLayout() != null);

    private static AreaModel CreateArea(LayoutModel layout, IReadOnlyList<PageModel> pages)
    {
        var paths = pages.Select(GetAngularPath).ToList();

        // A catch-all or empty Route shares no segment with anything, so it makes its area pathless.
        if (paths.Any(path => path.Length == 0 || path == "**"))
        {
            return new AreaModel(layout, string.Empty, pages);
        }

        var shared = paths[0].Split('/').ToList();
        foreach (var segments in paths.Skip(1).Select(path => path.Split('/')))
        {
            var common = 0;
            while (common < shared.Count && common < segments.Length && shared[common] == segments[common])
            {
                common++;
            }

            shared.RemoveRange(common, shared.Count - common);
        }

        // The prefix stops before its first route parameter. The area route renders the Layout, and Angular's default
        // 'emptyOnly' params inheritance does not pass that route's parameters to its non-empty children, so a
        // parameter in the prefix would never reach the Pages that read it.
        var firstParameter = shared.FindIndex(segment => segment.StartsWith(':'));
        if (firstParameter >= 0)
        {
            shared.RemoveRange(firstParameter, shared.Count - firstParameter);
        }

        return new AreaModel(layout, string.Join("/", shared), pages);
    }

    private static readonly Regex RouteParameterRegex = new(@"\{([^}]+)\}", RegexOptions.Compiled);
}

/// <summary>Where a route goes among its siblings: Angular takes the first route that matches.</summary>
public static class AngularRouteOrder
{
    /// <summary>0 for a normal path, 1 for the empty path, 2 for the catch-all <c>**</c>, which must come last.</summary>
    public static int Rank(string path) => path switch
    {
        "**" => 2,
        null or "" => 1,
        _ => 0
    };
}
