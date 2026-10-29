import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { CurrentUser } from './auth.models';
import { AuthService } from './auth.service';

const sunita: CurrentUser = {
  id: 3,
  fullName: 'Sunita Pawar',
  preferredLanguage: 'Mr',
  roles: ['Sahayak'],
  villages: [{ id: 1, nameEn: 'Shivapur', nameMr: 'शिवापूर' }],
  permissions: ['Villagers.View', 'Eligibility.Run'],
  menu: [{ key: 'dashboard', route: '/app/dashboard' }],
};

describe('AuthService', () => {
  let service: AuthService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    service = TestBed.inject(AuthService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  function signIn(): void {
    service.login('9000000003', 'secret', false).subscribe();
    httpTesting.expectOne('/api/auth/login').flush({ accessToken: 'token-1', expiresAtUtc: '2030-01-01T00:00:00Z' });
    httpTesting.expectOne('/api/auth/me').flush(sunita);
  }

  it('login stores the token in memory and loads the user, permissions and menu', () => {
    signIn();

    expect(service.accessToken()).toBe('token-1');
    expect(service.isAuthenticated()).toBe(true);
    expect(service.hasPermission('Villagers.View')).toBe(true);
    expect(service.hasPermission('Users.Manage')).toBe(false);
    expect(service.menu()).toEqual(sunita.menu);
  });

  it('never puts the access token in localStorage or sessionStorage', () => {
    signIn();

    const stored = JSON.stringify({ ...localStorage }) + JSON.stringify({ ...sessionStorage });
    expect(stored).not.toContain('token-1');
  });

  it('shares one refresh call between requests that need it at the same moment', () => {
    const results: string[] = [];
    service.refresh().subscribe((t) => results.push(t));
    service.refresh().subscribe((t) => results.push(t));

    httpTesting.expectOne('/api/auth/refresh').flush({ accessToken: 'token-2', expiresAtUtc: '2030-01-01T00:00:00Z' });

    expect(results).toEqual(['token-2', 'token-2']);
  });

  it('restoreSession signs in silently when the refresh cookie is valid', async () => {
    const restored = service.restoreSession();
    httpTesting.expectOne('/api/auth/refresh').flush({ accessToken: 'token-3', expiresAtUtc: '2030-01-01T00:00:00Z' });
    httpTesting.expectOne('/api/auth/me').flush(sunita);
    await restored;

    expect(service.isAuthenticated()).toBe(true);
  });

  it('restoreSession stays signed out when there is no valid cookie', async () => {
    const restored = service.restoreSession();
    httpTesting.expectOne('/api/auth/refresh').flush(null, { status: 401, statusText: 'Unauthorized' });
    await restored;

    expect(service.isAuthenticated()).toBe(false);
  });

  it('logout clears everything, tells the API and goes to the login page', () => {
    signIn();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    service.logout('idle');
    httpTesting.expectOne('/api/auth/logout').flush(null, { status: 204, statusText: 'No Content' });

    expect(service.accessToken()).toBeNull();
    expect(service.isAuthenticated()).toBe(false);
    expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: { reason: 'idle' } });
  });
});
