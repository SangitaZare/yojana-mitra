import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { TranslatePipe } from '@ngx-translate/core';
import { catchError, finalize, of } from 'rxjs';
import { createHouseholdForm, patchHouseholdForm, toHouseholdInput } from '../forms/family-forms';
import { HouseholdFields } from '../forms/household-fields';
import { HouseholdDetail } from '../villagers.models';
import { VillagersService } from '../villagers.service';

export interface HouseholdDialogData {
  household: HouseholdDetail;
}

/** Edit the family's own details. Closes with true when saved. */
@Component({
  selector: 'app-household-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, TranslatePipe, HouseholdFields],
  template: `
    <h2 mat-dialog-title>{{ 'householdDialog.title' | translate }}</h2>
    <form [formGroup]="form" (ngSubmit)="save()" novalidate>
      <mat-dialog-content>
        <app-household-fields [form]="form" [villages]="villages()" />
        @if (failed()) {
          <p class="error" role="alert">{{ 'common.saveFailed' | translate }}</p>
        }
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-stroked-button type="button" mat-dialog-close>{{ 'common.cancel' | translate }}</button>
        <button mat-flat-button type="submit" [disabled]="saving()">
          {{ (saving() ? 'common.saving' : 'common.save') | translate }}
        </button>
      </mat-dialog-actions>
    </form>
  `,
  styles: `.error { color: var(--ym-chip-bad-text); }`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HouseholdDialog {
  private readonly villagersService = inject(VillagersService);
  private readonly dialogRef = inject<MatDialogRef<HouseholdDialog, boolean>>(MatDialogRef);
  private readonly data = inject<HouseholdDialogData>(MAT_DIALOG_DATA);

  protected readonly form = createHouseholdForm(inject(NonNullableFormBuilder));
  protected readonly villages = toSignal(this.villagersService.getVillages().pipe(catchError(() => of([]))), {
    initialValue: [],
  });
  protected readonly saving = signal(false);
  protected readonly failed = signal(false);

  constructor() {
    patchHouseholdForm(this.form, this.data.household);
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.saving.set(true);
    this.failed.set(false);
    this.villagersService
      .updateHousehold(this.data.household.id, toHouseholdInput(this.form))
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => this.dialogRef.close(true),
        error: () => this.failed.set(true),
      });
  }
}
