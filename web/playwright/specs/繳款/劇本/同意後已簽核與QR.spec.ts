import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import { 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import { tRegex } from '../../../utils/i18n';
import { 開啟繳款列表頁 } from '../../../steps/繳款/查詢';
import { 開啟既有開立頁 } from '../../../steps/繳款/開立';
import {
  開立送出並切至簽核人,
  連續同意至核准,
  切換至曾簽核人若可,
  斷言開立頁可見虛擬帳號或QR,
  斷言明細虛擬帳號,
  讀取單據待簽核人,
} from '../../../steps/繳款/簽核';

/**
 * Stage1 簽完 → 以曾簽核人身分查已簽核列表 → 開立唯讀
 */
test('同意後已簽核查詢與唯讀', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, {
    source: '同意後已簽核查詢與唯讀',
    headerOverrides: { company: 'WHQ' },
  });

  const status = await 連續同意至核准(page, ctx.rno);
  const stillPending = await 讀取單據待簽核人(page, ctx.rno);
  缺測資則略過(
    !!stillPending?.emplid,
    `DATA_NOT_AVAILABLE：Stage1 未收斂仍有待簽 ${stillPending?.emplid || ''}（${status}）`,
  );

  recordRno({
    rno: ctx.rno,
    source: '同意後已簽核查詢與唯讀',
    expectedStatus: status,
    nextStage: nextStageForStatus(status),
    company: ctx.company,
    checkStatus: 'Unpaid',
    notes: 'Stage1 signed → 已簽核列表',
  });

  const asSigner = await 切換至曾簽核人若可(page, ctx.rno);
  缺測資則略過(!asSigner, 'DATA_NOT_AVAILABLE：無已簽核人可查已簽核列表');

  await 開啟繳款列表頁(page, 'approved');
  await page.locator('input[formcontrolname="rno"]').fill(ctx.rno);
  await page.getByRole('button', { name: tRegex('query') }).click();
  await page.waitForLoadState('networkidle');
  const row = page.locator('nz-table tbody tr').filter({ hasText: ctx.rno }).first();
  await expect(row).toBeVisible({ timeout: 30_000 });
  await 開啟既有開立頁(page, JSON.stringify({ rno: ctx.rno }));
  await expect(page.getByRole('button', { name: tRegex('save') })).toBeHidden({ timeout: 10_000 });
});

/**
 * UI 同意後開立頁可見 QR／虛擬帳號（TW）
 */
test('同意後開立頁QR預覽', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, {
    source: '同意後開立頁QR預覽',
    headerOverrides: { company: 'WHQ' },
    detailOverrides: { amount: 1000 },
  });

  const status = await 連續同意至核准(page, ctx.rno);
  const stillPending = await 讀取單據待簽核人(page, ctx.rno);
  缺測資則略過(
    !!stillPending?.emplid,
    `DATA_NOT_AVAILABLE：Stage1 未收斂仍有待簽 ${stillPending?.emplid || ''}（${status}）`,
  );

  await 斷言明細虛擬帳號(page, ctx.rno, { expectPresent: true });
  await 切換用戶(page, ctx.persona || getSwitchUserKeyword());
  await 開啟既有開立頁(page, JSON.stringify({ rno: ctx.rno }));
  await expect(page.locator('input[formcontrolname="status"], input[placeholder="狀態"]').first()).toBeVisible({
    timeout: 30_000,
  });
  await 斷言開立頁可見虛擬帳號或QR(page);

  recordRno({
    rno: ctx.rno,
    source: '同意後開立頁QR預覽',
    expectedStatus: status,
    nextStage: nextStageForStatus(status),
    company: ctx.company,
    checkStatus: 'Unpaid',
    notes: 'UI approve → QR（Unpaid 可能仍 pending 待 Stage2）',
  });
});
