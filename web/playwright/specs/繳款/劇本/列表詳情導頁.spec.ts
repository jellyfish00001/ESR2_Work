import { test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/共用/切換用戶';
import { 切換至曾簽核人若可 } from '../../../steps/繳款/簽核';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
  更新Ledger單號狀態,
} from '../../../steps/共用/單號Ledger';
import { 若無單號則略過, 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import { 列表依單號查詢並點進開立, type ArListRouteKey } from '../../../steps/繳款/查詢';

type DetailNavCase = {
  title: string;
  key: ArListRouteKey;
  expectedStatus: string;
  skipHint: string;
  asApprover?: boolean;
  asSignedApprover?: boolean;
};

const cases: DetailNavCase[] = [
  {
    title: '已申請詳情導頁',
    key: 'submitted',
    expectedStatus: 'temporary',
    skipHint: 'DATA_NOT_AVAILABLE：無 temporary；請先跑開立暫存',
  },
  {
    title: '待簽核詳情導頁',
    key: 'pending',
    expectedStatus: 'pending_approval',
    skipHint: 'DATA_NOT_AVAILABLE：無 pending_approval；請先跑開立送出',
    asApprover: true,
  },
  {
    title: '已簽核詳情導頁',
    key: 'approved',
    expectedStatus: 'pending_approval',
    skipHint: 'DATA_NOT_AVAILABLE：無 Stage1 已簽單；請先跑同意後已簽核',
    asSignedApprover: true,
  },
];

for (const c of cases) {
  test(`列表詳情導頁：${c.title}`, async ({ page }) => {
    const persona = getSwitchUserKeyword();
    const entry = 從Ledger認領單號({
      expectedStatus: c.expectedStatus,
      claimBy: `詳情導頁-${c.title}`,
    });
    若無單號則略過(entry, c.skipHint);

    try {
      await page.goto('/ers/home');
      await 切換用戶(page, persona);
      if (c.asApprover) {
        const switched = await 切換至簽核人若可(page, { rno: entry.rno });
        缺測資則略過(
          !switched,
          `DATA_NOT_AVAILABLE：無法依單 ${entry.rno} 簽核清單切換簽核人`,
        );
      }
      if (c.asSignedApprover) {
        const switched = await 切換至曾簽核人若可(page, entry.rno);
        缺測資則略過(!switched, `DATA_NOT_AVAILABLE：單 ${entry.rno} 尚無已簽核人`);
      }
      try {
        await 列表依單號查詢並點進開立(page, c.key, entry.rno);
      } catch (err) {
        const msg = String(err);
        缺測資則略過(msg.includes('DATA_NOT_AVAILABLE'), msg);
        throw err;
      }
      更新Ledger單號狀態(entry.rno, {
        source: `詳情導頁-${c.title}`,
        expectedStatus: entry.expectedStatus,
        nextStage: 'detail_nav',
        persona,
        company: entry.company,
        checkStatus: entry.checkStatus,
        notes: '導頁驗證完成',
      });
    } catch (err) {
      釋放Ledger單號認領(entry.rno, String(err));
      throw err;
    }
  });
}

test('列表詳情導頁：入賬報表', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  const entry = 從Ledger認領單號({
    expectedStatus: 'posted',
    claimBy: '詳情導頁-入賬報表',
  });
  若無單號則略過(entry, 'DATA_NOT_AVAILABLE：無 posted／入賬列測資');

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, persona);
    await 列表依單號查詢並點進開立(page, 'accountReport', entry.rno);
    更新Ledger單號狀態(entry.rno, {
      source: '詳情導頁-入賬報表',
      expectedStatus: entry.expectedStatus,
      nextStage: 'detail_nav',
      persona,
      company: entry.company,
    });
  } catch (err) {
    釋放Ledger單號認領(entry.rno, String(err));
    throw err;
  }
});

test('列表詳情導頁：待簽核入賬', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  const entry = 從Ledger認領單號({
    expectedStatus: 'post_review',
    claimBy: '詳情導頁-待簽核入賬',
  });
  若無單號則略過(entry, 'DATA_NOT_AVAILABLE：無 Post Review 測資');

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, persona);
    await 列表依單號查詢並點進開立(page, 'pendingAccount', entry.rno);
    釋放Ledger單號認領(entry.rno, '導頁完成');
  } catch (err) {
    釋放Ledger單號認領(entry!.rno, String(err));
    throw err;
  }
});

test('列表詳情導頁：待簽核Reverse', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  const entry = 從Ledger認領單號({
    expectedStatus: 'reverse_review',
    claimBy: '詳情導頁-待簽核Reverse',
  });
  若無單號則略過(entry, 'DATA_NOT_AVAILABLE：無 Reverse Review 測資');

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, persona);
    await 列表依單號查詢並點進開立(page, 'pendingReverse', entry.rno);
    釋放Ledger單號認領(entry.rno, '導頁完成');
  } catch (err) {
    釋放Ledger單號認領(entry!.rno, String(err));
    throw err;
  }
});
