import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { LANGUAGES, LanguageService } from '../../../core/i18n/language.service';

/** EN | मराठी | हिंदी switch, as in the prototype. */
@Component({
  selector: 'app-language-toggle',
  imports: [TranslatePipe],
  template: `
    <div class="toggle" role="group" [attr.aria-label]="'language.label' | translate">
      @for (option of languages; track option.code) {
        <button
          type="button"
          [class.active]="language.language() === option.code"
          [attr.aria-pressed]="language.language() === option.code"
          [attr.lang]="option.code"
          (click)="language.use(option.code)"
        >
          {{ option.label }}
        </button>
      }
    </div>
  `,
  styleUrl: './language-toggle.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LanguageToggle {
  protected readonly language = inject(LanguageService);
  protected readonly languages = LANGUAGES;
}
