import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
  更新Ledger單號狀態,
} from '../../../steps/共用/單號Ledger';
import { 若無單號則略過 } from '../../../steps/共用/缺測資則略過';
import {
  開啟已申請頁,
  已申請依單號查詢,
  已申請點取消,
} from '../../../steps/繳款/查詢';

/**
 * 劇本：已申請取消暫存單 → ledger 標 canceled／reopen
 */
test('已申請取消暫存單', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  const entry = 從Ledger認領單號({
    expectedStatus: 'temporary',
    claimBy: '已申請取消暫存單',
  });
  若無單號則略過(entry);

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, persona);
    await 開啟已申請頁(page);
    await 已申請依單號查詢(page, entry.rno);
    await 已申請點取消(page, entry.rno);

    await test.step('更新 ledger 為 canceled', async () => {
      更新Ledger單號狀態(entry.rno, {
        source: '已申請取消暫存單',
        expectedStatus: 'canceled',
        nextStage: 'reopen',
        persona,
        company: entry.company,
        checkStatus: entry.checkStatus,
        notes: '已取消；可供取消後再開劇本',
      });
      expect(entry.rno).toBeTruthy();
    });
  } catch (err) {
    釋放Ledger單號認領(entry.rno, String(err));
    throw err;
  }
});
