import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { TranslatePipe } from '@ngx-translate/core';
import { DocumentsService } from '../documents.service';

export interface DocumentViewerData {
  documentId: number;
  title: string;
}

type ViewerState =
  | { status: 'loading' }
  | { status: 'error' }
  | { status: 'ready'; url: string; safeUrl: SafeResourceUrl; isPdf: boolean };

/**
 * Shows a document inside the app. The file is fetched with the access token as a Blob and shown
 * through a temporary blob: URL, which is released when the dialog closes.
 */
@Component({
  selector: 'app-document-viewer-dialog',
  imports: [MatButtonModule, MatDialogModule, MatProgressBarModule, TranslatePipe],
  template: `
    <h2 mat-dialog-title>{{ data.title }}</h2>
    <mat-dialog-content class="content">
      @switch (state().status) {
        @case ('loading') {
          <mat-progress-bar mode="indeterminate" [attr.aria-label]="'common.loading' | translate" />
        }
        @case ('error') {
          <p role="alert">{{ 'common.loadFailed' | translate }}</p>
        }
      }
      @if (state(); as current) {
        @if (current.status === 'ready') {
          @if (current.isPdf) {
            <iframe [src]="current.safeUrl" [title]="data.title"></iframe>
          } @else {
            <img [src]="current.url" [alt]="data.title" />
          }
        }
      }
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      @if (state(); as current) {
        @if (current.status === 'ready') {
          <a mat-stroked-button [href]="current.url" download>{{ 'documents.download' | translate }}</a>
        }
      }
      <button mat-flat-button type="button" mat-dialog-close>{{ 'documents.close' | translate }}</button>
    </mat-dialog-actions>
  `,
  styles: `
    .content {
      min-width: min(80vw, 860px);
    }
    iframe {
      width: 100%;
      height: 70vh;
      border: 1px solid var(--ym-border);
      border-radius: 8px;
    }
    img {
      display: block;
      max-width: 100%;
      max-height: 70vh;
      margin: 0 auto;
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DocumentViewerDialog {
  protected readonly data = inject<DocumentViewerData>(MAT_DIALOG_DATA);
  protected readonly state = signal<ViewerState>({ status: 'loading' });

  constructor() {
    const sanitizer = inject(DomSanitizer);
    const subscription = inject(DocumentsService)
      .getFile(this.data.documentId)
      .subscribe({
        next: (blob) => {
          const url = URL.createObjectURL(blob);
          // Trusting this URL is safe: we created it from a file the API checked is a PDF or image.
          this.state.set({ status: 'ready', url, safeUrl: sanitizer.bypassSecurityTrustResourceUrl(url), isPdf: blob.type === 'application/pdf' });
        },
        error: () => this.state.set({ status: 'error' }),
      });

    inject(DestroyRef).onDestroy(() => {
      subscription.unsubscribe();
      const current = this.state();
      if (current.status === 'ready') {
        URL.revokeObjectURL(current.url);
      }
    });
  }
}
