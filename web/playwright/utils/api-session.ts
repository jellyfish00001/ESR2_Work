import { Page, Request } from '@playwright/test';
import { getApiBaseUrl } from './env';

const capturedAuth = new WeakMap<Page, string>();
const watchedPages = new WeakSet<Page>();

/**
 * 持續記錄 app 打 API 時帶的 Authorization（MSAL 快取加密，無法從 storage 直接取 token）
 */
function watchAuthorization(page: Page, apiBase: string): void {
  if (watchedPages.has(page)) {
    return;
  }
  watchedPages.add(page);
  page.on('request', (req: Request) => {
    if (!req.url().startsWith(apiBase)) {
      return;
    }
    const auth = req.headers()['authorization'] || '';
    if (/^Bearer\s+\S{20,}/i.test(auth)) {
      capturedAuth.set(page, auth);
    }
  });
}

/**
 * 取 app 最近一次 API 請求的 Authorization；尚未記錄時重新載入目前頁面以觸發 API 請求
 */
async function resolveAuthorization(page: Page, apiBase: string): Promise<string> {
  watchAuthorization(page, apiBase);
  const cached = capturedAuth.get(page);
  if (cached) {
    return cached;
  }

  const waitForAuth = page
    .waitForRequest(
      (req) => req.url().startsWith(apiBase) && /^Bearer\s+\S{20,}/i.test(req.headers()['authorization'] || ''),
      { timeout: 30_000 },
    )
    .then((req) => req.headers()['authorization'] || '')
    .catch(() => '');
  await page.reload({ waitUntil: 'domcontentloaded' }).catch(() => undefined);
  const auth = await waitForAuth;
  if (auth) {
    capturedAuth.set(page, auth);
  }
  return auth;
}

/**
 * 以 app 目前登入 session 組 API header（Bearer 取自 app 請求、MockUserId 取自 localStorage）
 */
export async function apiSessionHeaders(page: Page): Promise<Record<string, string>> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const authorization = await resolveAuthorization(page, apiBase);
  const mockUserId = await page
    .evaluate(() => localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '')
    .catch(() => '');

  const headers: Record<string, string> = { Accept: 'application/json' };
  if (authorization) {
    headers.Authorization = authorization;
  }
  if (mockUserId) {
    headers.MockUserId = mockUserId;
  }
  return headers;
}
