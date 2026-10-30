/** Same limits as the API (FileSignatures.cs). The API checks again from the file's content. */
export const MAX_FILE_BYTES = 5 * 1024 * 1024;
export const ACCEPTED_FILE_TYPES = '.pdf,.jpg,.jpeg,.png,application/pdf,image/jpeg,image/png';

const ALLOWED_TYPES = ['application/pdf', 'image/jpeg', 'image/png'];

export type FileProblem = 'type' | 'size' | 'empty';

/**
 * A quick check in the browser, so the Sahayak does not wait for a slow upload on a village
 * connection only to be told the file is wrong. It is not a security check: the server decides.
 */
export function checkFile(file: File): FileProblem | null {
  if (file.size === 0) {
    return 'empty';
  }
  if (file.size > MAX_FILE_BYTES) {
    return 'size';
  }
  return ALLOWED_TYPES.includes(file.type) ? null : 'type';
}

/** "1.2 MB", "340 KB" */
export function formatFileSize(bytes: number): string {
  return bytes >= 1024 * 1024 ? `${(bytes / (1024 * 1024)).toFixed(1)} MB` : `${Math.max(1, Math.round(bytes / 1024))} KB`;
}
