import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, provideRouter, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { authGuard, guestGuard, permissionGuard } from './auth.guards';
import { AuthService } from './auth.service';

describe('auth guards', () => {
  let signedIn: boolean;
  let permissions: string[];

  beforeEach(() => {
    signedIn = false;
    permissions = [];
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        {
          provide: AuthService,
          useValue: {
            isAuthenticated: () => signedIn,
            hasAnyPermission: (codes: string[]) => codes.some((c) => permissions.includes(c)),
          },
        },
      ],
    });
  });

  const run = (guard: typeof authGuard, data: Record<string, unknown> = {}, url = '/app/villagers') =>
    TestBed.runInInjectionContext(() =>
      guard({ data } as unknown as ActivatedRouteSnapshot, { url } as RouterStateSnapshot),
    );

  const asUrl = (result: unknown) => TestBed.inject(Router).serializeUrl(result as UrlTree);

  it('authGuard sends signed-out users to /login and remembers where they wanted to go', () => {
    expect(asUrl(run(authGuard))).toBe('/login?returnUrl=%2Fapp%2Fvillagers');
  });

  it('authGuard lets signed-in users through', () => {
    signedIn = true;
    expect(run(authGuard)).toBe(true);
  });

  it('guestGuard sends signed-in users from /login to the dashboard', () => {
    signedIn = true;
    expect(asUrl(run(guestGuard))).toBe('/app/dashboard');
  });

  it('permissionGuard allows the page when the user has one of the permissions', () => {
    permissions = ['Reports.ViewOwn'];
    expect(run(permissionGuard, { permissions: ['Reports.ViewOwn', 'Reports.ViewAll'] })).toBe(true);
  });

  it('permissionGuard shows the no-access page otherwise', () => {
    permissions = ['Villagers.View'];
    expect(asUrl(run(permissionGuard, { permissions: ['Users.Manage'] }))).toBe('/app/forbidden');
  });
});
