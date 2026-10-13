import { test as setup, expect } from '@playwright/test';
import fs from 'fs';
import path from 'path';

const authFile = path.resolve(__dirname, '.auth/user.json');

/**
 * 手動登入（含 MFA）：瀏覽器開啟後請完成登入，通過後寫入 storageState
 * 須等到進入應用（app-header 可見）才存檔，避免停在 /login 誤判成功
 */
setup('手動登入並儲存 session', async ({ page }) => {
  fs.mkdirSync(path.dirname(authFile), { recursive: true });

  if (fs.existsSync(authFile)) {
    try {
      const raw = JSON.parse(fs.readFileSync(authFile, 'utf8'));
      if (raw?.cookies?.length || raw?.origins?.length) {
        await page.goto('/ers/home');
        await page.waitForTimeout(2000);
        const header = page.locator('.app-header, app-header').first();
        if (await header.isVisible({ timeout: 15_000 }).catch(() => false)) {
          await page.context().storageState({ path: authFile });
          return;
        }
      }
    } catch {
      // 無效檔則重新登入
    }
  }

  try {
    await page.goto('/', { waitUntil: 'domcontentloaded' });
  } catch (error) {
    if (!String(error).includes('ERR_ABORTED')) {
      throw error;
    }
  }
  // 人工完成 SSO／MFA；須離開 Microsoft 登入頁
  await expect
    .poll(() => page.url(), { timeout: 5 * 60_000 })
    .not.toMatch(/microsoftonline|aadcdn|login\.microsoft/i);

  const header = page.locator('.app-header, app-header').first();
  await expect(header).toBeVisible({ timeout: 5 * 60_000 });

  await page.context().storageState({ path: authFile });
});
