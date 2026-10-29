import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

/**
 * Stands in for pages built in later phases, so every menu link and guard can be tried now.
 * titleKey and phase come from the route's data (withComponentInputBinding).
 */
@Component({
  selector: 'app-placeholder-page',
  imports: [MatButtonModule, RouterLink, TranslatePipe],
  template: `
    <h1>{{ titleKey() | translate }}</h1>
    <section class="card">
      <p>{{ 'placeholder.comingSoon' | translate }}</p>
      @if (phase(); as phaseNumber) {
        <p class="muted">{{ 'placeholder.phase' | translate: { phase: phaseNumber } }}</p>
      }
      <a mat-stroked-button routerLink="/app/dashboard">{{ 'placeholder.backToDashboard' | translate }}</a>
    </section>
  `,
  styles: `
    h1 { margin: 0 0 16px; font-size: 1.75rem; }
    .card { display: grid; gap: 12px; justify-items: start; max-width: 720px; padding: 24px;
      background: var(--ym-card); border: 1px solid var(--ym-border); border-radius: 16px; }
    p { margin: 0; }
    .muted { color: var(--ym-muted); }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PlaceholderPage {
  readonly titleKey = input.required<string>();
  readonly phase = input<number>();
}
