using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Angular.Authentication.Api;
using Intent.Engine;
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

    /// <summary>The login route, from the modelled Login Page, as an absolute Angular URL (e.g. <c>/account/login</c>).</summary>
    public static string GetLoginRoute(this ISoftwareFactoryExecutionContext context)
    {
        return GetRoute(context, JwtLoginPageId, DefaultLoginRoute);
    }

    /// <summary>The access denied route, from the modelled AccessDenied Page.</summary>
    public static string GetAccessDeniedRoute(this ISoftwareFactoryExecutionContext context)
    {
        return GetRoute(context, AccessDeniedPageId, DefaultAccessDeniedRoute);
    }

    private static string GetRoute(ISoftwareFactoryExecutionContext context, string pageId, string fallback)
    {
        if (!context.GetAccountPages().TryGetValue(pageId, out var page))
        {
            return fallback;
        }

        var route = page.GetAngularRoute();
        if (string.IsNullOrWhiteSpace(route))
        {
            return fallback;
        }

        return route.StartsWith('/') ? route : $"/{route}";
    }
}
