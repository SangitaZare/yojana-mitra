/** Shapes returned by the API's /api/auth endpoints. */

export interface AccessTokenResponse {
  accessToken: string;
  expiresAtUtc: string;
}

export type AppLanguage = 'En' | 'Mr' | 'Hi';

export interface MenuItem {
  /** Translated with "menu.<key>", e.g. menu.villagers. */
  key: string;
  route: string;
}

export interface Village {
  id: number;
  nameEn: string;
  nameMr: string;
}

export interface CurrentUser {
  id: number;
  fullName: string;
  preferredLanguage: AppLanguage;
  roles: string[];
  villages: Village[];
  permissions: string[];
  menu: MenuItem[];
}

/** RFC 9457 ProblemDetails, as sent by the API for every error. */
export interface ProblemDetails {
  status?: number;
  title?: string;
  detail?: string;
  lockedUntilUtc?: string;
  errors?: Record<string, string[]>;
}
