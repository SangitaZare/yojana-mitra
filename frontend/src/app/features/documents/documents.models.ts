/** Shapes of the /api/documents, /api/document-types and upload endpoints. Enums travel as text. */

export type DocumentStatus = 'Uploaded' | 'Verified' | 'Rejected';

export interface DocumentType {
  id: number;
  code: string;
  nameEn: string;
  nameMr: string;
  nameHi: string;
  howToGetEn: string;
  howToGetMr: string;
  howToGetHi: string;
  helpUrl: string | null;
}

export interface PersonDocument {
  id: number;
  personId: number;
  documentTypeId: number;
  contentType: string;
  sizeBytes: number;
  status: DocumentStatus;
  rejectionReason: string | null;
  uploadedByName: string;
  createdAtUtc: string;
  verifiedByName: string | null;
  verifiedAtUtc: string | null;
}

export interface VerificationQueueItem {
  id: number;
  documentTypeId: number;
  contentType: string;
  sizeBytes: number;
  personId: number;
  personNameEn: string;
  personNameMr: string | null;
  householdId: number;
  yojanaPatraNo: string;
  villageNameEn: string;
  villageNameMr: string;
  uploadedByName: string;
  /** The reviewer's own upload: someone else must verify it. */
  uploadedByMe: boolean;
  createdAtUtc: string;
}

export interface VerificationQueueQuery {
  villageId: number | null;
  page: number;
  pageSize: number;
}
