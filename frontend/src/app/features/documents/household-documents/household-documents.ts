import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { catchError, filter, map, of, startWith, switchMap } from 'rxjs';
import { Permissions } from '../../../core/auth/permissions';
import { LanguageService } from '../../../core/i18n/language.service';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { HouseholdDetail, Person } from '../../villagers/villagers.models';
import { DocumentViewerData, DocumentViewerDialog } from '../document-viewer/document-viewer-dialog';
import { documentTypeName } from '../document-type-name';
import { PersonDocument } from '../documents.models';
import { DocumentsService } from '../documents.service';
import { formatFileSize } from '../file-rules';
import { UploadDialog, UploadDialogData } from '../upload-dialog/upload-dialog';

type DocumentsState = { status: 'loading' } | { status: 'error' } | { status: 'ready'; documents: PersonDocument[] };

/** The Documents tab of the family profile: every member's documents and their review status. */
@Component({
  selector: 'app-household-documents',
  imports: [DatePipe, MatButtonModule, MatIconModule, MatProgressBarModule, MatTableModule, TranslatePipe, HasPermissionDirective],
  templateUrl: './household-documents.html',
  styleUrl: './household-documents.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HouseholdDocuments {
  private readonly documentsService = inject(DocumentsService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  protected readonly language = inject(LanguageService);
  protected readonly permissions = Permissions;
  protected readonly formatFileSize = formatFileSize;
  protected readonly columns = ['document', 'member', 'status', 'uploaded', 'actions'];

  readonly household = input.required<HouseholdDetail>();
  private readonly reloadCount = signal(0);

  private readonly types = toSignal(this.documentsService.getTypes().pipe(catchError(() => of([]))), {
    initialValue: [],
  });

  protected readonly state = toSignal(
    toObservable(computed(() => ({ id: this.household().id, reload: this.reloadCount() }))).pipe(
      switchMap(({ id }) =>
        this.documentsService.getHouseholdDocuments(id).pipe(
          map((documents): DocumentsState => ({ status: 'ready', documents })),
          catchError(() => of<DocumentsState>({ status: 'error' })),
          startWith<DocumentsState>({ status: 'loading' }),
        ),
      ),
    ),
    { initialValue: { status: 'loading' } as DocumentsState },
  );

  protected typeName(document: PersonDocument): string {
    return documentTypeName(this.types().find((t) => t.id === document.documentTypeId), this.language.language());
  }

  protected memberName(document: PersonDocument): string {
    const person: Person | undefined = this.household().members.find((m) => m.id === document.personId);
    if (!person) {
      return '';
    }
    return this.language.language() !== 'en' && person.fullNameMr ? person.fullNameMr : person.fullNameEn;
  }

  protected openUpload(): void {
    this.dialog
      .open<UploadDialog, UploadDialogData, boolean>(UploadDialog, {
        data: { members: this.household().members },
        width: '600px',
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(filter(Boolean))
      .subscribe(() => this.changed('documents.uploaded'));
  }

  protected view(document: PersonDocument): void {
    this.dialog.open<DocumentViewerDialog, DocumentViewerData>(DocumentViewerDialog, {
      data: { documentId: document.id, title: `${this.typeName(document)} · ${this.memberName(document)}` },
      maxWidth: '95vw',
    });
  }

  protected remove(document: PersonDocument): void {
    if (!confirm(this.translate.instant('documents.deleteConfirm'))) {
      return;
    }
    this.documentsService.delete(document.id).subscribe({
      next: () => this.changed('documents.deleted'),
      error: () => this.snackBar.open(this.translate.instant('common.saveFailed'), undefined, { duration: 6000 }),
    });
  }

  protected retry(): void {
    this.reloadCount.update((n) => n + 1);
  }

  private changed(messageKey: string): void {
    this.snackBar.open(this.translate.instant(messageKey), undefined, { duration: 3000 });
    this.reloadCount.update((n) => n + 1);
  }
}
