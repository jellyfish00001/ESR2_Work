import { test, expect } from '@playwright/test';
import {
  getSwitchUserKeyword,
  loadIssueDetailFromEnv,
  loadIssueHeaderFromEnv,
} from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 更新Ledger單號狀態 } from '../../../steps/common/ledger';
import {
  開啟已申請頁,
  已申請依單號查詢,
  已申請點取消,
} from '../../../steps/ar/query';
import {
  開啟開立頁,
  填寫開立表頭,
  新增一筆明細,
  暫存開立,
} from '../../../steps/ar/issue';

/**
 * 劇本：已申請取消暫存單 → ledger 標 canceled／reopen
 */
test('[QRY-12] @ar @scenario cancel draft slip', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  const header = { ...loadIssueHeaderFromEnv(), checkStatus: 'Unpaid' };
  const detail = loadIssueDetailFromEnv();

  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);
  await 新增一筆明細(page, detail);

  const rno = await 暫存開立(page);
  expect(rno).toBeTruthy();
  recordRno({
    rno: rno!,
    source: '已申請取消暫存單',
    expectedStatus: 'temporary',
    nextStage: nextStageForStatus('temporary'),
    persona,
    company: header.company,
    checkStatus: 'Unpaid',
  });

  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, rno!);
  await 已申請點取消(page, rno!);

  await test.step('update ledger to canceled', async () => {
    更新Ledger單號狀態(rno!, {
      source: '已申請取消暫存單',
      expectedStatus: 'canceled',
      nextStage: 'reopen',
      persona,
      company: header.company,
      checkStatus: 'Unpaid',
      notes: '已取消；可供取消後再開劇本',
    });
    expect(rno).toBeTruthy();
  });
});
