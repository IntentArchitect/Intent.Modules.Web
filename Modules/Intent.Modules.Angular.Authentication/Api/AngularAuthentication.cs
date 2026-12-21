using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Angular.Authentication.Api;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Angular.Api;
using Intent.Modules.Common.Templates;

namespace Intent.Modules.Angular.Authentication.Api;

public enum AuthenticationMode
{
    None,
    Jwt,
    Oidc
}

/// <summary>
/// What the model says about authentication: the mode chosen on the User Interface package's Security stereotype,
/// and the account Pages its script created. Every route the generated code redirects to comes from those Pages, so
/// a route edited in the designer is followed (Intent.Blazor.Authentication's GetLoginRoute lesson).
/// </summary>
public static class AngularAuthentication
{
    /// <summary>The metadata key the Security stereotype's script stamps on each account Page it creates.</summary>
    public const string PageIdMetadataKey = "angular-auth-page-id";

    public const string JwtLoginPageId = "jwt-login";
    public const string JwtRegisterPageId = "jwt-register";
    public const string JwtForgotPasswordPageId = "jwt-forgot-password";
    public const string JwtResetPasswordPageId = "jwt-reset-password";
    public const string JwtConfirmEmailPageId = "jwt-confirm-email";
    public const string JwtResendEmailConfirmationPageId = "jwt-resend-email-confirmation";
    public const string AccessDeniedPageId = "access-denied";

    private const string DefaultLoginRoute = "/account/login";
    private const string DefaultAccessDeniedRoute = "/account/access-denied";

    public static AuthenticationMode GetAuthenticationMode(this ISoftwareFactoryExecutionContext context)
    {
        return context.MetadataManager.GetAuthenticationMode(context.GetApplicationConfig().Id);
    }

    public static AuthenticationMode GetAuthenticationMode(this IMetadataManager metadataManager, string applicationId)
    {
        var package = metadataManager.UserInterface(applicationId)
            .GetUserInterfacePackageModels()
            .FirstOrDefault(p => p.HasSecurity() && !p.GetSecurity().Authentication().IsNone());

        if (package is null)
        {
            return AuthenticationMode.None;
        }

        var authentication = package.GetSecurity().Authentication();
        if (authentication.IsBearerTokenJWT())
        {
            return AuthenticationMode.Jwt;
        }

        return authentication.IsSingleSignOnOpenIDConnect() ? AuthenticationMode.Oidc : AuthenticationMode.None;
    }

    public static AuthenticationMode GetAuthenticationMode(this IIntentTemplate template)
    {
        return template.ExecutionContext.GetAuthenticationMode();
    }

    /// <summary>The account Pages the Security stereotype's script created, keyed by their page id.</summary>
    public static IReadOnlyDictionary<string, PageModel> GetAccountPages(this IMetadataManager metadataManager, string applicationId)
    {
        var pages = new Dictionary<string, PageModel>();
        foreach (var page in metadataManager.UserInterface(applicationId).GetPageModels())
        {
            if (page.InternalElement.Metadata.TryGetValue(PageIdMetadataKey, out var pageId) && !string.IsNullOrWhiteSpace(pageId))
            {
                pages.TryAdd(pageId, page);
            }
        }

        return pages;
    }

    public static IReadOnlyDictionary<string, PageModel> GetAccountPages(this ISoftwareFactoryExecutionContext context)
    {
        return context.MetadataManager.GetAccountPages(context.GetApplicationConfig().Id);
    }

    /// <summary>
    /// The account page id of <paramref name="page"/>, or null when it isn't one the Security stereotype manages.
    /// </summary>
    public static string GetAccountPageId(this PageModel page)
    {
        return page.InternalElement.Metadata.TryGetValue(PageIdMetadataKey, out var pageId) ? pageId : null;
    }

    /// <summary>
    /// The login route, as an absolute Angular URL (e.g. <c>/account/login</c>): the route of the Login Page the
    /// Security stereotype created or, when it was deleted, of a developer's own sign-in Page (see
    /// <see cref="FindLoginPage"/>). <c>/account/login</c> when there is neither.
    /// </summary>
    public static string GetLoginRoute(this ISoftwareFactoryExecutionContext context)
    {
        return RouteOf(context.FindLoginPage()) ?? DefaultLoginRoute;
    }

    /// <summary>
    /// The access denied route: the route of the AccessDenied Page the Security stereotype created, else of a Page
    /// modelled at <c>/account/access-denied</c>, else the application's root, so that a user without a required role
    /// is never sent to a route no Page has.
    /// </summary>
    public static string GetAccessDeniedRoute(this ISoftwareFactoryExecutionContext context)
    {
        return RouteOf(context.FindAccessDeniedPage()) ?? "/";
    }

    /// <summary>
    /// The Page signed-out users are sent to: the Login Page the Security stereotype created (Bearer Token (JWT)) or,
    /// when it was deleted, the Page that signs users in: one that calls, itself or from a Component Operation, the
    /// IdentityApi Proxy's Login operation (by its <c>angular-auth-operation-id</c> tag) or Intent.AspNetCore.IdentityService's
    /// Login operation. Null when there is none.
    /// </summary>
    public static PageModel FindLoginPage(this ISoftwareFactoryExecutionContext context)
    {
        if (context.GetAccountPages().TryGetValue(JwtLoginPageId, out var page))
        {
            return page;
        }

        return context.MetadataManager.UserInterface(context.GetApplicationConfig().Id)
            .GetPageModels()
            .FirstOrDefault(CallsLogin);
    }

    /// <summary>
    /// The Page users without a required role are sent to: the AccessDenied Page the Security stereotype created, else
    /// a Page modelled at its default route. Null when there is neither.
    /// </summary>
    public static PageModel FindAccessDeniedPage(this ISoftwareFactoryExecutionContext context)
    {
        if (context.GetAccountPages().TryGetValue(AccessDeniedPageId, out var page))
        {
            return page;
        }

        return context.MetadataManager.UserInterface(context.GetApplicationConfig().Id)
            .GetPageModels()
            .FirstOrDefault(p => RouteOf(p) == DefaultAccessDeniedRoute);
    }

    private const string IdentityServiceHandlerStereotype = "Identity Service Handler";

    private static bool CallsLogin(PageModel page)
    {
        return page.GetCalledOperations().Any(IsLoginOperation);
    }

    /// <summary>The operations a Page calls with Call Service Operation, itself or from one of its Component Operations.</summary>
    public static IEnumerable<IElement> GetCalledOperations(this PageModel page)
    {
        return new[] { page.InternalElement }
            .Concat(page.InternalElement.ChildElements)
            .SelectMany(element => element.AssociatedElements)
            .Where(end => end.IsCallServiceOperationActionTargetEndModel())
            .Select(end => end.TypeReference?.Element as IElement)
            .Where(operation => operation is not null);
    }

    /// <summary>
    /// True for an operation of Intent.AspNetCore.IdentityService's IdentityService: it, or its Service, carries the
    /// Identity Service Handler stereotype.
    /// </summary>
    public static bool IsIdentityServiceOperation(IElement operation)
    {
        return operation is not null && (IsIdentityServiceHandler(operation) || IsIdentityServiceHandler(operation.ParentElement));
    }

    private static bool IsLoginOperation(IElement operation)
    {
        if (operation is null)
        {
            return false;
        }

        if (operation.Metadata.TryGetValue(IdentityApi.OperationMetadataKey, out var operationId) && operationId == IdentityApi.Login)
        {
            return true;
        }

        return operation.Name == "Login" && IsIdentityServiceOperation(operation);
    }

    private static bool IsIdentityServiceHandler(IElement element)
    {
        return element?.Stereotypes.Any(stereotype => stereotype.Name == IdentityServiceHandlerStereotype) == true;
    }

    private static string RouteOf(PageModel page)
    {
        var route = page?.GetAngularRoute();
        if (string.IsNullOrWhiteSpace(route))
        {
            return null;
        }

        return route.StartsWith('/') ? route : $"/{route}";
    }
}
