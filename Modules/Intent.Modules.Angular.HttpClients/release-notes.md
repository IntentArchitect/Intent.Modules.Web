### Version 2.1.0

- New Feature: A failed call rejects with an `ApiRequestError`, generated in `api-request-error.ts`, which carries the status, the ProblemDetails body and the validation errors by field.
- New Feature: An endpoint with the File Transfer stereotype that returns a file is downloaded as a `FileDownload` with its `blob`, `fileName` and `contentType`.
- Improvement: Each proxy records whether it calls secured endpoints, so that Intent.Angular.Authentication's interceptor sends the bearer token only to them.
- Fixed: A file upload endpoint generated a `postWithFormData` call that didn't compile.
- Fixed: An optional date query parameter generated unbalanced braces.
- Fixed: A Command or Query with one field passed that field with the wrong casing.
- Fixed: An endpoint returning a number, boolean or date generated a call that didn't compile. The response is now converted to that type.
- Fixed: A nullable parameter of a service operation (a route, query or header value) is typed `T | null`, so a caller can pass `null`. A null query parameter was already left out of the request.

### Version 2.0.0

> ⚠️ **NOTE**
>
> Breaking release, requiring Intent Architect 5.1.0 or later and Intent.Modelers.UI 2.0.

- New Feature: Generates an Angular service for each Modelers.UI 2.0 Proxy, calling either a backend operation modelled in Intent or an external HTTP API. An external Proxy gets its own base URL setting in the environment files.
- New Feature: PATCH endpoints are supported.
- Fixed: Two Proxy Operations calling the same backend operation failed the Software Factory.

### Version 1.0.1

- Improvement: Updated module dependencies to their latest versions.

### Version 1.0.0

Initial version