import { FormControl } from '@angular/forms';
import { mobileValidator } from './mobile.validator';

describe('mobileValidator', () => {
  const check = (value: string) => mobileValidator(new FormControl(value));

  it.each(['9000000003', '6123456789', ' 9876543210 '])('accepts %s', (value) => {
    expect(check(value)).toBeNull();
  });

  it.each(['5123456789', '900000000', '90000000031', '+919000000003', '90000abcde'])('rejects %s', (value) => {
    expect(check(value)).toEqual({ mobile: true });
  });

  it('leaves empty values to Validators.required', () => {
    expect(check('')).toBeNull();
  });
});
