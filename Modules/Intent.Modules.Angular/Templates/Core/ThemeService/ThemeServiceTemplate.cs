using System;
using System.Collections.Generic;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplateStringInterpolation", Version = "1.0")]

namespace Intent.Modules.Angular.Templates.Core.ThemeService
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class ThemeServiceTemplate
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            return """
                import { Injectable, computed, effect, signal } from '@angular/core';

                export type Theme = 'light' | 'dark';

                const STORAGE_KEY = 'app.theme';

                /**
                 * The light or dark theme. The choice is saved in localStorage; without one, the operating system's preference
                 * is used. It is applied as the data-theme attribute and the color-scheme of <html>, which the stylesheets
                 * (and Angular Material's dark theme, when installed) key off.
                 */
                @Injectable({ providedIn: 'root' })
                export class ThemeService {
                  readonly theme = signal<Theme>(this.initialTheme());
                  readonly isDark = computed(() => this.theme() === 'dark');

                  constructor() {
                    effect(() => {
                      const theme = this.theme();
                      const root = document.documentElement;
                      root.setAttribute('data-theme', theme);
                      root.style.colorScheme = theme;
                    });
                  }

                  toggle(): void {
                    this.set(this.isDark() ? 'light' : 'dark');
                  }

                  set(theme: Theme): void {
                    localStorage.setItem(STORAGE_KEY, theme);
                    this.theme.set(theme);
                  }

                  private initialTheme(): Theme {
                    const saved = localStorage.getItem(STORAGE_KEY);
                    if (saved === 'light' || saved === 'dark') {
                      return saved;
                    }
                    return window.matchMedia?.('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
                  }
                }

                """;
        }
    }
}
