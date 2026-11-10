import { expect, Page, test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟開立頁, 讀取開立事項選項, 選取開立事項, type PaymentOption } from '../../../steps/ar/issue';

async function openIssue(page: Page): Promise<void> {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 開啟開立頁(page);
}

async function openDetail(page: Page, company: string, preferredModule?: string) {
    const options = await 讀取開立事項選項(page);
    const item = options.find(
        (option) => option.company === company &&
            (!preferredModule || String(option.module || '').toUpperCase() === preferredModule),
    );
    缺測資則略過(!item, `DATA_NOT_AVAILABLE：${company} 無可用繳款事項`);
    await 選取開立事項(page, item as PaymentOption);
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();
    const modal = page.locator('.ant-modal:visible').last();
    await expect(modal).toBeVisible();
    return modal;
}

async function assertAmounts(
    modal: Awaited<ReturnType<typeof openDetail>>,
    amount: string,
    amountLc: string,
    beforeTax: string,
): Promise<void> {
    await modal.locator('[formcontrolname="amount"] input').fill(amount);
    await expect(modal.locator('[formcontrolname="amount_lc"] input')).toHaveValue(amountLc);
    await expect(modal.locator('[formcontrolname="amount_before_tax_lc"] input')).toHaveValue(beforeTax);
    await pageEscape(modal);
}

async function pageEscape(modal: Awaited<ReturnType<typeof openDetail>>): Promise<void> {
    await modal.page().keyboard.press('Escape');
}

test('[ISS-40] @ar @issue NTD amount rounds to integer', async ({ page }) => {
    await openIssue(page);
    const modal = await openDetail(page, 'WHQ', 'A00');
    await assertAmounts(modal, '12.6', '13', '12');
});

test('[ISS-41] @ar @issue RMB amount rounds to two decimals', async ({ page }) => {
    await openIssue(page);
    const modal = await openDetail(page, 'WZS', 'A00');
    await assertAmounts(modal, '12.345', '12.35', '0');
});

test('[ISS-42] @ar @issue VND amount rounds to integer', async ({ page }) => {
    await openIssue(page);
    const modal = await openDetail(page, 'WVN');
    await assertAmounts(modal, '12.6', '13', '0');
});

test('[ISS-43] @ar @issue TW before-tax amount reverses VAT', async ({ page }) => {
    await openIssue(page);
    const modal = await openDetail(page, 'WHQ', 'A00');
    await assertAmounts(modal, '105', '105', '100');
});

test('[ISS-44] @ar @issue non-TW before-tax amount is zero', async ({ page }) => {
    await openIssue(page);
    const modal = await openDetail(page, 'WZS', 'A00');
    await assertAmounts(modal, '105', '105', '0');
});

test('[ISS-60] @ar @issue receipt control is hidden for WHQ', async ({ page }) => {
    await openIssue(page);
    const whq = await openDetail(page, 'WHQ', 'A00');
    await expect(whq.locator('label[nz-checkbox]')).toHaveCount(0);
    await page.keyboard.press('Escape');
});

test('[ISS-60] @ar @issue receipt control is available for WZS', async ({ page }) => {
    await openIssue(page);
    const wzs = await openDetail(page, 'WZS', 'A00');
    await expect(wzs.locator('label[nz-checkbox]')).toBeVisible();
    await page.keyboard.press('Escape');
});

test('[ISS-61] @ar @issue removing receipt asks for confirmation', async ({ page }) => {
    await openIssue(page);
    const modal = await openDetail(page, 'WZS', 'A00');
    const receiptCheckbox = modal.locator('label[nz-checkbox]');
    await expect(receiptCheckbox).toBeVisible();
    await receiptCheckbox.click();
    await expect(modal.getByRole('button', { name: tRegex('receipt-preview') })).toBeVisible();
    await receiptCheckbox.click();

    const confirm = page.locator('.ant-modal-confirm:visible').last();
    await expect(confirm).toContainText(tRegex('confirm-remove-receipt-content'));
    await expect(confirm.locator('.ant-btn-primary')).toBeVisible();
    await page.keyboard.press('Escape');
    await page.keyboard.press('Escape');
});

test('[ISS-62] @ar @issue receipt preview opens in modal', async ({ page }) => {
    await openIssue(page);
    const modal = await openDetail(page, 'WZS', 'A00');
    await modal.locator('[formcontrolname="payer_name"]').fill('Playwright receipt preview');
    await modal.locator('[formcontrolname="amount"] input').fill('105');
    await modal.locator('label[nz-checkbox]').click();
    await modal.getByRole('button', { name: tRegex('receipt-preview') }).click();

    const preview = page.locator('.ant-modal:visible').last();
    await expect(preview.locator('img')).toBeVisible({ timeout: 30_000 });
    await expect(preview.locator('img')).toHaveAttribute('src', /^blob:/);
});