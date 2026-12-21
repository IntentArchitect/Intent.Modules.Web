# Intent.Angular.HttpClients — Context

The durable _why_ behind this module's design. Read before modifying it.

## What the module is responsible for

Generating the Angular services that call a backend modelled in Intent (a Service, Command or Query the User Interface calls, directly or through a Modelers.UI Proxy) and external APIs modelled as Proxies, together with their DTO and enum contracts, `ApiRequestError`, `JsonResponse`, `PagedResult` and `FileDownload`. One service per proxy (`HttpServiceProxyTemplate`), with one method per endpoint.

## Decision: proxy templates publish metadata for Intent.Angular.Authentication

Each proxy template's file metadata carries `requires-authorization` (`"true"` when any endpoint it calls is secured) and `base-url-expression` (the TypeScript expression for its base URL). Intent.Angular.Authentication reads them by template id to limit its interceptor's bearer token to those base URLs, as Intent.Blazor.HttpClients' metadata does for Blazor's `AuthorizationMessageHandler`. This module takes no dependency on Authentication; Authentication depends on this one.

## Decision: no hooks for Intent.Angular.Authentication's Identity API (2.1.0)

Intent.Angular.Authentication models the Identity API as an ordinary Proxy (`IdentityApi`), which this module generates like any other; Authentication reads its template (class name, import path, endpoints, `base-url-expression`) but changes nothing in it. Rejected, after it was built: hooks that let Authentication rename a service, move its file, add RxJS operators to its methods, or stop it and its DTOs being generated, to turn a recognised backend service into its `AuthService`. They tied this module's templates to another module's design and made a modelled call rewrite `auth.service.ts`. See Authentication's CONTEXT.md, "Decision: the Identity API is a modelled Proxy".

## Invariant: a nullable input is typed `T | null`

With a parameter per input (a service operation), a nullable input's parameter is `T | null`, as a DTO's nullable field is. The pre-call statements already skip a nullable query parameter when it is null, so the caller must be able to pass null. Before 2.1.0 the type omitted `| null`, so a caller couldn't.
