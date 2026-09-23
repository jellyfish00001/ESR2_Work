import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueDetailFromEnv, loadIssueHeaderFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/共用/切換用戶';
import { 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import { tRegex } from '../../../utils/i18n';
import {
  開啟開立頁,
  填寫開立表頭,
  挑選含承辦之開立表頭,
  新增一筆明細,
  送出開立,
} from '../../../steps/繳款/開立';
import {
  讀取單據待簽核人,
  開啟待簽核頁,
  待簽核依單號查詢,
  待簽核點單號進入開立,
  斷言可見簽核動作鈕,
  填寫簽核意見,
  返回簽核,
  讀取繳款單狀態,
} from '../../../steps/繳款/簽核';

/**
 * 劇本：開立送出後由待簽人返回申請人
 */
test('開立送出後返回', async ({ page }) => {
  await page.goto('/ers/home');
  const persona = getSwitchUserKeyword();
  await 切換用戶(page, persona);

  const header = await 挑選含承辦之開立表頭(page, {
    ...loadIssueHeaderFromEnv(),
    checkStatus: 'Unpaid',
  });
  const detail = loadIssueDetailFromEnv();

  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);
  await 新增一筆明細(page, detail);

  const rno = await 送出開立(page);
  const assignee = await 讀取單據待簽核人(page, rno);
  缺測資則略過(!assignee?.emplid, `DATA_NOT_AVAILABLE：送出後無 pending 指派人（${rno}）`);

  recordRno({
    rno,
    source: '開立送出後返回',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona,
    company: header.company,
    checkStatus: 'Unpaid',
  });

  const switched = await 切換至簽核人若可(page, { rno });
  缺測資則略過(!switched, `DATA_NOT_AVAILABLE：無法切換至簽核人 ${assignee!.emplid}`);

  await 開啟待簽核頁(page);
  await 待簽核依單號查詢(page, rno);
  await 待簽核點單號進入開立(page, rno);
  await 斷言可見簽核動作鈕(page);
  await 填寫簽核意見(page, 'Playwright 返回測試');
  await 返回簽核(page);

  await test.step('断言單據狀態為 returned 且可再編輯', async () => {
    const status = await 讀取繳款單狀態(page, rno);
    expect(status).toBe('returned');
    recordRno({
      rno,
      source: '開立送出後返回',
      expectedStatus: 'returned',
      nextStage: nextStageForStatus('returned'),
      persona: assignee!.emplid,
      company: header.company,
      checkStatus: 'Unpaid',
    });
    await expect(page.getByRole('button', { name: tRegex('save') })).toBeVisible({ timeout: 30_000 });
  });
});
