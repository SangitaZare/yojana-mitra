import { BreakpointObserver } from '@angular/cdk/layout';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { map } from 'rxjs';
import { MenuItem } from '../../auth/auth.models';
import { AuthService } from '../../auth/auth.service';
import { LanguageService } from '../../i18n/language.service';
import { LanguageToggle } from '../../../shared/components/language-toggle/language-toggle';

/** Material Symbols icon for each menu key from /api/auth/me. */
const MENU_ICONS: Record<string, string> = {
  dashboard: 'grid_view',
  villagers: 'group',
  eligibility: 'fact_check',
  applications: 'description',
  verification: 'verified',
  reports: 'bar_chart',
  'my-reports': 'bar_chart',
  'admin-schemes': 'menu_book',
  'admin-users': 'admin_panel_settings',
};

/** The signed-in frame: sidebar menu (from the API), language switch, user card, page content. */
@Component({
  selector: 'app-shell',
  imports: [
    MatButtonModule,
    MatIconModule,
    MatSidenavModule,
    RouterLink,
    RouterLinkActive,
    RouterOutlet,
    TranslatePipe,
    LanguageToggle,
  ],
  templateUrl: './shell.html',
  styleUrl: './shell.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Shell {
  private readonly auth = inject(AuthService);
  private readonly language = inject(LanguageService);

  protected readonly isHandset = toSignal(
    inject(BreakpointObserver).observe('(max-width: 900px)').pipe(map((result) => result.matches)),
    { initialValue: false },
  );

  protected readonly user = this.auth.user;
  protected readonly mainItems = computed(() => this.auth.menu().filter((item) => !isAdminItem(item)));
  protected readonly adminItems = computed(() => this.auth.menu().filter(isAdminItem));

  protected readonly initials = computed(() =>
    (this.user()?.fullName ?? '')
      .split(' ')
      .filter(Boolean)
      .slice(0, 2)
      .map((part) => part[0].toUpperCase())
      .join(''),
  );

  /** "Shivapur" for one village, the Marathi name in Marathi; a count when there are several. */
  protected readonly villageLabel = computed(() => {
    const villages = this.user()?.villages ?? [];
    if (villages.length !== 1) {
      return null;
    }
    return this.language.language() === 'en' ? villages[0].nameEn : villages[0].nameMr;
  });

  protected readonly villageCount = computed(() => this.user()?.villages.length ?? 0);

  protected icon(key: string): string {
    return MENU_ICONS[key] ?? 'chevron_right';
  }

  protected signOut(): void {
    this.auth.logout();
  }
}

function isAdminItem(item: MenuItem): boolean {
  return item.key.startsWith('admin-');
}
