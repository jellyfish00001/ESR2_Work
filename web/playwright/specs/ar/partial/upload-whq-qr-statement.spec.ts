import { test, expect } from '@playwright/test';
import { existsSync } from 'node:fs';
import { resolve } from 'node:path';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 上傳銀行對帳單 } from '../../../steps/ar/carry/upload-bank-statement';

const STATEMENT_SET = (process.env.ERS_QR_STATEMENT_SET || '202610').trim();
const STATEMENT_FILE = resolve(
  __dirname,
  `../../../../.cursor/temp/test-data/files/whq-qr-statement-${STATEMENT_SET}.xlsx`,
);

/**
 * 半套：上傳 WHQ QR 銀行對帳單（入帳明細測資，檔案由 .cursor/temp/test-data 產生）
 */
test('[SUP-01] @ar @partial @carry upload WHQ QR statement', async ({ page }) => {
  缺測資則略過(!existsSync(STATEMENT_FILE), `DATA_NOT_AVAILABLE：找不到 ${STATEMENT_FILE}`);

  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());
  const message = await 上傳銀行對帳單(page, {
    company: 'WHQ',
    stmtType: 'qr',
    filePath: STATEMENT_FILE,
  });
  console.log(`[上傳對帳單] ${message}`);
  expect(message.length).toBeGreaterThan(0);
});
