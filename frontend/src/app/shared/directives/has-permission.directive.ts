import { Directive, effect, inject, input, TemplateRef, ViewContainerRef } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';

/**
 * Structural directive: shows its element only if the signed-in user has the permission.
 *   <button *appHasPermission="'Villagers.Delete'">Delete</button>
 * This only hides UI; the API still checks the permission on every request.
 */
@Directive({ selector: '[appHasPermission]' })
export class HasPermissionDirective {
  private readonly template = inject(TemplateRef<unknown>);
  private readonly viewContainer = inject(ViewContainerRef);
  private readonly auth = inject(AuthService);

  readonly appHasPermission = input.required<string>();

  private shown = false;

  constructor() {
    // Re-runs when the permission input or the signed-in user's permissions change.
    effect(() => {
      const allowed = this.auth.hasPermission(this.appHasPermission());
      if (allowed && !this.shown) {
        this.viewContainer.createEmbeddedView(this.template);
        this.shown = true;
      } else if (!allowed && this.shown) {
        this.viewContainer.clear();
        this.shown = false;
      }
    });
  }
}
