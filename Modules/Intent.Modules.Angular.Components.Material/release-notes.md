### Version 2.1.0

- New Feature: A failed generated service call is shown in a `MatSnackBar`.
- New Feature: An operation that only shows a Dialog gets a generated `MatDialog.open` body, which passes the dialog's inputs by name.
- New Feature: With the Angular `Enable Theme Toggle` setting on, `styles.scss` includes a Material dark theme that applies when `<html data-theme="dark">`.
- Improvement: The Roboto and Material Icons fonts are self-hosted from npm (`@fontsource/roboto`, `material-icons`), listed in `angular.json`'s `styles`, instead of loaded from fonts.googleapis.com. `index.html` no longer has Google font links added, so links you delete stay deleted. An existing application keeps its Google links until you delete them. See [Fonts and icons](https://docs.intentarchitect.com/articles/modules-web/intent-angular/intent-angular.html#fonts-and-icons).

### Version 2.0.0

> ⚠️ **NOTE**
>
> Breaking release, requiring Intent Architect 5.1.0 or later, Intent.Angular 6.0 and Intent.Modelers.UI 2.0. See [Upgrading to 6.0](https://docs.intentarchitect.com/articles/modules-web/intent-angular/intent-angular.html#upgrading-to-60) in the Intent.Angular documentation for what to check.

- New Feature: Built on Intent.Modelers.UI 2.0. No longer depends on Intent.Modelers.UI.Core.
- New Feature: A Layout with Header, Sider or Footer Regions gets a toolbar and side menu shell that hosts their components.
- Improvement: Dialog data injection applies only to Dialogs, and to Components opened with Show Dialog.
- Improvement: A layout imports the Material modules its HTML uses.
- Fixed: The sample page styles re-emitted the whole Material theme, which made production builds fail their budgets.
- Fixed: A new application's theme ignored the Primary Color and Accent Color settings until the next Software Factory run.
- Fixed: A dialog with Bindable properties but no `ngOnInit` operation failed the Software Factory.

### Version 1.0.1

- Improvement: Updated module dependencies to their latest versions.

### Version 1.0.0

Initial version
