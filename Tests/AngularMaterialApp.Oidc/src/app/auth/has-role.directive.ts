import { Directive, Input, TemplateRef, ViewContainerRef, effect, inject, signal } from '@angular/core';
import { AuthService } from './auth.service';

/**
 * Shows its element only to a signed-in user with one of the given roles, the equivalent of Blazor's AuthorizeView.
 * `*appHasRole="''"` (or an empty array) only requires the user to be signed in.
 *
 * <button *appHasRole="'Admin'">Delete</button>
 * <a *appHasRole="['Admin', 'Manager']" routerLink="/reports">Reports</a>
 */
@Directive({
  selector: '[appHasRole]',
  standalone: true
})
export class HasRoleDirective {
  private readonly auth = inject(AuthService);
  private readonly templateRef = inject<TemplateRef<unknown>>(TemplateRef);
  private readonly viewContainer = inject(ViewContainerRef);
  private readonly roles = signal<string[]>([]);
  private hasView = false;

  @Input() set appHasRole(roles: string | string[] | null | undefined) {
    this.roles.set((Array.isArray(roles) ? roles : [roles ?? '']).filter(role => !!role));
  }

  constructor() {
    effect(() => {
      const show = this.auth.hasRole(...this.roles());
      if (show && !this.hasView) {
        this.viewContainer.createEmbeddedView(this.templateRef);
        this.hasView = true;
      } else if (!show && this.hasView) {
        this.viewContainer.clear();
        this.hasView = false;
      }
    });
  }
}
