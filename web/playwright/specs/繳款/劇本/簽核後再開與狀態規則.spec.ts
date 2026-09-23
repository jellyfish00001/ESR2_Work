import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import { 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import { tRegex } from '../../../utils/i18n';
import { 新增一筆明細, 送出開立, 開啟既有開立頁 } from '../../../steps/繳款/開立';
import {
  開啟已申請頁,
  已申請依單號查詢,
  已申請點單號進入開立,
} from '../../../steps/繳款/查詢';
import {
  開立送出並切至簽核人,
  讀取單據待簽核人,
  斷言可見簽核動作鈕,
  填寫簽核意見,
  駁回簽核,
  返回簽核,
  連續同意至核准,
  切換至曾簽核人若可,
  讀取繳款單狀態,
} from '../../../steps/繳款/簽核';

/**
 * 駁回後申請人再開立編輯並再送出
 */
test('駁回後再開立再送出', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, { source: '駁回後再開立再送出' });

  await 開啟既有開立頁(
    page,
    JSON.stringify({ rno: ctx.rno, preUrl: 'ar-payment-report-pending-approval' }),
  );
  await 斷言可見簽核動作鈕(page);
  await 填寫簽核意見(page, 'Playwright 駁回後再開');
  await 駁回簽核(page);
  expect(await 讀取繳款單狀態(page, ctx.rno)).toBe('rejected');

  await 切換用戶(page, ctx.persona || getSwitchUserKeyword());
  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, ctx.rno);
  await 已申請點單號進入開立(page, ctx.rno);
  await expect(page.getByRole('button', { name: tRegex('save') })).toBeVisible({ timeout: 30_000 });
  await 新增一筆明細(page, loadIssueDetailFromEnv());
  const rno2 = await 送出開立(page);
  expect(rno2).toBe(ctx.rno);
  expect(await 讀取繳款單狀態(page, ctx.rno)).toBe('pending_approval');
  const assignee = await 讀取單據待簽核人(page, ctx.rno);
  expect(assignee?.emplid).toBeTruthy();

  recordRno({
    rno: ctx.rno,
    source: '駁回後再開立再送出',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona: ctx.persona,
    company: ctx.company,
    checkStatus: 'Unpaid',
    notes: 'rejected → resubmit',
  });
});

/**
 * 返回後申請人再開立編輯並再送出
 */
test('返回後再開立再送出', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, { source: '返回後再開立再送出' });

  await 開啟既有開立頁(
    page,
    JSON.stringify({ rno: ctx.rno, preUrl: 'ar-payment-report-pending-approval' }),
  );
  await 斷言可見簽核動作鈕(page);
  await 填寫簽核意見(page, 'Playwright 返回後再開');
  await 返回簽核(page);
  expect(await 讀取繳款單狀態(page, ctx.rno)).toBe('returned');

  await 切換用戶(page, ctx.persona || getSwitchUserKeyword());
  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, ctx.rno);
  await 已申請點單號進入開立(page, ctx.rno);
  await expect(page.getByRole('button', { name: tRegex('save') })).toBeVisible({ timeout: 30_000 });
  const rno2 = await 送出開立(page);
  expect(rno2).toBe(ctx.rno);
  expect(await 讀取繳款單狀態(page, ctx.rno)).toBe('pending_approval');

  recordRno({
    rno: ctx.rno,
    source: '返回後再開立再送出',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona: ctx.persona,
    company: ctx.company,
    checkStatus: 'Unpaid',
    notes: 'returned → resubmit',
  });
});

/**
 * 同意至 approved 後：已申請無取消；已簽核可查唯讀
 */
test('同意後已申請不可取消與已簽核唯讀', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, {
    source: '同意後已申請不可取消與已簽核唯讀',
    headerOverrides: { company: 'WHQ' },
  });

  const finalStatus = await 連續同意至核准(page, ctx.rno);
  const stillPending = await 讀取單據待簽核人(page, ctx.rno);
  缺測資則略過(
    !!stillPending?.emplid,
    `DATA_NOT_AVAILABLE：Stage1 未收斂仍有待簽 ${stillPending?.emplid || ''}（${finalStatus}）`,
  );

  recordRno({
    rno: ctx.rno,
    source: '同意後已申請不可取消與已簽核唯讀',
    expectedStatus: finalStatus,
    nextStage: nextStageForStatus(finalStatus),
    company: ctx.company,
    checkStatus: 'Unpaid',
  });

  await 切換用戶(page, ctx.persona || getSwitchUserKeyword());
  await page.goto('/ers/ar-payment-report-submitted');
  await page.locator('input[formcontrolname="rno"]').fill(ctx.rno);
  await page.getByRole('button', { name: tRegex('query') }).click();
  await page.waitForLoadState('networkidle');
  const submittedRow = page.locator('nz-table tbody tr').filter({ hasText: ctx.rno }).first();
  await expect(submittedRow).toBeVisible({ timeout: 30_000 });
  if (finalStatus === 'approved') {
    const cancelLink = submittedRow.locator('a.action-link').filter({ hasText: /取消/ });
    await expect(cancelLink).toHaveCount(0);
  }

  const asSigner = await 切換至曾簽核人若可(page, ctx.rno);
  缺測資則略過(!asSigner, 'DATA_NOT_AVAILABLE：無已簽核人可查已簽核列表');

  await page.goto('/ers/ar-payment-report-approved');
  await page.locator('input[formcontrolname="rno"]').fill(ctx.rno);
  await page.getByRole('button', { name: tRegex('query') }).click();
  await page.waitForLoadState('networkidle');
  const approvedRow = page.locator('nz-table tbody tr').filter({ hasText: ctx.rno }).first();
  await expect(approvedRow).toBeVisible({ timeout: 30_000 });
  await 開啟既有開立頁(page, JSON.stringify({ rno: ctx.rno }));
  await expect(page.getByRole('button', { name: tRegex('save') })).toBeHidden({ timeout: 10_000 });
});
