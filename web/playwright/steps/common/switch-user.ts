/** 原中文檔名：切換用戶 — 切換用戶／切換至簽核人若可（畫面右上「切換用戶」） */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../utils/i18n';
import { 讀取單據待簽核人 } from '../ar/approval/read-pending-approvers';
import { 關閉WebpackOverlay若存在 } from './close-webpack-overlay';

export type SwitchUserOptions = {
  /** 覆寫搜尋用工號；未指定且目標為預設 Wiwi 時才用 ERS_SWITCH_EMPLID */
  emplid?: string;
};

/**
 * 非 PRD：右上角切換用戶
 * 文案走 i18n（switchTitle／switch）；搜尋至少 2 字元
 */
export async function 切換用戶(page: Page, keyword = 'Wiwi', options: SwitchUserOptions = {}): Promise<void> {
  await test.step(`switch user to ${keyword}`, async () => {
    const defaultKeyword = (process.env.ERS_SWITCH_USER || 'Wiwi').trim();
    const targetingDefault =
      keyword.toLowerCase() === defaultKeyword.toLowerCase() || keyword.toLowerCase() === 'wiwi';
    const emplid = (options.emplid || (targetingDefault ? process.env.ERS_SWITCH_EMPLID : '') || '').trim();
    const searchKey = emplid || keyword;

    const header = page.locator('.app-header, app-header').first();
    await expect(header.getByText(/[\w\u4e00-\u9fff]{2,}/).first()).toBeVisible({ timeout: 30_000 });

    const shown = ((await header.innerText().catch(() => '')) || '').toLowerCase();
    const session = await page
      .evaluate(() => ({
        name: (localStorage.getItem('sessionChangeUserName') || '').toLowerCase(),
        no: (localStorage.getItem('sessionChangeUserNo') || localStorage.getItem('userId') || '').toLowerCase(),
      }))
      .catch(() => ({ name: '', no: '' }));

    const already =
      shown.includes(keyword.toLowerCase()) ||
      session.name.includes(keyword.toLowerCase()) ||
      (!!emplid && (shown.includes(emplid.toLowerCase()) || session.no.includes(emplid.toLowerCase()))) ||
      (targetingDefault && (shown.includes('wiwi') || session.name.includes('wiwi')));
    if (already) {
      return;
    }

    const switchIcon = header.locator('span.switch-icon, .anticon-swap').first();
    await expect(switchIcon).toBeVisible({ timeout: 15_000 });
    await 關閉WebpackOverlay若存在(page);
    // 非 PRD 環境提示列為 sticky，頁面捲動後會蓋住 header，force click 會點到提示列
    await 捲回頁首(page);
    await switchIcon.click({ force: true });

    const modal = page
      .locator('.ant-modal-wrap:visible .ant-modal')
      .filter({ hasText: tRegex('switchTitle') })
      .first();
    // 頁面剛切換時首次點擊偶爾未開 modal，最多重點一次
    const opened = await modal
      .waitFor({ state: 'visible', timeout: 5_000 })
      .then(() => true)
      .catch(() => false);
    if (!opened) {
      await 關閉WebpackOverlay若存在(page);
      await 捲回頁首(page);
      await switchIcon.click({ force: true });
    }
    await expect(modal).toBeVisible({ timeout: 10_000 });

    const select = modal.locator('nz-select').first();
    await select.click();
    await page.waitForTimeout(300);

    let search = modal.locator('.ant-select-selection-search-input, input[type="search"]').first();
    if (!(await search.isVisible().catch(() => false))) {
      search = page.locator('.cdk-overlay-pane:visible .ant-select-selection-search-input').last();
    }
    await expect(search).toBeVisible({ timeout: 10_000 });

    const searchResponsePromise = page
      .waitForResponse(
        (res) => /QueryEmployeeInfos|EmployeeInfo/i.test(res.url()) && res.request().method() !== 'OPTIONS',
        { timeout: 20_000 },
      )
      .catch(() => null);

    await search.click();
    await search.fill('');
    await search.fill(searchKey);
    await searchResponsePromise;
    await page.waitForTimeout(400);

    const emptyHint = page.locator('.cdk-overlay-pane:visible').getByText(/無此資料|无此资料|No data/i);
    if (await emptyHint.isVisible().catch(() => false)) {
      throw new Error(
        `DATA_NOT_AVAILABLE：切換用戶搜尋「${searchKey}」無結果；請確認關鍵字／工號`,
      );
    }

    const option = page
      .locator(
        '.cdk-overlay-pane:visible nz-option-item:not(.ant-select-item-option-disabled), .cdk-overlay-pane:visible .ant-select-item-option:not(.ant-select-item-option-disabled)',
      )
      .filter({
        hasText: new RegExp(`${escapeRegExp(searchKey)}|${escapeRegExp(keyword)}`, 'i'),
      })
      .first();
    await expect(option).toBeVisible({ timeout: 15_000 });
    await option.click();

    const switchBtn = modal.getByRole('button', { name: tRegex('switch') });
    await expect(switchBtn).toBeEnabled({ timeout: 10_000 });
    await switchBtn.click();

    await page.waitForLoadState('domcontentloaded');
    await expect
      .poll(async () => {
        const text = (
          (await page.locator('.app-header, app-header').first().innerText().catch(() => '')) || ''
        ).toLowerCase();
        const switchedEmplid = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') || '');
        return (
          text.includes(keyword.toLowerCase()) ||
          (!!emplid && (text.includes(emplid.toLowerCase()) || switchedEmplid.toLowerCase() === emplid.toLowerCase()))
        );
      }, { timeout: 45_000 })
      .toBeTruthy();
  });
}

export type SwitchApproverOptions = {
  /** 單號：優先讀該單簽核清單 pending 關指派人（aassignedemplid） */
  rno?: string;
};

/**
 * 待簽核／簽核人視角
 * 優先序：單據簽核清單指派人 → ERS_APPROVER_* → sessionOrigin
 */
export async function 切換至簽核人若可(
  page: Page,
  options: SwitchApproverOptions = {},
): Promise<boolean> {
  const rno = (options.rno || '').trim();
  if (rno) {
    const fromFlow = await 讀取單據待簽核人(page, rno);
    if (fromFlow?.emplid) {
      await 切換用戶(page, fromFlow.name || fromFlow.emplid, { emplid: fromFlow.emplid });
      return true;
    }
  }

  const approverEmplid = (process.env.ERS_APPROVER_EMPLID || '').trim();
  const approverUser = (process.env.ERS_APPROVER_USER || '').trim();
  if (approverEmplid || approverUser) {
    await 切換用戶(page, approverUser || approverEmplid, { emplid: approverEmplid || undefined });
    return true;
  }

  const origin = await page
    .evaluate(() => ({
      no: (localStorage.getItem('sessionOriginUser') || '').trim(),
      name: (localStorage.getItem('sessionOriginEnName') || '').trim(),
    }))
    .catch(() => ({ no: '', name: '' }));

  if (!origin.no && !origin.name) {
    return false;
  }

  try {
    await 切換用戶(page, origin.name || origin.no, {
      emplid: /^[A-Z0-9]+$/i.test(origin.no) ? origin.no : undefined,
    });
    return true;
  } catch {
    return false;
  }
}

/**
 * 關閉殘留的切換用戶 Modal（避免擋住後續導頁）
 */
export async function 關閉切換用戶Modal若開啟(page: Page): Promise<void> {
  const modal = page
    .locator('.ant-modal-wrap:visible .ant-modal')
    .filter({ hasText: tRegex('switchTitle') });
  if (await modal.count()) {
    const close = modal.first().locator('button[nz-modal-close], .ant-modal-close').first();
    if (await close.isVisible().catch(() => false)) {
      await close.click();
    } else {
      await page.keyboard.press('Escape');
    }
    await expect(modal.first()).toBeHidden({ timeout: 5_000 }).catch(() => undefined);
  }
}

/**
 * 視窗與所有可捲動容器捲回頂端，讓 header 不被 sticky 提示列遮住
 */
async function 捲回頁首(page: Page): Promise<void> {
  await page
    .evaluate(() => {
      window.scrollTo(0, 0);
      document.querySelectorAll<HTMLElement>('*').forEach((el) => {
        if (el.scrollTop > 0) {
          el.scrollTop = 0;
        }
      });
    })
    .catch(() => undefined);
}

function escapeRegExp(value: string): string {
  return value.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}
