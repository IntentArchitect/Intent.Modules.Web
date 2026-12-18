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

namespace Intent.Modules.Angular.Templates.AI.UIModellingInstructions
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class UIModellingInstructionsTemplate : MarkdownBaseTemplate<object>, IMarkdownFileBuilderTemplate
    {
        [IntentManaged(Mode.Fully)]
        public const string TemplateId = "Intent.Angular.AI.UIModellingInstructionsTemplate";

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public UIModellingInstructionsTemplate(IOutputTarget outputTarget, object model = null) : base(TemplateId, outputTarget, model)
        {
            WithContentHashing = true;
            MarkdownFile = new MarkdownFile($"ui-modeling-angular.instructions")
                .FromMarkdown($$"""
---
name: ui-modeling-angular.instructions
description: General guidance for AI on how to model UIs for Angular.
template-id: {{TemplateId}}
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

""");
        }

        [IntentManaged(Mode.Fully)]
        public override IMarkdownFile MarkdownFile { get; }

        [IntentManaged(Mode.Fully)]
        public override ITemplateFileConfig GetTemplateFileConfig() => MarkdownFile.GetConfig();

    }
}
