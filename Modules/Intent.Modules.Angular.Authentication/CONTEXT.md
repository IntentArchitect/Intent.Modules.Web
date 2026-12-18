# Intent.Angular.Authentication — Context

The durable _why_ behind this module's design. Read before modifying it.

## What the module is responsible for

Generating the authentication wiring for an Angular application in two **Authentication** modes: Bearer Token (JWT) against an ASP.NET Core Identity API, and Single Sign-On (OpenID Connect) through `angular-auth-oidc-client` with the Authorization Code flow and PKCE. It owns the `src/app/auth` files (`auth.service.ts`, `auth.interceptor.ts`, `auth.guard.ts`, `has-role.directive.ts`, `jwt-token-store.ts` for JWT, `auth.config.ts` for OIDC), the account Pages it adds to the model, and the extensions it makes to Intent.Angular's `app.config.ts`, environment files and routes.

## Decision: the `Security` stereotype mirrors Blazor's, as a separate definition

The stereotype on the User Interface package is named `Security`, always applied with Authentication `None` by default, and offers `None`, `Bearer Token (JWT)` and `Single Sign-On (OpenID Connect)`: the same names and values as Intent.Blazor.Authentication's, so a model reads the same whichever front end generates it.

It is **its own stereotype definition with its own id**, because Blazor's lives in a .NET module. An application has Angular or Blazor authentication, never both, so the two definitions never meet on one package. The cost: switching the front end means re-applying the stereotype. Don't try to share or alias the id.

## Decision: account Pages are model elements, tagged with `angular-auth-page-id`

The stereotype's on-applied/on-changed script adds and removes the account Pages in an `Account` folder. Each is tagged with `angular-auth-page-id` metadata, marked Unsecured and routed under `/account/...`.

- **JWT:** Login, Register, ForgotPassword, ResetPassword, ConfirmEmail, ResendEmailConfirmation and AccessDenied, plus the Navigations between them.
- **OIDC:** AccessDenied only. Sign-in happens at the provider, which returns to the application's root; a local login page would have nothing to do.

**The JWT page ids carry the mode, so switching away from JWT removes them. AccessDenied keeps one id across modes**, so switching between JWT and OIDC keeps the AccessDenied Page.

## Decision: switching the Authentication never asks

The script applies the switch without a confirmation dialog and logs every outcome. This follows Intent.Blazor.Authentication's decision (see its CONTEXT.md, "switching the Authentication type never asks"): an on-changed script gets no caller context, so it cannot tell a person from an agent, and a dialog either throws under an external MCP client or blocks indefinitely under Intent's own chat. A person loses only the warning before Pages are removed; one Ctrl+Z reverts the whole switch, because the script's changes land in the same undo step as the property change. Do not reintroduce a confirmation without a typed way to tell the caller apart.

## Invariant: Login and AccessDenied routes come from the tagged Pages, never constants

`auth.guard.ts` and `auth.service.ts` get the Login and AccessDenied routes through `GetLoginRoute()` and `GetAccessDeniedRoute()` in `Api/AngularAuthentication.cs`, which read the route of the Page tagged with `angular-auth-page-id`, so a route the developer edited in the designer is followed. The `/account/login` and `/account/access-denied` constants there are only the fallback for a missing Page. **Do not hardcode account routes in templates.** This is the lesson of Intent.Blazor.Authentication's `GetLoginRoute`: hardcoded account routes drifted from the modelled ones there before 2.0.2.

## Decision: no dependency on Intent.Angular.HttpClients

An application can have authentication and no proxies. Instead, Intent.Angular.HttpClients writes two keys into each proxy template's file metadata: `requires-authorization` and `base-url-expression`. This module finds the proxy templates by template id and reads those keys to build the interceptor's list of authorized base URLs. Without HttpClients installed, or against a version that doesn't write the keys, the list is empty and no call gets a token. That is the safe failure: a token is never sent to a URL that wasn't recorded as secured.

## Decision: token storage, and no BFF for now

- **JWT:** the access token is in memory; the refresh token and the user are in `sessionStorage`. That survives a reload and is cleared when the tab closes, at the cost that any XSS can read it. Accepted; no backend-for-frontend for now.
- **OIDC:** storage is `angular-auth-oidc-client`'s own, `sessionStorage` by default.

## Invariant: JWT roles come from the access token only when it is a JWT

`AuthService` decodes roles from the access token only if it parses as a JWT. ASP.NET Core Identity's own bearer tokens (what `MapIdentityApi` issues by default) are opaque, so with them roles are empty client-side and role-guarded Pages and `*appHasRole` content stay hidden. This is correct, not a bug: there is nothing to read, and the API enforces roles regardless.

## Invariant: policies are not enforced in the browser

Modelers.UI's effective security (the Page, then its folders, then the package; the first Unsecured stops the walk) can carry roles and policies. Roles become `data: { roles }` on the route. A policy can't be evaluated in the browser, so a Page that requires one gets only `canActivate: [authGuard]` (signed in, plus any roles) and a Software Factory warning that the API must enforce it. Don't silently drop the policy without the warning.

## Decision: account markup is seeded once; code-behind members regenerate

The account Pages and the Profile region's user menu are written once, with Angular Material markup when Intent.Angular.Components.Material is installed and plain HTML otherwise. After that the markup belongs to the developer. The code-behind members are generated every run with `@IntentIgnoreBody()` bodies, so a member the markup needs keeps existing while its body stays the developer's.

## Decision: `angular-auth-oidc-client` matches the Angular major

The npm package is installed at the version line that supports the application's Angular major (19, 20 or 21), since each line of the package targets one Angular major.

## Decision: environment `auth` settings are written once

`environment.auth` (JWT: `apiBaseUrl`; OIDC: `authority`, `clientId`, `scope`, optional `redirectUrl`) is added once and then left alone, because its values are the developer's deployment configuration.

## Generated-code and module-code gotchas

- **Templates that export a function or constant use the export name as their class name** (`authInterceptor`, `authGuard`, `authConfig`). Other modules and factory extensions import them by that name **without tracking a template dependency**: tracking the dependency would also import the class name, which for these files is the export itself and duplicates or breaks the import.
- **Factory extension classes are `[IntentManaged(Mode.Merge)]`, and their helper types live in `Api/`.** The weaver drops any type other than the class in a Fully-managed factory extension file, so a helper declared beside the extension silently disappears on the next Software Factory run.

## Backends this module expects

- **JWT:** an ASP.NET Core Identity API with `MapIdentityApi`: `/login`, `/refresh`, `/register`, `/forgotPassword`, `/resetPassword`, `/confirmEmail`, `/resendConfirmationEmail`.
- **OIDC:** a public client registration with PKCE, and CORS allowing the SPA's origin.
