### Version 6.1.0

- New Feature: A Layout wraps the Pages in its own folder and the folders below it. Each Layout's Pages are lazy-loaded, each on its own, from `routes/<layout>.routes.ts` as the children of a route that renders the Layout, at the path their Routes share up to the first route parameter, with providers from `routes/<layout>.providers.ts`. Two Pages with the same Route are then an error, since they would sit in different files where Angular can't tell they clash. When no Page has the shared path as its Route, that URL shows the Page not found, like any unknown URL. Applications where no Layout wraps a Page generate as before, apart from the order of their routes (see the catch-all fix below). Once one does, a Layout that wraps no Pages is no longer shown, and the Software Factory warns about it.
- New Feature: `app.config.ts` accepts providers and `provideHttpClient` features from other modules, with their interceptors merged into one `withInterceptors([...])`.
- New Feature: Other modules can add route guards and route data to a Page's route, and to the route of a Layout that wraps Pages.
- New Feature: An operation that only navigates to a Page gets a generated `router.navigate` body, which fills the route and query parameters by name from the operation's parameters or the component's fields and leaves off null query parameters.
- New Feature: An operation that only returns the result of one mapped backend call is generated as an `Observable` passthrough.
- New Feature: The `Enable Theme Toggle` setting (on by default) generates `theme.service.ts` and a light/dark toggle in the Header region.
- New Feature: The `Use Custom Stylesheets` setting (off by default) stops `styles.scss` and `theme.scss` from being generated, for applications that bring their own.
- New Feature: Added the `angular-app-menu`, `angular-updating-styling` and `angular-ux-theme-sync` AI skills, a default `design.md`, and UI modelling instructions.
- Improvement: The layout and page AI skills now cover the authentication user menu, `*appHasRole`, and showing server validation errors next to their fields.
- Improvement: The UI modelling instructions and the `angular-app-menu` and `angular-layout-application-shell` AI skills explain how Layouts wrap the Pages in their folder, and where each area's routes, guards and menus are.
- Improvement: A new application's `MainLayout` has Header, Sider and Profile Regions and a menu entry for Home, so its shell, side menu and user menu are generated from the start.
- Fixed: The error for an unresolved service call named Intent.Blazor.HttpClients instead of Intent.Angular.HttpClients.
- Fixed: The side menu highlighted Home on every Page, and an area's home link on every Page below it.
- Fixed: In an application where no Layout wraps a Page, a Page with the Route `/**` hid every Page generated after it: their URLs showed the Page not found. `app.routes.ts` now lists the empty path after the other routes and the catch-all last, so expect those lines to move in an existing application.
- Fixed: The side menu showed links to secured Pages to everyone, signed out included. With Intent.Angular.Authentication 1.0.0-pre.3, each of those links now shows only to users who can open the Page.

> ⚠️ **A side menu you already have is not changed.** A Layout's side menu (`<layout>-sider.component.html` and `.ts`) is generated once, so make these edits yourself, or delete both files and run the Software Factory again if you haven't changed them.
>
> 1. Add `[routerLinkActiveOptions]="{ paths: 'exact', queryParams: 'ignored', matrixParams: 'ignored', fragment: 'ignored' }"` to the link to `/`, and to any link whose route another link's route sits under, such as `/admin` above `/admin/users`.
> 2. With Intent.Angular.Authentication 1.0.0-pre.3, add `*appHasRole` to the `<li>` of each link to a secured Page: `*appHasRole="''"` for any signed-in user, `*appHasRole="'Admin'"` for a role, `*appHasRole="['Admin', 'Manager']"` for any of several. A Layout's own menu doesn't need the Layout's own roles. When a link needs two separate requirements, wrap the `<li>` in `<ng-container *appHasRole="...">` for the second.
> 3. In the `.ts` file, add `HasRoleDirective` to the component's `imports`, and import it by its relative path to `src/app/auth/has-role.directive.ts`, for example `import { HasRoleDirective } from '../../auth/has-role.directive';` from `src/app/layout/main`.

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
