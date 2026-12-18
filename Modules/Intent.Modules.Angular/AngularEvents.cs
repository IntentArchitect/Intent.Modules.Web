using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intent.Modules.Angular;

public class ComponentCreatedEvent
{
    public ComponentCreatedEvent(string componentName, string selector, string route, PageModel model)
    {
        ComponentName = componentName;
        Selector = selector;
        Route = route;
        Model = model;
    }

    public string ComponentName { get; }

    public string Selector { get; }

    public string Route { get; }

    public PageModel Model { get; }
}

/// <summary>
/// A symbol another module needs imported into a file Intent.Angular generates (<c>app.config.ts</c>). It comes either
/// from a module specifier (an npm package such as <c>angular-auth-oidc-client</c>), or from a file another template
/// generates, whose path relative to the importing file is worked out when it is written.
/// </summary>
public sealed class AngularImport
{
    private AngularImport(string name, string? moduleSpecifier, string? templateId, IMetadataModel? templateModel)
    {
        Name = name;
        ModuleSpecifier = moduleSpecifier;
        TemplateId = templateId;
        TemplateModel = templateModel;
    }

    /// <summary>Imports <paramref name="name"/> from a module specifier, e.g. <c>@angular/common/http</c>.</summary>
    public static AngularImport FromModule(string name, string moduleSpecifier) => new(name, moduleSpecifier, null, null);

    /// <summary>Imports <paramref name="name"/> from the file the template with <paramref name="templateId"/> generates.</summary>
    public static AngularImport FromTemplate(string name, string templateId, IMetadataModel? model = null) => new(name, null, templateId, model);

    public string Name { get; }
    public string? ModuleSpecifier { get; }
    public string? TemplateId { get; }
    public IMetadataModel? TemplateModel { get; }
}

/// <summary>
/// Asks <c>AppConfigTemplate</c> to add a provider expression to <c>appConfig.providers</c>, e.g.
/// <c>provideAuth(authConfig)</c>. Unlike Common.TypeScript's <c>ServiceConfigurationRequestEvent</c>, which only adds a
/// bare <c>binding()</c> call, the expression is written as given. A request for an expression already present is
/// ignored. Providers are written in <see cref="Order"/>, then the order they were requested in.
/// </summary>
public class ProviderRequestEvent
{
    public ProviderRequestEvent(string expression, IEnumerable<AngularImport>? imports = null, int order = 0)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            throw new ArgumentException("A provider expression is required.", nameof(expression));
        }

        Expression = expression;
        Imports = imports?.ToArray() ?? [];
        Order = order;
    }

    public string Expression { get; }
    public IReadOnlyList<AngularImport> Imports { get; }
    public int Order { get; }
}

/// <summary>
/// Asks <c>AppConfigTemplate</c> to pass a feature to the app's one <c>provideHttpClient(...)</c> call, e.g.
/// <c>withFetch()</c>. Interceptors requested with <see cref="ForInterceptor"/> are merged into one
/// <c>withInterceptors([...])</c> feature, in <see cref="Order"/>. Requesting a feature makes the app provide
/// <c>HttpClient</c> even when no other module asked for it.
/// </summary>
public class HttpClientFeatureRequestEvent
{
    public HttpClientFeatureRequestEvent(string feature, IEnumerable<AngularImport>? imports = null, int order = 0)
    {
        if (string.IsNullOrWhiteSpace(feature))
        {
            throw new ArgumentException("An HttpClient feature expression is required.", nameof(feature));
        }

        Feature = feature;
        Imports = imports?.ToArray() ?? [];
        Order = order;
    }

    private HttpClientFeatureRequestEvent(string interceptor, AngularImport import, int order)
    {
        Interceptor = interceptor;
        Imports = [import];
        Order = order;
    }

    /// <summary>Asks for a functional interceptor (<c>HttpInterceptorFn</c>) to be added to <c>withInterceptors([...])</c>.</summary>
    public static HttpClientFeatureRequestEvent ForInterceptor(string interceptor, AngularImport import, int order = 0) => new(interceptor, import, order);

    /// <summary>A feature expression written as given, or null for an interceptor request.</summary>
    public string? Feature { get; }

    /// <summary>The name of a functional interceptor, or null for a feature request.</summary>
    public string? Interceptor { get; }

    public IReadOnlyList<AngularImport> Imports { get; }
    public int Order { get; }
}
