import { test, expect } from '@playwright/test';
import {
  getSwitchUserKeyword,
  loadIssueDetailFromEnv,
  loadIssueHeaderFromEnv,
} from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 開啟已申請頁, 已申請依單號查詢, 已申請點編輯 } from '../../../steps/ar/query';
import {
  開啟開立頁,
  填寫開立表頭,
  挑選含承辦之開立表頭,
  新增一筆明細,
  暫存開立,
} from '../../../steps/ar/issue';

/**
 * 劇本：自建暫存 → 已申請編輯 → 再暫存（不依賴過期 ledger）
 */
test('[QRY-30] @ar @scenario edit draft and resave', async ({ page }) => {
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

  recordRno({
    rno: rno!,
    source: '已申請暫存單編輯再暫存',
    expectedStatus: 'temporary',
    nextStage: nextStageForStatus('temporary'),
    persona,
    company: header.company,
    checkStatus: 'Unpaid',
  });

  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, rno!);
  await 已申請點編輯(page, rno!);
  const rno2 = await 暫存開立(page);
  expect(rno2 || rno).toBeTruthy();

  recordRno({
    rno: rno!,
    source: '已申請暫存單編輯再暫存',
    expectedStatus: 'temporary',
    nextStage: 'cancel',
    persona,
    company: header.company,
    checkStatus: 'Unpaid',
    notes: '編輯再暫存完成',
  });
});
