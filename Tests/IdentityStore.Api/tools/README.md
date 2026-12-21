# End-to-end tests for Intent.Angular.Authentication (JWT)

IdentityStore.Api is the backend for five Angular front ends that test Intent.Angular.Authentication end to end, each
covering a different way of modelling the account screens:

| Front end | Port | What it covers |
| --- | --- | --- |
| IdentityStore.Web | 4200 | The `IdentityApi` Proxy as the Security stereotype models it (HTTP Requests), plus hand-modelled Pages that call the Proxy (account tools) and the backend's `IdentityService` directly (quick sign-in, profile). |
| IdentityStore.Connected.Web | 4201 | The Proxy's operations connected to the backend's `IdentityService`; the Login and Access Denied Pages renamed and re-routed; the Proxy and its Refresh operation renamed. |
| IdentityStore.Custom.Web | 4202 | The created account Pages deleted and replaced with hand-modelled ones that call the Proxy. |
| IdentityStore.Direct.Web | 4203 | The Proxy deleted; the account Pages call the backend's `IdentityService` directly, and the Login Page also calls its Refresh. |
| IdentityStore.Upgrade.Web | 4204 | Generated with 1.0.0-pre.0, upgraded, then switched JWT → None → OpenID Connect → JWT. |

In Development the backend seeds `admin@identitystore.test` / `Admin123!` (in the Identity role `Admin`, which the access token carries as a `role` claim) and
`user@identitystore.test` / `User123!`, issues 60-second access tokens so token renewal can be tested, and sends email
to `localhost:2525`.

## Run

From `Tests/IdentityStore.Api`:

```bash
node tools/smtp-sink.mjs                                   # writes each email to tools/mail
dotnet run --project IdentityStore.Api.Api --launch-profile IdentityStore.Api.Api   # https://localhost:44314
```

Serve each front end with `npx ng serve --port <port>` (table above), then from `tools/e2e` (after `npm install`):

```bash
E2E_MIX=1 node identity-e2e.mjs http://localhost:4200 ../mail
E2E_ROUTES='{"login":"/auth/sign-in","denied":"/auth/forbidden"}' node identity-e2e.mjs http://localhost:4201 ../mail
E2E_ROUTES='{"login":"/sign-in","register":"/sign-up","confirm":"/verify-email","resend":"/verify-email","forgot":"/recover","reset":"/recover","denied":"/"}' node identity-e2e.mjs http://localhost:4202 ../mail
node identity-e2e.mjs http://localhost:4203 ../mail
node identity-e2e.mjs http://localhost:4204 ../mail
```

`E2E_ROUTES` overrides the account routes (default `/account/...`); `E2E_MIX` adds IdentityStore.Web's five checks of
its hand-modelled pages. The runs can overlap: refresh tokens aren't stored (Intent.AspNetCore.IdentityService
2.0.0-pre.2), so simultaneous sign-ins of the seeded admin don't conflict.

The confirmation email links to the backend's `confirmEmail` endpoint. To have it open a front end's Confirm Email page
instead, which the Confirm Email check then follows, start the backend with that page's URL:

```bash
IdentityService__ConfirmEmailUrl=http://localhost:4200/account/confirm-email dotnet run --project IdentityStore.Api.Api --launch-profile IdentityStore.Api.Api
```

The script drives Microsoft Edge (Playwright's `msedge` channel) through 22 checks: the guard and returnUrl, register
(and its errors), confirm email, resend confirmation, sign in (and a wrong password), the bearer token on secured calls
only, the Admin role from the JWT (guard, Access Denied, `*appHasRole`, the side menu), restoring the session on reload,
renewing an expired token (on start-up and through the interceptor's 401 retry), a rejected refresh token, sign out, and
forgot / reset password. Each run takes about two minutes, most of it waiting for tokens to expire.
