# Intent.Angular.Authentication — Context

The durable _why_ behind this module's design. Read before modifying it.

## What the module is responsible for

Generating the authentication wiring for an Angular application in two **Authentication** modes: Bearer Token (JWT) against an ASP.NET Core Identity API, and Single Sign-On (OpenID Connect) through `angular-auth-oidc-client` with the Authorization Code flow and PKCE. It owns the `src/app/auth` files (`auth.service.ts`, `auth.interceptor.ts`, `auth.guard.ts`, `has-role.directive.ts`, `jwt-token-store.ts` for JWT, `auth.config.ts` for OIDC), the account Pages it adds to the model, and the extensions it makes to Intent.Angular's `app.config.ts`, environment files and routes.

## Decision: the `Security` stereotype mirrors Blazor's, as a separate definition

The stereotype on the User Interface package is named `Security`, always applied with Authentication `None` by default, and offers `None`, `Bearer Token (JWT)` and `Single Sign-On (OpenID Connect)`: the same names and values as Intent.Blazor.Authentication's, so a model reads the same whichever front end generates it.

It is **its own stereotype definition with its own id**, because Blazor's lives in a .NET module. An application has Angular or Blazor authentication, never both, so the two definitions never meet on one package. The cost: switching the front end means re-applying the stereotype. Don't try to share or alias the id.

## Decision: account Pages are model elements, tagged with `angular-auth-page-id`

The stereotype's on-applied/on-changed script adds and removes the account Pages in an `Account` folder. Each is tagged with `angular-auth-page-id` metadata, marked Unsecured and routed under `/account/...`.

- **JWT:** Login, Register, ForgotPassword, ResetPassword, ConfirmEmail, ResendEmailConfirmation and AccessDenied, plus the Navigations between them, and the Identity API they call (see "Decision: the Identity API is a modelled Proxy").
- **OIDC:** AccessDenied only. Sign-in happens at the provider, which returns to the application's root; a local login page would have nothing to do.

**The JWT page ids carry the mode, so switching away from JWT removes them. AccessDenied keeps one id across modes**, so switching between JWT and OIDC keeps the AccessDenied Page.

## Decision: switching the Authentication never asks

The script applies the switch without a confirmation dialog and logs every outcome. This follows Intent.Blazor.Authentication's decision (see its CONTEXT.md, "switching the Authentication type never asks"): an on-changed script gets no caller context, so it cannot tell a person from an agent, and a dialog either throws under an external MCP client or blocks indefinitely under Intent's own chat. A person loses only the warning before Pages are removed; one Ctrl+Z reverts the whole switch, because the script's changes land in the same undo step as the property change. Do not reintroduce a confirmation without a typed way to tell the caller apart.

## Invariant: Login and AccessDenied routes come from the tagged Pages, never constants

`auth.guard.ts` and `auth.service.ts` get the Login and AccessDenied routes through `GetLoginRoute()` and `GetAccessDeniedRoute()` in `Api/AngularAuthentication.cs`, which read the route of the Page tagged with `angular-auth-page-id`, so a route the developer edited in the designer is followed. When the tagged Login Page is deleted, `FindLoginPage()` falls back to the Page that signs users in: one whose Call Service Operation (from the Page or a Component Operation) targets the Proxy Operation tagged `login`, or an Intent.AspNetCore.IdentityService `Login` operation (it or its Service carries the "Identity Service Handler" stereotype). When the AccessDenied Page is deleted, `FindAccessDeniedPage()` falls back to a Page routed at `/account/access-denied`, else the guard returns to `/`: a redirect to a route no Page has fails silently in Angular. `AuthPageDefaultContentExtension` warns in both cases. Found by end-to-end testing with hand-modelled account screens (IdentityStore.Custom.Web). **Do not hardcode account routes in templates.** This is the lesson of Intent.Blazor.Authentication's `GetLoginRoute`: hardcoded account routes drifted from the modelled ones there before 2.0.2.

## Decision: depends on Intent.Angular.HttpClients (from 1.0.0-pre.1)

Until 1.0.0-pre.0 this module took no dependency on HttpClients, so that an application could have authentication without proxies. It now does (`.imodspec` dependency on 2.1.0-pre.1, hand-added, and a project reference), because in JWT mode the Identity API is a Proxy that HttpClients generates (next decision): `AuthService`, the account Pages and the interceptor resolve its service through HttpClients' `HttpServiceProxyTemplate` (class name, import path, endpoints and `base-url-expression` metadata). HttpClients has no hooks for this module; it generates the Proxy like any other. The interceptor's authorized base URLs are still read from the proxy templates' `requires-authorization` and `base-url-expression` metadata (`AuthorizedUrlsExtension`).

## Decision: the Identity API is a modelled Proxy; AuthService is the session (user decision, 2026-12-18)

In JWT mode the Security stereotype's script also models, in an `Account/IdentityApi` folder:

- an `IdentityApi` **Proxy** (tagged `angular-auth-proxy-id = identity-api`, Base URL `https://localhost:5001/`) whose **Proxy Operations** carry HTTP Requests to the `MapIdentityApi` routes (each tagged with `angular-auth-operation-id`: `login`, `refresh`, `register`, `forgot-password`, `reset-password`, `confirm-email`, `resend-confirmation-email`);
- the **Contracts** they use (tagged `angular-auth-contract-id`), named as Intent.AspNetCore.IdentityService names its DTOs (`LoginRequestDto`, `AccessTokenResponseDto`, ...);
- a **Call Service Operation** from each account Page to the operation it calls (the user chose to model them).

Intent.Angular.HttpClients generates the Proxy's service (`identity-api.ts`, with its own `identityApiConfig` environment entry) like any other. `AuthService` holds only the session: `startSession(tokens, email)`, which the Login Page calls with what `identityApi.login` returned, `refreshSession()`, which calls the operation tagged `refresh`, and the signals, guard and role helpers. The seeded account Page bodies call `identityApi` directly.

When the backend is modelled in Intent (Intent.AspNetCore.IdentityService), the developer either connects each Proxy Operation to its backend operation (removing its HTTP Request; the designer checks the Contracts against the DTOs), or deletes the Proxy and calls the backend directly. Either way the model shows the one client. Elements the script finds by their tags are left as they are, so those edits survive; it only creates what is missing, and removes the tagged elements when leaving JWT.

**Why (rejected, in order, after each was built):**

- **A fixed `AuthService` that was also the Identity API client, and recognising a modelled backend service by its routes (`POST login` + `POST refresh`) to generate it as `AuthService`.** Modelling one call rewrote the whole of `auth.service.ts` (another layout, DTOs imported instead of declared, the backend's base URL), and the result depended on whether the file existed before.
- **The same fixed `AuthService`, with the recognised service and its DTOs redirected to it and generating nothing.** It worked, but needed a C# copy of IdentityService's contract kept in step across repositories, route matching, hooks in HttpClients' templates (`Output*`, `GenerateFile`, `ResolveToFile`) and drift warnings. The user found it convoluted. Modelling the Identity API as a Proxy removes all of that: one client, visible in the model, generated by the ordinary path.

## Invariant: AuthService needs a Refresh operation: the IdentityApi Proxy's, else Intent.AspNetCore.IdentityService's

`AuthService.refreshSession()` calls the service method of the Proxy Operation tagged `refresh` with `{ refreshToken }` and passes what it returns (`accessToken`, `refreshToken`, `expiresIn`) to `applyTokens`, which `startSession` also calls before announcing the sign-in. That is the only shape this module depends on; everything else about the Proxy is the developer's. Without the Proxy it falls back to Intent.AspNetCore.IdentityService's Refresh operation when a Page calls it (see "Decision: without the Proxy, account Pages use the backend's generated IdentityService client"); without either, `AuthService` still compiles but can't renew the session, and the Software Factory warns. The script's operation and Contract shapes mirror Intent.AspNetCore.IdentityService's (`OnInstallMigration`, in Intent.Modules.NET), so that connecting them to its operations type-checks; when IdentityService changes, change `security-sync.js` with it.

## Invariant: a refresh belongs to the session it was sent for (ADO-2694)

In JWT mode a refresh can be answered after the user signed out, or after someone else signed in. `AuthService` therefore compares the stored refresh token with the one it sent before applying an answer, on success (which would restore the old user) and on failure (which would sign the new one out), and shares an in-flight refresh only between callers holding the same token. The start-up refresh is a second case: nothing is sent until the first guard subscribes to `whenReady()`, which on a public page can be long after the constructor, so `ready$` calls `refreshSession()` only then, and only without an access token. Never build the request in the constructor: it would hold the refresh token of whoever was signed in at page load. Without a Refresh operation there is no request, and the constructor does call `refreshSession()`, so that a reload signs the user out at once.

It stays lazy on purpose. Sending it on every page load, as the OpenID Connect constructor does, would sign a user out when the Identity API is briefly down during a reload of a public page.

## Invariant: a sign-in cancels the unanswered requests (ADO-2694)

In JWT mode a request can outlive the session it was sent in, and anything that subscribes to it again runs the interceptor again, which attaches whatever token is current: the retry after a late 401, and the service proxies' `retry(this.retries)` after an error or their `timeout`. So `startSession` emits `signedIn$` and the interceptor ends its pipe with `takeUntil` on it. A cancelled request completes without an error, so neither `retry` nor the timeout resends it. Code that starts a new request when one completes (`repeat`, `concat`, a hand-written second step) still does, as the user who has just signed in. A count of sign-ins checked on the 401 can't do this, because each new subscription reads it afresh. `takeUntil` must stay last in the pipe. It stops listening once the response has arrived: `startSession` called from an operator on that request (a custom tenant switch or external sign-in) would otherwise complete the operators downstream before the response reached them, losing it without an error. Only a sign-in emits, so a renewal (which rotates the refresh token, and so can't identify a sign-in) and a plain sign-out leave the retry and the redirect to sign-in as they were. User names aren't compared, because an opaque token need not identify anyone. The cost: whatever the interceptor has unanswered at a sign-in (requests to the authorized base URLs) is cancelled, including a call made while signed out, and a caller using `firstValueFrom` gets `EmptyError`. OpenID Connect needs none of this: signing in again leaves the page.

## Decision: the session helpers are `redirectToLogin` and `refreshSession`

`login` and `refresh` are the Identity API's operations, so the session helpers that had those names were renamed in both modes, so the guard, interceptor and Profile menu are the same everywhere: `redirectToLogin(returnUrl)` and `refreshSession()`. The Profile menu's code-behind and the account Pages' bodies are written once, so an application that has them from 1.0.0-pre.0 edits them (see the release notes' upgrade note). The test applications' account Page code-behind was deleted and re-seeded.

## Invariant: the Identity API's own calls skip the interceptor's token and 401 handling

The interceptor's `identityUrls` are the URLs of the IdentityApi service's operations, built from its `base-url-expression` metadata and each endpoint's route exactly as HttpClients builds them. They never get the bearer token or the refresh-and-retry: a 401 from sign-in is a wrong password, not an expired session, and a failed refresh must not refresh again. This matters once the Proxy is connected to a backend whose base URL is also secured. Pages may also call Intent.AspNetCore.IdentityService's operations directly (beside the Proxy, or instead of it), so the anonymous endpoints of any HttpClients service whose operations carry the "Identity Service Handler" stereotype are listed too: otherwise a direct sign-in shares the secured base URL of the application's other services and gets the token and the refresh-and-retry.

## Decision: without the Proxy, account Pages use the backend's generated IdentityService client

When the IdentityApi Proxy is deleted and an account Page calls an Intent.AspNetCore.IdentityService operation directly, `AuthPageDefaultContentExtension` seeds and types that Page's `identityApi` field against the service HttpClients generates for the backend Service (its methods have the Proxy's names, since both are named after the same operations). Before, the field stayed typed `IdentityApi`, a class that no longer existed, and the TypeScript weaver reverted a developer's fix on every run, so the README's "delete the Proxy" option could not be made to build. Likewise `AuthService` renews through that generated service when a Page calls Intent.AspNetCore.IdentityService's `Refresh` operation (HttpClients only generates the methods of operations something calls, so a Page must call it); without it the session can't be renewed, so every page reload signs the user out, and the Software Factory warns. Found by end-to-end testing (IdentityStore.Direct.Web).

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

`environment.auth` (OIDC only: `authority`, `clientId`, `scope`, optional `redirectUrl`; in JWT mode the Identity API's address is Intent.Angular.HttpClients' `identityApiConfig` entry for the IdentityApi Proxy) is added once and then left alone, because its values are the developer's deployment configuration.

## Generated-code and module-code gotchas

- **Templates that export a function or constant use the export name as their class name** (`authInterceptor`, `authGuard`, `authConfig`). Other modules and factory extensions import them by that name **without tracking a template dependency**: tracking the dependency would also import the class name, which for these files is the export itself and duplicates or breaks the import.
- **Factory extension classes are `[IntentManaged(Mode.Merge)]`, and their helper types live in `Api/`.** The weaver drops any type other than the class in a Fully-managed factory extension file, so a helper declared beside the extension silently disappears on the next Software Factory run.
- **Changing the class JSDoc of a generated TypeScript file breaks the TypeScript weaver** (Intent.Code.Weaving.TypeScript 2.0.3: "The children of the old and new trees were expected to have the same count"): it keeps the file's old comment and adds the new one. `auth.service.ts` changed its JSDoc in 1.0.0-pre.1, so an application upgrading from 1.0.0-pre.0 deletes it (it holds no bespoke code) before running the Software Factory; the release notes say so. Avoid changing a generated class's JSDoc otherwise.
- **`AuthService`'s class JSDoc and its field initializers are identical in every Authentication**, so that switching between JWT and OpenID Connect merges `auth.service.ts`. End-to-end testing found both breaking the switch: the per-mode JSDoc crashed the weaver, and after that was fixed the JWT-only `user = signal(this.tokenStore.user)` initializer survived into the OpenID Connect file (the weaver keeps changed initializers), so `user` now starts as `null` everywhere and the JWT constructor sets it. Keep the JSDoc text and every initializer mode-neutral and stable; put mode-specific code in constructors and methods.
- **The TypeScript weaver updates type annotations and imports, but not initializers or other expressions, when a generated name changes.** Renaming the IdentityApi Proxy leaves `inject(IdentityApi)` in `auth.service.ts` (even though it is fully generated) and in the account Pages; Intent.Angular's `app.routes.ts` keeps `component: LoginComponent` after a Page rename. The README tells developers to fix `inject(...)` and delete `auth.service.ts`. Intent.Angular also moves only a renamed Page's `.ts`, leaving its `.html` and `.scss` in the old folder.
- **After updating this module from 1.0.0-pre.0 in a running Intent, the open User Interface designer kept running 1.0.0-pre.0's Security stereotype script** (only the account Pages, no Proxy) until it reloaded from disk. Re-selecting the Authentication after the reload ran the new script.

## Backends this module expects

- **JWT:** an ASP.NET Core Identity API with `MapIdentityApi`: `/login`, `/refresh`, `/register`, `/forgotPassword`, `/resetPassword`, `/confirmEmail`, `/resendConfirmationEmail`. Set `environment.identityApiConfig.baseUrl` to its address, or connect the IdentityApi Proxy's operations to it when it is modelled in Intent (see above).
- **OIDC:** a public client registration with PKCE, and CORS allowing the SPA's origin.
