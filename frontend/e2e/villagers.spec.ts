import { expect, test } from '@playwright/test';
import { isoDate, pause, signIn, users } from './helpers';

/**
 * Phase 4A as a story: Sunita looks up Laxmibai, registers a new family and adds a member;
 * Rahul (another village) cannot see them; Kavita (Admin) deletes the test family.
 * Test families are named "E2E …" and deleted at the end, so the sample data stays as it is.
 */
test.describe.configure({ mode: 'serial' });

const runId = Date.now().toString().slice(-6);
const familyHead = `E2E Head ${runId}`;
const familyMember = `E2E Daughter ${runId}`;
let laxmibaiUrl = '';
let newFamilyUrl = '';

test('Sunita: list, search, village filter, masked profile, languages', async ({ page }) => {
  await signIn(page, users.sunita);

  await test.step('Villagers list shows the Shivapur sample families', async () => {
    await page.getByRole('link', { name: 'Villagers' }).click();
    await expect(page.getByRole('heading', { name: 'Villagers' })).toBeVisible();
    for (const name of ['Laxmibai Shinde', 'Gopal Jadhav', 'Rameshwar Patil', 'Anusaya Kale']) {
      await expect(page.getByRole('link', { name })).toBeVisible();
    }
    await pause(page);
  });

  await test.step('Search "Laxmi" finds only Laxmibai', async () => {
    await page.getByLabel('Search by name or Yojana Patra no.').fill('Laxmi');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.getByRole('link', { name: 'Laxmibai Shinde' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Gopal Jadhav' })).toHaveCount(0);
    await pause(page);
    await page.getByRole('button', { name: 'Clear' }).click();
    await expect(page.getByRole('link', { name: 'Gopal Jadhav' })).toBeVisible();
  });

  await test.step('Village filter offers only Sunita\'s village', async () => {
    await page.getByRole('combobox', { name: 'Village' }).click();
    await expect(page.getByRole('option')).toHaveText(['All villages', 'Shivapur']);
    await pause(page);
    await page.keyboard.press('Escape');
  });

  await test.step('Laxmibai\'s profile shows masked Aadhaar and mobile', async () => {
    await page.getByRole('link', { name: 'Laxmibai Shinde' }).click();
    await expect(page).toHaveURL(/\/app\/villagers\/\d+$/);
    laxmibaiUrl = new URL(page.url()).pathname;
    await expect(page.getByRole('heading', { level: 1 })).toContainText('Laxmibai Shinde');
    await expect(page.getByText('Yojana Patra YM-26-00418')).toBeVisible();
    await expect(page.getByText('XXXX XXXX 4821')).toBeVisible();
    await expect(page.getByText('+91 ••••• •3410')).toBeVisible();
    await expect(page.getByText(/Consent recorded/)).toBeVisible();
    // A Sahayak may not delete families.
    await expect(page.getByRole('button', { name: 'Delete family' })).toHaveCount(0);
    await pause(page);
  });

  await test.step('Family tab lists the 4 members', async () => {
    await page.getByRole('tab', { name: /Family/ }).click();
    for (const name of ['Ganesh Shinde', 'Savita Shinde', 'Om Shinde']) {
      await expect(page.getByRole('cell', { name, exact: true })).toBeVisible();
    }
    await expect(page.getByRole('cell', { name: 'Daughter-in-law', exact: true })).toBeVisible();
    await pause(page);
  });

  await test.step('Language switch: मराठी and हिंदी', async () => {
    await page.getByRole('button', { name: 'मराठी' }).click();
    await expect(page.getByRole('tab', { name: /कुटुंब/ })).toBeVisible();
    await pause(page);
    await page.getByRole('button', { name: 'हिंदी' }).click();
    await expect(page.getByRole('tab', { name: /परिवार/ })).toBeVisible();
    await pause(page);
    await page.getByRole('button', { name: 'EN' }).click();
    await expect(page.getByRole('tab', { name: /Family/ })).toBeVisible();
  });
});

test('Sunita: register a family (consent first, validation) and add a member', async ({ page }) => {
  await signIn(page, users.sunita);
  await page.getByRole('link', { name: 'Villagers' }).click();
  await page.getByRole('link', { name: 'Register a family' }).click();

  await test.step('Fields are locked until consent is given', async () => {
    await expect(page.getByLabel('Full name (English)')).toBeDisabled();
    await expect(page.getByText('Record consent to fill in the details.')).toBeVisible();
    await pause(page);
    await page.getByLabel('The family member agreed to share their details').check();
    await expect(page.getByLabel('Full name (English)')).toBeEnabled();
  });

  await test.step('Wrong Aadhaar, future birth date and bad mobile show errors', async () => {
    await page.getByLabel('Aadhaar: last 4 digits only').fill('12a4');
    await page.getByLabel('Date of birth').fill(isoDate(1));
    await page.getByLabel('Mobile number').fill('12345');
    await page.getByLabel('Full name (English)').click(); // leave the fields so errors show
    await expect(page.getByText('Enter exactly the last 4 digits of Aadhaar.')).toBeVisible();
    await expect(page.getByText('Date of birth cannot be in the future.')).toBeVisible();
    await expect(page.getByText(/Enter a 10-digit mobile number/)).toBeVisible();
    await pause(page);
  });

  await test.step('Fill the form correctly and register', async () => {
    await page.getByLabel('Full name (English)').fill(familyHead);
    await page.getByLabel('Aadhaar: last 4 digits only').fill('1234');
    await page.getByLabel('Date of birth').fill('1970-05-01');
    await page.getByLabel('Mobile number').fill('9123400001');
    await page.getByLabel('Occupation').fill('Farmer');
    await pause(page);
    await page.getByRole('button', { name: 'Register family' }).click();

    await expect(page.getByText(/Family registered\. Yojana Patra no\. YM-\d{2}-\d{5}/)).toBeVisible();
    await expect(page).toHaveURL(/\/app\/villagers\/\d+$/);
    newFamilyUrl = new URL(page.url()).pathname;
    await expect(page.getByRole('heading', { level: 1 })).toContainText(familyHead);
    await expect(page.getByText('+91 ••••• •0001')).toBeVisible();
    await pause(page);
  });

  await test.step('Add a member: Save waits for consent', async () => {
    await page.getByRole('tab', { name: /Family/ }).click();
    await page.getByRole('button', { name: 'Add member' }).click();
    const dialog = page.getByRole('dialog');
    await expect(dialog.getByRole('button', { name: 'Save' })).toBeDisabled();

    await dialog.getByLabel('The family member agreed to share their details').check();
    await dialog.getByRole('combobox', { name: 'Relation to head of family' }).click();
    await page.getByRole('option', { name: 'Daughter', exact: true }).click();
    await dialog.getByLabel('Full name (English)').fill(familyMember);
    await dialog.getByLabel('Date of birth').fill('2005-08-15');
    await dialog.getByLabel('Marital status').click();
    await page.getByRole('option', { name: 'Unmarried' }).click();
    await pause(page);
    await dialog.getByRole('button', { name: 'Save' }).click();

    await expect(page.getByRole('tab', { name: 'Family (2)' })).toBeVisible();
    await expect(page.getByRole('cell', { name: familyMember, exact: true })).toBeVisible();
    await pause(page);
  });

  await test.step('Edit the member\'s occupation', async () => {
    await page.getByRole('button', { name: `Edit ${familyMember}` }).click();
    const dialog = page.getByRole('dialog');
    await dialog.getByLabel('Occupation').fill('Student nurse');
    await pause(page);
    await dialog.getByRole('button', { name: 'Save' }).click();
    await expect(page.getByRole('cell', { name: 'Student nurse', exact: true })).toBeVisible();
    await pause(page);
  });
});

test('Rahul (Pimpalgaon) cannot see Shivapur families', async ({ page }) => {
  test.skip(!laxmibaiUrl, "Run the whole villagers story: this test needs Laxmibai's page from the first test.");
  await signIn(page, users.rahul);
  await page.getByRole('link', { name: 'Villagers' }).click();
  await expect(page.getByRole('link', { name: 'Laxmibai Shinde' })).toHaveCount(0);
  await expect(page.getByRole('link', { name: familyHead })).toHaveCount(0);
  await pause(page);

  await page.goto(laxmibaiUrl);
  await expect(page.getByText('This family was not found, or it is not in your villages.')).toBeVisible();
  await pause(page);
});

test('Kavita (Admin) deletes the test family', async ({ page }) => {
  test.skip(!newFamilyUrl, 'Run the whole villagers story: this test deletes the family registered earlier.');
  await signIn(page, users.kavita);
  await page.goto(newFamilyUrl);
  await expect(page.getByRole('heading', { level: 1 })).toContainText(familyHead);
  await pause(page);

  page.once('dialog', (dialog) => dialog.accept()); // the "Delete this family?" confirm box
  await page.getByRole('button', { name: 'Delete family' }).click();
  await expect(page).toHaveURL(/\/app\/villagers$/);

  await page.getByLabel('Search by name or Yojana Patra no.').fill(familyHead);
  await page.getByRole('button', { name: 'Search' }).click();
  await expect(page.getByText('No families found.')).toBeVisible();
  await pause(page);
});
