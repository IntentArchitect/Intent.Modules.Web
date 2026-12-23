using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.Modules.Common.FileBuilders.MarkdownFileBuilder;
using Intent.Modules.Common.Templates;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.ProjectItemTemplate.Partial", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.AI.AppMenuSkill
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class AppMenuSkillTemplate : MarkdownBaseTemplate<object>, IMarkdownFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.AI.AppMenuSkillTemplate";

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public AppMenuSkillTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
            WithContentHashing = true;
            MarkdownFile = new MarkdownFile($"SKILL", "md", "angular-app-menu")
                .FromMarkdown($$"""
---
name: angular-app-menu
description: Keeps an Angular Layout's menus (its Header, Sider, Footer and Profile region components, beside the Layout's own files) in sync with the Pages the Layout navigates to in the UI model, or populates them from a natural-language description of the menu. Resolves each item's region from its Navigation's own Comment, gates items with *appHasRole only when the Authentication module is installed, and keeps the Layout's HTML referencing the region components that exist. Use when asked to add, change or regenerate navigation/menu items, sider links, header links or the profile/user menu, and whenever a Navigation from a Layout to a Page was added, changed or removed, or a Header/Sider/Footer/Profile Region was added to or removed from a Layout.
template-id: {{TemplateId}}
paths:
  - "**/layout/**/*.component.html"
  - "**/layout/**/*.component.ts"
  - "**/*-header.component.html"
  - "**/*-sider.component.html"
  - "**/*-footer.component.html"
  - "**/*-profile.component.html"
---

# App menu

A Layout (e.g. `MainLayout`, files `src/app/layout/main/main.component.*`, or beside the Pages it wraps; see section 1) composes one standalone component per Region modelled on it, named after the Region: `main-header.component.*`, `main-sider.component.*`, `main-footer.component.*` and `main-profile.component.*`, in the Layout's folder. The Layout's HTML places the Header, Sider and Footer; the Profile is placed inside the Header, never in the Layout.

Each region component (`.ts`, `.html`, `.scss`) is created once by Intent and never overwritten. When the Sider is first created, Intent lists the Layout's Navigations in it; from then on, this skill owns the menu markup in every region. Menus are literal markup: never a shared nav-item array, a `@for` over a menu model, or a menu service.

## 1. Read first

If any of these can't be read, say which; a missing region file is normal.
- The Layout's `.html` and `.ts`, and every region component (`.html` and `.ts`) beside it.
- `src/app/app.routes.ts`: each page's path, and its `canActivate` and `data.roles`.
- When `src/app/routes/` exists, Layouts wrap Pages: also read each `routes/<layout>.routes.ts`.

**Layouts that wrap Pages.** A Layout in the same UI-designer folder as Pages wraps those Pages and the Pages in the folders below it. Its files are then in that folder's path (e.g. `src/app/admin/admin/admin.component.*`). Its Pages' routes are in `src/app/routes/<layout>.routes.ts`, as children of the Layout's route in `app.routes.ts`. A child's `path` is relative to the Layout's route: the page's full route is `/` followed by the Layout route's `path` and the child's `path`, joined with `/` and skipping either one when it is `''` (so a pathless Layout's `''` child is `/`). The Layout route's `canActivate` and `data.roles` apply to every Page it wraps, together with the child's own. Each Layout shows only its own Pages, so its menus list only the Pages it navigates to.

Then detect the project shape from files, never from the project's name:
- **Auth** when `src/app/auth/auth.service.ts` exists (the Authentication module is installed; `src/app/auth/has-role.directive.ts` is beside it). Otherwise **NoAuth**, and neither `AuthService` nor `*appHasRole` is ever used.
- **Theme toggle** when `src/app/theme/theme.service.ts` exists.
- **Material** when `package.json` depends on `@angular/material`.

## 2. Parse the items

Items come only from the request, or from the Layout's Navigations in the UI model: each Navigation from the Layout to a Page is one menu item (the calling agent passes them to you, or read them in the UI designer). Never add an item by convention, account items included.

| Field | Rule |
|---|---|
| Label | The Page's Title (its Page stereotype) when set; otherwise the page name in sentence case ("ProductList" → "Product list"). Ask if truly ambiguous |
| Route | The page's full path, with a leading `/`: its path in `app.routes.ts`, or, when a Layout wraps it, the Layout's route plus its path in `routes/<layout>.routes.ts` |
| Icon | Only when described, following the icon markup the project already uses; otherwise none, never guessed |
| Region | From the placement comment, below |
| Gate | From the page's route, below |

A page whose route has parameters (e.g. `products/:id`) can't be a menu item, because there is nothing to fill them with: leave it out and say so in your reply.

**Region** comes from the item's own placement comment (the Navigation's Comment in the model, or the request's wording), never from where similar items already sit, and items are never mirrored across regions.

| Placement comment | Region |
|---|---|
| Names Header, Sider, Footer or Profile, or a synonym ("side menu" → Sider, "top nav" or "app bar" → Header, "account menu" or "user menu" → Profile) | That region |
| Absent, or doesn't mention a region | Profile if the label or route is account-related ("My profile", "Change password", "Manage account"); otherwise Sider |
| Names something that isn't one of the four, or is ambiguous | Sider. Say in your reply which item fell back and why |
| Names a region the Layout has no component for | Sider. Say in your reply that the Layout needs a Region with that name in the UI designer, and a Software Factory run, before the item can move there. Never hand-create a region component: Intent generates them from the model |

An item renders only in its resolved region. The same route appears in two regions only when its comment places it in both.

**Gate** (Auth projects only):

| Page's route (and, when a Layout wraps it, the Layout's route), or the context says | Markup |
|---|---|
| `canActivate: [authGuard]` with `data: { roles: ['A', 'B'] }`, or "requires roles A or B" | `*appHasRole="['A', 'B']"`; a single role is `*appHasRole="'A'"` |
| `canActivate: [authGuard]` with no roles, or "signed-in users only" | `*appHasRole="''"` |
| No guard, and nothing in the context | no directive |

When a Layout wraps the page, both guards apply: the Layout route's and the page route's. That Layout's own menus leave out the Layout route's guard, since everyone who can see them already passed it. When both guards name roles, an item needs both: put the Layout's on an `<ng-container>` around the item, because an element takes only one structural directive.

The directive goes on the item's outermost element (the `<li>` in the Sider, the `<a>` elsewhere), so the item simply disappears. It is cosmetic: the route guard is what protects the page. Routes, guards and `data.roles` come from the model's Secured stereotype: never add, change or remove them in `app.routes.ts` or `routes/*.routes.ts` to make a menu work.

In a NoAuth project, render gated items ungated and say so in your reply; never drop them, and never add `AuthService`, `*appHasRole` or guards to make gating work.

## 3. Edit the region files

- **Additive:** keep existing items the context doesn't mention, unless told to replace the menu. When a Navigation was removed from the model, remove its item.
- **Idempotent:** before adding an item, look for it in the same file: by `routerLink` (case-insensitive, ignoring leading and trailing `/`), else by label (trimmed, case-insensitive). If it's there, keep it as is and add nothing.
- **Imports:** a region component is standalone, so its `.ts` `imports` must hold what its HTML uses: `RouterLink` and `RouterLinkActive` from `@angular/router` for links, `HasRoleDirective` from the `auth/has-role.directive` file for `*appHasRole`, and any Material module the markup uses. The region `.ts` files are once-off and yours to edit; keep everything already in them.
- Leave a region with no resolved items unchanged.

### Sider: e.g. `main-sider.component.html`

```html
<nav class="layout-sider">
  <ul>
    <li><a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ paths: 'exact', queryParams: 'ignored', matrixParams: 'ignored', fragment: 'ignored' }">Home</a></li>
    <li><a routerLink="/products" routerLinkActive="active">Products</a></li>
    <li *appHasRole="'Admin'"><a routerLink="/products-admin" routerLinkActive="active">Products admin</a></li>
  </ul>
</nav>
```

- Keep the `<nav class="layout-sider">` wrapper and its single `<ul>`, in Material projects too: the Layout already hosts the Sider inside its `<mat-sidenav>`, so the Sider is not converted to `<mat-nav-list>`.
- Each item is `<li><a routerLink="..." routerLinkActive="active">Label</a></li>`. The home link (`/`), and any link whose route another item's route sits under (`/admin` above `/admin/users`), gets `[routerLinkActiveOptions]="{ paths: 'exact', queryParams: 'ignored', matrixParams: 'ignored', fragment: 'ignored' }"`, so only its own path matches, whatever the query string; other links omit it.

### Header: e.g. `main-header.component.html`

```html
<header class="layout-header">
  <span class="app-name">My App</span>
  <a routerLink="/reports" routerLinkActive="active">Reports</a>
  <button type="button" class="theme-toggle" (click)="theme.toggle()" ...>...</button>
  <app-main-profile></app-main-profile>
</header>
```

- Fixed chrome, kept exactly: the `<header class="layout-header">` wrapper and the `.app-name` brand. In a Material layout the drawer toggle button lives in the Layout's toolbar, not here: never add one to the Header.
- Items are `<a routerLink="..." routerLinkActive="active">Label</a>`, after the brand and before the theme toggle and Profile, gated as in section 2.
- The theme toggle button (calling `theme.toggle()`, with `theme: ThemeService = inject(ThemeService)` in the `.ts`) stays exactly as it is when the theme toggle is enabled, and is never added when `theme.service.ts` doesn't exist. Say in your reply which you found.
- When the Profile component exists, its element (e.g. `<app-main-profile>`) is the Header's last child, unconditionally: never inside `*appHasRole` or an `@if`, whether or not the user is signed in.

### Footer: e.g. `main-footer.component.html`

Only when items resolve to Footer. Otherwise leave the scaffold, `<footer class="layout-footer">` with a placeholder comment; that's expected. Items are plain `<a routerLink="...">Label</a>` inside the `<footer>`, gated as in section 2.

### Profile: e.g. `main-profile.component.html`

- **Auth:** the Authentication module scaffolds the user menu here: when `auth.user()` is set, the user's name and a Sign out action (a `<mat-menu>` with a `mat-menu-item` button in Material projects, a plain button otherwise); when it isn't, Sign in (and Register, when the app has a register page). The `.ts` injects `auth: AuthService` and the `Router`, with `login()` calling `this.auth.login(this.router.url)` and `logout()` calling `this.auth.logout()`. Keep all of that.
  - Items resolved to Profile go in the signed-in branch, before Sign out: `<a mat-menu-item routerLink="...">Label</a>` inside the `<mat-menu>` in Material projects, `<a routerLink="...">Label</a>` otherwise. Gate one further, with `*appHasRole`, only when its own route or context says so.
  - Read the user only from `AuthService` (`auth.user()?.name`, `auth.isAuthenticated()`, `auth.hasRole(...)`). Never read or store tokens, call an identity endpoint, or add an `Authorization` header: the auth interceptor attaches the token to API calls itself.
  - If the Profile is still the bare placeholder in an Auth project, write the menu above from `AuthService`, following those shapes.
- **NoAuth:** the Profile is a placeholder `<div class="layout-profile">`. Items are plain `<a routerLink="...">Label</a>` inside it; no Sign in, Sign out or user name, and no `AuthService`.
- **Account actions** (Sign in, Register, Sign out) are added only when the context includes them, and ones already there stay unless the request says otherwise.

## 4. Keep the Layout's composition in sync

The Layout's `.html` is created once, from the Regions the Layout had then. Change only which region elements it references:
- Each Header, Sider and Footer component that exists is referenced exactly once, and one that no longer exists (its Region was removed from the model) is not.
- A Material Layout places them as Intent does for a new Layout: the Header inside the `<mat-toolbar>` (`<app-main-header class="app-header-region">`), the Sider inside `<mat-sidenav #drawer ...>`, with the toolbar's `drawer.toggle()` menu button, and the Footer last inside `<mat-sidenav-content>`, after the `<router-outlet>`. A plain Layout places them in its `.layout` wrapper: the Header first, the Sider inside `.layout-body` before `<main class="layout-content">`, and the Footer last.
- Never reference the Profile in the Layout; it belongs in the Header.
- The Layout's `.ts` is merged by Intent, which imports each region component its HTML references on the next Software Factory run. Add or remove the matching import and `imports` entry yourself too, so the app builds now.
- Leave everything else exactly as it is, even where it differs from the shapes above. If the references already match the components, don't touch the file.

## Definition of Done

- [ ] Auth or NoAuth, theme toggle, and Material detected from files before any edit, and your reply says what you found
- [ ] Each item's region resolved from its own placement comment; unrecognised placements, and regions the Layout lacks, fell back to Sider and were reported, with no region component created by hand
- [ ] No item for a page whose route has parameters
- [ ] Labels are the Page's Title, else its name in sentence case
- [ ] Gates are `*appHasRole="'A'"`, `*appHasRole="['A', 'B']"` or `*appHasRole="''"`, matching the route's guard; in a NoAuth project nothing is gated and the ungated items were reported
- [ ] No route, guard or `data.roles` added or changed in `app.routes.ts` or `routes/*.routes.ts`; no token handling added
- [ ] Every region `.ts` imports what its HTML uses (`RouterLink`, `RouterLinkActive`, `HasRoleDirective`, Material modules)
- [ ] Sider wrapper unchanged; the home link, and any link another item's route sits under, has the exact-path `routerLinkActiveOptions`
- [ ] Header chrome unchanged; theme toggle present only when `theme.service.ts` exists; Profile referenced last and unconditionally when it exists
- [ ] Profile keeps the Authentication module's user menu, holds only items resolved to it, and account actions only when the context lists them
- [ ] The Layout references exactly the Header, Sider and Footer components that exist, never the Profile; nothing else changed
- [ ] No duplicates within a file; existing items kept, removed Navigations' items removed
- [ ] No invented routes, roles or items; no nav-item model or menu service
- [ ] The app builds (`npx ng build`), and you ran the build to confirm it

""");
        }

        [IntentManaged(Mode.Fully)]
        public override IMarkdownFile MarkdownFile { get; }

        [IntentManaged(Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig() => MarkdownFile.GetConfig();

    }
}
