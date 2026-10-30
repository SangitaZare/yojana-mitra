import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { TranslatePipe } from '@ngx-translate/core';

export interface RejectDialogData {
  title: string;
}

/** Asks why a document is rejected. Closes with the reason, or nothing when cancelled. */
@Component({
  selector: 'app-reject-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule, TranslatePipe],
  template: `
    <h2 mat-dialog-title>{{ 'verification.rejectTitle' | translate: { name: data.title } }}</h2>
    <form [formGroup]="form" (ngSubmit)="submit()" novalidate>
      <mat-dialog-content>
        <p class="hint">{{ 'verification.rejectHint' | translate }}</p>
        <mat-form-field appearance="outline" class="reason">
          <mat-label>{{ 'verification.reason' | translate }}</mat-label>
          <textarea matInput formControlName="reason" rows="3" maxlength="300" cdkFocusInitial></textarea>
          @if (form.controls.reason.hasError('required') || form.controls.reason.hasError('whitespace')) {
            <mat-error>{{ 'verification.reasonRequired' | translate }}</mat-error>
          }
        </mat-form-field>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-stroked-button type="button" mat-dialog-close>{{ 'common.cancel' | translate }}</button>
        <button mat-flat-button type="submit">{{ 'verification.reject' | translate }}</button>
      </mat-dialog-actions>
    </form>
  `,
  styles: `
    .reason {
      width: min(70vw, 480px);
    }
    .hint {
      margin-top: 0;
      color: var(--ym-muted);
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RejectDialog {
  protected readonly data = inject<RejectDialogData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject<MatDialogRef<RejectDialog, string>>(MatDialogRef);

  protected readonly form = inject(NonNullableFormBuilder).group({
    reason: ['', [Validators.required, (c: { value: string }) => (c.value.trim() ? null : { whitespace: true })]],
  });

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.dialogRef.close(this.form.controls.reason.value.trim());
  }
}
