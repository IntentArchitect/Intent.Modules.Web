using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.HttpClients.Templates.HttpServiceProxy;
using Intent.Modules.Common.Templates;

namespace Intent.Modules.Angular.Authentication.Api;

/// <summary>
/// The <c>IdentityApi</c> Proxy the Security stereotype's script models in Bearer Token (JWT) mode: the client of the
/// ASP.NET Core Identity API, tagged with <c>angular-auth-proxy-id</c>, whose Proxy Operations are tagged with
/// <c>angular-auth-operation-id</c>. Intent.Angular.HttpClients generates its service like any other Proxy's; the
/// account Pages call it, and AuthService calls its Refresh operation to renew the session. A developer may connect
/// its operations to backend operations (Intent.AspNetCore.IdentityService's), rename them or change their Contracts;
/// only the tags are this module's. See CONTEXT.md, "Decision: the Identity API is a modelled Proxy".
/// </summary>
public sealed class IdentityApi
{
    public const string ProxyMetadataKey = "angular-auth-proxy-id";
    public const string ProxyId = "identity-api";
    public const string OperationMetadataKey = "angular-auth-operation-id";

    public const string Login = "login";
    public const string Refresh = "refresh";
    public const string Register = "register";
    public const string ForgotPassword = "forgot-password";
    public const string ResetPassword = "reset-password";
    public const string ConfirmEmail = "confirm-email";
    public const string ResendConfirmationEmail = "resend-confirmation-email";

    private readonly IReadOnlyDictionary<string, IElement> _operations;

    private IdentityApi(ProxyModel proxy)
    {
        Proxy = proxy;
        _operations = proxy.InternalElement.ChildElements
            .Where(child => child.Metadata.TryGetValue(OperationMetadataKey, out var id) && !string.IsNullOrWhiteSpace(id))
            .GroupBy(child => child.Metadata[OperationMetadataKey])
            .ToDictionary(group => group.Key, group => group.First());
    }

    public ProxyModel Proxy { get; }

    /// <summary>The IdentityApi Proxy in Bearer Token (JWT) mode, or null in another mode or when it was deleted.</summary>
    public static IdentityApi? Find(ISoftwareFactoryExecutionContext context)
    {
        if (context.GetAuthenticationMode() != AuthenticationMode.Jwt)
        {
            return null;
        }

        var proxy = context.MetadataManager.UserInterface(context.GetApplicationConfig().Id)
            .GetProxyModels()
            .FirstOrDefault(p => p.InternalElement.Metadata.TryGetValue(ProxyMetadataKey, out var id) && id == ProxyId);
        return proxy is null ? null : new IdentityApi(proxy);
    }

    /// <summary>
    /// The name of the service method Intent.Angular.HttpClients generates for the operation tagged
    /// <paramref name="operationId"/> (it names a method after its Proxy Operation), or null when there is none.
    /// </summary>
    public string? GetMethodName(string operationId) =>
        _operations.TryGetValue(operationId, out var operation) ? operation.Name.ToCamelCase(true) : null;

    /// <summary>The Intent.Angular.HttpClients template that generates the Proxy's service.</summary>
    public HttpServiceProxyTemplate? GetTemplate(ISoftwareFactoryExecutionContext context) =>
        context.FindTemplateInstances(HttpServiceProxyTemplate.TemplateId)
            .OfType<HttpServiceProxyTemplate>()
            .FirstOrDefault(template => template.Model.Id == Proxy.Id);

    /// <summary>The names the seeded account Page bodies use.</summary>
    public IdentityApiNames GetNames(ISoftwareFactoryExecutionContext context) =>
        new(GetTemplate(context)?.ClassName ?? Proxy.Name, operationId => GetMethodName(operationId) ?? DefaultMethodName(operationId));

    /// <summary>The names to seed with when the Proxy was deleted: those the script models.</summary>
    public static IdentityApiNames DefaultNames { get; } = new("IdentityApi", DefaultMethodName);

    private static string DefaultMethodName(string operationId) =>
        string.Concat(operationId.Split('-').Select((part, i) => i == 0 ? part : char.ToUpperInvariant(part[0]) + part[1..]));
}

/// <summary>The IdentityApi service's class name and, by operation id, its method names.</summary>
public sealed record IdentityApiNames(string ClassName, Func<string, string> MethodOf);
