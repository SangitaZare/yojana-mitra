import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, finalize, firstValueFrom, map, Observable, of, shareReplay, switchMap, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AccessTokenResponse, CurrentUser } from './auth.models';
import { IdleLogoutService } from './idle-logout.service';

export type SignOutReason = 'idle' | 'expired';

const SHARED_DEVICE_KEY = 'ym.sharedDevice';

/**
 * Holds the signed-in user. The access token lives only in memory (a signal), never in
 * localStorage, so a script injected into the page cannot steal it from storage. After a page
 * reload, restoreSession() gets a new access token using the httpOnly refresh-token cookie.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly idle = inject(IdleLogoutService);
  private readonly api = `${environment.apiUrl}/api/auth`;

  private readonly token = signal<string | null>(null);
  private readonly currentUser = signal<CurrentUser | null>(null);
  private refreshInFlight$: Observable<string> | null = null;

  readonly user = this.currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this.currentUser() !== null);
  readonly menu = computed(() => this.currentUser()?.menu ?? []);
  private readonly permissionSet = computed(() => new Set(this.currentUser()?.permissions ?? []));

  accessToken(): string | null {
    return this.token();
  }

  hasPermission(code: string): boolean {
    return this.permissionSet().has(code);
  }

  hasAnyPermission(codes: readonly string[]): boolean {
    return codes.some((code) => this.permissionSet().has(code));
  }

  login(mobile: string, password: string, sharedDevice: boolean): Observable<CurrentUser> {
    return this.http.post<AccessTokenResponse>(`${this.api}/login`, { mobile, password }).pipe(
      tap((response) => this.token.set(response.accessToken)),
      switchMap(() => this.loadCurrentUser()),
      tap(() => this.setSharedDevice(sharedDevice)),
    );
  }

  /**
   * Gets a new access token using the refresh cookie. If several requests need a refresh at the
   * same moment, they all share ONE call: the cookie is rotated, so a second call would fail.
   */
  refresh(): Observable<string> {
    this.refreshInFlight$ ??= this.http.post<AccessTokenResponse>(`${this.api}/refresh`, {}).pipe(
      map((response) => response.accessToken),
      tap((accessToken) => this.token.set(accessToken)),
      finalize(() => (this.refreshInFlight$ = null)),
      shareReplay({ bufferSize: 1, refCount: false }),
    );
    return this.refreshInFlight$;
  }

  /** Runs once at app start: signs the user back in silently if the refresh cookie is still valid. */
  restoreSession(): Promise<void> {
    return firstValueFrom(
      this.refresh().pipe(
        switchMap(() => this.loadCurrentUser()),
        tap(() => {
          if (sessionStorage.getItem(SHARED_DEVICE_KEY) === 'true') {
            this.idle.start(() => this.logout('idle'));
          }
        }),
        map(() => undefined),
        catchError(() => {
          this.clear();
          return of(undefined);
        }),
      ),
    );
  }

  logout(reason?: SignOutReason): void {
    this.http
      .post<void>(`${this.api}/logout`, {})
      .pipe(catchError(() => of(undefined)))
      .subscribe();
    this.clear();
    void this.router.navigate(['/login'], { queryParams: reason ? { reason } : {} });
  }

  /** Called by the interceptor when the session cannot be refreshed any more. */
  handleSessionExpired(): void {
    if (!this.isAuthenticated()) {
      return;
    }
    const returnUrl = this.router.url;
    this.clear();
    void this.router.navigate(['/login'], { queryParams: { reason: 'expired', returnUrl } });
  }

  private loadCurrentUser(): Observable<CurrentUser> {
    return this.http.get<CurrentUser>(`${this.api}/me`).pipe(tap((user) => this.currentUser.set(user)));
  }

  private setSharedDevice(sharedDevice: boolean): void {
    if (sharedDevice) {
      sessionStorage.setItem(SHARED_DEVICE_KEY, 'true');
      this.idle.start(() => this.logout('idle'));
    } else {
      sessionStorage.removeItem(SHARED_DEVICE_KEY);
    }
  }

  private clear(): void {
    this.idle.stop();
    sessionStorage.removeItem(SHARED_DEVICE_KEY);
    this.token.set(null);
    this.currentUser.set(null);
  }
}
