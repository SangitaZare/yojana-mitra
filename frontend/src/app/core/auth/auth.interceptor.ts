import { HttpErrorResponse, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from './auth.service';

/** These endpoints work with the refresh cookie, not the access token. */
const COOKIE_ENDPOINTS = ['/api/auth/login', '/api/auth/refresh', '/api/auth/logout'];

const withToken = (request: HttpRequest<unknown>, token: string) =>
  request.clone({ setHeaders: { Authorization: `Bearer ${token}` } });

/**
 * 1. Adds "Authorization: Bearer <access token>" to our API calls.
 * 2. If the API answers 401 (token expired), refreshes the token ONCE and repeats the request.
 * 3. If the refresh fails too, the session is over: sign out and go to the login page.
 */
export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const isApiCall = request.url.includes('/api/');
  const isCookieEndpoint = COOKIE_ENDPOINTS.some((path) => request.url.includes(path));

  if (!isApiCall || isCookieEndpoint) {
    return next(request);
  }

  const token = auth.accessToken();
  return next(token ? withToken(request, token) : request).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse) || error.status !== 401 || !token) {
        return throwError(() => error);
      }

      return auth.refresh().pipe(
        switchMap((newToken) => next(withToken(request, newToken))),
        catchError((refreshError: unknown) => {
          auth.handleSessionExpired();
          return throwError(() => refreshError);
        }),
      );
    }),
  );
};
