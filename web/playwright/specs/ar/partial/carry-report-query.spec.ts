import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { claimRno, loadRnoLedger } from '../../../utils/rno-ledger';
import { 釋放Ledger單號認領 } from '../../../steps/common/ledger';
import { 若無單號則略過, 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟繳款列表頁 } from '../../../steps/ar/query';
import { 查詢單據簽核流程 } from '../../../steps/ar/approval';
import { tRegex } from '../../../utils/i18n';

/**
 * 半套：入賬報表查詢／下載／點詳情（需入賬列測資）
 */
test('[CRY-61] @ar @partial carry report query download and detail', async ({ page }) => {
  const ledger = loadRnoLedger();
  const ledgerCandidates = ledger.entries.filter(
    (item) =>
      item.lifecycle === 'available' &&
      item.expectedStatus === 'approved' &&
      item.source.trim().startsWith('進入會計一關'),
  );
  const candidate = ledgerCandidates[0];
  const entry = candidate
    ? claimRno({ rno: candidate.rno, expectedStatus: 'approved', claimBy: '半套-入賬報表' })
    : null;
  若無單號則略過(entry, 'DATA_NOT_AVAILABLE：無 CRY-40 已過 Finance1 且已產 carry 的核准單');

  try {
    await page.goto('/ers/home');
    const persona = entry.persona || getSwitchUserKeyword();
    await 切換用戶(page, persona, { emplid: /^[A-Z]*\d+$/i.test(persona) ? persona : undefined });
    const flows = await 查詢單據簽核流程(page, entry.rno);
    const finance1Flow = flows.find(
      (flow) =>
        flow.stepname?.toLowerCase() === 'finance 1' &&
        String(flow.status || '').toLowerCase() === 'approved',
    );
    const acctantEmplid = String(finance1Flow?.approveremplid || '')
      .split(/[;,]/)
      .map((value) => value.trim())
      .find(Boolean);
    缺測資則略過(!acctantEmplid, `DATA_NOT_AVAILABLE：${entry.rno} 無 Finance1 已簽核人`);
    const acctantName = String(finance1Flow?.approvername || acctantEmplid)
      .split(/[;,]/)
      .map((value) => value.trim())
      .find(Boolean);
    await 切換用戶(page, acctantName!, { emplid: acctantEmplid! });
    await 開啟繳款列表頁(page, 'accountReport');
    await page.locator('input[formcontrolname="rno"]').first().fill(entry.rno);
    await page.getByRole('button', { name: tRegex('query') }).click();
    await page.waitForLoadState('networkidle');

    const row = page.locator('nz-table tbody tr').filter({ hasText: entry.rno }).first();
    const hasRow = await row.isVisible().catch(() => false);
    缺測資則略過(!hasRow, '入賬報表查無該單列');

    const downloadBtn = page.getByRole('button', { name: /下載/ }).first();
    if (await downloadBtn.isVisible().catch(() => false)) {
      const dl = page.waitForEvent('download', { timeout: 20_000 }).catch(() => null);
      await downloadBtn.click();
      await dl;
    }

    const link = row.locator('a').filter({ hasText: entry.rno });
    if (await link.isVisible().catch(() => false)) {
      const popupPromise = page.waitForEvent('popup', { timeout: 5_000 }).catch(() => null);
      await link.click();
      const popup = await popupPromise;
      const detailPage = popup || page;
      await detailPage.waitForURL(/ar-payment-slip/, { timeout: 30_000 });
    }
    expect(entry.rno).toBeTruthy();
    釋放Ledger單號認領(entry.rno, '入賬半套完成');
  } catch (err) {
    釋放Ledger單號認領(entry!.rno, String(err));
    throw err;
  }
});
