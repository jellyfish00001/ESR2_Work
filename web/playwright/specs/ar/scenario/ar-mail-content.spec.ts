/**
 * MAIL-*：繳款信件 UI／seed 觸發後 maillog 斷言（全信種計畫子集：可重跑 UI 路徑）
 */
import { expect, test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { seedPendingApproval, seedApproved } from '../../../steps/ar/seed';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import {
  讀取單據待簽核人,
  讀取繳款單狀態,
  開啟待簽核頁,
  待簽核依單號查詢,
  待簽核點單號進入開立,
  填寫簽核意見,
  駁回簽核,
  返回簽核,
} from '../../../steps/ar/approval';
import { 開啟已申請頁, 已申請依單號查詢, 已申請點取消 } from '../../../steps/ar/query';
import {
  queryMailLogRows,
  dumpMailContentHtml,
  assertNoUnreplacedPlaceholders,
} from '../../../steps/ar/mail/query-maillog';
import { assertArSlipDeepLink, assertNoHomeOrApReportLink } from '../../../steps/ar/mail/assert-mail-links';

const CN_COMPANY = process.env.ERS_AR_CN_COMPANY || 'WZS';
const CN_SEED = {
  company: CN_COMPANY,
  paymentMethod: process.env.ERS_AR_CN_PAYMENT_METHOD || undefined,
};
const MAIL_AS_IS = process.env.ERS_MAIL_ASIS === '1';

/**
 * 現況模式（ERS_MAIL_ASIS=1）只記錄缺陷到 annotation，不中斷案例
 */
function checkOrRecord(check: () => void): void {
  if (!MAIL_AS_IS) {
    check();
    return;
  }
  try {
    check();
  } catch (error) {
    test.info().annotations.push({ type: 'as-is-defect', description: String(error).slice(0, 500) });
  }
}

/**
 * 查最新 maillog 並做 deep link／占位符斷言
 */
async function assertLatestMail(
  caseId: string,
  rno: string,
  remark: string,
  requireDeepLink = true,
): Promise<string> {
  const rows = await queryMailLogRows(rno, remark, 3);
  缺測資則略過(rows.length === 0, `DATA_NOT_AVAILABLE：${rno} maillog 無 ${remark}`);
  const content = String(rows[0].mailContent || '');
  expect(content, `${caseId} mailContent`).toBeTruthy();
  dumpMailContentHtml(caseId, rno, remark, remark, content);
  checkOrRecord(() => assertNoUnreplacedPlaceholders(content, `${caseId} ${remark}`));
  checkOrRecord(() => assertNoHomeOrApReportLink(content, `${caseId} ${remark}`));
  if (requireDeepLink) {
    checkOrRecord(() => assertArSlipDeepLink(content, rno, `${caseId} ${remark}`));
  }
  return content;
}

test('[MAIL-01] @ar @scenario TW NextApply after submit', async ({ page }) => {
  test.setTimeout(240_000);
  const seeded = await seedPendingApproval(page, { company: 'WHQ' });
  await assertLatestMail('MAIL-01', seeded.rno, 'NextApply');
  recordRno({
    rno: seeded.rno,
    source: 'MAIL-01 NextApply TW',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona: seeded.persona,
    company: seeded.company,
  });
});

test('[MAIL-01C] @ar @scenario CN NextApply after submit', async ({ page }) => {
  test.setTimeout(240_000);
  const seeded = await seedPendingApproval(page, CN_SEED);
  await assertLatestMail('MAIL-01C', seeded.rno, 'NextApply');
  recordRno({
    rno: seeded.rno,
    source: 'MAIL-01C NextApply CN',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona: seeded.persona,
    company: seeded.company,
  });
});

test('[MAIL-02] @ar @scenario TW FinishApply after approved', async ({ page }) => {
  test.setTimeout(420_000);
  const seeded = await seedApproved(page, { company: 'WHQ', paidAtSubmit: true });
  expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('approved');
  await assertLatestMail('MAIL-02', seeded.rno, 'FinishApply');
  recordRno({
    rno: seeded.rno,
    source: 'MAIL-02 FinishApply TW',
    expectedStatus: 'approved',
    nextStage: nextStageForStatus('approved'),
    persona: seeded.persona,
    company: seeded.company,
  });
});

test('[MAIL-02C] @ar @scenario CN FinishApply after approved', async ({ page }) => {
  test.setTimeout(420_000);
  const seeded = await seedApproved(page, { ...CN_SEED, paidAtSubmit: true });
  expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('approved');
  await assertLatestMail('MAIL-02C', seeded.rno, 'FinishApply');
  recordRno({
    rno: seeded.rno,
    source: 'MAIL-02C FinishApply CN',
    expectedStatus: 'approved',
    nextStage: nextStageForStatus('approved'),
    persona: seeded.persona,
    company: seeded.company,
  });
});

test('[MAIL-03] @ar @scenario TW RejectApply after reject', async ({ page }) => {
  test.setTimeout(300_000);
  const runId = `${Date.now()}`;
  const seeded = await seedPendingApproval(page, { company: 'WHQ' });
  const pending = await 讀取單據待簽核人(page, seeded.rno);
  缺測資則略過(!pending?.emplid, `DATA_NOT_AVAILABLE：${seeded.rno} 無待簽人`);
  await 切換至簽核人若可(page, { rno: seeded.rno });
  await 開啟待簽核頁(page);
  await 待簽核依單號查詢(page, seeded.rno);
  await 待簽核點單號進入開立(page, seeded.rno);
  await 填寫簽核意見(page, `[PW MAIL-03 ${runId}] reject`);
  await 駁回簽核(page);
  expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('rejected');
  await assertLatestMail('MAIL-03', seeded.rno, 'RejectApply');
  recordRno({
    rno: seeded.rno,
    source: 'MAIL-03 RejectApply TW',
    expectedStatus: 'rejected',
    nextStage: nextStageForStatus('rejected'),
    persona: seeded.persona,
    company: seeded.company,
  });
});

test('[MAIL-03C] @ar @scenario CN RejectApply after reject', async ({ page }) => {
  test.setTimeout(300_000);
  const runId = `${Date.now()}`;
  const seeded = await seedPendingApproval(page, CN_SEED);
  const pending = await 讀取單據待簽核人(page, seeded.rno);
  缺測資則略過(!pending?.emplid, `DATA_NOT_AVAILABLE：${seeded.rno} 無待簽人`);
  await 切換至簽核人若可(page, { rno: seeded.rno });
  await 開啟待簽核頁(page);
  await 待簽核依單號查詢(page, seeded.rno);
  await 待簽核點單號進入開立(page, seeded.rno);
  await 填寫簽核意見(page, `[PW MAIL-03C ${runId}] reject`);
  await 駁回簽核(page);
  expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('rejected');
  await assertLatestMail('MAIL-03C', seeded.rno, 'RejectApply');
});

test('[MAIL-06C] @ar @scenario CN CanceledEmail after cancel', async ({ page }) => {
  test.setTimeout(240_000);
  const runId = `${Date.now()}`;
  const reason = `[PW MAIL-06C ${runId}] cancel`;
  const seeded = await seedPendingApproval(page, CN_SEED);
  await page.goto('/ers/home');
  await 切換用戶(page, seeded.persona || getSwitchUserKeyword());
  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, seeded.rno);
  await 已申請點取消(page, seeded.rno, reason);
  expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('canceled');
  const content = await assertLatestMail('MAIL-06C', seeded.rno, 'CanceledEmail');
  expect(content).toContain(reason);
});

test('[MAIL-15] @ar @scenario TW ReturnApply after return', async ({ page }) => {
  test.setTimeout(300_000);
  const runId = `${Date.now()}`;
  const seeded = await seedPendingApproval(page, { company: 'WHQ' });
  const pending = await 讀取單據待簽核人(page, seeded.rno);
  缺測資則略過(!pending?.emplid, `DATA_NOT_AVAILABLE：${seeded.rno} 無待簽人`);
  await 切換至簽核人若可(page, { rno: seeded.rno });
  await 開啟待簽核頁(page);
  await 待簽核依單號查詢(page, seeded.rno);
  await 待簽核點單號進入開立(page, seeded.rno);
  await 填寫簽核意見(page, `[PW MAIL-15 ${runId}] return`);
  await 返回簽核(page);
  expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('returned');
  await assertLatestMail('MAIL-15', seeded.rno, 'ReturnApply');
});

test('[MAIL-15C] @ar @scenario CN ReturnApply after return', async ({ page }) => {
  test.setTimeout(300_000);
  const runId = `${Date.now()}`;
  const seeded = await seedPendingApproval(page, CN_SEED);
  const pending = await 讀取單據待簽核人(page, seeded.rno);
  缺測資則略過(!pending?.emplid, `DATA_NOT_AVAILABLE：${seeded.rno} 無待簽人`);
  await 切換至簽核人若可(page, { rno: seeded.rno });
  await 開啟待簽核頁(page);
  await 待簽核依單號查詢(page, seeded.rno);
  await 待簽核點單號進入開立(page, seeded.rno);
  await 填寫簽核意見(page, `[PW MAIL-15C ${runId}] return`);
  await 返回簽核(page);
  expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('returned');
  await assertLatestMail('MAIL-15C', seeded.rno, 'ReturnApply');
});
