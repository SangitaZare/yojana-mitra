import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/**
 * "YYYY-MM-DD" from <input type="date">: not in the future and not more than 120 years ago.
 * Same rules as the API's validator. Empty values are left to Validators.required.
 */
export function dateOfBirthValidator(today: () => Date = () => new Date()): ValidatorFn {
  return (control: AbstractControl<string | null>): ValidationErrors | null => {
    const value = control.value;
    if (!value) {
      return null;
    }
    const now = today();
    const todayText = toIsoDate(now);
    const oldestText = toIsoDate(new Date(now.getFullYear() - 120, now.getMonth(), now.getDate()));

    // ISO dates compare correctly as text.
    if (value > todayText) {
      return { dateOfBirthFuture: true };
    }
    if (value <= oldestText) {
      return { dateOfBirthTooOld: true };
    }
    return null;
  };
}

function toIsoDate(date: Date): string {
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${date.getFullYear()}-${month}-${day}`;
}
