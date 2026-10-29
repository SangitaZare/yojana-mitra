import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/** Privacy rule: exactly the last 4 digits of Aadhaar, never the full number. Empty is allowed. */
export const aadhaarLast4Validator: ValidatorFn = (control: AbstractControl<string | null>): ValidationErrors | null => {
  const value = control.value?.trim();
  if (!value) {
    return null;
  }
  return /^\d{4}$/.test(value) ? null : { aadhaarLast4: true };
};
