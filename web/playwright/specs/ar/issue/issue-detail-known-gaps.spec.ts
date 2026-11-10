import { test, expect, Locator, Page } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';
import { selectInModalNzOption } from '../../../utils/nz-form';
import { 開啟指定模組明細視窗 } from '../../../steps/ar/issue/open-module-detail-dialog';

type PaymentItemOption = {
    company?: string;
    code?: string;
    name?: string;
    module?: string;
    paymentTypeNameZhcn?: string;
    paymentTypeNameZhtw?: string;
    paymentTypeNameEn?: string;
    paymentTypeCode?: string;
};

test(
    '[ISS-28] A09 payroll month is required',
    { tag: ['@ar', '@issue'] },
    async ({ page }) => {
        const modal = await 開啟指定模組明細視窗(page, 'WCD', 'A09');
        await fillBaseDetail(page, modal);

        await confirmShouldBeBlocked(page, modal);
    },
);

test(
    '[ISS-32] A01 advance item blocks over 200 characters',
    { tag: ['@ar', '@issue'] },
    async ({ page }) => {
        const modal = await 開啟指定模組明細視窗(page, 'WCD', 'A01');
        await fillBaseDetail(page, modal);
        await modal
            .locator('nz-form-item')
            .filter({ hasText: tRegex('advance-agent') })
            .locator('input')
            .first()
            .fill('PW-AGENT');
        await modal
            .locator('nz-form-item')
            .filter({ hasText: tRegex('advance-rno') })
            .locator('input')
            .first()
            .fill('PW-RNO');

        const advanceItem = modal
            .locator('nz-form-item')
            .filter({ hasText: tRegex('advance-item') })
            .locator('input')
            .first();
        await advanceItem.fill('');
        await advanceItem.pressSequentially('X'.repeat(201));
        expect((await advanceItem.inputValue()).length, 'A01 advance_item UI 長度不可超過 200').toBeLessThanOrEqual(200);
    },
);

test(
    '[ISS-33] A08 product name blocks over 200 characters',
    { tag: ['@ar', '@issue'] },
    async ({ page }) => {
        const modal = await 開啟指定模組明細視窗(page, 'WHQ', 'A08');
        await fillBaseDetail(page, modal);
        await modal
            .locator('nz-form-item')
            .filter({ hasText: tRegex('order-no') })
            .locator('input')
            .first()
            .fill('PW-ORDER');

        const productName = modal
            .locator('nz-form-item')
            .filter({ hasText: tRegex('product-name') })
            .locator('input')
            .first();
        await productName.fill('');
        await productName.pressSequentially('X'.repeat(201));
        expect((await productName.inputValue()).length, 'A08 product_name UI 長度不可超過 200').toBeLessThanOrEqual(200);
    },
);

async function fillBaseDetail(page: Page, modal: Locator): Promise<void> {
    await modal.locator('[formcontrolname="payer_name"]').fill('Playwright KG test');
    await selectInModalNzOption(page, modal, tRegex('currency'));
    await modal.locator('[formcontrolname="amount"] input').fill('100');
}

async function confirmShouldBeBlocked(
    page: Page,
    modal: Locator,
): Promise<void> {
    await modal.locator('.ant-modal-footer button.ant-btn-primary').last().click();
    await expect(page.locator('.ant-message-error, .ant-notification-notice-error').first()).toBeVisible({
        timeout: 10_000,
    });
    await expect(modal).toBeVisible();
}
