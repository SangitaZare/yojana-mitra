import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { TranslatePipe } from '@ngx-translate/core';
import { catchError, finalize, of } from 'rxjs';
import { LanguageService } from '../../../core/i18n/language.service';
import { Person } from '../../villagers/villagers.models';
import { documentTypeHowToGet, documentTypeName } from '../document-type-name';
import { DocumentsService } from '../documents.service';
import { ACCEPTED_FILE_TYPES, checkFile, FileProblem, formatFileSize } from '../file-rules';

export interface UploadDialogData {
  members: Person[];
}

/** Choose member, document type and file, then upload. Closes with true when uploaded. */
@Component({
  selector: 'app-upload-dialog',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatIconModule,
    MatProgressBarModule,
    MatSelectModule,
    TranslatePipe,
  ],
  templateUrl: './upload-dialog.html',
  styleUrl: './upload-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UploadDialog {
  private readonly documentsService = inject(DocumentsService);
  private readonly dialogRef = inject<MatDialogRef<UploadDialog, boolean>>(MatDialogRef);
  protected readonly data = inject<UploadDialogData>(MAT_DIALOG_DATA);
  protected readonly language = inject(LanguageService);
  protected readonly accept = ACCEPTED_FILE_TYPES;
  protected readonly formatFileSize = formatFileSize;
  protected readonly typeName = documentTypeName;

  protected readonly types = toSignal(this.documentsService.getTypes().pipe(catchError(() => of([]))), {
    initialValue: [],
  });

  protected readonly form = inject(NonNullableFormBuilder).group({
    // The head of the family is chosen by default.
    personId: [this.data.members.find((m) => m.isHead)?.id ?? 0, Validators.min(1)],
    documentTypeId: [0, Validators.min(1)],
  });

  /** Files do not fit well in reactive forms; the chosen file is kept in a signal instead. */
  protected readonly file = signal<File | null>(null);
  protected readonly fileProblem = signal<FileProblem | 'missing' | null>(null);
  protected readonly uploading = signal(false);
  protected readonly failed = signal(false);

  private readonly selectedTypeId = toSignal(this.form.controls.documentTypeId.valueChanges, { initialValue: 0 });
  protected readonly howToGet = computed(() => {
    const type = this.types().find((t) => t.id === this.selectedTypeId());
    return type ? documentTypeHowToGet(type, this.language.language()) : null;
  });

  protected memberName(person: Person): string {
    return this.language.language() !== 'en' && person.fullNameMr ? person.fullNameMr : person.fullNameEn;
  }

  protected chooseFile(input: HTMLInputElement): void {
    const chosen = input.files?.[0] ?? null;
    this.file.set(chosen);
    this.fileProblem.set(chosen ? checkFile(chosen) : 'missing');
    this.failed.set(false);
  }

  protected upload(): void {
    const file = this.file();
    if (!file) {
      this.fileProblem.set('missing');
    }
    if (this.form.invalid || !file || this.fileProblem()) {
      this.form.markAllAsTouched();
      return;
    }

    this.uploading.set(true);
    this.failed.set(false);
    const { personId, documentTypeId } = this.form.getRawValue();
    this.documentsService
      .upload(personId, documentTypeId, file)
      .pipe(finalize(() => this.uploading.set(false)))
      .subscribe({
        next: () => this.dialogRef.close(true),
        error: (error: unknown) => {
          // The server looked inside the file and refused it (e.g. a renamed file).
          if (error instanceof HttpErrorResponse && error.status === 400 && error.error?.errors?.File) {
            this.fileProblem.set('type');
          } else if (error instanceof HttpErrorResponse && error.status === 413) {
            this.fileProblem.set('size');
          } else {
            this.failed.set(true);
          }
        },
      });
  }
}
