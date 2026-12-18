### Version 1.0.0

- New Feature: The `Security` stereotype on the User Interface package chooses the Authentication: `None`, `Bearer Token (JWT)` or `Single Sign-On (OpenID Connect)`.
- New Feature: Choosing an Authentication adds the account Pages it needs to an `Account` folder and removes those of the previous choice.
- New Feature: Generates `auth.service.ts`, `auth.interceptor.ts`, `auth.guard.ts` and `has-role.directive.ts` in `src/app/auth`, plus `jwt-token-store.ts` for JWT or `auth.config.ts` for OpenID Connect.
- New Feature: Bearer Token (JWT) signs in, registers, resets passwords and confirms emails against an ASP.NET Core Identity API, and refreshes the access token when it expires.
- New Feature: Single Sign-On (OpenID Connect) signs in with the Authorization Code flow and PKCE through `angular-auth-oidc-client`, installed at the version that matches your Angular version.
- New Feature: The interceptor adds the bearer token only to calls to proxies that call secured endpoints.
- New Feature: Secured Pages get `canActivate: [authGuard]` and the roles they require, which send a signed-out user to sign in and a user without the role to the Access Denied page.
- New Feature: The `*appHasRole` directive shows markup only to users with one of the given roles.
- New Feature: The account Pages and the Profile region's user menu are scaffolded with Angular Material markup when Intent.Angular.Components.Material is installed, and with plain HTML otherwise.
- New Feature: A Page that requires a policy gets a Software Factory warning, because policies can't be checked in the browser.
- New Feature: The Software Factory warns when no Layout has both a Header and a Profile Region, because the user menu then has nowhere to render.
