import { defineConfig, devices } from '@playwright/test';
import dotenv from 'dotenv';
import path from 'path';

dotenv.config({ path: path.resolve(__dirname, '.env') });

const baseURL = process.env.ERS_UI_BASE_URL || 'http://localhost:4200';
const allowedHosts = ['localhost', '127.0.0.1', ...(process.env.ERS_ALLOWED_HOSTS || '').split(',').map((h) => h.trim()).filter(Boolean)];
if (!allowedHosts.includes(new URL(baseURL).hostname)) {
  throw new Error(`ERS_UI_BASE_URL 主機不在白名單：${baseURL}（其他環境請設 ERS_ALLOWED_HOSTS；PRD 禁止）`);
}
const authFile = path.resolve(__dirname, '.auth/user.json');

/**
 * ERS Playwright 設定
 * 登入：僅 `npm run auth`（人工 MFA）寫入 .auth/user.json
 * 預設只跑 chromium，不會觸發 setup，避免回歸反覆要求登入
 */
export default defineConfig({
  testDir: './specs',
  outputDir: 'CLI-test-results',
  fullyParallel: false,
  forbidOnly: !!process.env.CI,
  retries: 0,
  workers: 1,
  reporter: [
    ['list'],
    ['html', { open: 'never', outputFolder: 'playwright-report' }],
    ['json', { outputFile: 'CLI-test-results/results.json' }],
    ['./reporters/summary-reporter.cjs'],
  ],
  timeout: 120_000,
  expect: { timeout: 15_000 },
  use: {
    baseURL,
    headless: !!process.env.CI,
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
    video: 'off',
    locale: 'zh-TW',
    ...devices['Desktop Chrome'],
    storageState: authFile,
    // k8s DEV／QAS 使用公司內部 CA，Node 端 page.request 無法驗證憑證鏈
    ignoreHTTPSErrors: true,
  },
  projects: [
    {
      name: 'auth',
      testDir: '.',
      testMatch: /auth\.setup\.ts/,
      timeout: 600_000,
      use: {
        // auth.setup 自行 launch Chrome／persistent profile；勿注入過期 storageState
        storageState: undefined,
        channel: 'chrome',
        headless: false,
      },
    },
    {
      name: 'chromium',
      testIgnore: /auth\.setup\.ts/,
    },
  ],
});
