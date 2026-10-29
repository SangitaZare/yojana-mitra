import { DOCUMENT } from '@angular/common';
import { inject, Injectable, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';
import { AppLanguage } from '../auth/auth.models';

export type LanguageCode = 'en' | 'mr' | 'hi';

export interface LanguageOption {
  code: LanguageCode;
  /** Always shown in its own script, so everyone can find their language. */
  label: string;
}

export const LANGUAGES: readonly LanguageOption[] = [
  { code: 'en', label: 'EN' },
  { code: 'mr', label: 'मराठी' },
  { code: 'hi', label: 'हिंदी' },
];

const STORAGE_KEY = 'ym.lang';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly translate = inject(TranslateService);
  private readonly document = inject(DOCUMENT);
  private readonly current = signal<LanguageCode>('mr');

  readonly language = this.current.asReadonly();

  /** App start: the language chosen last time on this device, otherwise Marathi (Marathi first). */
  init(): Promise<void> {
    return this.use(this.readStored() ?? 'mr');
  }

  async use(code: LanguageCode): Promise<void> {
    await firstValueFrom(this.translate.use(code));
    this.current.set(code);
    this.document.documentElement.lang = code;
    try {
      localStorage.setItem(STORAGE_KEY, code);
    } catch {
      // Storage can be blocked (private mode); the choice then lasts until reload.
    }
  }

  /** After sign-in: use the user's preferred language unless this device already has a choice. */
  applyUserPreference(preferred: AppLanguage): Promise<void> {
    return this.readStored() ? Promise.resolve() : this.use(preferred.toLowerCase() as LanguageCode);
  }

  private readStored(): LanguageCode | null {
    try {
      const stored = localStorage.getItem(STORAGE_KEY);
      return LANGUAGES.some((l) => l.code === stored) ? (stored as LanguageCode) : null;
    } catch {
      return null;
    }
  }
}
