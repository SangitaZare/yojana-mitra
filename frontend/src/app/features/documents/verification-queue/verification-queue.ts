import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorIntl, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { catchError, filter, map, Observable, of, startWith, switchMap } from 'rxjs';
import { LanguageService } from '../../../core/i18n/language.service';
import { TranslatedPaginatorIntl } from '../../../core/i18n/translated-paginator-intl';
import { PagedResult } from '../../villagers/villagers.models';
import { VillagersService } from '../../villagers/villagers.service';
import { DocumentViewerData, DocumentViewerDialog } from '../document-viewer/document-viewer-dialog';
import { documentTypeName } from '../document-type-name';
import { VerificationQueueItem, VerificationQueueQuery } from '../documents.models';
import { DocumentsService } from '../documents.service';
import { RejectDialog, RejectDialogData } from '../reject-dialog/reject-dialog';

type QueueState =
  | { status: 'loading' }
  | { status: 'error' }
  | { status: 'ready'; result: PagedResult<VerificationQueueItem> };

/** Supervisors check uploaded documents here, oldest first, and verify or reject them. */
@Component({
  selector: 'app-verification-queue',
  imports: [
    DatePipe,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatPaginatorModule,
    MatProgressBarModule,
    MatSelectModule,
    MatTableModule,
    RouterLink,
    TranslatePipe,
  ],
  providers: [{ provide: MatPaginatorIntl, useClass: TranslatedPaginatorIntl }],
  templateUrl: './verification-queue.html',
  styleUrl: './verification-queue.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VerificationQueuePage {
  private readonly documentsService = inject(DocumentsService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  protected readonly language = inject(LanguageService);
  protected readonly columns = ['document', 'person', 'village', 'uploaded', 'actions'];

  protected readonly query = signal<VerificationQueueQuery>({ villageId: null, page: 1, pageSize: 20 });
  /** The row being saved, so its buttons can be disabled against double clicks. */
  protected readonly busyId = signal<number | null>(null);

  protected readonly villages = toSignal(inject(VillagersService).getVillages().pipe(catchError(() => of([]))), {
    initialValue: [],
  });
  private readonly types = toSignal(this.documentsService.getTypes().pipe(catchError(() => of([]))), {
    initialValue: [],
  });

  protected readonly state = toSignal(
    toObservable(this.query).pipe(
      switchMap((query) =>
        this.documentsService.getQueue(query).pipe(
          map((result): QueueState => ({ status: 'ready', result })),
          catchError(() => of<QueueState>({ status: 'error' })),
          startWith<QueueState>({ status: 'loading' }),
        ),
      ),
    ),
    { initialValue: { status: 'loading' } as QueueState },
  );

  protected typeName(item: VerificationQueueItem): string {
    return documentTypeName(this.types().find((t) => t.id === item.documentTypeId), this.language.language());
  }

  protected personName(item: VerificationQueueItem): string {
    return this.language.language() !== 'en' && item.personNameMr ? item.personNameMr : item.personNameEn;
  }

  protected villageName(item: VerificationQueueItem): string {
    return this.language.language() === 'en' ? item.villageNameEn : item.villageNameMr;
  }

  protected view(item: VerificationQueueItem): void {
    this.dialog.open<DocumentViewerDialog, DocumentViewerData>(DocumentViewerDialog, {
      data: { documentId: item.id, title: `${this.typeName(item)} · ${this.personName(item)}` },
      maxWidth: '95vw',
    });
  }

  protected verify(item: VerificationQueueItem): void {
    this.review(item, this.documentsService.verify(item.id), 'verification.verified');
  }

  protected reject(item: VerificationQueueItem): void {
    this.dialog
      .open<RejectDialog, RejectDialogData, string>(RejectDialog, {
        data: { title: `${this.typeName(item)} · ${this.personName(item)}` },
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(filter((reason): reason is string => !!reason))
      .subscribe((reason) => this.review(item, this.documentsService.reject(item.id, reason), 'verification.rejected'));
  }

  protected filterVillage(villageId: number | null): void {
    this.query.update((q) => ({ ...q, villageId, page: 1 }));
  }

  protected changePage(event: PageEvent): void {
    this.query.update((q) => ({ ...q, page: event.pageIndex + 1, pageSize: event.pageSize }));
  }

  protected retry(): void {
    this.query.update((q) => ({ ...q }));
  }

  private review(item: VerificationQueueItem, request: Observable<void>, messageKey: string): void {
    this.busyId.set(item.id);
    request.subscribe({
      next: () => {
        this.busyId.set(null);
        this.snackBar.open(this.translate.instant(messageKey), undefined, { duration: 3000 });
        this.retry();
      },
      error: (error: unknown) => {
        this.busyId.set(null);
        // 409: someone else reviewed it a moment ago. Reload so it leaves the list.
        const key = error instanceof HttpErrorResponse && error.status === 409 ? 'verification.alreadyReviewed' : 'common.saveFailed';
        this.snackBar.open(this.translate.instant(key), undefined, { duration: 6000 });
        this.retry();
      },
    });
  }
}
