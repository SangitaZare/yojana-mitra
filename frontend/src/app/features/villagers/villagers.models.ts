/** Shapes of the /api/households, /api/people and /api/villages endpoints. Enums travel as text. */

export type Gender = 'Female' | 'Male' | 'Other';
export type MaritalStatus = 'Unmarried' | 'Married' | 'Widowed' | 'Divorced' | 'Separated';
export type RelationToHead =
  | 'Self' | 'Spouse' | 'Son' | 'Daughter' | 'DaughterInLaw' | 'SonInLaw'
  | 'Grandson' | 'Granddaughter' | 'Father' | 'Mother' | 'Brother' | 'Sister' | 'Other';
export type RationCardType = 'None' | 'Orange' | 'Yellow' | 'Antyodaya' | 'White';
export type HouseType = 'Kutcha' | 'Pucca';
export type CookingFuel = 'Lpg' | 'Firewood' | 'Kerosene' | 'DungCake' | 'Biogas' | 'Electric' | 'Other';
export type ConsentMethod = 'Verbal' | 'Signed' | 'Thumb';

export const GENDERS: readonly Gender[] = ['Female', 'Male', 'Other'];
export const MARITAL_STATUSES: readonly MaritalStatus[] = ['Unmarried', 'Married', 'Widowed', 'Divorced', 'Separated'];
export const MEMBER_RELATIONS: readonly RelationToHead[] = [
  'Spouse', 'Son', 'Daughter', 'DaughterInLaw', 'SonInLaw', 'Grandson', 'Granddaughter',
  'Father', 'Mother', 'Brother', 'Sister', 'Other',
];
export const RATION_CARD_TYPES: readonly RationCardType[] = ['None', 'Orange', 'Yellow', 'Antyodaya', 'White'];
export const HOUSE_TYPES: readonly HouseType[] = ['Kutcha', 'Pucca'];
export const COOKING_FUELS: readonly CookingFuel[] = ['Lpg', 'Firewood', 'Kerosene', 'DungCake', 'Biogas', 'Electric', 'Other'];
export const CONSENT_METHODS: readonly ConsentMethod[] = ['Verbal', 'Signed', 'Thumb'];

export interface Village {
  id: number;
  nameEn: string;
  nameMr: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface HouseholdListItem {
  id: number;
  yojanaPatraNo: string;
  headNameEn: string;
  headNameMr: string | null;
  villageId: number;
  villageNameEn: string;
  villageNameMr: string;
  memberCount: number;
  createdAtUtc: string;
}

export interface Consent {
  givenAtUtc: string;
  method: ConsentMethod;
}

export interface Person {
  id: number;
  isHead: boolean;
  fullNameEn: string;
  fullNameMr: string | null;
  gender: Gender;
  /** "YYYY-MM-DD" */
  dateOfBirth: string;
  relationToHead: RelationToHead;
  maritalStatus: MaritalStatus;
  occupation: string | null;
  aadhaarLast4: string | null;
  /** The API never sends the full mobile number. */
  mobileLast4: string | null;
  isStudent: boolean;
  latestConsent: Consent | null;
}

export interface HouseholdDetail {
  id: number;
  yojanaPatraNo: string;
  village: Village;
  rationCardType: RationCardType;
  houseType: HouseType;
  cookingFuel: CookingFuel;
  hasLpgConnection: boolean;
  annualIncomeRupees: number | null;
  createdAtUtc: string;
  members: Person[];
}

export interface HouseholdDetailsInput {
  villageId: number;
  rationCardType: RationCardType;
  houseType: HouseType;
  cookingFuel: CookingFuel;
  hasLpgConnection: boolean;
  annualIncomeRupees: number | null;
}

export interface PersonDetailsInput {
  fullNameEn: string;
  fullNameMr: string | null;
  gender: Gender;
  dateOfBirth: string;
  maritalStatus: MaritalStatus;
  occupation: string | null;
  aadhaarLast4: string | null;
  /** When editing: null keeps the current number. */
  mobile: string | null;
  isStudent: boolean;
}

export interface ConsentInput {
  given: boolean;
  method: ConsentMethod;
}

export interface RegisterHouseholdRequest {
  household: HouseholdDetailsInput;
  head: PersonDetailsInput;
  consent: ConsentInput;
}

export interface RegisteredHousehold {
  id: number;
  yojanaPatraNo: string;
}

export interface HouseholdQuery {
  villageId: number | null;
  search: string;
  page: number;
  pageSize: number;
}
