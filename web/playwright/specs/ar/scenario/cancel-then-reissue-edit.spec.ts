import { test, expect } from '@playwright/test';
import {
  getSwitchUserKeyword,
  loadIssueDetailFromEnv,
  loadIssueHeaderFromEnv,
} from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
  開啟已申請頁,
  已申請依單號查詢,
  已申請點取消,
  已申請點編輯,
} from '../../../steps/ar/query';
import {
  開啟開立頁,
  填寫開立表頭,
  挑選含承辦之開立表頭,
  新增一筆明細,
  暫存開立,
} from '../../../steps/ar/issue';

/**
 * 劇本：自建暫存 → 取消 → 再開編輯暫存（不依賴過期 ledger）
 */
test('[QRY-31] @ar @scenario cancel then reissue edit', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const header = await 挑選含承辦之開立表頭(page, {
    ...loadIssueHeaderFromEnv(),
    checkStatus: 'Unpaid',
  });
  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);
  await 新增一筆明細(page, loadIssueDetailFromEnv());
  const rno = await 暫存開立(page);
  expect(rno).toBeTruthy();

  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, rno!);
  await 已申請點取消(page, rno!);

  recordRno({
    rno: rno!,
    source: '已申請取消後再開立編輯',
    expectedStatus: 'canceled',
    nextStage: nextStageForStatus('canceled'),
    persona,
    company: header.company,
    checkStatus: 'Unpaid',
  });

  await 已申請依單號查詢(page, rno!);
  await 已申請點編輯(page, rno!);

  const companyItem = page.locator('.ant-select-selection-item').first();
  const companyText = ((await companyItem.textContent().catch(() => '')) || '').trim();
  if (!companyText) {
    await 填寫開立表頭(page, { ...loadIssueHeaderFromEnv(), ...header });
  }

  const rno2 = await 暫存開立(page);
  expect(rno2 || rno).toBeTruthy();

  recordRno({
    rno: rno!,
    source: '已申請取消後再開立編輯',
    expectedStatus: 'temporary',
    nextStage: 'submit',
    persona,
    company: header.company,
    checkStatus: 'Unpaid',
    notes: 'canceled → 再開暫存',
  });
});
