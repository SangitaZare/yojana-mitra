import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { MatRadioModule } from '@angular/material/radio';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { catchError, finalize, of } from 'rxjs';
import { createHouseholdForm, createPersonForm, toHouseholdInput, toPersonInput } from '../forms/family-forms';
import { HouseholdFields } from '../forms/household-fields';
import { PersonFields } from '../forms/person-fields';
import { CONSENT_METHODS, ConsentMethod, Village } from '../villagers.models';
import { VillagersService } from '../villagers.service';

@Component({
  selector: 'app-register-family',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatCheckboxModule,
    MatIconModule,
    MatRadioModule,
    RouterLink,
    TranslatePipe,
    HouseholdFields,
    PersonFields,
  ],
  templateUrl: './register-family.html',
  styleUrl: './register-family.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RegisterFamilyPage {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly villagersService = inject(VillagersService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);

  protected readonly consentMethods = CONSENT_METHODS;
  protected readonly saving = signal(false);

  protected readonly form = this.fb.group({
    consent: this.fb.group({
      given: this.fb.control(false, Validators.requiredTrue),
      method: this.fb.control<ConsentMethod>('Verbal'),
    }),
    household: createHouseholdForm(this.fb),
    head: createPersonForm(this.fb),
  });

  protected readonly villages = signal<Village[]>([]);

  constructor() {
    const destroyRef = inject(DestroyRef);

    // Consent first: the family's details can only be filled in after consent is recorded.
    this.setDetailsEnabled(false);
    this.form.controls.consent.controls.given.valueChanges
      .pipe(takeUntilDestroyed(destroyRef))
      .subscribe((given) => this.setDetailsEnabled(given));

    this.villagersService
      .getVillages()
      .pipe(catchError(() => of([])), takeUntilDestroyed(destroyRef))
      .subscribe((villages) => {
        this.villages.set(villages);
        // A Sahayak working in one village: choose it for them.
        if (villages.length === 1) {
          this.form.controls.household.controls.villageId.setValue(villages[0].id);
        }
      });
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const consent = this.form.controls.consent.getRawValue();
    this.saving.set(true);
    this.villagersService
      .register({
        household: toHouseholdInput(this.form.controls.household),
        head: toPersonInput(this.form.controls.head),
        consent: { given: consent.given, method: consent.method },
      })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: (created) => {
          this.snackBar.open(this.translate.instant('register.saved', { patraNo: created.yojanaPatraNo }), undefined, {
            duration: 5000,
          });
          void this.router.navigate(['/app/villagers', created.id]);
        },
        error: () => this.snackBar.open(this.translate.instant('common.saveFailed'), undefined, { duration: 6000 }),
      });
  }

  private setDetailsEnabled(enabled: boolean): void {
    for (const group of [this.form.controls.household, this.form.controls.head]) {
      if (enabled) {
        group.enable();
      } else {
        group.disable();
      }
    }
  }
}
