import { ChangeDetectionStrategy, Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

/** Shown by permissionGuard when the user's role does not allow a page. */
@Component({
  selector: 'app-forbidden-page',
  imports: [MatButtonModule, RouterLink, TranslatePipe],
  template: `
    <section class="card" role="alert">
      <h1>{{ 'forbidden.title' | translate }}</h1>
      <p>{{ 'forbidden.text' | translate }}</p>
      <a mat-stroked-button routerLink="/app/dashboard">{{ 'placeholder.backToDashboard' | translate }}</a>
    </section>
  `,
  styles: `
    .card { display: grid; gap: 12px; justify-items: start; max-width: 720px; padding: 24px;
      background: var(--ym-chip-bad-bg); color: var(--ym-chip-bad-text); border-radius: 16px; }
    h1 { margin: 0; font-size: 1.5rem; }
    p { margin: 0; }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ForbiddenPage {}
