---
name: ui-modeling-angular.instructions
description: General guidance for AI on how to model UIs for Angular.
template-id: Intent.Angular.AI.UIModellingInstructionsTemplate
contentHash: 839EC56D05EC7263FCCF18088811D285582796E7C59E2FA18124EB3E5DB02C6F
---
## General Rules

- UI Pages / Dialogs / Components should be modeled in the UI Designer.
- Any navigation between Pages should be modeled.
- Pages / Components which are designed to talk to services should model those service interactions.
- If Pages / Components talk to Services the Service Package (where the services are modeled) should be added as a reference in the UI Designer (if its not already there).
- With the Intent.Angular.Authentication module installed, restrict a page to signed-in users, or to roles, with the Secured stereotype on the Page; Intent generates its route guard (`canActivate` and `data.roles`). Never ask for guards to be hand-written.

## Global navigation

A `Navigation` association from a Layout (usually `MainLayout`) to a page is itself the signal to create a menu item for the page — Navigation items are not modeled separately. The item's label is the Page's Title (its Page stereotype) when set, otherwise the page name in sentence case.

State the item's region in the association's own Comment (e.g. "Navigate to the product list page from the sider menu"); there is no stereotype for it. The closed vocabulary is Header, Sider, Footer and Profile, each of which is a Region on the Layout with that name. A comment that names no region defaults to Sider. Use Profile for pages belonging in the profile/account menu. If the named Region doesn't exist on the Layout, add it to the Layout as well. The Profile menu renders inside the Header, so a Layout with a Profile Region needs a Header Region too: add both. With the Intent.Angular.Authentication module installed, the sign-in / sign-out menu also renders in the Profile Region.

Model a Layout navigation for each **root-level entry page**: one whose route is stable and needs no route parameters, and which is a top-level capability a user would reach from the application shell (typically list, search or dashboard pages).

Do **not** model one for create, edit, details, manage or any page needing a route parameter (e.g. `/products/{id}`): such a page can't be a menu item, because there is nothing to fill its parameters with. Reach it by navigating from another page instead.

If it is unclear which pages are root-level entry points, or whether a workflow page belongs in global navigation, ask the user which screens to expose and in which region.

**After changing any Layout navigation or Region**, the app menu must be reconciled: the Layout's region components (e.g. `src/app/layout/main/main-sider.component.html`) are created once and then never regenerated. Never run the `angular-app-menu` skill yourself and never edit the menu files directly: gather the context that skill needs and hand it to a `coding` sub-agent once, at the end of the unit of work, instructing it to call `use_skill` for `angular-app-menu` first. The context is, for each Navigation from the Layout to a Page: the page's name, its Title when set, its route, the roles its Secured stereotype requires (or that it requires signing in), and the association's Comment verbatim; plus any navigations removed, and any Regions added to or removed from the Layout.
