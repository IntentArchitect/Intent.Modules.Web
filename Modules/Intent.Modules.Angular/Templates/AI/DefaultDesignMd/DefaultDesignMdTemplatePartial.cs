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

namespace Intent.Modules.Angular.Templates.AI.DefaultDesignMd
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class DefaultDesignMdTemplate : MarkdownBaseTemplate<object>, IMarkdownFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.AI.DefaultDesignMdTemplate";

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public DefaultDesignMdTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
            WithContentHashing = true;
            MarkdownFile = new MarkdownFile($"design")
                .FromMarkdown("""
# UX Design System

Design tokens and component rules for the Angular application, as SCSS variables in `src/theme.scss` and global styles in `src/styles.scss`. Component styles `@use` `theme.scss` for these tokens and mixins.

## Brand Palette

With Angular Material, the brand is three Material palettes (Angular Settings → Primary Color and Accent Color select the first two):

| Token | Value | Role |
|---|---|---|
| `$my-primary` | Material `blue` palette | Primary: toolbar, primary buttons, links, active navigation |
| `$my-accent` | Material `deep-orange` palette | Accent: secondary actions, highlights |
| `$my-warn` | Material `red` palette | Errors, destructive actions |

Colour tokens used by component styles:

| Token | With Material | Without Material | Role |
|---|---|---|---|
| `$primary-color` | `$my-primary` hue 500 | `#1976d2` | Primary accent |
| `$primary-dark` | `$my-primary` hue 700 | `#1565c0` | Primary hover / pressed |
| `$primary-light` | `$my-primary` hue 300 | `#42a5f5` | Gradient endpoint, borders |
| `$accent-color` | `$my-accent` hue 500 | `#7c4dff` | Accent |
| `$accent-dark` | `$my-accent` hue 700 | `#6200ea` | Accent hover |
| `$accent-light` | `$my-accent` hue 300 | `#b388ff` | Accent gradient endpoint |
| `$warn-color` | `$my-warn` hue 500 | — | Error text |
| `$warn-light` | `$my-warn` hue 50 | — | Error background |

## Semantic Colour Tokens

### Light Mode (default)

| Token | Value | Usage |
|---|---|---|
| `$text-primary` | `#333` | Primary text |
| `$text-secondary` | `#555` | Descriptions, secondary text |
| `$text-muted` | `#666` | Hints, de-emphasised text |
| `$background-gradient` | `linear-gradient(135deg, #f5f5f5 0%, #e3f2fd 100%)` | Page background (`page-container` mixin) |
| `$info-gradient` | `linear-gradient(135deg, #e3f2fd 0%, #bbdefb 100%)` | Information panels (`info-display` mixin) |
| `$sidebar-gradient` | `linear-gradient(180deg, rgba(25, 118, 210, 0.03) 0%, rgba(66, 165, 245, 0.05) 100%)` | Side navigation tint |

Surfaces, cards, inputs and dialogs take their colours from the Material theme (`$my-theme`, a light theme).

### Dark Mode (`html[data-theme='dark']`)

Only when the Angular setting "Enable Theme Toggle" is on: the `ThemeService` sets `data-theme` and `color-scheme` on `<html>`, and `styles.scss` applies a Material dark theme built from the same primary and accent palettes, with `color-scheme: dark`.

### Status Colours

| Token | Value |
|---|---|
| `$success-color` | `#00c853` |
| `$success-dark` | `#00a040` |
| `$success-gradient` | `linear-gradient(135deg, #00c853 0%, #69f0ae 100%)` |
| `$success-gradient-dark` | `linear-gradient(135deg, #00a040 0%, #00c853 100%)` |

Status chips: `.chip-success` (`#c8e6c9` background, `#2e7d32` text) and `.chip-error` (`#ffcdd2` background, `#c62828` text).

## Gradients

| Token | Value |
|---|---|
| `$primary-gradient` | `$primary-color` → `$primary-light`, 135deg |
| `$primary-gradient-dark` | `$primary-dark` → `$primary-color`, 135deg |
| `$accent-gradient` | `$accent-color` → `$accent-light`, 135deg |
| `$accent-gradient-dark` | `$accent-dark` → `$accent-color`, 135deg |

## Typography

**Body font:** the system stack `-apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', 'Oxygen', 'Ubuntu', 'Cantarell', 'Fira Sans', 'Droid Sans', 'Helvetica Neue', sans-serif`, antialiased. Material components use Material's default typography (`mat.m2-define-typography-config()`). Code: `'Courier New', monospace`.

| Element | Size | Weight | Line-height | Colour |
|---|---|---|---|---|
| Page title (`.page-title`) | `2.5rem` (`2rem` below 768px) | 700 | `1.2` | `$primary-color` |
| Description (`.description`) | `1.1rem` | 400 (600 for `strong`) | `1.8` | `$text-secondary` |
| Subtitle (`.subtitle-row`) | `1rem` | 400 | `1.5` | inherited |
| Error message (`.error-message`) | `14px` | 400 | — | `$warn-color` |

## Spacing

| Token | Value |
|---|---|
| `$spacing-xs` | `0.5rem` |
| `$spacing-sm` | `0.75rem` |
| `$spacing-md` | `1rem` |
| `$spacing-lg` | `1.5rem` |
| `$spacing-xl` | `2rem` |
| `$spacing-2xl` | `3rem` |

## Border Radius

| Token | Value | Usage |
|---|---|---|
| `$radius-sm` | `4px` | Inline code, error messages, tables |
| `$radius-md` | `6px` | Medium radius |
| `$radius-lg` | `8px` | Information panels |

## Motion

| Token | Value |
|---|---|
| `$transition-fast` | `0.2s` |
| `$transition-normal` | `0.3s` |

Keyframes `fadeInUp` (opacity and `translateY(20px)`), used by `.ux-fade-in-up` (`0.5s ease-out`).

## Shadows

| Token | Value | Usage |
|---|---|---|
| `$shadow-sm` | `0 2px 8px rgba(0, 0, 0, 0.1)` | Minimal elevation |
| `$shadow-md` | `0 2px 8px rgba(0, 0, 0, 0.15)` | Medium elevation |
| `$shadow-primary` | `0 8px 20px rgba(25, 118, 210, 0.3)` | Icon badge |
| `$shadow-primary-md` / `$shadow-primary-lg` | `0 4px 12px` / `0 6px 16px` of `rgba(25, 118, 210, 0.3 / 0.4)` | Primary-tinted elevation, rest / hover |
| `$shadow-accent-md` / `$shadow-accent-lg` | `0 4px 12px` / `0 6px 16px` of `rgba(124, 77, 255, 0.3 / 0.4)` | Accent-tinted elevation, rest / hover |
| `$shadow-success-md` / `$shadow-success-lg` | `0 4px 12px` / `0 6px 16px` of `rgba(0, 200, 83, 0.3 / 0.4)` | Success-tinted elevation, rest / hover |

## Application Shell

- **Top bar:** a Material toolbar in the primary colour, holding the menu toggle, the app name (600 weight), the theme toggle when enabled and, with authentication, the user menu; 56px high, content spaced apart with `16px` side padding.
- **Side navigation:** `240px` wide; links are blocks with `8px 16px` padding, inherited colour, no underline; the active link is `600` weight.
- **Content:** fills the remaining height and scrolls while the top bar and side navigation stay fixed.

## Page Patterns

- **Page container** (`page-container` mixin, `.page-container`): full height, content centred at the top, `$background-gradient` background, `3rem 2rem 0` padding.
- **Content wrapper** (`.content-wrapper`): up to `800px` wide, centred text.
- **Card content** (`.card-content`): up to `960px` wide, a column with `16px` gaps and `24px` padding; `.card-container` centres it with `24px` padding.
- **Icon badge** (`.icon-badge`): an `80px` circle with `$primary-gradient`, a white icon and `$shadow-primary`.
- **Gradient header card** (`.ux-gradient-primary`): `$primary-color` → `$primary-light` gradient, white text, no border, `0 4px 12px rgba(25, 118, 210, 0.3)` shadow. Title row icons are `32px`.
- **Information panel** (`info-display` mixin): `$info-gradient`, a `4px` `$primary-light` left border, `$spacing-lg` padding, `$radius-lg`. Notes (`.info-box`): `#fff8e1` background with a `4px` `#ffc107` left border and `#f57c00` heading.
- **Button row** (`.button-row`): a wrapping flex row with `0.5rem` gaps.

## Feedback States

- **Errors** (`.error-message`): `$warn-color` text on `$warn-light`, `$radius-sm`, `8px 12px` padding.
- **Loading:** `.loading-overlay` covers its container with white at 70% and a centred spinner; `.loading-container` is a centred column with `3rem` padding.
- **Empty state** (`.empty-state`): a centred column, `rgba(0, 0, 0, 0.54)` text, `40px` icon, `32px 16px` padding.
- **Tables** (`.table-container`): scrollable, `$radius-sm`; while loading, `0.8` opacity and no pointer events.

## Utility Classes

| Class | Effect |
|---|---|
| `.pa-4` | `padding: 1.5rem` |
| `.mb-4` | `margin-bottom: 1.5rem` |
| `.mr-1` / `.mr-2` | `margin-right: 0.25rem` / `0.5rem` |
| `.my-4` | `1rem` vertical margins |
| `.w-100` | `width: 100%` |
| `.text-white` | white text |
| `.font-weight-bold` | `font-weight: 600` |
| `.opacity-90` | `opacity: 0.9` |
| `.ux-fade-in-up` | `fadeInUp` entrance animation |

## Material Components

Material components (buttons, form fields, tables, dialogs, menus, snack bars, chips) are styled by the Material theme from the three palettes above, with Material's default density. Component styles adjust layout and spacing only, and take colours from the tokens above rather than literals.

""");
        }

        [IntentManaged(Mode.Fully)]
        public override IMarkdownFile MarkdownFile { get; }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override ITemplateFileConfig GetTemplateFileConfig()
        {
            var config = MarkdownFile.GetConfig();
            return new TemplateFileConfig(config.FileName, config.FileExtension, config.LocationInProject,
                OverwriteBehaviour.OnceOff, config.CodeGenType);
        }

    }
}
