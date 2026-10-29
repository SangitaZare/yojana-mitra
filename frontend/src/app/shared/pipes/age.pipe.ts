import { Pipe, PipeTransform } from '@angular/core';

/** Age in full years from a "YYYY-MM-DD" date of birth. */
export function ageOn(dateOfBirth: string, today: Date = new Date()): number {
  const [year, month, day] = dateOfBirth.split('-').map(Number);
  let age = today.getFullYear() - year;
  const birthdayPassed = today.getMonth() + 1 > month || (today.getMonth() + 1 === month && today.getDate() >= day);
  if (!birthdayPassed) {
    age--;
  }
  return age;
}

@Pipe({ name: 'age' })
export class AgePipe implements PipeTransform {
  transform(dateOfBirth: string | null | undefined): number | null {
    return dateOfBirth ? ageOn(dateOfBirth) : null;
  }
}
