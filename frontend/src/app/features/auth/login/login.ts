import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { finalize } from 'rxjs';
import { ProblemDetails } from '../../../core/auth/auth.models';
import { AuthService } from '../../../core/auth/auth.service';
import { LanguageService } from '../../../core/i18n/language.service';
import { LanguageToggle } from '../../../shared/components/language-toggle/language-toggle';
import { mobileValidator } from '../../../shared/validators/mobile.validator';

interface LoginError {
  key: string;
  params?: Record<string, string>;
}

@Component({
  selector: 'app-login',
  imports: [
    ReactiveFormsModule,
    TranslatePipe,
    MatButtonModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressSpinnerModule,
    LanguageToggle,
  ],
  templateUrl: './login.html',
  styleUrl: './login.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoginPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly language = inject(LanguageService);

  protected readonly form = inject(NonNullableFormBuilder).group({
    mobile: ['', [Validators.required, mobileValidator]],
    password: ['', Validators.required],
    sharedDevice: false,
  });

  protected readonly submitting = signal(false);
  protected readonly passwordHidden = signal(true);
  protected readonly error = signal<LoginError | null>(null);

  private readonly queryParams = toSignal(this.route.queryParamMap);
  /** Why the user is here: signed out after idle time, or the session ended. */
  protected readonly notice = computed(() => {
    switch (this.queryParams()?.get('reason')) {
      case 'idle':
        return 'login.signedOutIdle';
      case 'expired':
        return 'login.sessionExpired';
      default:
        return null;
    }
  });

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { mobile, password, sharedDevice } = this.form.getRawValue();
    this.submitting.set(true);
    this.error.set(null);

    this.auth
      .login(mobile.trim(), password, sharedDevice)
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: (user) => {
          void this.language.applyUserPreference(user.preferredLanguage);
          void this.router.navigateByUrl(this.safeReturnUrl());
        },
        error: (error: unknown) => {
          this.form.controls.password.reset();
          this.error.set(this.toLoginError(error));
        },
      });
  }

  /** Only return to pages inside the app, never to another site (open-redirect protection). */
  private safeReturnUrl(): string {
    const returnUrl = this.queryParams()?.get('returnUrl');
    return returnUrl?.startsWith('/app/') ? returnUrl : '/app/dashboard';
  }

  private toLoginError(error: unknown): LoginError {
    if (!(error instanceof HttpErrorResponse)) {
      return { key: 'login.errors.unknown' };
    }
    const problem = error.error as ProblemDetails | null;
    switch (error.status) {
      case 0:
        return { key: 'login.errors.network' };
      case 400:
      case 401:
        return problem?.lockedUntilUtc
          ? { key: 'login.errors.locked', params: { time: this.formatTime(problem.lockedUntilUtc) } }
          : { key: 'login.errors.invalidCredentials' };
      case 429:
        return { key: 'login.errors.tooManyRequests' };
      default:
        return { key: 'login.errors.unknown' };
    }
  }

  private formatTime(utc: string): string {
    const locale = { en: 'en-IN', mr: 'mr-IN', hi: 'hi-IN' }[this.language.language()];
    return new Intl.DateTimeFormat(locale, { hour: 'numeric', minute: '2-digit' }).format(new Date(utc));
  }
}
