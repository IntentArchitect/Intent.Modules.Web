using Intent.Modules.Common.Templates;
using Intent.Modules.Common.TypeScript.Templates;
using Intent.Templates;

namespace Intent.Modules.Angular.Authentication.Api;

internal static class AuthTemplateHelpers
{
    /// <summary>Intent.Angular's environment.ts template, by id: this module has no compile-time reference to it.</summary>
    public const string EnvironmentTemplateId = "Intent.Angular.Environment.Environment";

    /// <summary>The import path from <paramref name="template"/>'s file to the app's environment.ts.</summary>
    public static string EnvironmentImportPath(this TypeScriptTemplateBase<object> template)
    {
        var environment = template.GetTemplate<ITemplate>(EnvironmentTemplateId, new TemplateDiscoveryOptions { TrackDependency = false });
        return template.GetRelativePath(environment);
    }
}
