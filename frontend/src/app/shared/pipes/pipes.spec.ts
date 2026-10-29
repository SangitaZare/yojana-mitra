import { ageOn, AgePipe } from './age.pipe';
import { MaskAadhaarPipe } from './mask-aadhaar.pipe';
import { MaskMobilePipe } from './mask-mobile.pipe';

describe('MaskAadhaarPipe', () => {
  const pipe = new MaskAadhaarPipe();

  it('shows only the last 4 digits', () => expect(pipe.transform('4821')).toBe('XXXX XXXX 4821'));
  it('shows a dash when unknown', () => expect(pipe.transform(null)).toBe('—'));
});

describe('MaskMobilePipe', () => {
  const pipe = new MaskMobilePipe();

  it('masks like the prototype', () => expect(pipe.transform('3410')).toBe('+91 ••••• •3410'));
  it('shows a dash when unknown', () => expect(pipe.transform(undefined)).toBe('—'));
});

describe('age', () => {
  const today = new Date(2026, 9, 29); // 29 Oct 2026 (months start at 0)

  it('Laxmibai, born 15 Mar 1964, is 62', () => expect(ageOn('1964-03-15', today)).toBe(62));
  it('birthday tomorrow: not yet a year older', () => expect(ageOn('2000-10-30', today)).toBe(25));
  it('birthday today: a year older', () => expect(ageOn('2000-10-29', today)).toBe(26));
  it('pipe returns null without a date', () => expect(new AgePipe().transform(null)).toBeNull());
});
