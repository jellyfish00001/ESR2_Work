import { test, expect, Page } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getSwitchUserKeyword, getApiBaseUrl } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { tRegex } from '../../../utils/i18n';
import { selectNzOption } from '../../../utils/nz-form';
import {
  開啟開立頁,
  填寫開立表頭,
  挑選含承辦之開立表頭,
  讀取開立事項選項,
  送出開立,
} from '../../../steps/ar/issue';
import {
  開啟已申請頁,
  已申請依單號查詢,
  已申請點取消,
} from '../../../steps/ar/query';
import { 讀取繳款單狀態 } from '../../../steps/ar/approval';

const STATEMENT_DATE = process.env.ERS_AR_QR_STATEMENT_DATE || '2026-10-13';
const STATEMENT_SLIP_CODE =
  process.env.ERS_AR_QR_SLIP_CODE || 'AGENT-TEST-QR-20261013-ISS59-001-ICBC';
const STATEMENT_AMOUNT = Number(process.env.ERS_AR_QR_STATEMENT_AMOUNT || 1000);

async function queryQrStatements(page: Page) {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const response = await page.request.post(`${apiBase}/api/ArBankStmt/query-paid-documents`, {
    headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
    data: {
      paymentMethod: 'QR',
      paymentDate: STATEMENT_DATE,
      payerName: '',
      company: 'WHQ',
      slipCode: STATEMENT_SLIP_CODE,
    },
  });
  const body = await response.json().catch(() => null);
  expect(response.ok() && body?.status === 1, `query QR statements failed: ${body?.message || response.status()}`)
    .toBeTruthy();
  return (body?.data?.arBankStmtQr || []) as Array<{ icbcOrderNo?: string }>;
}

/**
 * Paid：選銀行明細 → 送出（送出後不可再選）→ 已申請取消 → 斷言單據 canceled 且對帳單回 unposted 可再選
 */
test('[ISS-59] @ar @scenario paid select statement then cancel', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const availableBefore = await queryQrStatements(page);
  缺測資則略過(availableBefore.length !== 1, `DATA_NOT_AVAILABLE：ISS-59 專用 statement 數量=${availableBefore.length}，預期 1`);
  expect(availableBefore[0].icbcOrderNo).toBe(STATEMENT_SLIP_CODE);

  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const headers = await apiSessionHeaders(page);
  const methodsResponse = await page.request.get(`${apiBase}/api/ArPaymentSlip/methods?company=WHQ`, { headers });
  const methodsBody = await methodsResponse.json().catch(() => null);
  const qrMethod = (methodsBody?.data || []).find((method: { code?: string }) => method.code === 'QR');
  缺測資則略過(!methodsResponse.ok() || !qrMethod, 'DATA_NOT_AVAILABLE：WHQ 無 QR 繳款方式');

  const header = await 挑選含承辦之開立表頭(page, {
    company: 'WHQ',
    paymentMethod: qrMethod.name,
    checkStatus: 'Paid',
  });
  header.paymentMethod = qrMethod.name;
  header.checkStatus = 'Paid';

  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);
  await page.getByRole('button', { name: tRegex('button.add') }).first().click();
  const detailModal = page.locator('.ant-modal:visible').last();
  await expect(detailModal).toBeVisible();
  await detailModal.locator('[formcontrolname="payer_name"]').fill('PW-ISS-59');
  await detailModal.locator('[formcontrolname="payment_date"] input').fill(STATEMENT_DATE);
  await detailModal.locator('[formcontrolname="slip_code"]').fill(STATEMENT_SLIP_CODE);
  const paidButton = detailModal.getByRole('button', { name: tRegex('select-paid-documents') });
  await expect(paidButton).toBeVisible();
  const queryResponse = page.waitForResponse(
    (response) => /ArBankStmt\/query-paid-documents/i.test(response.url()),
    { timeout: 30_000 },
  );
  await paidButton.click();
  const queryResult = await queryResponse;
  expect(queryResult.ok()).toBeTruthy();
  const paidModal = page
    .locator('.ant-modal-wrap')
    .filter({ has: page.locator('.ant-modal-title', { hasText: tRegex('select-paid-documents') }) })
    .locator('.ant-modal')
    .first();
  const row = paidModal.locator('nz-table tbody tr.ant-table-row').filter({ hasText: STATEMENT_SLIP_CODE }).first();
  await expect(row).toBeVisible();
  await row.locator('label[nz-checkbox]').click();
  await paidModal.getByRole('button', { name: tRegex('confirm') }).click();
  await expect(paidModal).toBeHidden();
  await detailModal.locator('.ant-modal-footer button.ant-btn-primary, button.ant-btn-primary').last().click();
  await expect(detailModal).toBeHidden();
  await expect(page.locator('nz-table tbody tr.ant-table-row').filter({ hasText: 'PW-ISS-59' })).toBeVisible();

  const rno = await 送出開立(page);
  expect(rno).toBeTruthy();
  recordRno({
    rno,
    source: 'Paid選對帳單送出後取消',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona,
    company: header.company,
    checkStatus: 'Paid',
  });

  await test.step('read slip: Paid actual amount comes from the bound statement', async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
      headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
      data: { rno },
    });
    const body = await response.json().catch(() => null);
    expect(body?.status, `read slip failed: ${body?.message}`).toBe(1);
    const details = (body?.data?.details || []) as Array<{ actual_amount?: string }>;
    expect(details.length).toBeGreaterThan(0);
    expect(Number(details[0].actual_amount), 'Paid actual amount is not overwritten with 0').toBe(STATEMENT_AMOUNT);
  });

  const whileBound = await queryQrStatements(page);
  expect(
    whileBound.some((statement) => statement.icbcOrderNo === STATEMENT_SLIP_CODE),
    'Statement bound to a submitted slip is not selectable',
  ).toBeFalsy();

  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, rno);
  await 已申請點取消(page, rno);
  expect(await 讀取繳款單狀態(page, rno)).toBe('canceled');

  const released = await queryQrStatements(page);
  expect(
    released.some((statement) => statement.icbcOrderNo === STATEMENT_SLIP_CODE),
    'Cancel unbinds the statement back to unposted',
  ).toBeTruthy();

  recordRno({
    rno,
    source: 'Paid選對帳單送出後取消',
    expectedStatus: 'canceled',
    nextStage: nextStageForStatus('canceled'),
    persona,
    company: header.company,
    checkStatus: 'Paid',
    notes: `canceled after Paid bind; QR statement ${STATEMENT_SLIP_CODE} released to unposted`,
  });
});
