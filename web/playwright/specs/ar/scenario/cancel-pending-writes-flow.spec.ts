import { expect, test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 查詢單據簽核流程, 讀取繳款單狀態 } from '../../../steps/ar/approval';
import { 開啟已申請頁, 已申請依單號查詢, 已申請點取消 } from '../../../steps/ar/query';

/**
 * QRY-43：審核中取消寫入 canceled 簽核列與原因
 */
test('[QRY-43] @ar @scenario pending cancel writes canceled flow with reason', async ({ page }) => {
  test.setTimeout(180_000);
  const runId = `${Date.now()}`;
  const reason = `[PW QRY-43 ${runId}] cancel with flow record`;
  const seeded = await seedPendingApproval(page, { company: 'WHQ' });
  const rno = seeded.rno;

  await page.goto('/ers/home');
  await 切換用戶(page, seeded.persona || getSwitchUserKeyword());
  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, rno);
  await 已申請點取消(page, rno, reason);

  expect(await 讀取繳款單狀態(page, rno)).toBe('canceled');
  const flows = await 查詢單據簽核流程(page, rno);
  const cancelFlow = flows.find(
    (f) => String(f.stepname || '').toLowerCase() === 'canceled'
      && String(f.status || '').toLowerCase() === 'canceled',
  );
  expect(cancelFlow, 'canceled approval flow row required').toBeTruthy();
  expect(String((cancelFlow as { comment?: string } | undefined)?.comment || '')).toBe(reason);

  recordRno({
    rno,
    source: 'QRY-43 pending cancel writes canceled flow',
    expectedStatus: 'canceled',
    nextStage: nextStageForStatus('canceled'),
    persona: seeded.persona,
    company: seeded.company,
    checkStatus: 'Unpaid',
    notes: reason,
  });
});
