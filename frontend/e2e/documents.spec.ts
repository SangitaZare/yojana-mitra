import { expect, Page, test } from '@playwright/test';
import { pause, signIn, users } from './helpers';

/**
 * Phase 4B as a story: Sunita registers a test family and uploads two documents (a renamed
 * program is refused); Anil (Supervisor) verifies one and rejects the other with a reason;
 * Sunita sees the result and deletes the rejected upload; Kavita (Admin) deletes the test family.
 */
test.describe.configure({ mode: 'serial' });

const runId = Date.now().toString().slice(-6);
const familyHead = `E2E Docs ${runId}`;
let familyUrl = '';

/** Anil and the later tests work on the family Sunita's test creates in the same run. */
const needsSunitasFamily = () =>
  test.skip(!familyUrl, 'Run the whole documents story: this test needs the family Sunita registers first.');

/** A real 1×1 PNG, so the viewer can show it. */
const png = Buffer.from(
  'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==',
  'base64',
);
const pdf = Buffer.from('%PDF-1.4\n1 0 obj << /Type /Catalog >> endobj\ntrailer << /Root 1 0 R >>\n%%EOF\n');

async function chooseOption(page: Page, label: string, option: string): Promise<void> {
  await page.getByRole('dialog').getByRole('combobox', { name: label }).click();
  await page.getByRole('option', { name: option }).click();
}

async function upload(page: Page, type: string, file: { name: string; mimeType: string; buffer: Buffer }): Promise<void> {
  await page.getByRole('button', { name: 'Upload document' }).click();
  await chooseOption(page, 'Document type', type);
  await page.getByRole('dialog').locator('input[type=file]').setInputFiles(file);
  await pause(page);
  await page.getByRole('dialog').getByRole('button', { name: 'Upload', exact: true }).click();
  await expect(page.getByText('Document uploaded. A supervisor will check it.')).toBeVisible();
}

test('Sunita: register a family and upload documents', async ({ page }) => {
  await signIn(page, users.sunita);
  await page.getByRole('link', { name: 'Villagers' }).click();
  await page.getByRole('link', { name: 'Register a family' }).click();
  await page.getByLabel('The family member agreed to share their details').check();
  await page.getByLabel('Full name (English)').fill(familyHead);
  await page.getByLabel('Date of birth').fill('1968-02-10');
  await page.getByRole('button', { name: 'Register family' }).click();
  await expect(page).toHaveURL(/\/app\/villagers\/\d+$/);
  familyUrl = new URL(page.url()).pathname;

  await page.getByRole('tab', { name: 'Documents' }).click();
  await expect(page.getByText(/No documents yet/)).toBeVisible();

  await test.step('A program renamed to .pdf is refused by the server', async () => {
    await page.getByRole('button', { name: 'Upload document' }).click();
    await chooseOption(page, 'Document type', 'Aadhaar card');
    await page.getByRole('dialog').locator('input[type=file]').setInputFiles({
      name: 'aadhaar.pdf',
      mimeType: 'application/pdf', // the browser believes the name; the server looks inside
      buffer: Buffer.from('MZ this is really a Windows program'),
    });
    await page.getByRole('dialog').getByRole('button', { name: 'Upload', exact: true }).click();
    await expect(page.getByRole('dialog').getByText('Only PDF, JPG or PNG files can be uploaded.')).toBeVisible();
    await pause(page);
    await page.getByRole('dialog').getByRole('button', { name: 'Cancel' }).click();
  });

  await test.step('Upload Aadhaar (photo) and bank passbook (PDF)', async () => {
    await upload(page, 'Aadhaar card', { name: 'aadhaar.png', mimeType: 'image/png', buffer: png });
    await upload(page, 'Bank passbook', { name: 'passbook.pdf', mimeType: 'application/pdf', buffer: pdf });
    await expect(page.getByText('Waiting for check')).toHaveCount(2);
    await pause(page);
  });

  await test.step('The photo opens in the viewer', async () => {
    await page.getByRole('button', { name: 'View Aadhaar card' }).click();
    await expect(page.getByRole('dialog').getByRole('img')).toBeVisible();
    await pause(page);
    await page.getByRole('dialog').getByRole('button', { name: 'Close' }).click();
  });

  await test.step('A Sahayak has no verification queue', async () => {
    await expect(page.getByRole('link', { name: 'Verification queue' })).toHaveCount(0);
  });
});

test('Anil (Supervisor): verify one document, reject the other', async ({ page }) => {
  needsSunitasFamily();
  await signIn(page, users.anil);
  await page.getByRole('link', { name: 'Verification queue' }).click();
  await expect(page.getByRole('heading', { name: 'Verification queue' })).toBeVisible();

  const aadhaarRow = page.getByRole('row').filter({ hasText: familyHead }).filter({ hasText: 'Aadhaar card' });
  const passbookRow = page.getByRole('row').filter({ hasText: familyHead }).filter({ hasText: 'Bank passbook' });

  await test.step('Verify the Aadhaar photo', async () => {
    await aadhaarRow.getByRole('button', { name: 'View' }).click();
    await expect(page.getByRole('dialog').getByRole('img')).toBeVisible();
    await pause(page);
    await page.getByRole('dialog').getByRole('button', { name: 'Close' }).click();
    await aadhaarRow.getByRole('button', { name: 'Verify' }).click();
    await expect(page.getByText('Document verified.')).toBeVisible();
    await expect(aadhaarRow).toHaveCount(0);
  });

  await test.step('Reject the passbook: a reason is required', async () => {
    await passbookRow.getByRole('button', { name: 'Reject' }).click();
    const dialog = page.getByRole('dialog');
    await dialog.getByRole('button', { name: 'Reject' }).click();
    await expect(dialog.getByText('Write a reason.')).toBeVisible();
    await dialog.getByLabel('Reason').fill('Account number is not readable');
    await pause(page);
    await dialog.getByRole('button', { name: 'Reject' }).click();
    await expect(page.getByText('Document rejected. The Sahayak will see the reason.')).toBeVisible();
    await expect(passbookRow).toHaveCount(0);
  });
});

test('Sunita: sees the review and deletes the rejected upload', async ({ page }) => {
  needsSunitasFamily();
  await signIn(page, users.sunita);
  await page.goto(familyUrl);
  await page.getByRole('tab', { name: 'Documents' }).click();

  await expect(page.getByText('Verified', { exact: true })).toBeVisible();
  await expect(page.getByText('Reason: Account number is not readable')).toBeVisible();
  // A verified document is evidence: there is no delete button for it.
  await expect(page.getByRole('button', { name: 'Delete Aadhaar card' })).toHaveCount(0);
  await pause(page);

  page.once('dialog', (dialog) => dialog.accept()); // the "Delete this document?" confirm box
  await page.getByRole('button', { name: 'Delete Bank passbook' }).click();
  await expect(page.getByText('Document deleted.')).toBeVisible();
  await expect(page.getByRole('row').filter({ hasText: 'Bank passbook' })).toHaveCount(0);
  await pause(page);
});

test('Kavita (Admin) deletes the test family', async ({ page }) => {
  needsSunitasFamily();
  await signIn(page, users.kavita);
  await page.goto(familyUrl);
  page.once('dialog', (dialog) => dialog.accept());
  await page.getByRole('button', { name: 'Delete family' }).click();
  await expect(page).toHaveURL(/\/app\/villagers$/);
});
