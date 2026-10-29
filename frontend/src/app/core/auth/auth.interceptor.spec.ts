import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { authInterceptor } from './auth.interceptor';
import { AuthService } from './auth.service';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpTesting: HttpTestingController;
  let auth: {
    accessToken: ReturnType<typeof vi.fn>;
    refresh: ReturnType<typeof vi.fn>;
    handleSessionExpired: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    auth = {
      accessToken: vi.fn(() => 'old-token'),
      refresh: vi.fn(() => of('new-token')),
      handleSessionExpired: vi.fn(),
    };
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: auth },
      ],
    });
    http = TestBed.inject(HttpClient);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('adds the bearer token to API calls', () => {
    http.get('/api/permissions').subscribe();

    const request = httpTesting.expectOne('/api/permissions');
    expect(request.request.headers.get('Authorization')).toBe('Bearer old-token');
    request.flush([]);
  });

  it('does not add the token to login, refresh or logout (they use the cookie)', () => {
    http.post('/api/auth/login', {}).subscribe();

    const request = httpTesting.expectOne('/api/auth/login');
    expect(request.request.headers.has('Authorization')).toBe(false);
    request.flush({});
  });

  it('does not touch non-API requests, such as translation files', () => {
    http.get('/i18n/mr.json').subscribe();

    const request = httpTesting.expectOne('/i18n/mr.json');
    expect(request.request.headers.has('Authorization')).toBe(false);
    request.flush({});
  });

  it('on 401 refreshes once and repeats the request with the new token', () => {
    let result: unknown;
    http.get('/api/auth/me').subscribe((body) => (result = body));

    httpTesting.expectOne('/api/auth/me').flush(null, { status: 401, statusText: 'Unauthorized' });

    const retry = httpTesting.expectOne('/api/auth/me');
    expect(retry.request.headers.get('Authorization')).toBe('Bearer new-token');
    retry.flush({ id: 1 });

    expect(auth.refresh).toHaveBeenCalledTimes(1);
    expect(result).toEqual({ id: 1 });
  });

  it('when the refresh fails too, ends the session and passes the error on', () => {
    auth.refresh.mockReturnValue(throwError(() => new Error('refresh failed')));
    let failed = false;
    http.get('/api/auth/me').subscribe({ error: () => (failed = true) });

    httpTesting.expectOne('/api/auth/me').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(auth.handleSessionExpired).toHaveBeenCalled();
    expect(failed).toBe(true);
  });

  it('passes 403 through without refreshing (signed in, but not allowed)', () => {
    let status = 0;
    http.get('/api/permissions').subscribe({ error: (e) => (status = e.status) });

    httpTesting.expectOne('/api/permissions').flush(null, { status: 403, statusText: 'Forbidden' });

    expect(status).toBe(403);
    expect(auth.refresh).not.toHaveBeenCalled();
  });
});
