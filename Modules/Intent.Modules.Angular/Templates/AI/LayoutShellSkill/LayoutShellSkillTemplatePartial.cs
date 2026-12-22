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

namespace Intent.Modules.Angular.Templates.AI.LayoutShellSkill
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class LayoutShellSkillTemplate : MarkdownBaseTemplate<object>, IMarkdownFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.AI.LayoutShellSkillTemplate";

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public LayoutShellSkillTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
            WithContentHashing = true;
            MarkdownFile = new MarkdownFile($"SKILL", "md", "angular-layout-application-shell")
                .FromMarkdown($$"""
---
name: angular-layout-application-shell
description: Creates the main layout/shell component for an Angular application using Angular Material sidenav pattern, providing a fixed header with navigation toggle, collapsible side menu, and content area with router outlet.
template-id: {{TemplateId}}
paths:

---

MANDATORY FIRST STEP — READ SAMPLE FILES BEFORE ANY OTHER IMPLEMENTATION WORK

## Reference Examples

You MUST read all of the following skill asset files using the skill asset/file access mechanism before generating output. These sample files are in the same folder as this SKILL file:

1. **`main-layout-sample.ts`** — TypeScript structure template (imports, component metadata, minimal class implementation)
2. **`main-layout-sample.html`** — HTML layout template (toolbar, sidenav container, drawer, content area structure)
3. **`main-layout-sample.scss`** — Styling template (always read, even for minimal styling)

## CRITICAL: Preserve Existing Implementation & Structural Constraints

- **Use this skill for**: Main layout/shell components in Angular applications
- **Do NOT use for**: Page components, dialogs, or feature-specific layouts
- **Source of truth**: The existing component TypeScript file defines all methods, properties, and navigation behavior
- **Layout is purely structural**: Focus on shell structure, not application features
- **Region components**: When the Layout has Header, Sider, Footer or Profile Regions in the model, each is its own component beside the layout (e.g. `main-header.component.*`, `main-sider.component.*`), and the menu items live in them, not in the layout's HTML. Adding, removing or gating menu items there is the `angular-app-menu` skill's job.

### You MUST NOT:
- Add authentication logic, a user menu or a profile dropdown when `src/app/auth/auth.service.ts` doesn't exist; when it does, follow section 2a
- Create navigation items for routes that don't exist or aren't specified
- Modify or add service calls (layout is purely structural)
- Add footer, breadcrumbs, or other UI elements (unless specified in TS file or context)
- Change fundamental structure (toolbar + sidenav + content)
- Add properties or methods to component class (unless required by existing functionality, or by the user menu in section 2a)
- Modify existing navigation methods in the TypeScript file

## 1. Purpose & Structure Requirements

The main layout is the **root structural component** wrapping the entire application. When Layouts wrap Pages (a Layout in the same UI-designer folder as Pages, with `src/app/routes/` generated), each Layout is instead the shell for its own Pages only, and `AppComponent` holds just the `<router-outlet>`: never put shell markup in `AppComponent`. A Layout that wraps no Pages is then never shown, so its markup does nothing: move it into the folder of the Pages it should wrap.

### Core structure (Angular Material sidenav pattern):
- **Header/Toolbar**: Fixed top bar with branding and navigation controls (`<mat-toolbar>`)
- **Side Menu/Navigation**: Collapsible drawer with application links (`<mat-sidenav>`)
- **Content Area**: Where routed components render (`<mat-sidenav-content>` with `<router-outlet>`)

### Layout requirements:
- Use `<mat-sidenav-container>` as the layout wrapper
- Layout must occupy full viewport height (`height: 100vh`)
- Content area scrollable while header and drawer remain fixed
- Header fixed at top with appropriate z-index
- Sidenav container accounts for header height (e.g., `padding-top: 64px`)

## 2. Header/Toolbar Implementation

Use `<mat-toolbar color="primary">` fixed at the top.

### Required elements:
- **Menu toggle button** that calls `drawer.toggle()`:
  ```html
  <button mat-icon-button (click)="drawer.toggle()">
    <mat-icon>menu</mat-icon>
  </button>
  ```
- **Home link/branding**:
  - If navigation method exists in TS (e.g., `navigateToHome()`): use `(click)="navigateToHome()"`
  - Otherwise: use `routerLink="/"`

Do NOT add other elements not in the component TS file; the user menu is covered by section 2a.

## 2a. Authentication and the User Menu

Check whether `src/app/auth/auth.service.ts` exists (the Intent.Angular.Authentication module is installed).

**When it exists:**
- The user menu belongs in the Layout's Profile region component (e.g. `main-profile.component.html`), which the Header places last; never in the layout's own HTML. When the Layout has no Profile region, put it at the end of the Header (or the toolbar), and say in your reply that adding a Profile Region to the Layout in the UI designer would give it its own component.
- The component injects the service and the router: `auth: AuthService = inject(AuthService);` and `private readonly router: Router = inject(Router);`.
- Signed in (`auth.user()` is set): show `auth.user()?.name` and a Sign out action calling `auth.logout()`. In Material projects this is a `mat-button` with `[matMenuTriggerFor]` opening a `<mat-menu>` whose `mat-menu-item` signs out (import `MatButtonModule`, `MatMenuModule`, `MatIconModule`).
- Signed out: a Sign in button calling `login()`, which calls `this.auth.login(this.router.url)` so the user returns to the current page.
- Hide menu items a user's roles don't allow with `*appHasRole="'Admin'"` or `*appHasRole="['Admin', 'Manager']"` (`*appHasRole="''"` means signed in), importing `HasRoleDirective` from `src/app/auth/has-role.directive.ts`. Use it only for roles the matching route's `data.roles` in `app.routes.ts` (from the model's Secured stereotype) or the request names. It only hides the link: the route guard protects the page.
- Never add or change route guards, read or store tokens, call an identity endpoint, or add `Authorization` headers: guards come from the model and the auth interceptor attaches the token itself.
- Keep a user menu the Authentication module already scaffolded; don't rebuild it.

**When it doesn't exist:** add no authentication logic, user menu, Sign in/Sign out, or `*appHasRole`.

## 3. Navigation Menu Implementation

Use `<mat-sidenav #drawer mode="side" opened>` for the drawer.

### Structure:
- `#drawer` template reference variable is required for toggle button
- Inside drawer, use `<mat-nav-list>` to organize items
- Render navigation items per specification (see Navigation Items section below)

### Responsive behavior:
- **Desktop**: `mode="side"` with `opened="true"` (always visible)
- **Mobile** (optional): `mode="over"` (drawer overlays content)
- Toggle button controls drawer visibility
- If responsive behavior needed, use Angular CDK's `BreakpointObserver` (only if already in TS file)

Do NOT invent routes or navigation items.

## 4. Navigation Items Rendering

Navigation items are provided as input or specified in context.

### For each navigation item:

| Element | Implementation |
|---------|---------------|
| Container | `<mat-list-item>` or `<a mat-list-item>` |
| Icon | `<mat-icon matListItemIcon>iconName</mat-icon>` |
| Label | `<span matListItemTitle>Display Text</span>` |

### Binding rules:
- **If navigation method exists in TS** (e.g., `navigateToCustomers()`):
  - Use `(click)="navigationMethod()"`
- **If no navigation method exists**:
  - Use `routerLink="/path"` with `routerLinkActive="active"`

### Dynamic menu items:
- If items dynamically loaded from service in component TS:
  - Use existing service method without modification
  - Bind to data returned by that service

Do NOT:
- Add navigation items not specified
- Modify existing navigation methods
- Create items for non-existent routes

## 5. Content Area with Router Outlet

The `<mat-sidenav-content>` MUST contain `<router-outlet></router-outlet>`.

### Requirements:
- Content area is where all page components render
- Do NOT add additional markup beyond what's needed for layout structure
- Content should be scrollable while header/drawer remain fixed

## 6. TypeScript Component Configuration

The component class should be **minimal** (usually just decorator and imports).

### Required imports (standalone component):
```typescript
imports: [
  RouterOutlet,
  RouterLink,
  RouterLinkActive,
  MatToolbarModule,
  MatSidenavModule,
  MatButtonModule,
  MatIconModule,
  MatListModule
]
```

### Styling:
- Use `:host` styles to control root element behavior (e.g., `display: flex`, `height: 100vh`)

Do NOT:
- Add properties or methods unless needed for existing functionality
- Create navigation methods—they must already exist in TS file

## 7. Styling Requirements

- **Use global utilities first**: `.app-header`, `.app-sidebar`, `.app-content`, `.home-link`, `.pa-4`, `.mb-4`, etc.
- **Add component SCSS** for viewport-filling layout when global styles don't provide it
- **The generated layout must visually match the sample layout**
- **Add new utilities to `styles.scss`** only when reusable across multiple pages
- **NEVER modify** existing styles in `styles.scss` or `theme.scss`—only add new ones
- **Component SCSS imports only `theme.scss`** (`@use '../../../theme' as *;`, path relative to the component) for tokens and mixins such as `@include page-container;`. NEVER `@use` `styles.scss` from a component: it copies all global and Material theme CSS into that component and breaks the `anyComponentStyle` budget. Use global classes by class name in the template instead.
- **Component SCSS required**: The main-layout sample relies on component SCSS for viewport-filling layout. Copy/adapt sample SCSS unless those exact styles exist globally. Do not leave component SCSS empty if template uses classes that aren't confirmed global.

## Definition of Done

### HTML structure:
- [ ] `<mat-toolbar>` used for header
- [ ] `<mat-sidenav-container>` wraps entire layout
- [ ] `<mat-sidenav #drawer>` used for navigation menu with proper template reference
- [ ] `<mat-sidenav-content>` contains `<router-outlet>`

### Header/Toolbar:
- [ ] Toolbar uses `color="primary"` and is fixed at top
- [ ] Menu toggle button exists with `(click)="drawer.toggle()"` and `<mat-icon>menu</mat-icon>`
- [ ] Home link/branding uses either existing navigation method or `routerLink="/"`
- [ ] No invented elements not in TS file; a user menu only when `src/app/auth/auth.service.ts` exists

### Navigation menu:
- [ ] `<mat-sidenav #drawer mode="side" opened>` structure used
- [ ] `<mat-nav-list>` organizes navigation items
- [ ] All navigation items rendered from specified source (not invented)
- [ ] Each item includes `<mat-icon matListItemIcon>` and `<span matListItemTitle>`

### Navigation bindings:
- [ ] Items with existing navigation methods use `(click)="navigationMethod()"`
- [ ] Items without methods use `routerLink="/path"` and `routerLinkActive="active"`
- [ ] No navigation methods invented or modified

### Content area:
- [ ] `<mat-sidenav-content>` contains only `<router-outlet>` and minimal structural markup
- [ ] No additional components or features beyond what's specified

### TypeScript configuration:
- [ ] All required imports present (`RouterOutlet`, `RouterLink`, `RouterLinkActive`, Material modules)
- [ ] Component class minimal with no unnecessary properties/methods
- [ ] Material modules included: `MatToolbarModule`, `MatSidenavModule`, `MatButtonModule`, `MatIconModule`, `MatListModule`
- [ ] No properties or methods added unless they exist in original TS file

### Responsive behavior:
- [ ] Drawer toggle button controls visibility
- [ ] Desktop mode uses `mode="side"` with `opened="true"`
- [ ] Mobile mode (if implemented) uses `mode="over"`

### Layout styling:
- [ ] Layout occupies full viewport height (100vh)
- [ ] Header fixed at top with appropriate z-index
- [ ] Sidenav container accounts for header height
- [ ] Content area scrollable while header/drawer remain fixed
- [ ] `:host` styles control root element behavior

### Authentication:
- [ ] With `auth.service.ts`: user menu in the Profile region (or end of the Header), showing `auth.user()?.name` with Sign out via `auth.logout()`, or Sign in via `auth.login(router.url)`
- [ ] `*appHasRole` used only for roles from `app.routes.ts` or the request, with `HasRoleDirective` imported
- [ ] No route guards, token handling or `Authorization` headers added
- [ ] Without `auth.service.ts`: no auth logic, user menu or `*appHasRole`

### Forbidden actions avoided:
- [ ] No navigation items for non-existent routes
- [ ] No service calls added or modified
- [ ] No footer, breadcrumbs, or extra UI (unless specified)
- [ ] Fundamental structure (toolbar + sidenav + content) preserved

### Styling:
- [ ] Existing `styles.scss` and `theme.scss` not modified (only additions if needed)
- [ ] Component SCSS includes layout-specific styles (viewport height, positioning)
- [ ] Global utility classes used where appropriate
- [ ] Component SCSS adapted from sample when sample uses component styling

### Compilation:
- [ ] All referenced methods exist in component TS
- [ ] All template reference variables properly used (`#drawer`)
- [ ] Code compiles with all necessary imports
""").WithFrontMatter(fm =>
                {
                    fm.Set("paths", @"
  - ""**/*.component.ts""
  - ""**/*.component.html""
  - ""**/*.component.scss""");
                });
        }

        [IntentManaged(Mode.Fully)]
        public override IMarkdownFile MarkdownFile { get; }

        [IntentManaged(Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig() => MarkdownFile.GetConfig();

    }
}