import * as fs from 'fs';
import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { loadRnoLedger } from '../../../utils/rno-ledger';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟繳款列表頁 } from '../../../steps/ar/query';
import { 切換至工號 } from '../../../steps/ar/carry';

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const COMPANY = 'WHQ';
const CREDIT = '50';
const QUERY_API = '/api/ArAccountReport/query';
const DETAIL_API = '/api/ArAccountReport/detail';
const APPROVED_SOURCES = ['進入會計一關產生入帳明細', 'CRY group10 fixture after Finance 1 approve'];
const PRE_FINANCE1_SOURCES = ['CRY-42 invite after fixture', 'CRY group10 carry fixture'];
const DETAIL_HEADERS = ['Posting Key', 'Account Number', 'Amount In Local Currency', 'Line Text', 'Reference 3'];
const XLSX_SIGNATURE = 'PK';

type ReportRow = {
    carryNo: string; rno: string; acctant?: string | null; amount: number; signTime?: string | null; postStatus?: string;
};
type ReportDetail = { postKey?: string | number; actamt1?: string | number; rno?: string };
type ReportFixture = { rno: string; carryNo: string; acctant: string };

/** Guard against pointing the suite to anything other than local DEV */
function startLocal(): void {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
}

/** Switch identity; a second home navigation right after the first one breaks the MSAL redirect handling */
async function switchTo(page: Page, emplid: string): Promise<void> {
    await 切換至工號(page, emplid);
    expect(new URL(page.url()).hostname, 'Only local DEV UI is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
}

/** Report list through the same API the page uses; acctant null means no accountant filter */
async function queryReport(page: Page, filter: { rno?: string; acctant?: string | null }): Promise<ReportRow[]> {
    const response = await page.request.post(`${apiBase}${QUERY_API}`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
        data: { pageIndex: 1, pageSize: 100, data: { rno: filter.rno ?? null, acctant: filter.acctant ?? null } },
    });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `Account report query: ${body?.message}`).toBeTruthy();
    return (body.data || []) as ReportRow[];
}

/** Carry lines shown in the expanded row */
async function queryDetail(page: Page, row: ReportRow): Promise<ReportDetail[]> {
    const url = `${apiBase}${DETAIL_API}?rno=${encodeURIComponent(row.rno)}&carryNo=${encodeURIComponent(row.carryNo)}`;
    const response = await page.request.get(url, { headers: await apiSessionHeaders(page) });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `Account report detail: ${body?.message}`).toBeTruthy();
    return (body.data || []) as ReportDetail[];
}

/** Employee number before the slash of "emplid/name" */
function emplidOf(acctant: unknown): string {
    return String(acctant ?? '').split('/')[0].trim();
}

/** WHQ ledger slips of the given sources, newest first */
function ledgerRnos(sources: string[], expectedStatus: string): { rno: string; persona?: string }[] {
    return loadRnoLedger().entries
        .filter((entry) => sources.includes(entry.source.trim()) && entry.expectedStatus === expectedStatus &&
            (entry.company || COMPANY) === COMPANY)
        .sort((left, right) => String(right.createdAt).localeCompare(String(left.createdAt)));
}

/** A slip already past Finance 1 whose carry acctant was written back, viewed as that accountant */
async function approvedFixture(page: Page): Promise<ReportFixture> {
    for (const entry of ledgerRnos(APPROVED_SOURCES, 'approved')) {
        if (!entry.persona || !/^[A-Z]*\d+$/i.test(entry.persona)) {
            continue;
        }
        await switchTo(page, entry.persona);
        const row = (await queryReport(page, { rno: entry.rno, acctant: entry.persona }))
            .find((item) => item.rno === entry.rno);
        if (row) {
            return { rno: row.rno, carryNo: row.carryNo, acctant: emplidOf(row.acctant) };
        }
    }
    缺測資則略過(true, 'DATA_NOT_AVAILABLE：ledger has no WHQ slip past Finance 1 with acctant written back (run CRY-40)');
    throw new Error('unreachable');
}

/** Read rno cells of the main table in display order */
async function rnoColumn(page: Page): Promise<string[]> {
    const cells = page.locator('app-ar-account-report nz-table tbody tr:not(.ant-table-expanded-row)')
        .locator('td:nth-child(2)');
    return (await cells.allInnerTexts()).map((value) => value.trim()).filter(Boolean);
}

/** Open the report as the current identity and return the default query response */
async function openReport(page: Page): Promise<ReportRow[]> {
    const responsePromise = page.waitForResponse((response) => response.url().includes(QUERY_API) &&
        response.request().method() === 'POST');
    await 開啟繳款列表頁(page, 'accountReport');
    const body = await (await responsePromise).json();
    expect(body?.status, `Default query: ${body?.message}`).toBe(1);
    return (body.data || []) as ReportRow[];
}

/** Fill the rno filter and query */
async function queryByRno(page: Page, rno: string): Promise<void> {
    await page.locator('input[formcontrolname="rno"]').first().fill(rno);
    const responsePromise = page.waitForResponse((response) => response.url().includes(QUERY_API) &&
        response.request().method() === 'POST');
    await page.getByRole('button', { name: tRegex('query') }).click();
    await responsePromise;
    await expect(page.locator('app-ar-account-report nz-table tbody tr').filter({ hasText: rno }).first()).toBeVisible();
}

test.describe('carry report', () => {
    test.describe.configure({ timeout: 5 * 60_000 });

    test('[CRY-60] default accountant filter hides carries not yet written back by Finance 1',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            const fixture = await approvedFixture(page);
            const rows = await openReport(page);
            await expect(page.locator('nz-select[formcontrolname="acctant"]'), 'Accountant defaults to the login user')
                .toContainText(fixture.acctant);
            expect(rows.length, 'Default query lists the accountant own carries').toBeGreaterThan(0);
            for (const row of rows) {
                expect(emplidOf(row.acctant), `${row.rno} belongs to the login accountant`).toBe(fixture.acctant);
            }
            const preFinance1: string[] = [];
            for (const entry of ledgerRnos(PRE_FINANCE1_SOURCES, 'pending_approval')) {
                const unfiltered = await queryReport(page, { rno: entry.rno, acctant: null });
                if (unfiltered.some((row) => row.rno === entry.rno && emplidOf(row.acctant) === '')) {
                    preFinance1.push(entry.rno);
                }
            }
            缺測資則略過(preFinance1.length === 0,
                'DATA_NOT_AVAILABLE：no carry waiting at Finance 1 (acctant blank) in the ledger (run CRY-42)');
            for (const rno of preFinance1) {
                expect(rows.some((row) => row.rno === rno), `${rno} is hidden by the default filter`).toBe(false);
                expect(await queryReport(page, { rno, acctant: fixture.acctant }), `${rno} by rno with default acctant`)
                    .toHaveLength(0);
            }
            test.info().annotations.push({ type: 'pre-finance1', description: preFinance1.join(', ') });
        });

    test('[CRY-62] amount sums credit actamt1 only',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            const fixture = await approvedFixture(page);
            const row = (await queryReport(page, { rno: fixture.rno, acctant: fixture.acctant }))[0];
            const lines = await queryDetail(page, row);
            const credit = lines.filter((line) => String(line.postKey) === CREDIT)
                .reduce((sum, line) => sum + Number(line.actamt1), 0);
            const total = lines.reduce((sum, line) => sum + Number(line.actamt1), 0);
            expect(credit, 'Carry has credit lines').toBeGreaterThan(0);
            expect(total, 'Carry has debit lines too').toBeGreaterThan(credit);
            expect(Number(row.amount), 'List amount equals credit actamt1 sum').toBeCloseTo(credit, 2);
            await openReport(page);
            await queryByRno(page, fixture.rno);
            const shown = credit.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            await expect(page.locator('app-ar-account-report nz-table tbody tr').filter({ hasText: fixture.rno }).first())
                .toContainText(shown);
        });

    test('[CRY-63] expanding a row shows the carry line columns',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            const fixture = await approvedFixture(page);
            const row = (await queryReport(page, { rno: fixture.rno, acctant: fixture.acctant }))[0];
            const lines = await queryDetail(page, row);
            await openReport(page);
            await queryByRno(page, fixture.rno);
            const mainRow = page.locator('app-ar-account-report nz-table tbody tr').filter({ hasText: fixture.rno }).first();
            const detailPromise = page.waitForResponse((response) => response.url().includes(DETAIL_API));
            await mainRow.getByText(tRegex('ar-account-report.detail')).click();
            await detailPromise;
            const expanded = page.locator('app-ar-account-report tr.ant-table-expanded-row').first();
            await expect(expanded).toBeVisible();
            for (const header of DETAIL_HEADERS) {
                await expect(expanded.locator('thead th').filter({ hasText: header }).first(), header).toBeVisible();
            }
            await expect(expanded.locator('tbody tr').filter({ hasText: fixture.rno }), 'One row per carry line')
                .toHaveCount(lines.length);
            await expect(expanded.locator('tbody'), 'Lines belong to the slip').toContainText(fixture.rno);
            await expect(expanded.locator('tbody'), 'Credit posting key shown').toContainText(CREDIT);
        });

    test('[CRY-64] download page and download all return AccountReport.xlsx',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            await approvedFixture(page);
            await openReport(page);
            for (const key of ['button.downloadpage', 'button.downloadall']) {
                const downloadPromise = page.waitForEvent('download', { timeout: 60_000 });
                await page.getByRole('button', { name: tRegex(key) }).click();
                const download = await downloadPromise;
                expect(download.suggestedFilename(), key).toBe('AccountReport.xlsx');
                const file = await download.path();
                const bytes = fs.readFileSync(file!);
                expect(bytes.length, `${key} is not empty`).toBeGreaterThan(0);
                expect(bytes.subarray(0, 2).toString('latin1'), `${key} is an xlsx (zip) file`).toBe(XLSX_SIGNATURE);
            }
        });

    test('[CRY-68] list defaults to sign time descending and column headers toggle ascending then descending',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            await approvedFixture(page);
            const rows = await openReport(page);
            缺測資則略過(rows.length < 2, 'DATA_NOT_AVAILABLE：the accountant has fewer than 2 carries to sort');
            const signTimes = rows.map((row) => String(row.signTime ?? ''));
            const signed = signTimes.filter(Boolean);
            expect(signed, 'Default order is sign time descending').toEqual([...signed].sort().reverse());
            expect(signTimes.slice(signed.length).every((value) => value === ''), 'Blank sign time sorts last').toBe(true);
            const pageRnos = await rnoColumn(page);
            expect(pageRnos, 'Table keeps the API order by default').toEqual(rows.slice(0, pageRnos.length).map((row) => row.rno));
            const header = page.locator('app-ar-account-report nz-table thead th').filter({ hasText: tRegex('rno') }).first();
            await header.click();
            const ascending = await rnoColumn(page);
            expect(ascending, 'First click sorts ascending').toEqual([...pageRnos].sort());
            await header.click();
            const descending = await rnoColumn(page);
            expect(descending, 'Second click sorts descending').toEqual([...pageRnos].sort().reverse());
        });
});
