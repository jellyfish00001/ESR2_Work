import { expect, Locator, Page, Response, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { formItemByI18nKey, selectNzOption, selectNzOptionByI18nKey } from '../../../utils/nz-form';
import { tExactRegex, tRegex } from '../../../utils/i18n';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟開立頁, 新增一筆明細, 開立客戶代碼關鍵字搜尋 } from '../../../steps/ar/issue';

type PaymentOption = {
    code: string;
    name: string;
    company: string;
    paymentTypeCode?: string;
    paymentTypeNameZhcn?: string;
    paymentTypeNameZhtw?: string;
    paymentTypeNameEn?: string;
    paymentTypeNameEs?: string;
    module?: string;
    customerCode?: string;
    sop_path_url?: string;
};

type IssueOptions = {
    companies: Array<{ companyCategory: string; area?: string }>;
    paymentOptions: PaymentOption[];
};

async function openIssuePage(page: Page): Promise<void> {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 開啟開立頁(page);
}

async function loadIssueOptions(page: Page): Promise<IssueOptions> {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const response = await page.request.get(`${apiBase}/api/ArPaymentSlip/options`, {
        headers: await apiSessionHeaders(page),
    });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `payment options failed: ${body?.message || response.status()}`)
        .toBeTruthy();
    return body.data as IssueOptions;
}

async function selectPaymentItem(page: Page, item: PaymentOption): Promise<void> {
    await selectNzOptionByI18nKey(page, 'company', item.company);
    await selectNzOptionByI18nKey(page, 'payment-method');
    const typeNames = [
        item.paymentTypeNameZhtw,
        item.paymentTypeNameZhcn,
        item.paymentTypeNameEn,
        item.paymentTypeNameEs,
        item.paymentTypeCode,
    ].filter((name): name is string => !!name?.trim());
    const typePattern = new RegExp(typeNames.map(escapeRegExp).join('|'), 'i');
    await selectNzOption(page, tRegex('payment-type'), typePattern);
    await selectNzOptionByI18nKey(page, 'payment-item', item.name);
}

function escapeRegExp(value: string): string {
    return value.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

function customerSelect(page: Page) {
    return formItemByI18nKey(page, 'customer-code').locator('nz-select').first();
}

function categorySelect(page: Page) {
    return formItemByI18nKey(page, 'payee-type').locator('nz-select').first();
}

function headSelect(page: Page, i18nKey: string) {
    return formItemByI18nKey(page, i18nKey).locator('nz-select').first();
}

async function isSelectDisabled(select: Locator): Promise<boolean> {
    return await select.evaluate((element) => element.classList.contains('ant-select-disabled'));
}

function nonTwCompanySet(options: IssueOptions): Set<string> {
    return new Set(
        options.companies
            .filter((company) => company.area && company.area.toUpperCase() !== 'TW')
            .map((company) => company.companyCategory),
    );
}

/** 開公司下拉讀出申請人可選的公司別 */
async function listSelectableCompanies(page: Page): Promise<string[]> {
    await headSelect(page, 'company').click();
    const companyOptions = page.locator(
        '.cdk-overlay-pane:visible nz-option-item:not(.ant-select-item-option-disabled)',
    );
    await expect(companyOptions.first()).toBeVisible();
    const companies: string[] = [];
    for (let index = 0; index < (await companyOptions.count()); index += 1) {
        companies.push(((await companyOptions.nth(index).innerText()) || '').trim());
    }
    await page.keyboard.press('Escape');
    return companies;
}

/** 取該公司客戶主檔第一筆代碼，供關鍵字搜尋 */
async function firstCustomerCode(page: Page, company: string): Promise<string | undefined> {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const response = await page.request.get(
        `${apiBase}/api/ArSysPaymentItem/customers?company=${encodeURIComponent(company)}&keyword=`,
        { headers: await apiSessionHeaders(page) },
    );
    const body = await response.json().catch(() => null);
    const rows = (body?.status === 1 ? body.data : []) as Array<{ customer_code?: string }>;
    return rows.map((row) => (row.customer_code || '').trim()).find((code) => /^[A-Za-z0-9]+$/.test(code));
}

test('[ISS-04] employee customer code is populated and locked', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const item = options.paymentOptions.find((option) => !!option.customerCode?.trim());
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有帶 customer_code 的繳款事項');
    await selectPaymentItem(page, item!);

    await expect(customerSelect(page).locator('.ant-select-selection-item')).toContainText(item!.customerCode!);
    const disabled = await customerSelect(page).evaluate((element) =>
        element.classList.contains('ant-select-disabled'),
    );
    expect(disabled, 'Employee 且事項有客戶代碼時欄位應鎖定').toBeTruthy();
});

test('[ISS-10] changing company clears dependent header and details', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    test.fail(true, 'KG-16: 規格要求改公司清空繳款對象；2026-10-13 現況重設為 Employee，依使用者決議以規格為準');
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const companySelect = formItemByI18nKey(page, 'company').locator('nz-select').first();
    await companySelect.click();
    const companyOptions = page.locator(
        '.cdk-overlay-pane:visible nz-option-item:not(.ant-select-item-option-disabled)',
    );
    await expect(companyOptions.first()).toBeVisible();
    const availableCompanies: string[] = [];
    for (let index = 0; index < (await companyOptions.count()); index += 1) {
        availableCompanies.push(((await companyOptions.nth(index).innerText()) || '').trim());
    }
    await page.keyboard.press('Escape');
    const firstItem = options.paymentOptions.find((option) => availableCompanies.includes(option.company));
    const otherCompany = availableCompanies.find((company) => company !== firstItem?.company);
    缺測資則略過(!firstItem || !otherCompany, 'DATA_NOT_AVAILABLE：申請人可選公司不足兩個或無可用事項');

    await selectPaymentItem(page, firstItem!);
    await 新增一筆明細(page, loadIssueDetailFromEnv());
    await selectNzOptionByI18nKey(page, 'company', otherCompany!);

    await expect(page.locator('nz-table tbody tr.ant-table-row')).toHaveCount(0);
    await expect(formItemByI18nKey(page, 'payment-type').locator('.ant-select-selection-item')).toHaveCount(0);
    await expect(formItemByI18nKey(page, 'payment-item').locator('.ant-select-selection-item')).toHaveCount(0);
    await expect(customerSelect(page).locator('.ant-select-selection-item')).toHaveCount(0);
    await expect(categorySelect(page).locator('.ant-select-selection-item')).toHaveCount(0);
});

test('[ISS-11] changing payee type clears payment item and customer', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    test.fail(true, 'KG-17: 改繳款對象後事項應清空，現況仍保留原事項');
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const nonTwCompanies = new Set(
        options.companies
            .filter((company) => company.area && company.area.toUpperCase() !== 'TW')
            .map((company) => company.companyCategory),
    );
    const item = options.paymentOptions.find(
        (option) => nonTwCompanies.has(option.company) && !!option.customerCode?.trim(),
    );
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有非 TW 且帶 customer_code 的繳款事項');

    await selectPaymentItem(page, item!);
    await expect(customerSelect(page).locator('.ant-select-selection-item')).toContainText(item!.customerCode!);
    await selectNzOption(page, tRegex('payee-type'), tRegex('vendor'));

    await expect(formItemByI18nKey(page, 'payment-item').locator('.ant-select-selection-item')).toHaveCount(0);
    await expect(customerSelect(page).locator('.ant-select-selection-item')).toHaveCount(0);
});

test('[ISS-12] payment item is locked after adding a detail', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const item = options.paymentOptions[0];
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有可用繳款事項');
    await selectPaymentItem(page, item!);
    await 新增一筆明細(page, loadIssueDetailFromEnv());

    const disabled = await formItemByI18nKey(page, 'payment-item')
        .locator('nz-select')
        .evaluate((element) => element.classList.contains('ant-select-disabled'));
    expect(disabled, '已有明細時繳款事項應鎖定').toBeTruthy();
});

test('[ISS-13] payment item with SOP displays a link', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const item = options.paymentOptions.find((option) => !!option.sop_path_url?.trim());
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有帶 SOP 路徑的繳款事項');
    await selectPaymentItem(page, item!);

    const sopLink = page.getByRole('link', { name: 'SOP' });
    await expect(sopLink).toBeVisible();
    expect(await sopLink.getAttribute('href')).toBeTruthy();
});

test('[ISS-14] payment item without module defaults to A01 fields', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const item = options.paymentOptions.find((option) => !option.module?.trim());
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有 module 空白的繳款事項');
    await selectPaymentItem(page, item!);
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();

    const modal = page.locator('.ant-modal:visible').last();
    await expect(modal).toBeVisible();
    // Module fields bind [formControlName], which renders no formcontrolname attribute, so match by label
    for (const titleKey of ['advance-agent', 'advance-item', 'advance-rno']) {
        const formItem = modal.locator('nz-form-item')
            .filter({ has: page.locator('nz-form-label', { hasText: tExactRegex(titleKey) }) });
        await expect(formItem.locator('input'), `A01 ${titleKey} should be visible`).toBeVisible();
        await expect(formItem.locator('.ant-form-item-required')).toBeVisible();
    }
    await page.keyboard.press('Escape');
});

test('[ISS-03] non-TW vendor customer code is searchable', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const nonTw = nonTwCompanySet(options);
    const item = options.paymentOptions.find(
        (option) => nonTw.has(option.company) && !!option.customerCode?.trim(),
    );
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有非 TW 且帶 customer_code 的繳款事項');

    await selectPaymentItem(page, item!);
    await expect(customerSelect(page).locator('.ant-select-selection-item')).toContainText(item!.customerCode!);
    expect(await isSelectDisabled(customerSelect(page)), 'Employee locks the item customer code').toBeTruthy();

    await selectNzOption(page, tRegex('payee-type'), tRegex('vendor'));
    await expect.poll(() => isSelectDisabled(customerSelect(page)), { message: 'Vendor enables customer code' })
        .toBeFalsy();
    await expect(customerSelect(page).locator('.ant-select-selection-item')).toHaveCount(0);

    const keyword = await firstCustomerCode(page, item!.company);
    缺測資則略過(!keyword, `DATA_NOT_AVAILABLE：${item!.company} 客戶主檔無可搜尋代碼`);
    await 開立客戶代碼關鍵字搜尋(page, keyword!);
});

test('[ISS-15] switching back to Employee re-applies item customer code', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const nonTw = nonTwCompanySet(options);
    const item = options.paymentOptions.find(
        (option) => nonTw.has(option.company) && !!option.customerCode?.trim(),
    );
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有非 TW 且帶 customer_code 的繳款事項');

    await selectPaymentItem(page, item!);
    await selectNzOption(page, tRegex('payee-type'), tRegex('vendor'));
    await expect.poll(() => isSelectDisabled(customerSelect(page))).toBeFalsy();
    await selectNzOption(page, tRegex('payee-type'), tExactRegex('Employee'));

    await expect(customerSelect(page).locator('.ant-select-selection-item')).toContainText(item!.customerCode!);
    expect(await isSelectDisabled(customerSelect(page)), 'Employee re-locks the item customer code').toBeTruthy();
});

test('[ISS-16] details lock payment type and status until removed', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const item = options.paymentOptions[0];
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有可用繳款事項');
    await selectPaymentItem(page, item!);
    await 新增一筆明細(page, loadIssueDetailFromEnv());

    for (const key of ['payment-type', 'payment-item', 'payment-status']) {
        expect(await isSelectDisabled(headSelect(page, key)), `${key} locked while details exist`).toBeTruthy();
    }

    const rows = page.locator('nz-table tbody tr.ant-table-row');
    await rows.first().getByRole('button', { name: tRegex('delete') }).click();
    await expect(rows).toHaveCount(0);
    for (const key of ['payment-type', 'payment-item', 'payment-status']) {
        await expect.poll(() => isSelectDisabled(headSelect(page, key)), { message: `${key} unlocked without details` })
            .toBeFalsy();
    }
});

test('[ISS-17] changing company clears payment method', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const availableCompanies = await listSelectableCompanies(page);
    const item = options.paymentOptions.find((option) => availableCompanies.includes(option.company));
    const otherCompany = availableCompanies.find((company) => company !== item?.company);
    缺測資則略過(!item || !otherCompany, 'DATA_NOT_AVAILABLE：申請人可選公司不足兩個或無可用事項');

    await selectPaymentItem(page, item!);
    await expect(headSelect(page, 'payment-method').locator('.ant-select-selection-item')).toHaveCount(1);
    await selectNzOptionByI18nKey(page, 'company', otherCompany!);

    await expect(headSelect(page, 'payment-method').locator('.ant-select-selection-item')).toHaveCount(0);
    await expect(headSelect(page, 'payment-type').locator('.ant-select-selection-item')).toHaveCount(0);
    await expect(headSelect(page, 'payment-item').locator('.ant-select-selection-item')).toHaveCount(0);
});

test('[ISS-18] employee item without customer code allows picking a customer', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await openIssuePage(page);
    const options = await loadIssueOptions(page);
    const availableCompanies = await listSelectableCompanies(page);
    const item = options.paymentOptions.find(
        (option) => availableCompanies.includes(option.company) && !option.customerCode?.trim(),
    );
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：沒有無 customer_code 的繳款事項');

    await selectPaymentItem(page, item!);
    await expect(categorySelect(page).locator('.ant-select-selection-item')).toContainText(tExactRegex('Employee'));
    await expect.poll(() => isSelectDisabled(customerSelect(page)), { message: 'Customer code is selectable' })
        .toBeFalsy();
    await expect(customerSelect(page).locator('.ant-select-selection-item')).toHaveCount(0);
});

test('[ISS-19] TW donate invoice syncs charity code', { tag: ['@ar', '@issue'] }, async ({ page }) => {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    const barcodeResponses: Response[] = [];
    page.on('response', (response) => {
        if (/\/api\/ArSysBarcode\/getByEmplid/i.test(response.url()) && response.request().method() === 'GET') {
            barcodeResponses.push(response);
        }
    });
    await 開啟開立頁(page);
    await expect.poll(() => barcodeResponses.length, { message: 'issue page loads applicant barcodes' })
        .toBeGreaterThan(0);
    await page.waitForLoadState('networkidle');
    const barcodeBody = await barcodeResponses[barcodeResponses.length - 1].json().catch(() => null);
    const rawList = barcodeBody?.data;
    const barcodes = (Array.isArray(rawList) ? rawList : rawList ? [rawList] : []) as Array<{
        barcode_id?: string;
        charity_id?: string;
    }>;
    const donor = barcodes.find((barcode) => !!barcode.barcode_id && !!barcode.charity_id?.trim());
    缺測資則略過(!donor, 'DATA_NOT_AVAILABLE：申請人手機條碼皆無愛心碼');

    await selectNzOptionByI18nKey(page, 'company', 'WHQ');
    await expect(page.locator('.barcodeArea')).toBeVisible();
    const barcodeSelect = headSelect(page, 'ar-mobile-barcode.mobile-barcode');
    const currentBarcode = ((await barcodeSelect.locator('.ant-select-selection-item').textContent()) || '').trim();
    if (currentBarcode !== donor!.barcode_id) {
        await selectNzOptionByI18nKey(page, 'ar-mobile-barcode.mobile-barcode', donor!.barcode_id!);
    }
    const charityInput = formItemByI18nKey(page, 'ar-mobile-barcode.love-code').locator('input').first();

    await selectNzOptionByI18nKey(page, 'donate-invoice', 'No');
    await expect(charityInput, 'Donate N clears charity code').toHaveValue('');
    await selectNzOptionByI18nKey(page, 'donate-invoice', 'Yes');
    await expect(charityInput, 'Donate Y fills charity code of selected barcode').toHaveValue(donor!.charity_id!.trim());
});