using System;
using System.Collections.Generic;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FileTemplateStringInterpolation", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Component.LayoutRegionStyle
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class LayoutRegionStyleTemplate
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            return Api.LayoutRegions.CanonicalName(Model) switch
            {
                Api.LayoutRegions.Header => """
                    .layout-header {
                      display: flex;
                      align-items: center;
                      justify-content: space-between;
                      padding: 0 16px;
                      height: 56px;
                    }

                    .app-name {
                      font-weight: 600;
                    }
                    """,
                Api.LayoutRegions.Sider => """
                    .layout-sider ul {
                      list-style: none;
                      margin: 0;
                      padding: 8px 0;
                    }

                    .layout-sider a {
                      display: block;
                      padding: 8px 16px;
                      color: inherit;
                      text-decoration: none;
                    }

                    .layout-sider a.active {
                      font-weight: 600;
                    }
                    """,
                Api.LayoutRegions.Footer => """
                    .layout-footer {
                      padding: 8px 16px;
                    }
                    """,
                _ => """
                    :host {
                      display: block;
                    }
                    """
            } + System.Environment.NewLine;
        }
    }
}
