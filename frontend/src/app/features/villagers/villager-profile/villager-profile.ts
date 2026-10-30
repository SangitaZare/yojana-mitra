import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { MatTabsModule } from '@angular/material/tabs';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { catchError, filter, map, of, startWith, switchMap } from 'rxjs';
import { Permissions } from '../../../core/auth/permissions';
import { LanguageService } from '../../../core/i18n/language.service';
import { HouseholdDocuments } from '../../documents/household-documents/household-documents';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { AgePipe } from '../../../shared/pipes/age.pipe';
import { MaskAadhaarPipe } from '../../../shared/pipes/mask-aadhaar.pipe';
import { MaskMobilePipe } from '../../../shared/pipes/mask-mobile.pipe';
import { HouseholdDialog, HouseholdDialogData } from '../household-dialog/household-dialog';
import { MemberDialog, MemberDialogData } from '../member-dialog/member-dialog';
import { HouseholdDetail, Person } from '../villagers.models';
import { VillagersService } from '../villagers.service';

type ProfileState =
  | { status: 'loading' }
  | { status: 'notFound' }
  | { status: 'error' }
  | { status: 'ready'; household: HouseholdDetail };

@Component({
  selector: 'app-villager-profile',
  imports: [
    DatePipe,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
    MatTableModule,
    MatTabsModule,
    RouterLink,
    TranslatePipe,
    AgePipe,
    MaskAadhaarPipe,
    MaskMobilePipe,
    HasPermissionDirective,
    HouseholdDocuments,
  ],
  templateUrl: './villager-profile.html',
  styleUrl: './villager-profile.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VillagerProfilePage {
  private readonly villagersService = inject(VillagersService);
  private readonly dialog = inject(MatDialog);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  protected readonly language = inject(LanguageService);
  protected readonly permissions = Permissions;
  protected readonly memberColumns = ['name', 'relation', 'age', 'occupation', 'actions'];

  /** Household id from the route /app/villagers/:id (withComponentInputBinding). */
  readonly id = input.required<string>();
  /** Bumped after every save, which reloads the profile. */
  private readonly reloadCount = signal(0);

  protected readonly state = toSignal(
    toObservable(computed(() => ({ id: Number(this.id()), reload: this.reloadCount() }))).pipe(
      switchMap(({ id }) =>
        this.villagersService.getHousehold(id).pipe(
          map((household): ProfileState => ({ status: 'ready', household })),
          catchError((error: unknown) =>
            of<ProfileState>({ status: error instanceof HttpErrorResponse && error.status === 404 ? 'notFound' : 'error' }),
          ),
          startWith<ProfileState>({ status: 'loading' }),
        ),
      ),
    ),
    { initialValue: { status: 'loading' } as ProfileState },
  );

  /** Keeps showing the last loaded profile while a reload is running. */
  private lastHousehold: HouseholdDetail | null = null;
  protected readonly household = computed(() => {
    const current = this.state();
    if (current.status === 'ready') {
      this.lastHousehold = current.household;
    }
    return current.status === 'loading' ? this.lastHousehold : current.status === 'ready' ? current.household : null;
  });

  protected readonly head = computed(() => this.household()?.members.find((m) => m.isHead) ?? null);

  protected displayName(person: Person): string {
    return this.language.language() !== 'en' && person.fullNameMr ? person.fullNameMr : person.fullNameEn;
  }

  protected initials(person: Person): string {
    return person.fullNameEn
      .split(' ')
      .filter(Boolean)
      .slice(0, 2)
      .map((part) => part[0].toUpperCase())
      .join('');
  }

  protected villageName(household: HouseholdDetail): string {
    return this.language.language() === 'en' ? household.village.nameEn : household.village.nameMr;
  }

  protected addMember(household: HouseholdDetail): void {
    this.openMemberDialog({ householdId: household.id, person: null });
  }

  protected editMember(household: HouseholdDetail, person: Person): void {
    this.openMemberDialog({ householdId: household.id, person });
  }

  protected editHousehold(household: HouseholdDetail): void {
    this.dialog
      .open<HouseholdDialog, HouseholdDialogData, boolean>(HouseholdDialog, {
        data: { household },
        width: '720px',
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(filter(Boolean))
      .subscribe(() => this.saved());
  }

  protected deleteFamily(household: HouseholdDetail): void {
    if (!confirm(this.translate.instant('profile.deleteConfirm'))) {
      return;
    }
    this.villagersService.deleteHousehold(household.id).subscribe({
      next: () => void this.router.navigate(['/app/villagers']),
      error: () => this.snackBar.open(this.translate.instant('common.saveFailed'), undefined, { duration: 6000 }),
    });
  }

  protected retry(): void {
    this.reloadCount.update((n) => n + 1);
  }

  private openMemberDialog(data: MemberDialogData): void {
    this.dialog
      .open<MemberDialog, MemberDialogData, boolean>(MemberDialog, { data, width: '720px', maxWidth: '95vw' })
      .afterClosed()
      .pipe(filter(Boolean))
      .subscribe(() => this.saved());
  }

  private saved(): void {
    this.snackBar.open(this.translate.instant('common.saved'), undefined, { duration: 3000 });
    this.reloadCount.update((n) => n + 1);
  }
}
