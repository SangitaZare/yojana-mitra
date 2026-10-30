import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, shareReplay } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResult } from '../villagers/villagers.models';
import { DocumentType, PersonDocument, VerificationQueueItem, VerificationQueueQuery } from './documents.models';

/** Upload, view, review and delete documents. The auth interceptor adds the token. */
@Injectable({ providedIn: 'root' })
export class DocumentsService {
  private readonly http = inject(HttpClient);
  private readonly api = `${environment.apiUrl}/api`;

  /** The 5 document types rarely change: fetched once, then shared by every page. */
  private readonly types$ = this.http.get<DocumentType[]>(`${this.api}/document-types`).pipe(shareReplay(1));

  getTypes(): Observable<DocumentType[]> {
    return this.types$;
  }

  getHouseholdDocuments(householdId: number): Observable<PersonDocument[]> {
    return this.http.get<PersonDocument[]>(`${this.api}/households/${householdId}/documents`);
  }

  /** multipart/form-data: the browser sets the Content-Type header with the boundary itself. */
  upload(personId: number, documentTypeId: number, file: File): Observable<number> {
    const form = new FormData();
    form.append('documentTypeId', String(documentTypeId));
    form.append('file', file, file.name);
    return this.http.post<number>(`${this.api}/people/${personId}/documents`, form);
  }

  /** The file as a Blob: it needs the access token, so a plain <a href> would not work. */
  getFile(documentId: number): Observable<Blob> {
    return this.http.get(`${this.api}/documents/${documentId}/file`, { responseType: 'blob' });
  }

  delete(documentId: number): Observable<void> {
    return this.http.delete<void>(`${this.api}/documents/${documentId}`);
  }

  getQueue(query: VerificationQueueQuery): Observable<PagedResult<VerificationQueueItem>> {
    let params = new HttpParams().set('page', query.page).set('pageSize', query.pageSize);
    if (query.villageId) {
      params = params.set('villageId', query.villageId);
    }
    return this.http.get<PagedResult<VerificationQueueItem>>(`${this.api}/documents/queue`, { params });
  }

  verify(documentId: number): Observable<void> {
    return this.http.post<void>(`${this.api}/documents/${documentId}/verify`, {});
  }

  reject(documentId: number, reason: string): Observable<void> {
    return this.http.post<void>(`${this.api}/documents/${documentId}/reject`, { reason });
  }
}
