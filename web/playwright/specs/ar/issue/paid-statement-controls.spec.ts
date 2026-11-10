import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { selectNzOption, selectNzOptionByI18nKey } from '../../../utils/nz-form';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟開立頁, 讀取開立事項選項, 選取開立事項, type PaymentOption } from '../../../steps/ar/issue';

type PaymentMethod = { code: string; name: string };

async function openPaidDetail(page: Page, methodCode: string) {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 開啟開立頁(page);

    const options = await 讀取開立事項選項(page);
    const item = options.find(
        (option) => option.company === 'WHQ' && String(option.module || '').toUpperCase() === 'A00',
    );
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：WHQ 無 A00 繳款事項');
    await 選取開立事項(page, item as PaymentOption);

    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const response = await page.request.get(
        `${apiBase}/api/ArPaymentSlip/methods?company=WHQ`,
        { headers: await apiSessionHeaders(page) },
    );
    const body = await response.json().catch(() => null);
    const method = (body?.data || []).find((option: PaymentMethod) => option.code === methodCode) as
        | PaymentMethod
        | undefined;
    缺測資則略過(!response.ok() || !method, `DATA_NOT_AVAILABLE：WHQ 無 ${methodCode} 繳款方式`);
    await selectNzOption(page, tRegex('payment-method'), method!.name);
    await selectNzOption(page, tRegex('payment-status'), tRegex('paid'));
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();

    const detailModal = page.locator('.ant-modal:visible').last();
    await expect(detailModal).toBeVisible();
    return { apiBase, detailModal };
}

async function openPaidDocuments(detailModal: Awaited<ReturnType<typeof openPaidDetail>>['detailModal'], page: Page) {
    const button = detailModal.getByRole('button', { name: tRegex('select-paid-documents') });
    await expect(button).toBeVisible();
    const response = page.waitForResponse(
        (res) => /ArBankStmt\/query-paid-documents/i.test(res.url()) && res.request().method() === 'POST',
        { timeout: 30_000 },
    );
    await button.click();
    return await response;
}

test('[ISS-50] @ar @issue Paid amount is disabled and statement selector is visible', async ({ page }) => {
    const { detailModal } = await openPaidDetail(page, 'REMIT');
    await expect(detailModal.locator('[formcontrolname="amount"] input')).toBeDisabled();
    await expect(detailModal.getByRole('button', { name: tRegex('select-paid-documents') })).toBeVisible();
    await page.keyboard.press('Escape');
});

test('[ISS-51] @ar @issue QR paid query sends payment date and slip code', async ({ page }) => {
    const { detailModal } = await openPaidDetail(page, 'QR');
    const slipCode = 'AGENT-TEST-QR-20261012-001-ICBC';
    const paymentDate = detailModal.locator('nz-date-picker[formcontrolname="payment_date"]');
    await paymentDate.click();
    const fixtureDate = page.locator('.ant-picker-dropdown:visible td[title="2026-10-12"]');
    await expect(fixtureDate).toBeVisible();
    await fixtureDate.click();
    await expect(paymentDate.locator('input')).toHaveValue('2026-10-12');
    await detailModal.locator('[formcontrolname="slip_code"]').fill(slipCode);
    const response = await openPaidDocuments(detailModal, page);
    const query = response.request().postDataJSON();
    const body = await response.json().catch(() => null);
    const qrDocuments = body?.data?.arBankStmtQr || [];

    expect(query.paymentMethod).toBe('QR');
    expect(String(query.paymentDate)).toContain('2026-10-12');
    expect(query.company).toBe('WHQ');
    expect(query.slipCode).toBe(slipCode);
    缺測資則略過(
        qrDocuments.length === 0,
        `DATA_NOT_AVAILABLE：${slipCode} 不在可查詢的 unposted statement 中`,
    );
    expect(qrDocuments.every((document: { icbcOrderNo?: string }) => document.icbcOrderNo === slipCode))
        .toBeTruthy();
    await expect(page.locator('.ant-modal:visible').last()).toBeVisible();
    await page.keyboard.press('Escape');
    await page.keyboard.press('Escape');
});

test('[ISS-52] @ar @issue REMIT paid query sends company and payer filter', async ({ page }) => {
    const { detailModal } = await openPaidDetail(page, 'REMIT');
    const payerName = 'Playwright ISS-52 payer filter';
    await detailModal.locator('[formcontrolname="payer_name"]').fill(payerName);
    const response = await openPaidDocuments(detailModal, page);
    const query = response.request().postDataJSON();

    expect(query.paymentMethod).toBe('REMIT');
    expect(query.paymentDate).toBeTruthy();
    expect(query.company).toBe('WHQ');
    expect(query.payerName).toBe(payerName);
    await expect(page.locator('.ant-modal:visible').last()).toBeVisible();
    await page.keyboard.press('Escape');
    await page.keyboard.press('Escape');
});

/** Unposted AGENT-TEST QR rows uploaded by BNK-01 share this transaction date */
const BNK_QR_DATE = '2026-01-15';

test('[ISS-53] @ar @issue paid statement selector is single-select', async ({ page }) => {
    let { detailModal } = await openPaidDetail(page, 'REMIT');
    let response = await openPaidDocuments(detailModal, page);
    expect(response.ok()).toBeTruthy();
    let paidModal = page.locator('.ant-modal:visible').last();
    let rows = paidModal.locator('nz-table tbody tr.ant-table-row');
    if ((await rows.count()) < 2) {
        test.info().annotations.push({ type: 'data', description: `REMIT has fewer than two rows; QR ${BNK_QR_DATE} used` });
        ({ detailModal } = await openPaidDetail(page, 'QR'));
        const paymentDate = detailModal.locator('nz-date-picker[formcontrolname="payment_date"] input');
        await paymentDate.click();
        await paymentDate.fill(BNK_QR_DATE);
        await paymentDate.press('Enter');
        response = await openPaidDocuments(detailModal, page);
        expect(response.ok()).toBeTruthy();
        paidModal = page.locator('.ant-modal:visible').last();
        rows = paidModal.locator('nz-table tbody tr.ant-table-row');
    }
    缺測資則略過((await rows.count()) < 2, `DATA_NOT_AVAILABLE：REMIT 與 QR ${BNK_QR_DATE} 皆少於兩筆 unposted statement`);

    const firstCheckbox = rows.nth(0).locator('label[nz-checkbox]');
    const secondCheckbox = rows.nth(1).locator('label[nz-checkbox]');
    await firstCheckbox.click();
    await secondCheckbox.click();
    await expect(firstCheckbox.locator('input[type="checkbox"]')).not.toBeChecked();
    await expect(secondCheckbox.locator('input[type="checkbox"]')).toBeChecked();
    await page.keyboard.press('Escape');
    await page.keyboard.press('Escape');
});

test('[ISS-54] @ar @issue confirming without a selected statement warns', async ({ page }) => {
    const { detailModal } = await openPaidDetail(page, 'REMIT');
    const response = await openPaidDocuments(detailModal, page);
    expect(response.ok()).toBeTruthy();
    const paidModal = page.locator('.ant-modal:visible').last();
    await paidModal.getByRole('button', { name: tRegex('confirm') }).click();
    await expect(page.locator('.ant-message-warning, .ant-notification-notice-warning').first()).toBeVisible();
    await expect(paidModal).toBeVisible();
    await page.keyboard.press('Escape');
    await page.keyboard.press('Escape');
});

test('[ISS-55] @ar @issue CASH paid query returns invalid payment method', async ({ page }) => {
    const { detailModal } = await openPaidDetail(page, 'CASH');
    const response = await openPaidDocuments(detailModal, page);
    const body = await response.json().catch(() => null);

    expect(response.ok()).toBeTruthy();
    expect(body?.status).not.toBe(1);
    expect(String(body?.message || '')).toMatch(/Invalid payment method/i);
    await expect(page.locator('.ant-message-error, .ant-notification-notice-error').first()).toBeVisible();
    await page.keyboard.press('Escape');
});