using System;
using System.Collections.Generic;
using System.Linq;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FileTemplateStringInterpolation", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Component.LayoutComponentHtml
{


    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class LayoutComponentHtmlTemplate
    {

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            // the content can be set from another template or factory extension
            if (!string.IsNullOrWhiteSpace(_content))
            {
                return _content;
            }

            // Without a component library to lay it out, a Layout with Header, Sider or Footer Regions gets a plain
            // shell composing their components around the router outlet. The file is once-off, so this is only
            // written when the layout is first created.
            var regions = Api.LayoutRegions.GeneratedOf(Model)
                .Where(region => Api.LayoutRegions.CanonicalName(region) != Api.LayoutRegions.Profile)
                .ToDictionary(Api.LayoutRegions.CanonicalName, Api.LayoutRegions.Selector);
            if (regions.Count == 0)
            {
                return @$"<!-- Replace this with your HTML template -->";
            }

            string Tag(string region, string indent) => regions.TryGetValue(region, out var selector)
                ? $"{indent}<{selector}></{selector}>{System.Environment.NewLine}"
                : string.Empty;

            return $"""
                <div class="layout">
                {Tag(Api.LayoutRegions.Header, "  ")}  <div class="layout-body">
                {Tag(Api.LayoutRegions.Sider, "    ")}    <main class="layout-content">
                      <router-outlet></router-outlet>
                    </main>
                  </div>
                {Tag(Api.LayoutRegions.Footer, "  ")}</div>

                """;
        }
    }
}
