import { test as setup, expect, chromium, BrowserContext, Page } from '@playwright/test';
import fs from 'fs';
import path from 'path';

const authDir = path.resolve(__dirname, '.auth');
const authFile = path.join(authDir, 'user.json');
const authLockFile = path.join(authDir, 'auth.lock');
const profileDir = path.join(authDir, 'chrome-profile');
const baseURL = process.env.ERS_UI_BASE_URL || 'http://localhost:4200';
const AUTH_TIMEOUT_MS = 10 * 60_000;

/**
 * 手動登入（含 MFA）：系統 Chrome＋持久 profile，完成後寫入 .auth/user.json
 * - 既有 user.json 仍有效則只刷新檔案時間，不開登入窗
 * - MFA 用 launchPersistentContext（保留 MSAL／AAD cookie），避免每次都像新裝置
 * - 勿用 Playwright 內建 Chromium 跑 Azure AD（易 #code 迴圈、表頭出不來）
 */
setup('手動登入並儲存 session', async () => {
  fs.mkdirSync(authDir, { recursive: true });
  acquireLock();

  try {
    if (await tryReuseSavedSession()) {
      return;
    }

    // eslint-disable-next-line no-console
    console.log(
      '[auth] 請在跳出的 Google Chrome 視窗完成 SSO／MFA；看到 ERS 表頭後會自動存檔並關閉（勿關其他測試視窗）',
    );

    const context = await launchAuthBrowser();
    const page = context.pages()[0] || (await context.newPage());

    try {
      await gotoHomeToleratingMsal(page);
      await waitUntilLoggedIn(page);
      await page.waitForTimeout(1500);
      await context.storageState({ path: authFile });
      // eslint-disable-next-line no-console
      console.log('[auth] 登入成功，已寫入 .auth/user.json');
    } finally {
      await context.close().catch(() => undefined);
    }
  } finally {
    releaseLock();
  }
});

/** 避免並行 auth／殘留 lock */
function acquireLock(): void {
  if (fs.existsSync(authLockFile)) {
    const lockAgeMs = Date.now() - fs.statSync(authLockFile).mtimeMs;
    if (lockAgeMs < AUTH_TIMEOUT_MS) {
      throw new Error(
        '另一個 npm run auth 仍在進行（.auth/auth.lock）。請先關掉多餘的 Chrome／Playwright 視窗，或刪除 .auth/auth.lock 後重試',
      );
    }
    fs.unlinkSync(authLockFile);
  }
  fs.writeFileSync(authLockFile, String(process.pid), 'utf8');
}

function releaseLock(): void {
  try {
    if (fs.existsSync(authLockFile)) {
      fs.unlinkSync(authLockFile);
    }
  } catch {
    // ignore
  }
}

/** 用「有載入 user.json」的 context 驗證 session（先前 bug：空 context 永遠判失效） */
async function tryReuseSavedSession(): Promise<boolean> {
  if (!fs.existsSync(authFile)) {
    return false;
  }

  let raw: { cookies?: unknown[]; origins?: unknown[] };
  try {
    raw = JSON.parse(fs.readFileSync(authFile, 'utf8'));
  } catch {
    return false;
  }
  if (!(raw?.cookies?.length || raw?.origins?.length)) {
    return false;
  }

  const browser = await chromium.launch({
    channel: 'chrome',
    headless: true,
  });
  try {
    const context = await browser.newContext({
      baseURL,
      storageState: authFile,
      locale: 'zh-TW',
      viewport: { width: 1440, height: 900 },
    });
    const page = await context.newPage();
    await gotoHomeToleratingMsal(page);
    const header = page.locator('.app-header, app-header').first();
    const ok = await header.isVisible({ timeout: 20_000 }).catch(() => false);
    if (ok) {
      await context.storageState({ path: authFile });
      // eslint-disable-next-line no-console
      console.log('[auth] 既有 session 有效，已更新 .auth/user.json，無需再登入');
      await context.close();
      return true;
    }
    // eslint-disable-next-line no-console
    console.log('[auth] 既有 session 已失效，改開 Chrome 請完成 SSO／MFA（僅此一次）');
    await context.close();
    return false;
  } finally {
    await browser.close().catch(() => undefined);
  }
}

/** 系統 Chrome＋本機 profile，利於 AAD／MSAL */
async function launchAuthBrowser(): Promise<BrowserContext> {
  fs.mkdirSync(profileDir, { recursive: true });
  return chromium.launchPersistentContext(profileDir, {
    channel: 'chrome',
    headless: false,
    baseURL,
    locale: 'zh-TW',
    viewport: { width: 1440, height: 900 },
    ignoreHTTPSErrors: true,
    args: ['--disable-blink-features=AutomationControlled'],
  });
}

/** MSAL 導向常中斷第一次 navigation，忽略可預期 abort */
async function gotoHomeToleratingMsal(page: Page): Promise<void> {
  try {
    await page.goto('/ers/home', { waitUntil: 'domcontentloaded', timeout: 60_000 });
  } catch (error) {
    if (!/ERR_ABORTED|interrupted by another navigation|Timeout/i.test(String(error))) {
      throw error;
    }
  }
}

/**
 * 以表頭出現為準（勿先要求離開 microsoftonline：#code 交換期間 URL 會來回跳）
 */
async function waitUntilLoggedIn(page: Page): Promise<void> {
  const header = page.locator('.app-header, app-header').first();
  await expect(header, '請在 Chrome 完成 SSO／MFA，直到 ERS 表頭出現').toBeVisible({
    timeout: AUTH_TIMEOUT_MS,
  });
  const baseHost = new URL(baseURL).hostname;
  await expect
    .poll(() => new URL(page.url()).hostname, { timeout: 30_000 })
    .toBe(baseHost);
}
