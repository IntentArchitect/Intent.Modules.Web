---
uid: modules-web.intent-angular
---

# Intent.Angular

This module generates an Angular application from the **User Interface** designer. Each Page, Dialog and Component generates a standalone Angular component (`.ts`, `.html` and `.scss`). The module also generates the application's routes, configuration, global styles, and the AI skills that help you implement each screen.

Companion modules add to it:

- **Intent.Angular.Components.Material** adds Angular Material, its theme and a toolbar and side menu layout.
- **Intent.Angular.HttpClients** generates the services that call your backend and any external APIs modelled as Proxies.
- **Intent.Angular.Authentication** signs users in with a JWT or OpenID Connect, guards secured Pages and adds the account Pages.
> ⚠️ **Upgrading from 5.x?** Version 6.0 is a breaking release built on Intent.Modelers.UI 2.0. Read [Upgrading to 6.0](#upgrading-to-60) before you update.

## Component Operation Bodies

A Component Operation's body is generated only when all of it can be. Otherwise, writing the body is left to you or to the AI. That happens when the operation:

- invokes another operation without an Invocation mapping,
- calls a Proxy Operation,
- calls a backend operation without an Invocation mapping,
- navigates or shows a dialog,
- or returns a value.

The services such an operation uses are still injected, along with `Router` when it navigates. An operation that calls a service keeps its `isLoading` and `serviceErrors` fields. The method gets `@IntentIgnoreBody()` and starts empty, or throws when it returns a value. `ngOnInit` keeps its reading of route and query parameters.

An operation whose actions all have mappings is generated in full, as before.

Some operations that navigate, show a dialog or return a value are still generated in full, because what they do is clear from the model:

- **Navigation.** An operation that only navigates to a Page gets a `router.navigate` body. Each route and query parameter of the Page is filled from the operation parameter or component field with the same name. A query parameter whose value is null is left off the URL.
- **Passthrough.** An operation that only returns the result of one mapped backend call returns that call's `Observable`, for the caller to subscribe to.
- **Show Dialog.** With Intent.Angular.Components.Material, an operation that only shows a Dialog gets a `MatDialog.open` body. Each of the dialog's inputs is passed from the operation parameter or component field with the same name.

## Settings

Both settings are in the **Angular Settings** group of the application's settings.

### Enable Theme Toggle

On by default. Generates `theme.service.ts` and a light/dark toggle in the Layout's **Header** region. The `ThemeService` sets `data-theme` on `<html>`, and with Intent.Angular.Components.Material, `styles.scss` applies a Material dark theme when it is `dark`. Turn it off for an application with one theme.

### Use Custom Stylesheets

Off by default. When on, `styles.scss` and `theme.scss` are not generated, so you can bring your own stylesheets. The rules in [Styles](#styles) then don't apply, and the AI skills ask you which files hold your theme.

## Styles

`theme.scss` holds the palette, the design tokens and the `page-container` and `info-display` mixins. It emits no CSS. `styles.scss` holds the global styles and, with Angular Material, the Material theme.

A component's `.scss` file imports only `theme.scss`:

```scss
@use '../../../theme' as *;

.home-container {
  @include page-container;
}
```

Never `@use` `styles.scss` from a component. Doing so copies all the global styles, and with Angular Material the whole Material theme, into that component, and production builds then fail their budgets. Put new shared tokens and mixins in `theme.scss`. Put new global classes in `styles.scss`, and use them from templates by class name.

## Layouts and areas

A Layout wraps the Pages in its own folder and in every folder below it. To give an admin area and a public site each their own shell, put each group of Pages in a folder with its own Layout:

```text
Public/        PublicLayout, Home (/), About (/about)
Admin/         AdminLayout, Dashboard (/admin), Users (/admin/users)
Account/       SignIn (/account/sign-in): no Layout
```

For each Layout that wraps Pages, the Software Factory generates:

- In `app.routes.ts`, one route that renders the Layout at the path its Pages' Routes start with (`admin`), and lazy-loads its Pages with `loadChildren`. The Layout loads with `loadComponent`, the first time one of its Pages is opened.
- `routes/<layout>.routes.ts`, with the Pages' routes relative to that path. Each Page loads on its own with `loadComponent`, the first time it is opened. The Layout's router outlet renders them.
- `routes/<layout>.providers.ts`, an empty list of providers for the area. It's created once, for your own providers.
- The Layout's own files in its folder, for example `admin/admin/admin.component.ts`.

`app.component.ts` then holds only a `<router-outlet>`. A Page with no Layout in its folder or a folder above it, such as a sign-in Page, renders with no Layout. Keep each Page's Route absolute: the Software Factory works out the area's path from the Routes.

When no Page has the area's own path as its Route, that URL shows the Page not found, like any unknown URL. The Page not found can sit in any area.

The designer reports an error for two Layouts in one folder, and for a Layout in a folder below another Layout's. When Layouts wrap Pages, the Software Factory also reports an error for two Pages with the same Route, since they would sit in different files where Angular can't tell they clash, and for two Layouts whose names give the same routes file (`Admin` and `AdminLayout` both give `admin.routes.ts`).

Only a Layout in a folder wraps Pages, never one at the root of the package. While no Layout wraps a Page, the application generates as before: `app.routes.ts` lists every Page, the empty path after the others and a `/**` Page last, and they all render inside the first Layout. Once one Layout wraps Pages, that's over for the whole application: a Layout that wraps no Pages is no longer shown, and the Software Factory warns about it. So when you add the first area, also move your existing Layout into the folder of the Pages it should wrap, or the other Pages lose their shell.

### Moving a Layout or Page to another folder

The Software Factory moves only the `.ts` file. A Layout's or Page's `.html` and `.scss`, and a Layout's Region components, are created once and never overwritten, so they stay in the old folder until a second Software Factory run creates them in the new one. Run the Software Factory twice, copy over any edits from the old files, then delete them. This is a gap in Intent Architect itself (ADO-2613).

## Extension Points

Other modules can add to what this module generates without editing its templates. To add a provider to `app.config.ts`, such as `provideAuth(authConfig)`, publish a `ProviderRequestEvent`. To pass a feature to the application's one `provideHttpClient(...)` call, publish an `HttpClientFeatureRequestEvent`; interceptors requested with `HttpClientFeatureRequestEvent.ForInterceptor` are merged into a single `withInterceptors([...])` in their `Order`. Both take the `AngularImport`s the expression needs, from an npm package or from another template's file. To add route guards or route data to a Page's route, such as `canActivate` and `data`, call `AddRouteDecorator` on the `AppRoutesTemplate`; to add them to the route of a Layout that wraps Pages, call `AddAreaRouteDecorator`. Intent.Angular.Authentication uses all of these.

## Upgrading to 6.0

Version 6.0, together with Intent.Angular.Components.Material 2.0 and Intent.Angular.HttpClients 2.0, is built on Intent.Modelers.UI 2.0. In that version a screen is its own **Page**, **Dialog** or **Component** element, and the Component View tree is gone. It requires Intent Architect 5.1.0 or later. The [Intent.Modelers.UI](https://docs.intentarchitect.com/articles/modules-common/intent-modelers-ui/intent-modelers-ui.html#upgrading-from-1x) documentation describes everything the designer converts. This section covers what the upgrade means for an Angular application.

### Before you upgrade

Commit your application, so you can review what the update changes.

### Update the modules

Update Intent.Angular to 6.0. Also update Intent.Angular.Components.Material to 2.0 and Intent.Angular.HttpClients to 2.0 if you have them. Then run the Software Factory and review its changes before you apply them. Each screen keeps generating the same files at the same paths.

### Check the converted model

- **Model Definitions become Contracts.** A Contract has properties only, so it is generated as an interface. A Model Definition that had constructors or operations was generated as a class, and is now generated as an interface.
- **Navigation must target a Page.** A Navigation to a Dialog or a Component now reports an error. Open a Dialog with **Show Dialog** instead, and place a Component inside another element with **Composition**.
- **Layout regions.** For a Layout with **Header**, **Sider**, **Footer** or **Profile** Regions, a component is created for each of those regions. An existing layout's HTML is never rewritten, so add the region selectors (for example `<app-main-header>`) to it where you want them.
- **Dialog data with Angular Material.** With Intent.Angular.Components.Material, dialog data injection (`MAT_DIALOG_DATA`) now applies only to a Dialog, or to a Component that a Show Dialog association targets. Previously, every Component that wasn't a page got it.

### Remove Intent.Modelers.UI.Core

A new application doesn't use Intent.Modelers.UI.Core. If your application already has it, updating moves it to its 2.0 version, so that leftover 1.x elements keep a definition. You can uninstall it once nothing in your model still relies on it. Before you uninstall it, clear the following, or the designer reports errors afterwards:

1. Delete the **Component Views** and **View Bindings**. Modelers.UI 2.0 doesn't use them.
2. Re-type each Property typed as a backend **Command** or **Query** to a Contract or DTO with the same fields. Modelers.UI 2.0 doesn't accept a Command or a Query as a Property's type.
3. Delete any **Constructor** left in a Contract by a converted Model Definition.
4. Keep Intent.Modelers.UI.Core installed while any of your Navigations or Show Dialogs has a mapping you still need to edit. Only Intent.Modelers.UI.Core defines those mappings.

### Expect these changes in the generated code

- **Some operation bodies are handed over to you.** See [Component Operation Bodies](#component-operation-bodies). An operation that already exists in your code keeps its current body, including any edits. The method keeps its `@IntentMerge()` decorator, because the Software Factory doesn't change an existing decorator. Change it to `@IntentIgnoreBody()` to make the hand-over explicit. Otherwise, the body is generated again if the operation later becomes fully mapped.
- **Check operations that navigate, show a dialog or invoke another operation.** Previously, the parts of an operation that could be generated were generated and the rest were silently left out, so these bodies may be incomplete.
- **The production bundle budget is raised.** `angular.json` is regenerated with an `initial` budget of 1 MB (warning) and 1.5 MB (error).

### Fix component styles

In earlier versions, component styles imported `styles.scss`, which breaks the rule in [Styles](#styles). `styles.scss`, `theme.scss` and the sample page and layout styles are written only once, so an existing application keeps its current styles. If `ng build` reports a component style over its budget, fix it by hand:

1. With Intent.Angular.Components.Material, move the design tokens (`$success-color` through `$spacing-2xl`) from `styles.scss` into `theme.scss`. In those tokens, drop the `theme.` prefix on the colours they use (`#{theme.$primary-color}` becomes `#{$primary-color}`). Without Material, the tokens are already in `theme.scss`, so skip this step.
2. Add `@mixin page-container { … }` and `@mixin info-display { … }` to `theme.scss`. Give each the rules of the `.page-container` or `.info-display` class, without any `theme.` prefix. Then make those classes `@include` the mixins.
3. In `styles.scss`, import the theme with `@use './theme' as *;`, and remove `@forward 'theme.scss';` if it's there. With Material, also drop every remaining `theme.` prefix in `styles.scss` (`theme.$my-theme` becomes `$my-theme`, `theme.$primary-color` becomes `$primary-color`, and so on). Otherwise Sass reports `There is no module with the namespace "theme"`.
4. In each component `.scss` file:
   - Replace `@use '../../../styles.scss' as *;`, and any `@use '../../../theme' as theme;`, with `@use '../../../theme' as *;`.
   - Drop the `theme.` prefixes.
   - Replace `@extend .page-container;` with `@include page-container;`, and `@extend .info-display;` with `@include info-display;`.
