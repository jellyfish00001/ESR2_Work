/** 原中文檔名：點補繳 — 待簽詳情頁 UI 點補繳鈕 */
import { expect, Page, test } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';
import { 開啟既有開立頁 } from '../issue';
import { 切換用戶 } from '../../common/switch-user';
import { 填寫簽核意見 } from '../approval/approval-actions';

/**
 * 切到指定簽核人、開待簽詳情、填意見並點補繳
 */
export async function 畫面點補繳(
  page: Page,
  rno: string,
  assigneeEmplid: string,
  comment: string,
): Promise<void> {
  await test.step(`UI makeup ${rno} by ${assigneeEmplid}`, async () => {
    await 切換用戶(page, assigneeEmplid, { emplid: assigneeEmplid });
    await 開啟既有開立頁(
      page,
      JSON.stringify({ rno, preUrl: 'ar-payment-report-pending-approval' }),
    );
    const signOff = page.locator('app-ar-payment-sign-off');
    await expect(signOff, '應有簽核組件').toBeVisible({ timeout: 30_000 });
    await signOff.scrollIntoViewIfNeeded();
    if (comment) {
      await 填寫簽核意見(page, comment);
    }
    const makeup = signOff.getByRole('button', { name: tRegex('makeup') });
    await expect(makeup, '應顯示補繳鈕').toBeVisible({ timeout: 30_000 });
    await makeup.click();
    const pop = page.locator('.cdk-overlay-container .ant-popconfirm, .cdk-overlay-container .ant-popover').last();
    if (await pop.isVisible().catch(() => false)) {
      const ok = pop.getByRole('button', { name: tRegex('confirm') });
      if (await ok.count()) {
        await ok.click();
      } else {
        await pop.locator('button.ant-btn-primary, button.ant-btn-dangerous').last().click();
      }
    }
    await expect(page.getByText(tRegex('operate-successfully'))).toBeVisible({ timeout: 60_000 });
  });
}
