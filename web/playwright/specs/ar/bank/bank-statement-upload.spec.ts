import * as fs from 'fs';
import { expect, Locator, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { apiTextRegex } from '../../../utils/api-i18n';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tAll, tRegex } from '../../../utils/i18n';
import { readXlsxRows, writeXlsx } from '../../../utils/xlsx';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const PAGE_PATH = '/ers/ar-bank-stmt';
const STMT_API = '/api/ArBankStmt';
const COMPANY = 'WHQ';
const RUN = Date.now().toString(36).toUpperCase();
const ORDER_PREFIX = `AGENT-TEST-QR-BNK-${RUN}`;
const UPLOAD_ROWS = 4;
const PAGE_SIZE = 10;
const XLSX_MIME = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';
/** Statement date far from current slips so Paid statement pickers never offer these rows */
const STMT_DATE = '2026/01/15';

/** Upload columns in ArBankStmtQrQueryDto order */
const QR_UPLOAD_COLUMNS = [
    'stmtDate', 'txnTime', 'terminalId', 'icbcOrderNo', 'thirdPartyOrderNo', 'merchantOrderNo',
    'txnType', 'payType', 'payMethod', 'merchantExtra', 'payerBank', 'dcFlag', 'cardNo',
    'merchantCustomData', 'totalAmount', 'paidAmount', 'feeAmount', 'installmentFee',
    'creditAmount', 'bonusIncome', 'bonusExpense', 'couponAmount',
];

/** Data columns per statement type with one column only that type shows */
const STMT_TYPES = [
    { type: 'qr', label: 'ArBankStmt_qr', columns: 25, own: 'merchantOrderNo' },
    { type: 'icbc', label: 'ArBankStmt_icbc', columns: 16, own: 'purpose' },
    { type: 'ccb', label: 'ArBankStmt_ccb', columns: 19, own: 'corpSeqNo' },
    { type: 'unified', label: 'ArBankStmt_unified', columns: 14, own: 'payerName' },
] as const;

/** Download columns: #, 22 statement fields, RNO, Status, Company */
const QR_DOWNLOAD_COLUMNS = 26;

type ApiBody<T = unknown> = { status?: number; message?: string; data?: T; total?: number };
type QrRow = Record<string, unknown> & { id: string; status: string; company: string; merchantOrderNo: string; rno?: string };

/** Guard against pointing the suite to anything other than local DEV, then act as the default admin persona */
async function startLocal(page: Page): Promise<void> {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await page.goto('/ers/home');
    expect(new URL(page.url()).hostname, 'Only local DEV UI is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await 切換用戶(page, getSwitchUserKeyword());
}

/** JSON call against the local API with the browser session */
async function callApi<T = unknown>(page: Page, path: string, data: unknown): Promise<ApiBody<T>> {
    const response = await page.request.post(`${apiBase}${path}`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' }, data,
    });
    expect(response.ok(), `POST ${path} HTTP ${response.status()}`).toBeTruthy();
    return (await response.json()) as ApiBody<T>;
}

/** QR statement rows of the test company through the query API */
async function queryQr(page: Page, status = '', pageSize = 1000): Promise<ApiBody<{ arBankStmtQr?: QrRow[] }>> {
    const body = await callApi<{ arBankStmtQr?: QrRow[] }>(page, `${STMT_API}/query`, {
        pageIndex: 1, pageSize, data: { companyList: [COMPANY], stmtType: 'qr', status, rno: '' },
    });
    expect(body.status, `Query QR statements: ${body.message}`).toBe(1);
    return body;
}

/** This run's uploaded rows keyed by merchant order number */
async function ownRows(page: Page): Promise<QrRow[]> {
    const rows = (await queryQr(page)).data?.arBankStmtQr || [];
    return rows.filter((row) => String(row.merchantOrderNo).startsWith(ORDER_PREFIX))
        .sort((a, b) => String(a.merchantOrderNo).localeCompare(String(b.merchantOrderNo)));
}

/** Set status through the API the page uses for exempt */
async function updateStatus(page: Page, ids: string[]): Promise<ApiBody> {
    return await callApi(page, `${STMT_API}/update-status`, { ids, newStatus: 'exempt', stmtType: 'qr' });
}

/** Merchant order number of one uploaded row */
function orderNo(index: number): string {
    return `${ORDER_PREFIX}-${index}`;
}

/** QR upload workbook with this run's rows */
function qrWorkbook(): Buffer {
    const rows = Array.from({ length: UPLOAD_ROWS }, (_, i) => {
        const merchantOrderNo = orderNo(i + 1);
        const amount = String(100 + i);
        const values: Record<string, string> = {
            stmtDate: STMT_DATE, txnTime: `${STMT_DATE} 10:0${i}:00`, terminalId: 'AGENT-TEST-T01',
            icbcOrderNo: `${merchantOrderNo}-ICBC`, thirdPartyOrderNo: `${merchantOrderNo}-3RD`, merchantOrderNo,
            txnType: 'SALE', payType: 'QR', payMethod: 'QR', merchantExtra: 'AGENT-TEST', payerBank: 'AGENT-TEST BANK',
            dcFlag: 'C', cardNo: '', merchantCustomData: 'AGENT-TEST', totalAmount: amount, paidAmount: amount,
            feeAmount: '0', installmentFee: '0', creditAmount: amount, bonusIncome: '0', bonusExpense: '0', couponAmount: '0',
        };
        return QR_UPLOAD_COLUMNS.map((column) => values[column]);
    });
    return writeXlsx([QR_UPLOAD_COLUMNS, ...rows]);
}

/** UI message regex for keys that carry {n} placeholders */
function tPattern(key: string): RegExp {
    const parts = tAll(key).map((text) => text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&').replace(/\\\{\d+\\\}/g, '.*'));
    return new RegExp(parts.join('|'), 'i');
}

/** Whole-text UI regex so Posted never matches Unposted */
function tExact(key: string): RegExp {
    const parts = tAll(key).map((text) => text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&'));
    return new RegExp(`^\\s*(${parts.join('|')})\\s*$`, 'i');
}

/** Pick an option of a plain nz-select */
async function pickOption(page: Page, scope: Locator, control: string, option: string | RegExp): Promise<void> {
    await scope.locator(`nz-select[formcontrolname="${control}"]`).first().click();
    const exact = typeof option === 'string' ? new RegExp(`^\\s*${option}\\s*$`) : option;
    const item = page.locator('.cdk-overlay-pane:visible nz-option-item').filter({ hasText: exact }).first();
    await expect(item, `${control} option ${String(option)}`).toBeVisible({ timeout: 15_000 });
    await item.click();
}

/** Visible option texts of a plain nz-select, closing the dropdown afterwards */
async function optionTexts(page: Page, scope: Locator, control: string): Promise<string[]> {
    const select = scope.locator(`nz-select[formcontrolname="${control}"]`).first();
    await select.click();
    const items = page.locator('.cdk-overlay-pane:visible nz-option-item');
    await expect(items.first()).toBeVisible({ timeout: 15_000 });
    const texts = (await items.allInnerTexts()).map((text) => text.trim());
    await select.click();
    await expect(items).toHaveCount(0);
    return texts;
}

/** Open the bank statement page and wait for the query form */
async function openPage(page: Page): Promise<Locator> {
    await page.goto(PAGE_PATH);
    const form = page.locator('form').first();
    await expect(form.locator('nz-select[formcontrolname="stmtType"]')).toBeVisible({ timeout: 30_000 });
    return form;
}

/** Query through the page and return the API body */
async function queryInUi(page: Page, form: Locator, type: string, status?: RegExp): Promise<ApiBody<Record<string, QrRow[]>>> {
    await pickOption(page, form, 'company', COMPANY);
    const typeEntry = STMT_TYPES.find((entry) => entry.type === type)!;
    await pickOption(page, form, 'stmtType', tRegex(typeEntry.label));
    if (status) {
        await pickOption(page, form, 'status', status);
    }
    const response = page.waitForResponse((res) => res.url().includes(`${STMT_API}/query`));
    await form.getByRole('button', { name: tRegex('query') }).click();
    return (await (await response).json()) as ApiBody<Record<string, QrRow[]>>;
}

/** Count requests to a path while running an action */
async function countRequests(page: Page, pathFragment: string, action: () => Promise<void>): Promise<number> {
    let count = 0;
    const listener = (request: { url(): string }) => {
        if (request.url().includes(pathFragment)) {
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

/** Data rows of the statement table that contain a text */
function tableRow(page: Page, text: string): Locator {
    return page.locator('nz-table tbody tr').filter({ hasText: text });
}

/** Header texts of the statement table without the scrollbar cell */
async function headerTexts(page: Page): Promise<string[]> {
    const cells = page.locator('nz-table .ant-table-thead').first().locator('th:not(.ant-table-cell-scrollbar)');
    return (await cells.allInnerTexts()).map((text) => text.trim());
}

test.describe('bank statement upload', () => {
    test.describe.configure({ mode: 'serial', timeout: 5 * 60_000 });

    test('[BNK-01] supported statement upload creates unposted rows and the unified template is in English',
        { tag: ['@ar', '@bank'] }, async ({ page }) => {
            await startLocal(page);
            await openPage(page);
            await page.locator('.operation-button').getByRole('button', { name: tRegex('upload') }).click();
            const modal = page.locator('.ant-modal').filter({ has: page.locator('nz-select[formcontrolname="currency"], nz-upload') });
            await expect(modal).toBeVisible();
            const ok = modal.locator('.ant-modal-footer button').last();

            const blankUploads = await countRequests(page, `${STMT_API}/upload`, async () => {
                await ok.click();
                await expect(page.locator('.ant-message').getByText(tRegex('required-Fields-excelFile')).first()).toBeVisible();
            });
            expect(blankUploads, 'Company is required before any upload').toBe(0);

            const currency = modal.locator('nz-select[formcontrolname="currency"]');
            await pickOption(page, modal, 'stmtType', tRegex('ArBankStmt_unified'));
            await expect(currency, 'Unified statements ask for a currency').toBeVisible();
            await pickOption(page, modal, 'stmtType', tRegex('ArBankStmt_ccb'));
            await expect(currency, 'CCB statements ask for a currency').toBeVisible();
            await pickOption(page, modal, 'stmtType', tRegex('ArBankStmt_icbc'));
            await expect(currency, 'ICBC statements carry no currency').toBeHidden();

            const template = modal.getByText(tRegex('downloadTemplate'));
            for (const entry of STMT_TYPES) {
                await pickOption(page, modal, 'stmtType', tRegex(entry.label));
                const href = await template.getAttribute('href');
                expect(href, `${entry.type} has its own template`).toBe(`assets/file/ar-bank-stmt-template-${entry.type}.xlsx`);
                const bytes = await page.evaluate(async (url) => Array.from(new Uint8Array(await (await fetch(url)).arrayBuffer())), href!);
                const header = readXlsxRows(Buffer.from(bytes))[0] || [];
                expect(header.length, `${entry.type} template has a header row`).toBeGreaterThan(0);
                if (entry.type === 'unified') {
                    expect(header.filter((cell) => cell !== '').every((cell) => /^[\x20-\x7E]+$/.test(cell)),
                        `Unified template titles are English: ${header.join(' | ')}`).toBe(true);
                }
            }

            await pickOption(page, modal, 'company', COMPANY);
            await pickOption(page, modal, 'stmtType', tRegex('ArBankStmt_qr'));
            const fileInput = modal.locator('input[type="file"]');
            const wrongName = await countRequests(page, `${STMT_API}/upload`, async () => {
                await fileInput.setInputFiles({ name: 'agent-test-bnk.xlsx', mimeType: XLSX_MIME, buffer: qrWorkbook() });
                await ok.click();
                await expect(page.locator('.ant-message').getByText(tPattern('tips.attach-required')).first()).toBeVisible();
            });
            expect(wrongName, 'A file name without the statement type is stopped before the API').toBe(0);

            await fileInput.setInputFiles({ name: `agent-test-bnk-qr-${RUN}.xlsx`, mimeType: XLSX_MIME, buffer: qrWorkbook() });
            const uploaded = page.waitForResponse((res) => res.url().includes(`${STMT_API}/upload`));
            await ok.click();
            const body = await (await uploaded).json();
            expect(body.status, `Upload succeeds: ${body.message}`).toBe(1);
            expect(String(body.message)).toContain(String(UPLOAD_ROWS));
            await expect(page.locator('.ant-message').getByText(tRegex('save-successfully')).first()).toBeVisible();
            await expect(modal).toBeHidden();

            const rows = await ownRows(page);
            expect(rows.map((row) => row.merchantOrderNo), 'Every uploaded row is stored').toEqual(
                Array.from({ length: UPLOAD_ROWS }, (_, i) => orderNo(i + 1)));
            for (const row of rows) {
                expect(row.status, `${row.merchantOrderNo} starts unposted`).toBe('unposted');
                expect(row.company, `${row.merchantOrderNo} belongs to the chosen company`).toBe(COMPANY);
                expect(row.rno ?? '', `${row.merchantOrderNo} is not bound to a slip`).toBe('');
            }
        });

    test('[BNK-02] query needs company and type, has no ALL option and switches columns by type',
        { tag: ['@ar', '@bank'] }, async ({ page }) => {
            await startLocal(page);
            const form = await openPage(page);

            const companies = await optionTexts(page, form, 'company');
            expect(companies, 'Company list comes from the login user permissions').toContain(COMPANY);
            expect(companies.some((text) => /^all$/i.test(text)), 'No ALL company option').toBe(false);
            const types = await optionTexts(page, form, 'stmtType');
            expect(types, 'Exactly the four statement types').toHaveLength(STMT_TYPES.length);
            expect(types.some((text) => /^all$/i.test(text)), 'No ALL type option').toBe(false);

            await form.locator('nz-select[formcontrolname="company"]').hover();
            await form.locator('nz-select[formcontrolname="company"] .ant-select-clear').click();
            const blankQueries = await countRequests(page, `${STMT_API}/query`, async () => {
                await form.getByRole('button', { name: tRegex('query') }).click();
                await expect(page.locator('.ant-message').getByText(tRegex('required-Fields-excelFile')).first()).toBeVisible();
            });
            expect(blankQueries, 'Company is required before querying').toBe(0);

            for (const entry of STMT_TYPES) {
                const body = await queryInUi(page, form, entry.type);
                expect(body.status, `${entry.type} query: ${body.message}`).toBe(1);
                const headers = await headerTexts(page);
                expect(headers, `${entry.type} shows checkbox, ${entry.columns} columns and action`).toHaveLength(entry.columns + 2);
                expect(headers.some((text) => tRegex(entry.own).test(text)), `${entry.type} shows ${entry.own}`).toBe(true);
                for (const other of STMT_TYPES.filter((item) => item.type !== entry.type)) {
                    expect(headers.some((text) => tRegex(other.own).test(text)), `${entry.type} hides ${other.own}`).toBe(false);
                }
                const list = Object.values(body.data || {}).find((value) => Array.isArray(value)) as QrRow[] | undefined;
                for (const row of list || []) {
                    expect(row.company, `${entry.type} rows stay in the chosen company`).toBe(COMPANY);
                }
                const total = body.total ?? 0;
                expect((list || []).length, `${entry.type} returns one page only`).toBeLessThanOrEqual(PAGE_SIZE);
                if (entry.type === 'qr') {
                    缺測資則略過(total <= PAGE_SIZE, `DATA_NOT_AVAILABLE：${COMPANY} QR has ${total} rows, paging needs more than ${PAGE_SIZE}`);
                    expect((list || []).length, 'QR first page is full').toBe(PAGE_SIZE);
                    await expect(page.locator('nz-table').getByText(new RegExp(`\\b${total}\\b`)).first(), 'Total shows every match').toBeVisible();
                }
            }
        });

    test('[BNK-03] download contains every row of the query, not only the current page',
        { tag: ['@ar', '@bank'] }, async ({ page }) => {
            await startLocal(page);
            const form = await openPage(page);
            const body = await queryInUi(page, form, 'qr');
            const total = body.total ?? 0;
            缺測資則略過(total <= PAGE_SIZE, `DATA_NOT_AVAILABLE：${COMPANY} QR has ${total} rows, needs more than one page`);

            const downloadPromise = page.waitForEvent('download', { timeout: 60_000 });
            await page.locator('.operation-button').getByRole('button', { name: tRegex('download') }).click();
            const download = await downloadPromise;
            expect(download.suggestedFilename()).toBe('ar-bank-stmt-qr.xlsx');
            const rows = readXlsxRows(fs.readFileSync((await download.path())!));
            expect(rows[0], 'Header: #, statement fields, RNO, Status, Company').toHaveLength(QR_DOWNLOAD_COLUMNS);
            const data = rows.slice(1).filter((row) => row.some((cell) => cell !== ''));
            expect(data.length, `All ${total} rows, not the ${PAGE_SIZE}-row page`).toBe(total);
            expect(data.every((row) => row[QR_DOWNLOAD_COLUMNS - 1] === COMPANY), 'Only the chosen company').toBe(true);
            const own = data.filter((row) => row[6]?.startsWith(ORDER_PREFIX));
            expect(own, 'This run uploaded rows are in the file').toHaveLength(UPLOAD_ROWS);
        });

    test('[BNK-04] only unposted rows can be set to exempt, single and batch both confirm first',
        { tag: ['@ar', '@bank'] }, async ({ page }) => {
            await startLocal(page);
            const rows = await ownRows(page);
            缺測資則略過(rows.length !== UPLOAD_ROWS, `DATA_NOT_AVAILABLE：BNK-01 rows of run ${RUN} are missing`);
            const posted = ((await queryQr(page, 'posted')).data?.arBankStmtQr || [])[0];
            缺測資則略過(!posted, `DATA_NOT_AVAILABLE：no posted ${COMPANY} QR statement`);
            const statusOf = async (id: string) => {
                const all = (await queryQr(page)).data?.arBankStmtQr || [];
                return all.find((row) => row.id === id)?.status;
            };

            const form = await openPage(page);
            await queryInUi(page, form, 'qr');
            const single = tableRow(page, orderNo(1));
            await expect(single, 'Newest upload is on the first page').toHaveCount(1);
            const popconfirm = page.locator('.ant-popover:visible');

            const cancelled = await countRequests(page, `${STMT_API}/update-status`, async () => {
                await single.locator('td').last().locator('a').click();
                await expect(popconfirm).toBeVisible();
                await popconfirm.locator('.ant-popover-buttons button').first().click();
                await expect(popconfirm).toBeHidden();
            });
            expect(cancelled, 'Cancel in the confirm keeps the row unchanged').toBe(0);
            expect(await statusOf(rows[0].id)).toBe('unposted');

            let updated = page.waitForResponse((res) => res.url().includes(`${STMT_API}/update-status`));
            await single.locator('td').last().locator('a').click();
            await popconfirm.locator('.ant-popover-buttons button').last().click();
            expect((await (await updated).json()).status, 'Single exempt succeeds').toBe(1);
            await expect.poll(() => statusOf(rows[0].id)).toBe('exempt');
            await expect(single.locator('nz-tag')).toHaveText(tExact('ar_exempt'));
            await expect(single.locator('label[nz-checkbox]').first(), 'Exempt row cannot be selected').toHaveClass(/ant-checkbox-wrapper-disabled/);
            await expect(single.locator('td').last().locator('a'), 'Exempt row has no exempt action').toHaveCSS('pointer-events', 'none');

            for (const index of [2, 3]) {
                await tableRow(page, orderNo(index)).locator('label[nz-checkbox]').first().click();
            }
            const batch = page.locator('.operation-button button').filter({ hasText: tRegex('ar_exempt') });
            await expect(batch, 'Batch button counts the selection').toContainText('2');
            updated = page.waitForResponse((res) => res.url().includes(`${STMT_API}/update-status`));
            await batch.click();
            await expect(popconfirm).toBeVisible();
            await popconfirm.locator('.ant-popover-buttons button').last().click();
            expect((await (await updated).json()).status, 'Batch exempt succeeds').toBe(1);
            for (const row of rows.slice(1, 3)) {
                await expect.poll(() => statusOf(row.id), `${row.merchantOrderNo} becomes exempt`).toBe('exempt');
            }

            await queryInUi(page, form, 'qr', tExact('ar_posted'));
            const postedRow = page.locator('nz-table tbody tr').filter({ has: page.locator('nz-tag') }).first();
            await expect(postedRow.locator('label[nz-checkbox]').first(), 'Posted row cannot be selected').toHaveClass(/ant-checkbox-wrapper-disabled/);
            await expect(postedRow.locator('td').last().locator('a'), 'Posted row has no exempt action').toHaveCSS('pointer-events', 'none');

            const onlyUnposted = apiTextRegex('ArBankStmt-OnlyUnpostedExempt');
            const cases: Array<[string, string[]]> = [
                ['posted row', [posted.id]],
                ['exempt row', [rows[0].id]],
                ['unposted with posted row', [rows[3].id, posted.id]],
                ['unknown id', ['00000000-0000-0000-0000-000000000001']],
            ];
            for (const [name, ids] of cases) {
                const rejected = await updateStatus(page, ids);
                expect(rejected.status, `API rejects ${name}`).not.toBe(1);
                expect(rejected.message, `${name} explains the rule`).toMatch(onlyUnposted);
            }
            expect(await statusOf(posted.id), 'Posted row stays posted').toBe('posted');
            expect(await statusOf(rows[3].id), 'Mixed request changes nothing').toBe('unposted');
        });
});
