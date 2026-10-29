import { FormControl } from '@angular/forms';
import { aadhaarLast4Validator } from './aadhaar-last4.validator';
import { dateOfBirthValidator } from './date-of-birth.validator';

describe('aadhaarLast4Validator', () => {
  const check = (value: string) => aadhaarLast4Validator(new FormControl(value));

  it('accepts exactly 4 digits', () => expect(check('4821')).toBeNull());
  it('accepts empty (Aadhaar is optional)', () => expect(check('')).toBeNull());
  it.each(['123456789012', '482', '48a1'])('rejects %s (never the full number)', (value) =>
    expect(check(value)).toEqual({ aadhaarLast4: true }),
  );
});

describe('dateOfBirthValidator', () => {
  const validator = dateOfBirthValidator(() => new Date(2026, 9, 29));
  const check = (value: string) => validator(new FormControl(value));

  it('accepts a normal date', () => expect(check('1964-03-15')).toBeNull());
  it('accepts today (newborn)', () => expect(check('2026-10-29')).toBeNull());
  it('rejects tomorrow', () => expect(check('2026-10-30')).toEqual({ dateOfBirthFuture: true }));
  it('rejects more than 120 years ago', () => expect(check('1906-10-29')).toEqual({ dateOfBirthTooOld: true }));
  it('leaves empty to Validators.required', () => expect(check('')).toBeNull());
});
