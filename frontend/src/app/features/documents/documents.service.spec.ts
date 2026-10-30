import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { DocumentsService } from './documents.service';
import { checkFile, formatFileSize, MAX_FILE_BYTES } from './file-rules';

describe('DocumentsService', () => {
  let service: DocumentsService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    service = TestBed.inject(DocumentsService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('uploads the file and type as multipart form data', () => {
    const file = new File(['%PDF-1.7'], 'aadhaar.pdf', { type: 'application/pdf' });

    service.upload(7, 1, file).subscribe();

    const request = httpTesting.expectOne('/api/people/7/documents');
    expect(request.request.method).toBe('POST');
    const body = request.request.body as FormData;
    expect(body.get('documentTypeId')).toBe('1');
    expect((body.get('file') as File).name).toBe('aadhaar.pdf');
    request.flush(42);
  });

  it('downloads files as a Blob', () => {
    service.getFile(42).subscribe();

    const request = httpTesting.expectOne('/api/documents/42/file');
    expect(request.request.responseType).toBe('blob');
    request.flush(new Blob(['%PDF']));
  });

  it('asks for the document types only once', () => {
    service.getTypes().subscribe();
    service.getTypes().subscribe();

    httpTesting.expectOne('/api/document-types').flush([]);
  });

  it('sends the rejection reason', () => {
    service.reject(42, 'Photo is blurred').subscribe();

    const request = httpTesting.expectOne('/api/documents/42/reject');
    expect(request.request.body).toEqual({ reason: 'Photo is blurred' });
    request.flush(null);
  });

  it('leaves out "all villages" in the queue query', () => {
    service.getQueue({ villageId: null, page: 1, pageSize: 20 }).subscribe();

    const request = httpTesting.expectOne((r) => r.url === '/api/documents/queue');
    expect(request.request.params.has('villageId')).toBe(false);
    request.flush({ items: [], page: 1, pageSize: 20, totalCount: 0 });
  });
});

describe('file rules', () => {
  const fileOf = (size: number, type: string) => {
    const file = new File([], 'x', { type });
    Object.defineProperty(file, 'size', { value: size });
    return file;
  };

  it('accepts PDF, JPG and PNG up to 5 MB', () => {
    expect(checkFile(fileOf(1000, 'application/pdf'))).toBeNull();
    expect(checkFile(fileOf(MAX_FILE_BYTES, 'image/jpeg'))).toBeNull();
    expect(checkFile(fileOf(1000, 'image/png'))).toBeNull();
  });

  it('refuses other types, big files and empty files', () => {
    expect(checkFile(fileOf(1000, 'application/x-msdownload'))).toBe('type');
    expect(checkFile(fileOf(MAX_FILE_BYTES + 1, 'image/jpeg'))).toBe('size');
    expect(checkFile(fileOf(0, 'image/jpeg'))).toBe('empty');
  });

  it('formats sizes for people', () => {
    expect(formatFileSize(340 * 1024)).toBe('340 KB');
    expect(formatFileSize(1.25 * 1024 * 1024)).toBe('1.3 MB');
  });
});
