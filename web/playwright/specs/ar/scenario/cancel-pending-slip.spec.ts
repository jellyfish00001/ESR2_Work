import { test, expect, Page } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import type { RnoLedgerEntry } from '../../../utils/rno-ledger.types';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
  更新Ledger單號狀態,
  標記Ledger單號廢棄,
} from '../../../steps/common/ledger';
import { 若無單號則略過 } from '../../../steps/common/skip-if-no-data';
import { 讀取繳款單狀態 } from '../../../steps/ar/approval';
import {
  開啟已申請頁,
  已申請依單號查詢,
  已申請點取消,
} from '../../../steps/ar/query';

/** 本人開立、第一階段簽核中的單；其他來源可能是他公司別或帶對帳單／入帳的保留測資，取消會破壞資料 */
const CANCELLABLE_SOURCES = ['開立繳款單並送出簽核', 'save/submit seed stage1 pending'];
const CLAIM_BY = '已申請取消審核中單';
const MAX_CLAIM_ATTEMPTS = 10;

/**
 * 劇本：已申請取消審核中單（pending_approval）
 */
test('[QRY-12] @ar @scenario cancel pending-approval slip', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const entry = await 認領庫內仍審核中的單(page);
  若無單號則略過(entry);

  try {
    await 開啟已申請頁(page);
    await 已申請依單號查詢(page, entry.rno);
    await 已申請點取消(page, entry.rno);

    await test.step('update ledger to canceled', async () => {
      更新Ledger單號狀態(entry.rno, {
        source: CLAIM_BY,
        expectedStatus: 'canceled',
        nextStage: 'reopen',
        persona,
        company: entry.company,
        checkStatus: entry.checkStatus,
      });
      expect(entry.rno).toBeTruthy();
    });
  } catch (err) {
    釋放Ledger單號認領(entry.rno, String(err));
    throw err;
  }
});

/**
 * ledger 可能落後於庫（他案例簽核／駁回後未回寫），認領後以 API 核對仍為 pending_approval，不符標 stale 換下一筆
 */
async function 認領庫內仍審核中的單(page: Page): Promise<RnoLedgerEntry | null> {
  for (let attempt = 0; attempt < MAX_CLAIM_ATTEMPTS; attempt++) {
    const entry = 從Ledger認領單號({
      expectedStatus: 'pending_approval',
      sources: CANCELLABLE_SOURCES,
      claimBy: CLAIM_BY,
    });
    if (!entry) {
      return null;
    }
    const status = await 讀取繳款單狀態(page, entry.rno);
    if (status === 'pending_approval') {
      return entry;
    }
    標記Ledger單號廢棄(entry.rno, `${CLAIM_BY}: DB status ${status || 'unknown'} != pending_approval`);
  }
  return null;
}
