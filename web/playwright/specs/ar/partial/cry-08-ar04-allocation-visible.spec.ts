/**
 * CRY-08：AR04 且分攤列 > 1 時，簽核／唯讀詳情須顯示專案分攤區
 * 根因：readonly 時 form payment_type 曾被 patch 成 i18n 名稱，shouldShowPaymentProjects === 'AR04' 失敗
 */
import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟既有開立頁 } from '../../../steps/ar/issue';
import { 以API駁回, 讀取單據待簽核人 } from '../../../steps/ar/approval';
import { seedPic2AllocationPending, SeededSlip } from '../../../steps/ar/seed';

type SlipQuery = {
  head?: { payment_type?: string; status?: string };
  projects?: Array<{ project?: string; amount?: number }>;
};

/** 讀取單據表頭繳款類別與分攤列（呼叫前須已切到有權限身分） */
async function readSlipProjects(page: Page, rno: string): Promise<{
  paymentType: string;
  projectCount: number;
  ok: boolean;
  message: string;
}> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const headers = await apiSessionHeaders(page);
  headers['Content-Type'] = 'application/json';
  const res = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
    headers,
    data: { rno },
  });
  expect(res.ok(), `query HTTP ${res.status()}`).toBeTruthy();
  const body = await res.json();
  const data = body.data as SlipQuery;
  return {
    paymentType: String(data?.head?.payment_type || ''),
    projectCount: (data?.projects || []).length,
    ok: body?.status === 1,
    message: String(body?.message || ''),
  };
}

test('[CRY-08] @ar @partial AR04 readonly detail shows allocation when projects > 1', async ({
  page,
}) => {
  test.setTimeout(360_000);
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(
    /^(localhost|127\.0\.0\.1)$/,
  );

  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());

  // DEV 樣本 R26102800780＝AR04＋2 列分攤；ERS_AR_CRY08_RNO='' 則改走 seed
  const envRno = process.env.ERS_AR_CRY08_RNO;
  const claimedRno =
    envRno === undefined ? 'R26102800780' : String(envRno).trim();
  let seeded: SeededSlip | null = null;
  let rno = claimedRno;
  let assigneeEmplid = '';
  let company = 'WHQ';
  const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);

  try {
    if (!rno) {
      seeded = await seedPic2AllocationPending(page, {
        company: 'WHQ',
        paymentSubject: process.env.ERS_AR_ALLOCATION_SUBJECT || 'PD特賣',
      });
      rno = seeded.rno;
      assigneeEmplid = seeded.assigneeEmplid || '';
      company = seeded.company;
      recordRno({
        rno,
        source: 'CRY-08 seed AR04 PIC2',
        expectedStatus: 'pending_approval',
        nextStage: 'allocation',
        persona: assigneeEmplid,
        company,
        checkStatus: 'Paid',
        notes: `[PW CRY-08 ${runId}] allocation visibility`,
      });
    }

    if (!assigneeEmplid) {
      const pending = await 讀取單據待簽核人(page, rno).catch(() => null);
      assigneeEmplid = pending?.emplid || '';
    }
    缺測資則略過(
      !assigneeEmplid,
      `DATA_NOT_AVAILABLE：${rno} 無 pending 待簽人（單據可能已結案）`,
    );

    await 切換用戶(page, assigneeEmplid, { emplid: assigneeEmplid });

    const slip = await readSlipProjects(page, rno);
    缺測資則略過(!slip.ok, `DATA_NOT_AVAILABLE：${rno} 無法讀單（${slip.message}）`);
    缺測資則略過(
      slip.projectCount <= 1,
      `DATA_NOT_AVAILABLE：${rno} 分攤列數 ${slip.projectCount}（需 > 1）`,
    );
    expect(slip.paymentType.toUpperCase(), 'head.payment_type 應為 AR04').toBe('AR04');

    await 開啟既有開立頁(
      page,
      JSON.stringify({ rno, preUrl: 'ar-payment-report-pending-approval' }),
    );

    const shareLabel = page.getByText(tRegex('title.share-dept'));
    await expect(shareLabel.first(), '專案分攤區標題應可見').toBeVisible({ timeout: 30_000 });

    // 分攤表頭 i18n（zh-TW）：繳款明細序號／繳款部門／分攤金額／稅額／分攤金額(未稅)
    for (const key of [
      'ar-payment-project.line-no',
      'payee-department',
      'ar-payment-project.amount',
      'ar-payment-project.tax-amount',
      'ar-payment-project.net-amount',
    ]) {
      await expect(
        page.getByText(tRegex(key)).first(),
        `分攤欄名 ${key} 應可見`,
      ).toBeVisible({ timeout: 15_000 });
    }
    // 繳款描述序號欄
    await expect(page.getByText(tRegex('Seq')).first(), '繳款描述 Seq 欄應可見').toBeVisible({
      timeout: 15_000,
    });
  } finally {
    if (seeded?.rno) {
      const pending = await 讀取單據待簽核人(page, seeded.rno).catch(() => null);
      if (pending?.emplid) {
        await 以API駁回(
          page,
          seeded.rno,
          pending.emplid,
          `[PW CRY-08 ${runId}] cleanup`,
        );
        recordRno({
          rno: seeded.rno,
          source: 'CRY-08 cleanup',
          expectedStatus: 'rejected',
          nextStage: nextStageForStatus('rejected'),
          persona: pending.emplid,
          company: seeded.company,
          checkStatus: 'Paid',
          notes: 'rejected after CRY-08',
        });
      }
    }
  }
});
