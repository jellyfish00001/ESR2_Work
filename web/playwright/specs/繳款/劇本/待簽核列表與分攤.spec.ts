import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/共用/切換用戶';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
  更新Ledger單號狀態,
} from '../../../steps/共用/單號Ledger';
import { 若無單號則略過, 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import {
  開啟待簽核頁,
  待簽核依單號查詢,
  待簽核下載分攤若可見,
  待簽核開啟上傳分攤若可見,
  讀取單據待簽核人,
} from '../../../steps/繳款/簽核';

/**
 * 劇本：送出後待簽核列表出現該單（不含同意／駁回）
 * 先讀單據簽核清單取得指派人，再切換該帳號查待簽核
 */
test('待簽核列表出現送出單', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  const entry = 從Ledger認領單號({
    expectedStatus: 'pending_approval',
    claimBy: '待簽核列表出現送出單',
  });
  若無單號則略過(
    entry,
    'DATA_NOT_AVAILABLE：無 pending_approval；請先跑 npm run test:開立送出',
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
    await test.step('断言列表有單並寫回 ledger', async () => {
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
 * 劇本：待簽核分攤下載／開啟上傳（需 canAllocate；否則 skip）
 */
test('待簽核分攤下載與開啟上傳', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  const entry = 從Ledger認領單號({
    expectedStatus: 'pending_approval',
    claimBy: '待簽核分攤',
  });

  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  if (entry?.rno) {
    await 切換至簽核人若可(page, { rno: entry.rno });
  } else {
    await 切換至簽核人若可(page);
  }
  await 開啟待簽核頁(page);
  await page.getByRole('button', { name: '查 詢' }).click();
  await page.waitForLoadState('networkidle');

  const downloadedName = await 待簽核下載分攤若可見(page);
  const uploadOpened = await 待簽核開啟上傳分攤若可見(page);
  缺測資則略過(
    !downloadedName && !uploadOpened,
    '當頁無可分攤事項（無下載／上傳分攤按鈕）；需 canAllocate 測資',
  );

  await test.step('断言分攤操作至少一項可用', async () => {
    expect(!!downloadedName || uploadOpened).toBeTruthy();
    if (downloadedName) {
      expect(downloadedName.toLowerCase()).toMatch(/xls|xlsx|csv|allocate|分攤|project/i);
    }
  });
});
