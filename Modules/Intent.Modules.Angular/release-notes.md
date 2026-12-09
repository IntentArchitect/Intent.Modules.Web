### Version 6.0.0

> ⚠️ **NOTE**
>
> Breaking release, requiring Intent Architect 5.1.0 or later and Intent.Modelers.UI 2.0. Updating converts your User Interface model; see [Upgrading to 6.0](https://docs.intentarchitect.com/articles/modules-web/intent-angular/intent-angular.html#upgrading-to-60) for what to check.

- New Feature: Built on Intent.Modelers.UI 2.0 (Pages, Dialogs and Components). Existing applications keep their files.
- New Feature: Contracts in a folder or the package get their own TypeScript interface files.
- New Feature: A Layout's Header, Sider, Footer and Profile Regions are scaffolded as their own components.
- New Feature: A Component Operation's body is generated only when all of it can be; otherwise it's left for you or the AI to implement.
- Improvement: A Page with no Route is routed at its name.
- Fixed: Component styles no longer import `styles.scss`, which made production builds fail their budgets.
- Fixed: A screen with two or more operations that call services didn't compile.

### Version 5.1.1

- Improvement: Updated module dependencies to their latest versions.

### Version 5.1.0

- Improvement: Converted template and markdown files to use skills.
- Improvement: AI Context improved to provide more consistant and better AI results.
- Improvement: Code builders updated to generate more consistant code, specifically around Intent Managed decorators

### Version 5.0.0

- Improvement: Overhaul of the module to support Angular 18 and leverage the latest features of Intent Architect.
- Improvement: Added support to be able to choose Angular version.

### Version 4.0.0

- Improvement: Updated Angular dependency to `17.3.8`.

### Version 3.4.3

- Bugfix: Under certain circumstances an exception would be thrown during software factory execution.

### Version 3.4.2

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 3.4.1

- Updated supported client version to [3.3.0-pre.0, 4.0.0).

### Version 3.4.0

- Update: `ApiService` template enriched to provide class with more options.
