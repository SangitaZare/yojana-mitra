import { expect, Page } from '@playwright/test';

/** Dev users from the seeder (fictional people). */
export const users = {
  kavita: '9000000001', // Admin, all villages
  anil: '9000000002', // Supervisor, all villages
  sunita: '9000000003', // Sahayak, Shivapur
  rahul: '9000000004', // Sahayak, Pimpalgaon
} as const;

function password(): string {
  const value = process.env['E2E_PASSWORD'];
  if (!value) {
    throw new Error('Set E2E_PASSWORD to the dev password (dotnet user-secrets list, DevSeed:Password).');
  }
  return value;
}

/** Signs in through the real login page, in English. */
export async function signIn(page: Page, mobile: string): Promise<void> {
  await page.addInitScript(() => localStorage.setItem('ym.lang', 'en'));
  await page.goto('/login');
  await page.getByLabel('Mobile number').fill(mobile);
  await page.getByLabel('Password', { exact: true }).fill(password());
  await page.getByRole('button', { name: 'Sign in' }).click();
  await expect(page).toHaveURL(/\/app\/dashboard/);
}

/** "YYYY-MM-DD" for <input type="date">, `days` from today. */
export function isoDate(days: number): string {
  const date = new Date();
  date.setDate(date.getDate() + days);
  return date.toISOString().slice(0, 10);
}

/** A pause so a person watching can see the result of a step (only when slowed down). */
export async function pause(page: Page): Promise<void> {
  const slowMo = Number(process.env['E2E_SLOWMO'] ?? 0);
  if (slowMo > 0) {
    await page.waitForTimeout(Math.max(1500, slowMo * 2));
  }
}
