import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatRadioModule } from '@angular/material/radio';
import { MatSelectModule } from '@angular/material/select';
import { TranslatePipe } from '@ngx-translate/core';
import { finalize, Observable } from 'rxjs';
import { createPersonForm, patchPersonForm, toPersonInput } from '../forms/family-forms';
import { PersonFields } from '../forms/person-fields';
import { CONSENT_METHODS, ConsentMethod, MEMBER_RELATIONS, Person, RelationToHead } from '../villagers.models';
import { VillagersService } from '../villagers.service';

export interface MemberDialogData {
  householdId: number;
  /** null = add a new member; otherwise edit this person. */
  person: Person | null;
}

/** Add a family member (with their own consent) or edit any member. Closes with true when saved. */
@Component({
  selector: 'app-member-dialog',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatCheckboxModule,
    MatDialogModule,
    MatFormFieldModule,
    MatRadioModule,
    MatSelectModule,
    TranslatePipe,
    PersonFields,
  ],
  templateUrl: './member-dialog.html',
  styles: `
    .row { display: grid; gap: 8px; margin-bottom: 8px; }
    .consent { padding: 12px 16px; border-radius: 10px; background: var(--ym-accent-bg); margin-bottom: 16px; }
    .methods { display: flex; flex-wrap: wrap; gap: 8px 16px; }
    .error { color: var(--ym-chip-bad-text); }
    mat-form-field { width: 100%; }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MemberDialog {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly villagersService = inject(VillagersService);
  private readonly dialogRef = inject<MatDialogRef<MemberDialog, boolean>>(MatDialogRef);
  protected readonly data = inject<MemberDialogData>(MAT_DIALOG_DATA);

  protected readonly isEdit = this.data.person !== null;
  protected readonly isHead = this.data.person?.isHead ?? false;
  protected readonly relations = MEMBER_RELATIONS;
  protected readonly consentMethods = CONSENT_METHODS;
  protected readonly saving = signal(false);
  protected readonly failed = signal(false);

  protected readonly form = this.fb.group({
    person: createPersonForm(this.fb),
    relationToHead: this.fb.control<RelationToHead>('Son'),
    consent: this.fb.group({
      given: this.fb.control(false, Validators.requiredTrue),
      method: this.fb.control<ConsentMethod>('Verbal'),
    }),
  });

  constructor() {
    if (this.data.person) {
      patchPersonForm(this.form.controls.person, this.data.person);
      this.form.controls.relationToHead.setValue(this.data.person.relationToHead);
      // Consent was given when the member was added; editing needs no new consent.
      this.form.controls.consent.disable();
    }
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const person = toPersonInput(this.form.controls.person);
    const relation = this.form.controls.relationToHead.value;
    const request: Observable<unknown> = this.data.person
      ? this.villagersService.updatePerson(this.data.person.id, person, this.isHead ? 'Self' : relation)
      : this.villagersService.addMember(this.data.householdId, person, relation, this.form.controls.consent.getRawValue());

    this.saving.set(true);
    this.failed.set(false);
    request.pipe(finalize(() => this.saving.set(false))).subscribe({
      next: () => this.dialogRef.close(true),
      error: () => this.failed.set(true),
    });
  }
}
