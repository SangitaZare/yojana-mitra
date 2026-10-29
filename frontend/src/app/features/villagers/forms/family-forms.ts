import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { aadhaarLast4Validator } from '../../../shared/validators/aadhaar-last4.validator';
import { dateOfBirthValidator } from '../../../shared/validators/date-of-birth.validator';
import { mobileValidator } from '../../../shared/validators/mobile.validator';
import {
  CookingFuel,
  Gender,
  HouseholdDetail,
  HouseholdDetailsInput,
  HouseType,
  MaritalStatus,
  Person,
  PersonDetailsInput,
  RationCardType,
} from '../villagers.models';

/** Typed reactive form for one person. Used for the head, new members and edits. */
export function createPersonForm(fb: NonNullableFormBuilder) {
  return fb.group({
    fullNameEn: ['', [Validators.required, Validators.maxLength(150)]],
    fullNameMr: ['', Validators.maxLength(150)],
    gender: fb.control<Gender>('Female'),
    dateOfBirth: ['', [Validators.required, dateOfBirthValidator()]],
    maritalStatus: fb.control<MaritalStatus>('Married'),
    occupation: ['', Validators.maxLength(100)],
    aadhaarLast4: ['', aadhaarLast4Validator],
    mobile: ['', mobileValidator],
    isStudent: false,
  });
}

export type PersonForm = ReturnType<typeof createPersonForm>;

/** Fills the form for editing. The mobile stays empty: we only know its last 4 digits. */
export function patchPersonForm(form: PersonForm, person: Person): void {
  form.patchValue({
    fullNameEn: person.fullNameEn,
    fullNameMr: person.fullNameMr ?? '',
    gender: person.gender,
    dateOfBirth: person.dateOfBirth,
    maritalStatus: person.maritalStatus,
    occupation: person.occupation ?? '',
    aadhaarLast4: person.aadhaarLast4 ?? '',
    mobile: '',
    isStudent: person.isStudent,
  });
}

export function toPersonInput(form: PersonForm): PersonDetailsInput {
  const v = form.getRawValue();
  const orNull = (text: string) => (text.trim() ? text.trim() : null);
  return {
    fullNameEn: v.fullNameEn.trim(),
    fullNameMr: orNull(v.fullNameMr),
    gender: v.gender,
    dateOfBirth: v.dateOfBirth,
    maritalStatus: v.maritalStatus,
    occupation: orNull(v.occupation),
    aadhaarLast4: orNull(v.aadhaarLast4),
    mobile: orNull(v.mobile),
    isStudent: v.isStudent,
  };
}

/** Typed reactive form for the family's own details. */
export function createHouseholdForm(fb: NonNullableFormBuilder) {
  return fb.group({
    villageId: fb.control<number | null>(null, Validators.required),
    rationCardType: fb.control<RationCardType>('Yellow'),
    houseType: fb.control<HouseType>('Kutcha'),
    cookingFuel: fb.control<CookingFuel>('Firewood'),
    hasLpgConnection: false,
    annualIncomeRupees: fb.control<number | null>(null, [Validators.min(0), Validators.max(100_000_000)]),
  });
}

export type HouseholdForm = ReturnType<typeof createHouseholdForm>;

export function patchHouseholdForm(form: HouseholdForm, household: HouseholdDetail): void {
  form.patchValue({
    villageId: household.village.id,
    rationCardType: household.rationCardType,
    houseType: household.houseType,
    cookingFuel: household.cookingFuel,
    hasLpgConnection: household.hasLpgConnection,
    annualIncomeRupees: household.annualIncomeRupees,
  });
}

export function toHouseholdInput(form: HouseholdForm): HouseholdDetailsInput {
  const v = form.getRawValue();
  return {
    villageId: v.villageId!,
    rationCardType: v.rationCardType,
    houseType: v.houseType,
    cookingFuel: v.cookingFuel,
    hasLpgConnection: v.hasLpgConnection,
    annualIncomeRupees: v.annualIncomeRupees,
  };
}
