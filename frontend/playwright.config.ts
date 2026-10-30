import { defineConfig } from '@playwright/test';

/**
 * End-to-end tests: a real browser clicks through the real app (Angular + API + database).
 *
 *   npm run e2e          fast, headless (no window)
 *   npm run e2e:watch    full-screen Chrome, slowed down, so you can watch every step
 *   npm run e2e:ui       Playwright UI: pick a test, see each step with before/after snapshots
 *   npm run e2e:step     Playwright Inspector: run one click at a time with "Step over"
 *
 * Slower or faster while watching (milliseconds per action, default 1000):
 *   $env:E2E_SLOWMO = "2000"; npm run e2e:watch
 *
 * Needs E2E_PASSWORD (the dev users' password from user-secrets) in the environment.
 * If the API or Angular is not running yet, Playwright starts it.
 */
const watching = process.argv.includes('--headed');
const stepping = process.argv.includes('--debug');
if (watching) {
  // Slow motion for people watching; the test workers inherit this setting.
  process.env['E2E_SLOWMO'] ??= '1000';
}
// A real, maximized window when a person watches (viewport null = use the window size).
const fullScreen = watching || stepping;

export default defineConfig({
  testDir: './e2e',
  // One browser after the other: the tests share dev data and run as a story.
  fullyParallel: false,
  workers: 1,
  // Slow motion makes each test take longer; allow 10 minutes while watching.
  timeout: watching ? 600_000 : 90_000,
  expect: { timeout: 10_000 },
  reporter: [['list'], ['html', { open: 'never', outputFolder: 'playwright-report' }]],
  use: {
    baseURL: 'http://localhost:4200',
    channel: 'chrome', // your installed Google Chrome; no extra browser download
    headless: !fullScreen,
    viewport: fullScreen ? null : { width: 1366, height: 820 },
    launchOptions: {
      slowMo: Number(process.env['E2E_SLOWMO'] ?? 0),
      args: fullScreen ? ['--start-maximized'] : [],
    },
    screenshot: 'only-on-failure',
    trace: 'retain-on-failure',
  },
  webServer: [
    {
      command: 'dotnet run --project ../backend/src/YojanaMitra.Api',
      url: 'http://localhost:5186/health',
      reuseExistingServer: true,
      timeout: 180_000,
    },
    {
      command: 'npm start',
      url: 'http://localhost:4200',
      reuseExistingServer: true,
      timeout: 180_000,
    },
  ],
});
