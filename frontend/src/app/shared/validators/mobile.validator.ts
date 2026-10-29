import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

const INDIAN_MOBILE = /^[6-9]\d{9}$/;

/** 10-digit Indian mobile number (starts with 6–9). Empty values are left to Validators.required. */
export const mobileValidator: ValidatorFn = (control: AbstractControl<string | null>): ValidationErrors | null => {
  const value = control.value?.trim();
  if (!value) {
    return null;
  }
  return INDIAN_MOBILE.test(value) ? null : { mobile: true };
};
