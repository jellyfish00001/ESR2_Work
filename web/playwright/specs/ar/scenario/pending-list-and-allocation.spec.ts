import { readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test, expect, Page } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { selectNzOption } from '../../../utils/nz-form';
import { nextStageForStatus } from '../../../utils/rno-ledger';
import { readCellFills, readCellNumberFormats, readXlsxRows, writeXlsx } from '../../../utils/xlsx';
import { seedPic2AllocationPending } from '../../../steps/ar/seed';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/common/switch-user';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
  更新Ledger單號狀態,
} from '../../../steps/common/ledger';
import { 若無單號則略過, 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import {
  開啟待簽核頁,
  待簽核依單號查詢,
  讀取單據待簽核人,
  以API駁回,
} from '../../../steps/ar/approval';

/**
 * 劇本：送出後待簽核列表出現該單（不含同意／駁回）
 * 先讀單據簽核清單取得指派人，再切換該帳號查待簽核
 */
test('[QRY-06] @ar @scenario pending list shows submitted slip', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  const entry = 從Ledger認領單號({
    expectedStatus: 'pending_approval',
    claimBy: '待簽核列表出現送出單',
  });
  若無單號則略過(
    entry,
    'DATA_NOT_AVAILABLE：無 pending_approval；請先跑 npm run test:issue-submit',
  );

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, persona);

    const fromFlow = await 讀取單據待簽核人(page, entry.rno);
    缺測資則略過(
      !fromFlow?.emplid,
      `DATA_NOT_AVAILABLE：單 ${entry.rno} 簽核清單無 pending 指派人（請確認 Stage1／繳款事項承辦）`,
    );

    const switched = await 切換至簽核人若可(page, { rno: entry.rno });
    缺測資則略過(!switched, `DATA_NOT_AVAILABLE：無法切換至簽核人 ${fromFlow!.emplid}`);

    await 開啟待簽核頁(page);
    try {
      await 待簽核依單號查詢(page, entry.rno);
    } catch (err) {
      const msg = String(err);
      缺測資則略過(msg.includes('DATA_NOT_AVAILABLE'), msg);
      throw err;
    }
    await test.step('assert list has slip and write back ledger', async () => {
      expect(entry.rno).toBeTruthy();
      更新Ledger單號狀態(entry.rno, {
        source: '待簽核列表出現送出單',
        expectedStatus: 'pending_approval',
        nextStage: 'allocation',
        persona: fromFlow!.emplid,
        company: entry.company,
        checkStatus: entry.checkStatus,
        notes: `簽核人 ${fromFlow!.name}（${fromFlow!.emplid}）步驟 ${fromFlow!.stepname}`,
      });
    });
  } catch (err) {
    釋放Ledger單號認領(entry.rno, String(err));
    throw err;
  }
});

/**
 * 劇本：AR04 單簽到 Person In Charge 2nd → 待簽核頁僅在查詢條件為 AR04 時顯示分攤鈕，下載含該單，可開上傳
 * 測後由 PIC2 駁回清理
 */
test('[QRY-05] @ar @scenario pending allocation download and upload', async ({ page }) => {
  test.setTimeout(360_000);
  const seeded = await seedPic2AllocationPending(page, {
    company: 'WHQ',
    paymentSubject: process.env.ERS_AR_ALLOCATION_SUBJECT || 'PD特賣',
  });
  const rno = seeded.rno;

  try {
    const switched = await 切換至簽核人若可(page, { rno });
    缺測資則略過(!switched, `DATA_NOT_AVAILABLE：無法切換至 PIC2 ${seeded.assigneeEmplid}`);
    const ar04Name = await readAr04TypeName(page);

    await 開啟待簽核頁(page);
    await 待簽核依單號查詢(page, rno);
    const downloadButton = page.getByRole('button', { name: tRegex('ar-payment-pending.download-allocate') });
    await test.step('allocation actions hidden without AR04 condition', async () => {
      await expect(downloadButton).toBeHidden();
    });

    await test.step('query with AR04 condition', async () => {
      await selectNzOption(page, tRegex('ar-payment-pending.payment-type'), ar04Name);
      const queryResponse = page.waitForResponse(
        (res) => /ArPaymentPending\/query/i.test(res.url()) && res.request().method() !== 'OPTIONS',
        { timeout: 30_000 },
      );
      await page.getByRole('button', { name: tRegex('query') }).click();
      await queryResponse;
      await expect(page.locator('nz-table tbody tr').filter({ hasText: rno }).first()).toBeVisible();
      await expect(downloadButton).toBeVisible();
    });

    let downloadedRows: string[][] = [];
    let downloadPath = '';
    await test.step('download allocation includes the PIC2 slip', async () => {
      const downloadPromise = page.waitForEvent('download', { timeout: 30_000 });
      await downloadButton.click();
      const download = await downloadPromise;
      expect(download.suggestedFilename().toLowerCase()).toMatch(/xlsx?$/);
      const filePath = await download.path();
      downloadPath = filePath;
      const buffer = readFileSync(filePath);
      downloadedRows = readXlsxRows(buffer);
      expect(downloadedRows.some((row) => row.some((cell) => String(cell).includes(rno))), 'Allocation workbook lists rno')
        .toBeTruthy();
      const dataRow = downloadedRows.find((row) => row[0] === rno);
      expect(dataRow, 'data row for the seeded slip').toBeTruthy();
      expect(String(dataRow![7]), 'Responsible is the PIC employee id').toContain(seeded.assigneeEmplid);
      expect(String(dataRow![15]), 'Difference shows payment status').toBe('金額一致');
      const amountColumns = [8, 9, 10, 11, 13, 14];
      const formats = readCellNumberFormats(buffer);
      for (const column of amountColumns) {
        const cell = formats.find((item) => item.row === downloadedRows.indexOf(dataRow!) && item.column === column);
        expect(cell?.format, `column ${column} uses thousands format`).toBe('#,##0.00');
      }
    });

    await test.step('allocation inputs are marked with * and yellow header', async () => {
      const header = downloadedRows[0];
      const fills = readCellFills(readFileSync(downloadPath));
      const requiredColumns = [12, 13, 14];
      for (const column of requiredColumns) {
        expect(header[column], `column ${column} header marked required`).toMatch(/^\*/);
        const fill = fills.find((item) => item.row === 0 && item.column === column)?.fill;
        expect(fill, `column ${column} header has yellow fill`).toMatch(/^(indexed:13|rgb:FFFFFF00)$/);
      }
      for (const [column, title] of header.entries()) {
        if (!requiredColumns.includes(column)) {
          expect(title, `column ${column} is not an input column`).not.toMatch(/^\*/);
        }
      }
      expect(downloadedRows[1][0], 'hint row explains the * mark').toContain('*');
    });

    await test.step('upload mismatched amounts shows a readable error list', async () => {
      const projectCode = await readOneProjectCode(page);
      缺測資則略過(!projectCode, 'DATA_NOT_AVAILABLE：查無可用 Project code，無法驗證分攤金額錯誤文案');
      const badRows = downloadedRows.map((row) => row.map((cell) => String(cell ?? '')));
      const dataIndex = badRows.findIndex((row) => row[0] === rno);
      badRows[dataIndex][12] = projectCode;
      badRows[dataIndex][13] = '1';
      badRows[dataIndex][14] = '1';
      await uploadAllocationFile(page, writeXlsx(badRows, 'allocate'));
      const errors = page.locator('.upload-errors li');
      await expect(errors.first()).toBeVisible({ timeout: 30_000 });
      const joined = (await errors.allTextContents()).join('\n');
      expect(joined).toContain('填寫合計');
      expect(joined).toContain('應為');
      expect(joined).not.toMatch(/含稅 \d+(\.\d+)?\//);
    });

    await test.step('upload balanced amounts succeeds', async () => {
      const projectCode = await readOneProjectCode(page);
      const goodRows = downloadedRows.map((row) => row.map((cell) => String(cell ?? '')));
      const dataIndex = goodRows.findIndex((row) => row[0] === rno);
      goodRows[dataIndex][12] = projectCode;
      goodRows[dataIndex][13] = toMoney(goodRows[dataIndex][9]);
      goodRows[dataIndex][14] = toMoney(goodRows[dataIndex][11]);
      await uploadAllocationFile(page, writeXlsx(goodRows, 'allocate'));
      await expect(page.getByText(tRegex('ar-payment-pending.upload-success'))).toBeVisible({ timeout: 30_000 });
    });
  } finally {
    await test.step('cleanup: PIC2 rejects seeded slip', async () => {
      const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
      await 以API駁回(page, rno, seeded.assigneeEmplid, `[PW SEED ${runId}] QRY-05 cleanup`);
      更新Ledger單號狀態(rno, {
        source: 'QRY-05 allocation cleanup',
        expectedStatus: 'rejected',
        nextStage: nextStageForStatus('rejected'),
        persona: seeded.assigneeEmplid,
        company: seeded.company,
        checkStatus: 'Paid',
        notes: 'rejected after allocation checks',
      });
    });
  }
});

/** 從開立選項取 AR04 各語系名稱，組下拉選項比對用 RegExp */
async function readAr04TypeName(page: Page): Promise<RegExp> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const response = await page.request.get(`${apiBase}/api/ArPaymentSlip/options`, {
    headers: await apiSessionHeaders(page),
  });
  const body = await response.json().catch(() => null);
  const option = ((body?.data?.paymentOptions || []) as Array<Record<string, string | undefined>>)
    .find((row) => row.paymentTypeCode === 'AR04');
  const names = [
    option?.paymentTypeNameZhtw,
    option?.paymentTypeNameZhcn,
    option?.paymentTypeNameEn,
    option?.paymentTypeNameEs,
    'AR04',
  ].filter((name): name is string => !!name?.trim());
  return new RegExp(names.map((name) => name.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')).join('|'), 'i');
}

/** Excel 數字改成兩位小數文字，避免浮點尾數和明細金額對不上 */
function toMoney(value: string): string {
  const amount = Number(String(value ?? '').replace(/,/g, ''));
  if (!Number.isFinite(amount)) {
    return String(value ?? '');
  }
  return amount.toFixed(2);
}

/** 取一筆存在的 Project code，沒有則回空字串 */
async function readOneProjectCode(page: Page): Promise<string> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const response = await page.request.get(`${apiBase}/api/Pjcodes?code=A&company=WHQ`, {
    headers: await apiSessionHeaders(page),
  });
  const body = await response.json().catch(() => null);
  const rows = Array.isArray(body) ? body : body?.data;
  const code = (rows as Array<{ code?: string }> | undefined)?.find((row) => row.code?.trim())?.code?.trim();
  return code || '';
}

/** 在上傳視窗選檔並確認；上一筆錯誤視窗還開著時先關掉 */
async function uploadAllocationFile(page: Page, buffer: Buffer): Promise<void> {
  const uploadButton = page.getByRole('button', { name: tRegex('ar-payment-pending.upload-allocate') });
  const openModal = page.locator('.ant-modal-wrap:visible .ant-modal');
  if (await openModal.isVisible().catch(() => false)) {
    const cancel = openModal.locator('button').filter({ hasText: tRegex('cancel') }).first();
    if (await cancel.isVisible().catch(() => false)) {
      await cancel.click();
    } else {
      await page.keyboard.press('Escape');
    }
    await expect(openModal).toBeHidden({ timeout: 10_000 });
  }
  await uploadButton.click({ timeout: 10_000 });
  const modal = page.locator('.ant-modal-wrap:visible .ant-modal');
  await expect(modal).toBeVisible({ timeout: 10_000 });
  const filePath = join(tmpdir(), `allocate-${Date.now()}.xlsx`);
  writeFileSync(filePath, buffer);
  await modal.locator('input[type="file"]').setInputFiles(filePath);
  const uploaded = page.waitForResponse(
    (res) => /ArPaymentPending\/allocate\/upload/i.test(res.url()) && res.request().method() === 'POST',
    { timeout: 30_000 },
  );
  await modal.getByRole('button', { name: tRegex('confirm') }).click();
  await uploaded;
}
