import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthService } from '../../core/auth/auth.service';

/** Placeholder until Phase 6 builds the real dashboard (follow-ups, KPIs, live updates). */
@Component({
  selector: 'app-dashboard',
  imports: [TranslatePipe],
  template: `
    <h1>{{ 'dashboard.greeting' | translate: { name: firstName() } }}</h1>
    <section class="card">
      <p>{{ 'dashboard.intro' | translate }}</p>
    </section>
  `,
  styles: `
    h1 { margin: 0 0 16px; font-size: 1.75rem; }
    .card { max-width: 720px; padding: 24px; background: var(--ym-card); border: 1px solid var(--ym-border); border-radius: 16px; }
    p { margin: 0; color: var(--ym-muted); }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardPage {
  private readonly user = inject(AuthService).user;
  protected readonly firstName = computed(() => this.user()?.fullName.split(' ')[0] ?? '');
}
