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

namespace Intent.Modules.Angular.Templates.AI.UxThemeSyncSkill
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class UxThemeSyncSkillTemplate : MarkdownBaseTemplate<object>, IMarkdownFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.AI.UxThemeSyncSkillTemplate";

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public UxThemeSyncSkillTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
            WithContentHashing = true;
            MarkdownFile = new MarkdownFile($"SKILL", "md", "angular-ux-theme-sync")
                .FromMarkdown($$"""
---
name: angular-ux-theme-sync
description: Updates an Angular app's src/theme.scss (SCSS design tokens and, with Angular Material, its palettes and theme) and src/styles.scss (global styles, Material theme includes, dark theme) to match a new or replaced design.md. Use when a design specification has changed and the app needs its colours, typography, spacing, radii, shadows, motion, global classes or Material theme refreshed.
template-id: {{TemplateId}}
paths:
  - "**/theme.scss"
  - "**/styles.scss"
  - "**/design.md"
---

# Angular theme sync

Express a changed `design.md` in the Angular app's existing theme, changing only what the design addresses. Creating a theme from scratch is out of scope.

The theme is two files:
- `src/theme.scss`: SCSS design tokens (colour, gradient, shadow, radius, transition and spacing variables such as `$primary-color` and `$text-primary`) and shared mixins. It must not emit any CSS, because every component's `.scss` `@use`s it and anything it outputs is duplicated into each one. With Angular Material it also defines the palettes `$my-primary`, `$my-accent` and `$my-warn` (`mat.m2-define-palette`) and `$my-theme` (`mat.m2-define-light-theme`), and derives the colour tokens from the palettes (`mat.m2-get-color-from-palette`).
- `src/styles.scss`: global styles. With Material it `@include`s `mat.core()` and `mat.all-component-themes($my-theme)`, and, when the theme toggle is enabled, a dark theme under `html[data-theme='dark']` (`$my-dark-theme` from `mat.m2-define-dark-theme`, applied with `mat.all-component-colors`).

## 1. Read first

Read in full: `design.md`, `src/theme.scss` and `src/styles.scss`. If `design.md` or `theme.scss` is missing, stop and say which: an app with the Angular setting "Use Custom Stylesheets" has neither generated stylesheet, so ask the user which files hold its theme.

Then note:
- **Material** when `theme.scss` `@use`s `@angular/material`.
- **Theme toggle** when `src/app/theme/theme.service.ts` exists. Its `ThemeService` sets `data-theme="light"` or `data-theme="dark"`, and the matching `color-scheme`, on `<html>`. Without it the app has one theme only.

## 2. Extract the design intent

`design.md` can be in any form: a token table, prose, a brand guide, a Figma export. Read it for intent, not for matching names. Pull out what it states for:

- **Colour:** brand and accent (with dark and light variants), warn, backgrounds and surfaces, text, borders, status (success, warning, error, info), gradients.
- **Typography:** font families, type scale, weights, line heights.
- **Shape and motion:** spacing scale, radius tiers, transition durations and easing, shadows.
- **Controls:** any explicit rules for buttons, links, cards or panels, inputs, tables, chips, dialogs, navigation, page headers, empty, error or loading states, utility classes.

A category the design doesn't mention keeps its current values. If the design contradicts itself, use the most prominent (or last) value and leave an SCSS comment beside the token noting the conflict.

## 3. Where each value goes

| Design concept | File → place |
|---|---|
| Brand palettes (Material) | `theme.scss` → `$my-primary`, `$my-accent`, `$my-warn` (`mat.m2-define-palette(...)`). A brand colour that no Material palette matches is a custom palette map (hues 50–900 and their contrast colours) defined in `theme.scss` and passed to `mat.m2-define-palette` |
| Brand colours (no Material) | `theme.scss` → `$primary-color`, `$primary-dark`, `$primary-light`, `$accent-color`, `$accent-dark`, `$accent-light` |
| Derived colour tokens (Material) | `theme.scss` → the `mat.m2-get-color-from-palette(...)` lines: change the hue picked, not the derivation, unless the design gives a literal |
| Status and text colours | `theme.scss` → `$success-*`, `$warn-*`, `$text-primary`, `$text-secondary`, `$text-muted` |
| Gradients and shadows | `theme.scss` → `$*-gradient*`, `$shadow-*` |
| Radius, motion, spacing | `theme.scss` → `$radius-*`, `$transition-*`, `$spacing-*` |
| Typography (Material) | `theme.scss` → the `typography:` entry of `$my-theme` (`mat.m2-define-typography-config(...)`, e.g. its font family) |
| Density (Material) | `theme.scss` → the `density:` entry of `$my-theme` |
| Shared layout mixins | `theme.scss` → existing mixins such as `page-container` and `info-display`: values only |
| Page background, base font, base elements | `styles.scss` → `body` and the other base rules |
| Global component classes and utilities | `styles.scss` → the existing classes (`.page-title`, `.icon-badge`, `.info-box`, `.card-content`, `.error-message`, `.empty-state`, `.table-container`, `.ux-gradient-primary`, chips, spacing utilities, ...) |
| Material component appearance | `styles.scss` → only through the theme (`$my-theme`); add a Material component override only when the design addresses that component, and never restyle Material's internal classes broadly |
| Other theme | `styles.scss` → the `html[data-theme='...']` block (section 4) |
| Layout chrome (header, sider) | the layout region components' `.scss` under `src/app/layout/`, where the rule already exists; never new files |

Where the files don't follow this layout, map by variable name and selector. Each value is one of: a token value to replace in place; a new token, added beside its group in the existing naming style; a rule property to change in place; or no change.

## 4. Theme polarity

SCSS variables are compiled once, so `theme.scss` only ever holds the default theme. The default is light (`mat.m2-define-light-theme`, light surfaces) unless the app already says otherwise. The design's default is what it states; if it's silent, keep the current one.

- **No theme toggle:** there is one theme; express the design's default in it. Never add a `data-theme` block or a `ThemeService`: the toggle is the Angular setting "Enable Theme Toggle". If the design asks for both themes, say so in your reply.
- **Same polarity:** update the default in `theme.scss` and the other theme's values in the `html[data-theme='...']` block of `styles.scss`, each from its own palette. Anything the other theme changes beyond Material's colours (surfaces, text, gradients, global classes) is a rule inside that block, with literal values or CSS custom properties, because the SCSS variables can't change at runtime.
- **Flip:** make the design's default the default: `$my-theme` uses `mat.m2-define-dark-theme` for a dark default (or light for a light one), and the override block in `styles.scss` is renamed to the opposite selector (`html[data-theme='dark']` ↔ `html[data-theme='light']`) and given the opposite-polarity theme (`mat.m2-define-light-theme` or `mat.m2-define-dark-theme`, applied with `mat.all-component-colors`) and `color-scheme`. Rename every `data-theme` selector in every stylesheet, component `.scss` included; a partial rename leaves the toggled theme without its overrides.

## 5. Keep the plumbing working

- `theme.scss` emits no CSS: only `@use`, variables, functions and mixins. Never add a selector, rule or `@include` of a CSS-emitting mixin at its top level.
- Components `@use` `theme.scss` (never `styles.scss`) and reference its token names, so keep every existing token name; add new ones beside their group. Re-point a token only when its target was renamed or removed.
- Keep `@include mat.core()` and `@include mat.all-component-themes($my-theme)` in `styles.scss`, and the `@use` lines at the top of both files.
- **Material palettes are Angular settings.** Unless Angular Settings → Primary Color or Accent Color is "Custom", the Software Factory rewrites the `$my-primary` and `$my-accent` lines to the selected Material palettes on every run, undoing an edit to them. When the design changes either palette, tell the user to select the matching palette in those settings, or "Custom" when it is a custom palette. Never edit the application's settings yourself.
- Never change `angular.json`, `package.json`, or how the stylesheets are loaded.

## 6. Edit minimally

One colour is written several ways, and a value you rebase in one spelling stays on the old palette in
the others. Before calling a colour done, search for every form of it — `#1976D2` and `#1976d2`,
`rgb(25, 118, 210)` and `rgb(25,118,210)`, and the same two spacings inside `rgba(...)` — across every
stylesheet under `src/`, component `.scss` files included, not just `theme.scss`. Missing the spaced
variant is the usual way a theme is left with most of its shadows, hovers, focus rings and tints still on
the previous brand. Where a literal duplicates a token, prefer replacing it with the token.

Never:
- delete rules, tokens or properties the design doesn't address;
- change selectors, other than the polarity rename;
- restructure or reorder sections or declarations, or reformat unrelated rules;
- add a component library, a CSS framework, or a stylesheet file.

## Definition of Done

- [ ] `design.md`, `theme.scss` and `styles.scss` read before any edit; Material, theme toggle, and current and target polarity identified
- [ ] Palette, colour, typography, spacing, radius, motion and shadow tokens reflect what the design specifies, and only that
- [ ] `theme.scss` still emits no CSS; every existing token name still exists
- [ ] Other-theme differences live under `html[data-theme='...']` in `styles.scss`; on a flip, every `data-theme` selector renamed in every stylesheet and the override block holds opposite-polarity values
- [ ] No dark-theme block or `ThemeService` added to an app without the theme toggle
- [ ] Every spelling of each changed colour updated across all stylesheets
- [ ] The user was told about any Primary Color or Accent Color setting the change needs
- [ ] Unrelated SCSS unchanged
- [ ] The app builds (`npx ng build`), with no new `anyComponentStyle` budget warnings, and you ran the build to confirm it

""");
        }

        [IntentManaged(Mode.Fully)]
        public override IMarkdownFile MarkdownFile { get; }

        [IntentManaged(Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig() => MarkdownFile.GetConfig();

    }
}
