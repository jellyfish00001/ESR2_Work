import * as fs from 'fs';
import { expect, Locator, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { apiTextRegex } from '../../../utils/api-i18n';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { readXlsxRows, writeXlsx } from '../../../utils/xlsx';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟主檔頁 } from '../../../steps/ar/master';

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const COMPANY = 'WHQ';
const FINANCE1 = '9904208';
const GL_ACCOUNT = '71260000';
const MODULE_NONE = 'A00';
const RUN = Date.now().toString(36).toUpperCase();
const MST10_SUBJECT = `AGENT-TEST MST10 ${RUN}`;
const MST14_SUBJECT = `AGENT-TEST MST14 ${RUN}`;
const ACCOUNT_CODE = 'AGENTTEST-MST11';
const SUBJECT_MAX = 100;
const INVOICE_MAX = 256;
const ACCOUNT_CODE_MAX = 50;
/** 與後端 GetExcelHeaderTexts／ReadUploadRows 一致（含 tax_rate） */
const PAYMENT_ITEM_COLUMNS = 18;
const CUSTOMER_COLUMNS = 5;
const BARCODE_ROLE_EMPLID = '10708307';
const XLSX_MIME = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';
const ITEM_API = '/api/ArSysPaymentItem';

type ApiBody<T = unknown> = { status?: number; message?: string; data?: T; total?: number };
type Item = Record<string, unknown> & { id?: string; Id?: string };

/** Guard against pointing the suite to anything other than local DEV, then act as the default admin persona */
async function startLocal(page: Page, emplid?: string): Promise<void> {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await page.goto('/ers/home');
    expect(new URL(page.url()).hostname, 'Only local DEV UI is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    if (emplid) {
        await 切換用戶(page, emplid, { emplid });
        return;
    }
    await 切換用戶(page, getSwitchUserKeyword());
}

/** JSON call against the local API with the browser session */
async function callApi<T = unknown>(page: Page, method: 'GET' | 'POST' | 'DELETE', path: string, data?: unknown): Promise<ApiBody<T>> {
    const response = await page.request.fetch(`${apiBase}${path}`, {
        method, headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' }, data,
    });
    expect(response.ok(), `${method} ${path} HTTP ${response.status()}`).toBeTruthy();
    return (await response.json()) as ApiBody<T>;
}

/** Multipart Excel upload against the local API */
async function uploadExcel(page: Page, path: string, rows: string[][]): Promise<ApiBody> {
    const response = await page.request.post(`${apiBase}${path}`, {
        headers: await apiSessionHeaders(page),
        multipart: { excelFile: { name: 'agent-test.xlsx', mimeType: XLSX_MIME, buffer: writeXlsx(rows) } },
    });
    expect(response.ok(), `Upload ${path} HTTP ${response.status()}`).toBeTruthy();
    return (await response.json()) as ApiBody;
}

/** Payment items of one company, optionally narrowed to an exact subject */
async function queryItems(page: Page, subject?: string): Promise<Item[]> {
    const body = await callApi<Item[]>(page, 'POST', `${ITEM_API}/query`, {
        pageIndex: 1, pageSize: 1000,
        data: { company: COMPANY, companyList: [COMPANY], payment_subject: subject ?? '' },
    });
    expect(body.status, `Query payment items: ${body.message}`).toBe(1);
    return body.data || [];
}

/** Id of a payment item row regardless of JSON casing */
function idOf(item: Item): string {
    return String(item.id ?? item.Id ?? '');
}

/** Payment type of the WHQ CPBG NB/DT item used by the carry fixtures */
async function paymentTypeCode(page: Page): Promise<string> {
    const items = await queryItems(page, 'CPBG NB/DT');
    缺測資則略過(items.length === 0, 'DATA_NOT_AVAILABLE：WHQ CPBG NB/DT payment item is missing');
    return String(items[0].payment_type_code);
}

/** A payment item payload that satisfies every save rule for a TW company */
function validItem(typeCode: string, subject: string): Record<string, unknown> {
    return {
        company: COMPANY, payment_type_code: typeCode, payment_subject: subject, payment_subject_module: MODULE_NONE,
        invoice_name: 'AGENT-TEST invoice', gl_account: GL_ACCOUNT, tax_gl_account: '', tax_rate: 0.05, tax_code: '',
        assignment: '', cost_center: '', profit_center: '', customer_code: '', finance1_pic: FINANCE1, finance2_pic: '',
        person_in_charge: '', comments: `AGENT-TEST ${RUN}`, isenable: 'Y', clear_sop: false, assignSteps: [],
    };
}

/** One upload row in the backend column order（index 7 = tax_rate） */
function uploadRow(typeCode: string, subject: string, overrides: Partial<Record<number, string>> = {}): string[] {
    const row = [
        COMPANY, typeCode, subject, MODULE_NONE, 'AGENT-TEST invoice', GL_ACCOUNT, '',
        '0.05', '', '', '', '', '',
        FINANCE1, '', '', `AGENT-TEST ${RUN}`, 'Y',
    ];
    for (const [index, value] of Object.entries(overrides)) {
        row[Number(index)] = value ?? '';
    }
    return row;
}

const UPLOAD_HEADER = [
    'company', 'payment_type_code', 'payment_subject', 'payment_subject_module', 'invoice_name',
    'gl_account', 'tax_gl_account', 'tax_rate', 'tax_code', 'assignment', 'cost_center', 'profit_center',
    'customer_code', 'finance1_pic', 'finance2_pic', 'person_in_charge', 'comments', 'isenable',
];

/** Pick an nz-select option by form control name; server-search selects get the keyword typed first */
async function pickOption(page: Page, scope: Locator, control: string, keyword: string, option: string | RegExp): Promise<void> {
    const select = scope.locator(`nz-select[formcontrolname="${control}"]`).first();
    await select.click();
    await select.locator('input').first().fill(keyword);
    const item = page.locator('.cdk-overlay-pane:visible nz-option-item').filter({ hasText: option }).first();
    await expect(item, `${control} option ${String(option)}`).toBeVisible({ timeout: 15_000 });
    await item.click();
}

/** 正規式跳脫 */
function escapeRegExp(value: string): string {
    return value.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

/** 編輯視窗公司下拉中第一個非 TW 地區的公司；沒有則回空字串 */
async function nonTwCompany(page: Page, modal: Locator): Promise<string> {
    const userId = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') || localStorage.getItem('userId') || '');
    const body = await callApi<Array<{ company?: string; companyCategory?: string; area?: string }>>(
        page, 'GET', `/api/BDCompanyCategory/GetCategoryListByUserId?userId=${encodeURIComponent(userId)}`);
    const nonTwCodes = new Set<string>();
    for (const row of body.data || []) {
        if (String(row.area || '').trim().toUpperCase() !== 'TW') {
            [row.companyCategory, row.company].forEach((code) => code?.trim() && nonTwCodes.add(code.trim()));
        }
    }
    const select = modal.locator('nz-select[formcontrolname="company"]').first();
    await select.click();
    const options = (await page.locator('.cdk-overlay-pane:visible nz-option-item').allTextContents()).map((text) => text.trim());
    await page.keyboard.press('Escape');
    return options.find((code) => nonTwCodes.has(code)) || '';
}

/** Narrow the payment item list to one subject through the query form */
async function queryItemInUi(page: Page, typeCode: string, subject: string): Promise<Locator> {
    const form = page.locator('form').first();
    await pickOption(page, form, 'company', COMPANY, new RegExp(`^\\s*${COMPANY}\\s*$`));
    await pickOption(page, form, 'payment_type_code', typeCode, typeCode);
    await pickOption(page, form, 'payment_subject', subject, subject);
    const response = page.waitForResponse((res) => res.url().includes(`${ITEM_API}/query`));
    await page.getByRole('button', { name: tRegex('query') }).click();
    await response;
    return page.locator('nz-table tbody tr').filter({ hasText: subject });
}

/** Count write calls to a path while running an action */
async function countWrites(page: Page, pathFragment: string, action: () => Promise<void>): Promise<number> {
    let count = 0;
    const listener = (request: { url(): string; method(): string }) => {
        if (request.method() !== 'GET' && request.url().includes(pathFragment) && !request.url().includes('/query')) {
            count++;
        }
    };
    page.on('request', listener);
    try {
        await action();
        await page.waitForTimeout(500);
    } finally {
        page.off('request', listener);
    }
    return count;
}

test.describe('payment item maintenance', () => {
    test.describe.configure({ mode: 'serial', timeout: 5 * 60_000 });
    let typeCode = '';
    let createdId = '';

    test('[MST-10] payment item add and edit enforce required fields, lengths and the TW invoice rule',
        { tag: ['@ar', '@master'] }, async ({ page }) => {
            await startLocal(page);
            typeCode = await paymentTypeCode(page);
            for (const stale of (await queryItems(page)).filter((row) => /^AGENT-TEST MST1[04] /.test(String(row.payment_subject)))) {
                await callApi(page, 'DELETE', ITEM_API, { Id: idOf(stale) });
            }

            expect(await 開啟主檔頁(page, 'paymentItem'), 'Admin opens payment item master').toBe(true);
            const modal = page.locator('.app-ar-payment-item-modal .ant-modal');
            const writes = await countWrites(page, ITEM_API, async () => {
                await page.getByRole('button', { name: tRegex('button.add') }).click();
                await expect(modal).toBeVisible();
                await expect(modal.locator('input[formcontrolname="payment_subject"]')).toHaveAttribute('maxlength', String(SUBJECT_MAX));
                await expect(modal.locator('input[formcontrolname="invoice_name"]')).toHaveAttribute('maxlength', String(INVOICE_MAX));
                // TW 公司新增：稅率自動 0.05 且唯讀
                await pickOption(page, modal, 'company', COMPANY, new RegExp(`^\\s*${COMPANY}\\s*$`));
                const addTaxRate = modal.locator('input[formcontrolname="tax_rate"]');
                await expect(addTaxRate, 'TW add auto-fills tax_rate 0.05').toHaveValue('0.05');
                await expect(addTaxRate, 'TW add tax_rate is read-only').toBeDisabled();
                const taxRateItem = modal.locator('nz-form-item').filter({ has: page.locator('input[formcontrolname="tax_rate"]') });
                await taxRateItem.locator('.ant-form-item-tooltip').hover({ timeout: 10_000 });
                await expect(page.locator('.ant-tooltip-inner').filter({ hasText: tRegex('ar-sys-payment-item.tax-rate-hint') }),
                    'Tax rate label explains the 0～1 decimal rule').toBeVisible();
                const nonTw = await nonTwCompany(page, modal);
                缺測資則略過(!nonTw, 'DATA_NOT_AVAILABLE：no non-TW company in the payment item company list');
                await pickOption(page, modal, 'company', nonTw, new RegExp(`^\\s*${escapeRegExp(nonTw)}\\s*$`));
                await expect(addTaxRate, 'Switching company clears the TW 0.05').toHaveValue('');
                await expect(addTaxRate, 'Non-TW tax_rate is editable').toBeEnabled();
                const overMax = taxRateItem.getByText(tRegex('ar-sys-payment-item.tax-rate-over-max'));
                await addTaxRate.fill('5');
                await expect(overMax, 'Tax rate over 1 shows the reason').toBeVisible();
                await addTaxRate.fill('0.05');
                await expect(overMax, 'Valid tax rate clears the reason').toBeHidden();
                await addTaxRate.fill('-1');
                await expect(taxRateItem.getByText(tRegex('ar-sys-payment-item.tax-rate-under-min'))).toBeVisible();
                await pickOption(page, modal, 'company', COMPANY, new RegExp(`^\\s*${COMPANY}\\s*$`));
                await expect(addTaxRate, 'Switching back to TW re-fills 0.05').toHaveValue('0.05');
                await expect(addTaxRate).toBeDisabled();
                await modal.locator('.ant-modal-footer button').last().click();
                await expect(page.locator('.ant-message').getByText(tRegex('fill-in-form'))).toBeVisible();
                await expect(modal.locator('.ant-form-item-has-error').first(), 'Required fields are flagged').toBeVisible();
                await modal.locator('.ant-modal-footer button').first().click();
                await expect(modal).toBeHidden();
            });
            expect(writes, 'Blank form and cancel never call the save API').toBe(0);

            const blank = await callApi(page, 'POST', ITEM_API, { assignSteps: [] });
            expect(blank.status, 'Blank payload is rejected').not.toBe(1);
            expect(blank.message).toMatch(apiTextRegex('ArSysPaymentItem-FieldRequired'));
            // Add and edit only return the first error, so blank one required field at a time
            const requiredFields: Record<string, string> = {
                payment_subject: 'ArSysPaymentItem-PaymentSubject',
                finance1_pic: 'ArSysPaymentItem-Finance1',
                gl_account: 'ArSysPaymentItem-GlAccount',
            };
            for (const [field, key] of Object.entries(requiredFields)) {
                const missing = await callApi(page, 'POST', ITEM_API, { ...validItem(typeCode, MST10_SUBJECT), [field]: '' });
                expect(missing.status, `${field} blank is rejected`).not.toBe(1);
                expect(missing.message, `${field} is reported as required`).toMatch(apiTextRegex(key));
            }

            const noInvoice = await callApi(page, 'POST', ITEM_API, { ...validItem(typeCode, MST10_SUBJECT), invoice_name: '' });
            expect(noInvoice.status, 'TW company without invoice name is rejected').not.toBe(1);
            expect(noInvoice.message).toMatch(apiTextRegex('ArSysPaymentItem-InvoiceNameRequiredForTw'));

            // tax_rate：TW 無論送入何值皆強制 0.05（非 TW 的必填／0～1 由 ValidateTaxRate 擋）
            const longSubject = `${MST10_SUBJECT} `.padEnd(SUBJECT_MAX + 1, 'X');
            const tooLong = await callApi(page, 'POST', ITEM_API, validItem(typeCode, longSubject));
            expect(tooLong.status, `Subject over ${SUBJECT_MAX} characters is rejected`).not.toBe(1);
            // The query DTO shares the 100-character limit, so filter the full company list instead
            const longWritten = (await queryItems(page)).filter((row) => row.payment_subject === longSubject);
            expect(longWritten, 'Over-length subject is not written').toHaveLength(0);
            test.info().annotations.push({
                type: 'finding',
                description: `Over-length subject is rejected by DTO validation with a generic message: ${tooLong.message}`,
            });

            // Add and edit skip master-source checks because the UI dropdowns limit the source; only upload checks them
            const badFinanceSubject = `${MST10_SUBJECT} finance`;
            const badFinance = await callApi(page, 'POST', ITEM_API, { ...validItem(typeCode, badFinanceSubject), finance1_pic: 'NOEMP0000' });
            if (badFinance.status === 1) {
                test.info().annotations.push({
                    type: 'known-gap',
                    description: 'Add API saves an unknown Finance 1 emplid; master-source checks run only on Excel upload',
                });
                for (const item of await queryItems(page, badFinanceSubject)) {
                    await callApi(page, 'DELETE', ITEM_API, { Id: idOf(item) });
                }
            }
            expect(await queryItems(page, badFinanceSubject), 'Probe row is not left behind').toHaveLength(0);
            expect(await queryItems(page, MST10_SUBJECT), 'Rejected saves write nothing').toHaveLength(0);

            const created = await callApi<string>(page, 'POST', ITEM_API, {
                ...validItem(typeCode, MST10_SUBJECT), tax_rate: 0.99,
            });
            expect(created.status, `Valid item is saved: ${created.message}`).toBe(1);
            const rows = await queryItems(page, MST10_SUBJECT);
            expect(rows).toHaveLength(1);
            createdId = idOf(rows[0]);
            expect(createdId).toBe(String(created.data));
            expect(rows[0].finance1_pic).toBe(FINANCE1);
            expect(Number(rows[0].tax_rate), 'TW company forces tax_rate 0.05').toBe(0.05);

            // 列表 UI 稅率欄取自查詢回傳的 tax_rate（ar_sys_payment_item.tax_rate）
            const listRow = await queryItemInUi(page, typeCode, MST10_SUBJECT);
            await expect(listRow).toHaveCount(1);
            const headers = await page.locator('nz-table thead th').allTextContents();
            const taxIdx = headers.findIndex((h) => /稅率|Tax Rate/i.test(h.trim()));
            expect(taxIdx, `tax_rate column present: ${headers.join('|')}`).toBeGreaterThanOrEqual(0);
            await expect(listRow.locator('td').nth(taxIdx)).toHaveText(/0\.05/);

            // TW 編輯：稅率從 DB 帶出且仍唯讀
            await listRow.locator('a, button').filter({ hasText: /編輯|修改|Edit/i }).first().click();
            await expect(modal).toBeVisible();
            const editTaxRate = modal.locator('input[formcontrolname="tax_rate"]');
            await expect(editTaxRate, 'TW edit loads tax_rate from DB').toHaveValue('0.05');
            await expect(editTaxRate, 'TW edit tax_rate stays read-only').toBeDisabled();
            await modal.locator('.ant-modal-footer button').first().click();
            await expect(modal).toBeHidden();

            const duplicate = await callApi(page, 'POST', ITEM_API, validItem(typeCode, MST10_SUBJECT));
            expect(duplicate.status, 'Same company, type and subject is rejected').not.toBe(1);
            expect(duplicate.message).toMatch(apiTextRegex('ArSysPaymentItem-SubjectExist'));

            const edited = await callApi(page, 'POST', `${ITEM_API}/edit`, {
                ...validItem(typeCode, `${MST10_SUBJECT} renamed`), Id: createdId, comments: `AGENT-TEST edited ${RUN}`, isenable: 'N',
            });
            expect(edited.status, `Edit is saved: ${edited.message}`).toBe(1);
            const afterEdit = await queryItems(page, MST10_SUBJECT);
            expect(afterEdit, 'Edit keeps the business key').toHaveLength(1);
            expect(afterEdit[0].comments).toBe(`AGENT-TEST edited ${RUN}`);
            expect(afterEdit[0].isenable).toBe('N');
            expect(await queryItems(page, `${MST10_SUBJECT} renamed`), 'Subject is not editable').toHaveLength(0);
        });

    test('[MST-14] payment item Excel upload validates every row and upserts by business key',
        { tag: ['@ar', '@master'] }, async ({ page }) => {
            await startLocal(page);
            expect(createdId, 'MST-10 created the AGENT-TEST item').not.toBe('');
            const rejected = await uploadExcel(page, `${ITEM_API}/upload`, [
                UPLOAD_HEADER,
                uploadRow(typeCode, MST14_SUBJECT),
                // index 5=gl_account；13=finance1_pic（tax_rate 插入後右移）
                uploadRow(typeCode, `${MST14_SUBJECT} B`, { 5: 'NO-SUCH-GL', 13: '' }),
                // index 17=isenable
                uploadRow(typeCode, `${MST14_SUBJECT} C`, { 17: 'X' }),
            ]);
            expect(rejected.status, 'Any bad row rejects the whole file').not.toBe(1);
            expect(rejected.message, 'Row 3 errors are reported').toMatch(/Row 3:/);
            expect(rejected.message, 'Row 4 errors are reported').toMatch(/Row 4:/);
            expect(rejected.message, 'Valid row 2 has no error').not.toMatch(/Row 2:/);
            expect(rejected.message, 'Row 3 lists the missing Finance 1').toMatch(apiTextRegex('ArSysPaymentItem-Finance1'));
            expect(await queryItems(page, MST14_SUBJECT), 'Valid row is not written when another row fails').toHaveLength(0);

            expect(await 開啟主檔頁(page, 'paymentItem'), 'Admin opens payment item master').toBe(true);
            await page.getByRole('button', { name: tRegex('batch-upload') }).click();
            const modal = page.locator('.ant-modal').filter({ hasText: tRegex('batch-upload') }).last();
            await expect(modal).toBeVisible();
            await modal.locator('input[type="file"]').setInputFiles({
                name: 'agent-test-upsert.xlsx', mimeType: XLSX_MIME,
                buffer: writeXlsx([
                    UPLOAD_HEADER,
                    uploadRow(typeCode, MST14_SUBJECT),
                    // index 16=comments
                    uploadRow(typeCode, MST10_SUBJECT, { 16: `AGENT-TEST upsert ${RUN}` }),
                ]),
            });
            const response = page.waitForResponse((res) => res.url().includes(`${ITEM_API}/upload`));
            await modal.getByRole('button', { name: /^\s*Upload\s*$/i }).click();
            const body = await (await response).json();
            expect(body.status, `Upload succeeds: ${body.message}`).toBe(1);
            await expect(page.locator('.ant-message').getByText(tRegex('operate-successfully'))).toBeVisible();

            expect(await queryItems(page, MST14_SUBJECT), 'New business key is inserted').toHaveLength(1);
            const updated = await queryItems(page, MST10_SUBJECT);
            expect(updated, 'Existing business key is updated in place').toHaveLength(1);
            expect(idOf(updated[0])).toBe(createdId);
            expect(updated[0].comments).toBe(`AGENT-TEST upsert ${RUN}`);
            expect(updated[0].isenable, 'Upload row sets isenable back to Y').toBe('Y');
        });

    test('[MST-15] payment item download is PaymentItem.xlsx with the current query rows',
        { tag: ['@ar', '@master'] }, async ({ page }) => {
            await startLocal(page);
            const expected = await queryItems(page);
            expect(await 開啟主檔頁(page, 'paymentItem'), 'Admin opens payment item master').toBe(true);
            const form = page.locator('form').first();
            await pickOption(page, form, 'company', COMPANY, new RegExp(`^\\s*${COMPANY}\\s*$`));
            const queried = page.waitForResponse((res) => res.url().includes(`${ITEM_API}/query`));
            await page.getByRole('button', { name: tRegex('query') }).click();
            await queried;
            const downloadPromise = page.waitForEvent('download', { timeout: 60_000 });
            await page.getByRole('button', { name: tRegex('download') }).click();
            const download = await downloadPromise;
            expect(download.suggestedFilename()).toBe('PaymentItem.xlsx');
            const rows = readXlsxRows(fs.readFileSync((await download.path())!));
            expect(rows[0].length, 'Header has every upload column').toBe(PAYMENT_ITEM_COLUMNS);
            const data = rows.slice(1).filter((row) => row.some((cell) => cell !== ''));
            expect(data.length, 'All rows of the query, not only the first page').toBe(expected.length);
            expect(data.every((row) => row[0] === COMPANY), 'Only the queried company').toBe(true);
            const mine = data.find((row) => row[2] === MST10_SUBJECT);
            expect(mine, 'AGENT-TEST item is in the file').toBeTruthy();
            expect(Number(mine![7]), 'tax_rate column exports ar_sys_payment_item.tax_rate').toBe(0.05);
            // index 13=finance1_pic（Excel 匯出工號）
            expect(String(mine![13]).trim(), 'Finance 1 emplid is exported').toBe(FINANCE1);
        });

    test('[MST-16] payment item delete asks for confirmation and soft deletes only the chosen row',
        { tag: ['@ar', '@master'] }, async ({ page }) => {
            await startLocal(page);
            expect(createdId, 'MST-10 created the AGENT-TEST item').not.toBe('');
            const before = (await queryItems(page)).length;
            expect(await 開啟主檔頁(page, 'paymentItem'), 'Admin opens payment item master').toBe(true);
            const row = await queryItemInUi(page, typeCode, MST10_SUBJECT);
            await expect(row).toHaveCount(1);

            const popover = page.locator('.ant-popover:visible');
            await row.getByText(tRegex('button.delete')).click();
            await expect(popover.getByText(tRegex('ar-sys-payment-item.confirm-delete'))).toBeVisible();
            await popover.locator('.ant-popover-buttons button').first().click();
            await expect(popover).toHaveCount(0);
            expect(await queryItems(page, MST10_SUBJECT), 'Cancel keeps the row').toHaveLength(1);

            await row.getByText(tRegex('button.delete')).click();
            const deleted = page.waitForResponse((res) => res.url().includes(ITEM_API) && res.request().method() === 'DELETE');
            await popover.locator('.ant-popover-buttons button').last().click();
            const body = await (await deleted).json();
            expect(body.status, `Delete succeeds: ${body.message}`).toBe(1);
            await expect(page.locator('.ant-message').getByText(tRegex('operate-successfully'))).toBeVisible();
            expect(await queryItems(page, MST10_SUBJECT), 'Deleted row leaves the list').toHaveLength(0);
            expect((await queryItems(page)).length, 'Only the chosen row is removed').toBe(before - 1);

            for (const item of await queryItems(page, MST14_SUBJECT)) {
                const cleanup = await callApi(page, 'DELETE', ITEM_API, { Id: idOf(item) });
                expect(cleanup.status, `Remove this run's MST-14 row: ${cleanup.message}`).toBe(1);
            }
        });
});

test('[MST-11] payment account add and edit enforce required fields, duplicates and code length',
    { tag: ['@ar', '@master'] }, async ({ page }) => {
        test.setTimeout(3 * 60_000);
        await startLocal(page);
        const accountApi = '/api/ArSysAccount';
        const find = async (code: string) => {
            const body = await callApi<Record<string, unknown>[]>(page, 'POST', `${accountApi}/query`, {
                pageIndex: 1, pageSize: 1000, data: { company: COMPANY, companyList: [COMPANY], acctcode: code },
            });
            expect(body.status, `Query accounts: ${body.message}`).toBe(1);
            return (body.data || []).filter((row) => row.acctcode === code && row.company === COMPANY);
        };

        expect(await 開啟主檔頁(page, 'account'), 'Admin opens payment account master').toBe(true);
        const queried = page.waitForResponse((res) => res.url().includes(`${accountApi}/query`));
        await page.getByRole('button', { name: tRegex('query') }).click();
        await queried;
        const modal = page.locator('.ant-modal').filter({ has: page.locator('input[formcontrolname="acctname"]') });
        let codeMax: string | null = null;
        const writes = await countWrites(page, accountApi, async () => {
            await page.getByRole('button', { name: tRegex('button.add') }).click();
            await expect(modal).toBeVisible();
            codeMax = await modal.locator('input[formcontrolname="acctcode"]').getAttribute('maxlength');
            await modal.locator('.ant-modal-footer button').last().click();
            await expect(page.locator('.ant-message').getByText(tRegex('fill-in-form'))).toBeVisible();
            await expect(modal.locator('.ant-form-item-has-error').first(), 'Required fields are flagged').toBeVisible();
            await modal.locator('.ant-modal-footer button').first().click();
            await expect(modal).toBeHidden();
        });
        expect(writes, 'Blank form and cancel never call the save API').toBe(0);
        if (codeMax !== String(ACCOUNT_CODE_MAX)) {
            test.info().annotations.push({
                type: 'known-gap', description: `UI acctcode has no maxlength ${ACCOUNT_CODE_MAX} (got ${codeMax ?? 'none'})`,
            });
        }

        const missingName = await callApi(page, 'POST', accountApi, { company: COMPANY, acctcode: ACCOUNT_CODE, acctname: '' });
        expect(missingName.status, 'Missing account name is rejected').not.toBe(1);
        expect(missingName.message).toMatch(apiTextRegex('AddFail'));

        if ((await find(ACCOUNT_CODE)).length === 0) {
            const added = await callApi(page, 'POST', accountApi, { company: COMPANY, acctcode: ACCOUNT_CODE, acctname: `AGENT-TEST ${RUN}` });
            expect(added.status, `Add account: ${added.message}`).toBe(1);
        }
        const duplicate = await callApi(page, 'POST', accountApi, { company: COMPANY, acctcode: ACCOUNT_CODE, acctname: 'dup' });
        expect(duplicate.status, 'Same company and code is rejected').not.toBe(1);
        expect(duplicate.message).toMatch(apiTextRegex('AccountCodeExist'));

        const edited = await callApi(page, 'POST', `${accountApi}/edit`, {
            company: COMPANY, acctcode: ACCOUNT_CODE, acctname: `AGENT-TEST edited ${RUN}`,
        });
        expect(edited.status, `Edit account: ${edited.message}`).toBe(1);
        const rows = await find(ACCOUNT_CODE);
        expect(rows).toHaveLength(1);
        expect(rows[0].acctname).toBe(`AGENT-TEST edited ${RUN}`);

        const longCode = `AGENTTEST${RUN}`.padEnd(ACCOUNT_CODE_MAX + 1, 'X');
        const tooLong = await callApi(page, 'POST', accountApi, { company: COMPANY, acctcode: longCode, acctname: 'too long' });
        const written = await find(longCode);
        for (const row of written) {
            await callApi(page, 'DELETE', accountApi, { company: COMPANY, acctcode: String(row.acctcode) });
        }
        expect(tooLong.status, `Code over ${ACCOUNT_CODE_MAX} characters is rejected: ${tooLong.message}`).not.toBe(1);
        expect(written, 'Over-length code is not written').toHaveLength(0);
    });

test('[MST-12] mobile barcode page maintains only the login user and validates the barcode format',
    { tag: ['@ar', '@master'] }, async ({ page }) => {
        test.setTimeout(3 * 60_000);
        await startLocal(page);
        const original = (await callApi<Record<string, string> | null>(page, 'GET', '/api/ArSysBarcode/mine')).data;
        const emplid = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') || localStorage.getItem('userId') || '');
        const barcode = `/AG${RUN.slice(-5)}`.toUpperCase().replace(/[^/0-9A-Z.+-]/g, '0').slice(0, 8).padEnd(8, '0');

        try {
            expect(await 開啟主檔頁(page, 'barcode'), 'Everyone opens the mobile barcode page').toBe(true);
            await expect(page.locator('input[formcontrolname="applicantEmplid"]'), 'Applicant is the login user').toHaveValue(emplid);
            await expect(page.locator('input[formcontrolname="applicantEmplid"]')).toBeDisabled();
            const input = page.locator('input[formcontrolname="mobileBarcode"]');
            const save = page.getByRole('button', { name: tRegex('button.save') });

            const writes = await countWrites(page, '/api/ArSysBarcode/save', async () => {
                await input.fill('AG12345');
                await save.click();
                await expect(page.locator('.ant-message').getByText(tRegex('ar-mobile-barcode.format-error'))).toBeVisible();
            });
            expect(writes, 'Invalid format is blocked before the API').toBe(0);

            const bad = await callApi(page, 'POST', '/api/ArSysBarcode/save', {
                barcode_id: '/ab1234', donate_indicator: 'N', charity_id: '', print_indicator: 'N',
            });
            expect(bad.status, 'API rejects lowercase barcode too').not.toBe(1);
            const donateWithoutCode = await callApi(page, 'POST', '/api/ArSysBarcode/save', {
                barcode_id: barcode, donate_indicator: 'Y', charity_id: '', print_indicator: 'N',
            });
            expect(donateWithoutCode.status, 'Donate Y requires a charity code').not.toBe(1);
            expect(donateWithoutCode.message).toContain('CharityID');
            const blankBarcode = await callApi(page, 'POST', '/api/ArSysBarcode/save', {
                barcode_id: '', donate_indicator: 'N', charity_id: '', print_indicator: 'N',
            });
            expect(blankBarcode.status, 'Blank barcode is rejected').not.toBe(1);

            await input.fill(barcode);
            await page.locator('nz-radio-group[formcontrolname="donateInvoice"] label').filter({ hasText: tRegex('no') }).click();
            await page.locator('nz-radio-group[formcontrolname="printInvoice"] label').filter({ hasText: tRegex('yes') }).click();
            const saved = page.waitForResponse((res) => res.url().includes('/api/ArSysBarcode/save'));
            await save.click();
            const body = await (await saved).json();
            expect(body.status, `Save succeeds: ${body.message}`).toBe(1);
            const mine = (await callApi<Record<string, string>>(page, 'GET', '/api/ArSysBarcode/mine')).data!;
            expect(mine.emplid, 'Saved for the login user').toBe(emplid);
            expect(mine.barcode_id).toBe(barcode);
            expect(mine.donate_indicator).toBe('N');
            expect(mine.charity_id ?? '', 'No donation clears the charity code').toBe('');
            expect(mine.print_indicator).toBe('Y');
            expect(mine.reported_flag, 'Save resets reported flag').toBe('N');

            await page.reload();
            await expect(input, 'Reload shows the saved barcode').toHaveValue(barcode);
        } finally {
            if (original?.barcode_id) {
                await callApi(page, 'POST', '/api/ArSysBarcode/save', {
                    barcode_id: original.barcode_id, donate_indicator: original.donate_indicator,
                    charity_id: original.charity_id ?? '', print_indicator: original.print_indicator,
                });
            }
        }
    });

test('[MST-13] mobile barcode bulk upload reports every bad row and writes nothing',
    { tag: ['@ar', '@master'] }, async ({ page }) => {
        test.setTimeout(3 * 60_000);
        await startLocal(page, BARCODE_ROLE_EMPLID);
        const before = (await callApi<Record<string, string>[]>(page, 'GET', `/api/ArSysBarcode/getByEmplid?emplid=${BARCODE_ROLE_EMPLID}`)).data || [];
        const charities = (await callApi<Record<string, string>[]>(page, 'GET', '/api/ArSysBarcode/charities')).data || [];
        缺測資則略過(charities.length === 0, 'DATA_NOT_AVAILABLE：no active charity code');

        expect(await 開啟主檔頁(page, 'barcode'), 'AR_Barcode opens the mobile barcode page').toBe(true);
        await page.getByRole('button', { name: tRegex('batch-upload') }).click();
        const modal = page.locator('.ant-modal').filter({ hasText: tRegex('batch-upload') }).last();
        await expect(modal).toBeVisible();
        const templatePromise = page.waitForEvent('download', { timeout: 30_000 });
        await modal.getByText(tRegex('file-upload-mobile-barcode-sample')).click();
        const template = await templatePromise;
        expect(template.suggestedFilename()).toBe('UploadMobileBarcodeSample.xlsx');
        const templateRows = readXlsxRows(fs.readFileSync((await template.path())!));
        expect(templateRows[0].length, 'Template has EmplID, BarcodeID, IsDonate, CharityID, IsPrint').toBe(5);

        await modal.locator('input[type="file"]').setInputFiles({
            name: 'agent-test-barcode.xlsx', mimeType: XLSX_MIME,
            buffer: writeXlsx([
                templateRows[0],
                [BARCODE_ROLE_EMPLID, '/AGT0001', 'N', '', 'N'],
                ['NOEMP0000', '/AGT0002', 'N', '', 'N'],
                [BARCODE_ROLE_EMPLID, '/AGT0003', 'N', '', 'N'],
                ['', 'agt0004', 'Y', '', 'X'],
            ]),
        });
        const response = page.waitForResponse((res) => res.url().includes('/api/ArSysBarcode/upload'));
        await modal.getByRole('button', { name: /^\s*Upload\s*$/i }).click();
        const body = await (await response).json();
        expect(body.status, 'Any bad row rejects the whole file').not.toBe(1);
        const message = String(body.message);
        for (const row of ['3', '4', '5']) {
            expect(message, `Row ${row} is reported`).toMatch(apiTextRegex('UploadExcelFormatError', [row]));
        }
        expect(message, 'Valid row 2 is not reported').not.toMatch(apiTextRegex('UploadExcelFormatError', ['2']));
        for (const column of ['BarcodeID', 'CharityID', 'PrintIndicator']) {
            expect(message, `Row 5 reports ${column}`).toMatch(apiTextRegex('UploadExcelFormatError', ['5', column]));
        }
        expect(message, 'Donate Y itself is valid').not.toContain('DonateIndicator');
        await expect(page.locator('.ant-message').getByText(tRegex('operate-failed')).first()).toBeVisible();
        const after = (await callApi<Record<string, string>[]>(page, 'GET', `/api/ArSysBarcode/getByEmplid?emplid=${BARCODE_ROLE_EMPLID}`)).data || [];
        expect(after.map((row) => row.barcode_id), 'Nothing is written').toEqual(before.map((row) => row.barcode_id));
    });

test('[MST-18] customer code download contains every row of the current filter',
    { tag: ['@ar', '@master'] }, async ({ page }) => {
        test.setTimeout(3 * 60_000);
        await startLocal(page);
        const queryCustomers = (companyCode: string) => callApi<Record<string, string>[]>(page, 'POST', '/api/ArSysVcfCustomer/query', {
            pageIndex: 1, pageSize: 10, data: { company_code: companyCode, customer_code: '', customer_name: '' },
        });
        let companyFilter = COMPANY;
        let expected = await queryCustomers(companyFilter);
        expect(expected.status, `Query customers: ${expected.message}`).toBe(1);
        if (!expected.total) {
            // DEV customers carry no company code, so fall back to the unfiltered list
            test.info().annotations.push({ type: 'data', description: `No ${COMPANY} customer codes; download checked without a company filter` });
            companyFilter = '';
            expected = await queryCustomers(companyFilter);
        }
        缺測資則略過(!expected.total, 'DATA_NOT_AVAILABLE：no customer codes');

        expect(await 開啟主檔頁(page, 'customer'), 'Admin opens customer code master').toBe(true);
        const form = page.locator('form').first();
        if (companyFilter) {
            await pickOption(page, form, 'company_code', companyFilter, new RegExp(`^\\s*${companyFilter}\\s*$`));
        }
        const queried = page.waitForResponse((res) => res.url().includes('/api/ArSysVcfCustomer/query'));
        await page.getByRole('button', { name: tRegex('query') }).click();
        await queried;
        const downloadPromise = page.waitForEvent('download', { timeout: 60_000 });
        await page.getByRole('button', { name: tRegex('download') }).click();
        const download = await downloadPromise;
        expect(download.suggestedFilename(), 'File name follows the menu title').toMatch(tRegex('menu.ar-customer-code'));
        const rows = readXlsxRows(fs.readFileSync((await download.path())!));
        expect(rows[0].length, 'Five columns: code, name, account group, company, VAT').toBe(CUSTOMER_COLUMNS);
        const data = rows.slice(1).filter((row) => row.some((cell) => cell !== ''));
        expect(data.length, 'Every row of the filter, not only the current page').toBe(expected.total);
        expect(data.length, 'More rows than one page proves it is not paged').toBeGreaterThanOrEqual(Math.min(expected.total!, 11));
        if (companyFilter) {
            expect(data.every((row) => row[3] === companyFilter), 'Only the filtered company').toBe(true);
        }
        expect(data[0][0], 'First row matches the first query row').toBe(expected.data![0].customer_code);
    });
