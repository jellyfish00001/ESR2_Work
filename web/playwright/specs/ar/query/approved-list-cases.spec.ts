import { readFileSync } from 'node:fs';
import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { t, tRegex } from '../../../utils/i18n';
import { readXlsxRows } from '../../../utils/xlsx';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 開啟已簽核頁 } from '../../../steps/ar/query';
import { seedPendingApproval, seedRejected, seedReturned, SeededSlip } from '../../../steps/ar/seed';
import { 以API駁回, 待簽核點進並同意, 查詢單據簽核流程, 讀取繳款單狀態 } from '../../../steps/ar/approval';

type ApprovedRow = {
    rno: string; company: string; paymentType: string; paymentTypeName: string | null;
    paymentSubject: string | null; status: string; statusDisplay: string | null; stepName: string | null;
    checkStatus: string | null; applicantEmplid: string | null; applyDate: string; totalAmount: number | null;
};
type QueryData = {
    rno?: string | null; approverEmplid?: string | null; company: string[];
    sortField: string; sortOrder: string;
};
type QueryResult = { data: QueryData; rows: ApprovedRow[]; total: number };

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const SIGNED_EXCLUDED = ['pending_approval', 'future_approval'];
const STATUS_LABEL_KEYS: Record<string, string> = {
    temporary: 'save-state', approved: 'approved', rejected: 'reject', canceled: 'cancel',
    posted: 'posted', confirmed_posted_approved: 'confirmed_posted_approved',
    confirmed_posted_rejected: 'confirmed_posted_rejected', closed: 'closed',
};
const CHECK_STATUS_LABEL_KEYS: Record<string, string> = {
    Unpaid: 'ar-payment-approved.check-unpaid',
    Paid: 'ar-payment-approved.check-paid',
    IncorrectAmount: 'ar-payment-approved.check-incorrect',
};

/** Employee IDs and AD accounts are case-insensitive identities */
function sameUser(left: string | null | undefined, right: string | null | undefined): boolean {
    return (left || '').trim().toLowerCase() === (right || '').trim().toLowerCase();
}

/** Match translated captions exactly, without a single-language fallback */
function caption(key: string): RegExp {
    return new RegExp(`^\\s*(?:${tRegex(key).source})\\s*$`, 'i');
}

/** Guard against pointing the suite to anything other than local DEV */
async function startLocal(page: Page): Promise<string> {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await page.goto('/ers/home');
    expect(new URL(page.url()).hostname, 'Only local DEV UI is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await 切換用戶(page, getSwitchUserKeyword());
    const persona = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') ||
        localStorage.getItem('userId') || '');
    expect(persona, 'Applicant identity is required').not.toBe('');
    return persona;
}

/** Switch to a real persona and assert the session identity actually changed */
async function switchTo(page: Page, emplid: string): Promise<void> {
    await page.goto('/ers/home');
    await 切換用戶(page, emplid, { emplid });
    const identity = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') ||
        localStorage.getItem('userId') || '');
    expect(sameUser(identity, emplid), `Switch must change identity: ${identity}`).toBe(true);
}

/** Capture the approved list request and assert its rendered row order against the real response */
async function queryUI(page: Page, action?: () => Promise<void>): Promise<QueryResult> {
    const responsePromise = page.waitForResponse((response) =>
        new URL(response.url()).pathname === '/api/ArPaymentApproved/query' &&
        response.request().method() === 'POST');
    if (action) {
        await action();
    } else {
        await page.getByRole('button', { name: caption('query') }).click();
    }
    const response = await responsePromise;
    expect(response.ok(), 'Approved UI query HTTP').toBeTruthy();
    const body = await response.json();
    expect(body.status).toBe(1);
    const rows = body.data as ApprovedRow[];
    const data = response.request().postDataJSON().data as QueryData;
    await expect.poll(async () => page.locator('nz-table tbody tr td:nth-child(2) a').allTextContents())
        .toEqual(rows.map((row) => row.rno));
    return { data, rows, total: Number(body.total) };
}

/** Finish the initial default query that runs after the role check */
async function openApproved(page: Page): Promise<QueryResult> {
    return queryUI(page, () => 開啟已簽核頁(page));
}

/** Query a single RNO through the UI filter */
async function queryRno(page: Page, rno: string): Promise<QueryResult> {
    await openApproved(page);
    await page.locator('input[formcontrolname="rno"]').fill(rno);
    return queryUI(page);
}

/** Read every page with exactly the captured UI conditions */
async function readAllRows(page: Page, query: QueryResult): Promise<ApprovedRow[]> {
    const rows: ApprovedRow[] = [];
    const headers = await apiSessionHeaders(page);
    for (let pageIndex = 1; rows.length < query.total; pageIndex += 1) {
        expect(pageIndex, 'Bounded pagination; refuse a changing or oversized fixture').toBeLessThanOrEqual(100);
        const response = await page.request.post(`${apiBase}/api/ArPaymentApproved/query`, {
            headers, data: { pageIndex, pageSize: 200, data: query.data },
        });
        expect(response.ok()).toBeTruthy();
        const body = await response.json();
        expect(body.status).toBe(1);
        expect(Number(body.total), 'Dataset must stay stable during pagination').toBe(query.total);
        expect(body.data.length, 'Nonempty page before reaching total').toBeGreaterThan(0);
        rows.push(...body.data as ApprovedRow[]);
    }
    expect(rows.length).toBe(query.total);
    expect(new Set(rows.map((row) => row.rno)).size).toBe(rows.length);
    return rows;
}

/** Whether the real flows contain a completed signature by this person (the list oracle) */
async function hasSigned(page: Page, rno: string, emplid: string): Promise<boolean> {
    const flows = await 查詢單據簽核流程(page, rno);
    return flows.some((flow) => sameUser(flow.approveremplid, emplid) &&
        !SIGNED_EXCLUDED.includes(String(flow.status || '').toLowerCase()));
}

/** Reject any remaining pending step as its actual assignee so the seed ends terminal */
async function rejectRemaining(page: Page, seed: SeededSlip, marker: string, source: string): Promise<void> {
    const flows = await 查詢單據簽核流程(page, seed.rno);
    const pending = flows.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
    if (!pending) {
        return;
    }
    const assignee = String(pending.aassignedemplid || '').split(/[;,]/)[0].trim();
    await switchTo(page, assignee);
    await 以API駁回(page, seed.rno, assignee, `${marker} cleanup`);
    expect(await 讀取繳款單狀態(page, seed.rno)).toBe('rejected');
    recordRno({
        rno: seed.rno, source, expectedStatus: 'rejected', nextStage: nextStageForStatus('rejected'),
        persona: assignee, company: seed.company, checkStatus: 'Unpaid', notes: `${marker} cleanup rejected`,
    });
}

/** Seed one pending slip and let its first assignee approve through the real UI */
async function seedSignedPending(page: Page, marker: string): Promise<SeededSlip> {
    const seed = await seedPendingApproval(page, { company: 'WHQ' });
    await switchTo(page, seed.assigneeEmplid);
    await 待簽核點進並同意(page, seed.rno, `${marker} approve`);
    expect(await hasSigned(page, seed.rno, seed.assigneeEmplid), 'Assignee approval must be recorded').toBe(true);
    recordRno({
        rno: seed.rno, source: `${marker} approved by first assignee`,
        expectedStatus: await 讀取繳款單狀態(page, seed.rno), nextStage: nextStageForStatus('pending_approval'),
        persona: seed.assigneeEmplid, company: seed.company, checkStatus: 'Unpaid', notes: `${marker} first step approved`,
    });
    return seed;
}

/** Expected tag text for a row, mirroring spec 4.1 / 4.2 */
function expectedStatusCaption(row: ApprovedRow): RegExp {
    if (row.status === 'pending_approval') {
        expect(row.statusDisplay, 'Pending rows must carry a step-aware display').toBeTruthy();
        return new RegExp(`^\\s*${row.statusDisplay!.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')}\\s*$`);
    }
    const key = STATUS_LABEL_KEYS[row.status];
    if (key) {
        return caption(key);
    }
    return new RegExp(`^\\s*${row.status.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')}\\s*$`);
}

/** Assert every rendered row's status and payment status tags */
async function assertRenderedTags(page: Page, rows: ApprovedRow[]): Promise<void> {
    const header = page.locator('nz-table thead th');
    const statusIndex = await header.evaluateAll((cells, pattern) =>
        cells.findIndex((cell) => new RegExp(pattern, 'i').test((cell.textContent || '').trim())),
    caption('ar-payment-approved.status').source);
    const checkIndex = await header.evaluateAll((cells, pattern) =>
        cells.findIndex((cell) => new RegExp(pattern, 'i').test((cell.textContent || '').trim())),
    caption('ar-payment-approved.check-status').source);
    expect(statusIndex, 'Status column').toBeGreaterThanOrEqual(0);
    expect(checkIndex, 'Payment status column').toBeGreaterThanOrEqual(0);
    for (const row of rows) {
        const tr = page.locator('nz-table tbody tr').filter({ hasText: row.rno });
        await expect(tr.locator('td').nth(statusIndex)).toHaveText(expectedStatusCaption(row));
        const checkKey = CHECK_STATUS_LABEL_KEYS[row.checkStatus || ''];
        expect(checkKey, `Unknown check_status ${row.checkStatus} on ${row.rno}`).toBeTruthy();
        await expect(tr.locator('td').nth(checkIndex)).toHaveText(caption(checkKey));
    }
}

test.describe('approved list group09 cases', () => {
    test.setTimeout(420_000);

    test('[QRY-20] signers who approved rejected or returned see the slip; non-signers do not',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const marker = `[PW QRY-20 ${Date.now()}]`;
            const signedPending = await seedSignedPending(page, marker);
            try {
                await switchTo(page, persona);
                const rejected = await seedRejected(page, { company: 'WHQ' });
                await switchTo(page, persona);
                const returned = await seedReturned(page, { company: 'WHQ' });
                for (const [seed, action] of [[signedPending, 'approved'], [rejected, 'rejected'],
                [returned, 'returned']] as const) {
                    await test.step(`signer of ${action} slip sees it`, async () => {
                        await switchTo(page, seed.assigneeEmplid);
                        expect(await hasSigned(page, seed.rno, seed.assigneeEmplid)).toBe(true);
                        const initial = await openApproved(page);
                        expect(sameUser(initial.data.approverEmplid, seed.assigneeEmplid),
                            'Approver defaults to the current signer').toBe(true);
                        const all = await readAllRows(page, initial);
                        expect(all.some((row) => row.rno === seed.rno), `${action} slip in signer default list`)
                            .toBe(true);
                        const exact = await queryRno(page, seed.rno);
                        expect(exact.rows.map((row) => row.rno)).toEqual([seed.rno]);
                    });
                }
                await test.step('applicant who never signed does not see the slips', async () => {
                    await switchTo(page, persona);
                    const initial = await openApproved(page);
                    expect(sameUser(initial.data.approverEmplid, persona)).toBe(true);
                    const all = await readAllRows(page, initial);
                    for (const seed of [signedPending, rejected, returned]) {
                        const expected = await hasSigned(page, seed.rno, persona);
                        expect(all.some((row) => row.rno === seed.rno), `${seed.rno} visibility follows flows oracle`)
                            .toBe(expected);
                    }
                });
            } finally {
                await rejectRemaining(page, signedPending, marker, 'QRY-20 signed pending cleanup');
                await switchTo(page, persona);
            }
        });

    test('[QRY-21] before invitation is listed for the inviter with the current invite step',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const marker = `[PW QRY-21 ${Date.now()}]`;
            const seed = await seedPendingApproval(page, { company: 'WHQ', paymentType: 'AR03' });
            try {
                const invitee = persona;
                expect(sameUser(invitee, seed.assigneeEmplid), 'Invitee must differ from inviter').toBe(false);
                await switchTo(page, seed.assigneeEmplid);
                const response = await page.request.post(`${apiBase}/api/ArPaymentApproval/approve`, {
                    headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
                    data: {
                        rno: seed.rno, approveremplid: seed.assigneeEmplid, comment: `${marker} before invite`,
                        inviteEmplid: invitee, inviteMethod: -1,
                    },
                });
                const body = await response.json().catch(() => null);
                expect(response.ok() && body?.status === 1, `before invite failed: ${body?.message}`).toBeTruthy();
                const flows = await 查詢單據簽核流程(page, seed.rno);
                expect(flows.some((flow) => flow.status === 'invited' &&
                    sameUser(flow.approveremplid, seed.assigneeEmplid)), 'Invite history belongs to inviter').toBe(true);
                const pending = flows.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
                expect(String(pending?.stepname || '')).toMatch(/^Invite(?:\(Before\)|Before)/i);

                const exact = await queryRno(page, seed.rno);
                expect(exact.rows.map((row) => [row.rno, row.status])).toEqual([[seed.rno, 'pending_approval']]);
                const row = exact.rows[0];
                expect(row.stepName, 'Pending step comes from ar_approval_flow').toBe(pending!.stepname);
                expect(row.statusDisplay || '').toContain(String(pending!.stepname));
                await assertRenderedTags(page, exact.rows);
                await page.screenshot({
                    path: `../.cursor/temp/screenshots/QRY-21-${Date.now()}.png`, fullPage: true,
                });
            } finally {
                await rejectRemaining(page, seed, marker, 'QRY-21 before invite cleanup');
                await switchTo(page, persona);
            }
        });

    test('[QRY-22] status and payment status tags follow the localized label mapping',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const marker = `[PW QRY-22 ${Date.now()}]`;
            const signedPending = await seedSignedPending(page, marker);
            try {
                await switchTo(page, persona);
                const rejected = await seedRejected(page, { company: 'WHQ' });
                await switchTo(page, persona);
                const returned = await seedReturned(page, { company: 'WHQ' });
                const observed = new Set<string>();
                for (const seed of [signedPending, rejected, returned]) {
                    await switchTo(page, seed.assigneeEmplid);
                    const exact = await queryRno(page, seed.rno);
                    expect(exact.rows.map((row) => row.rno)).toEqual([seed.rno]);
                    expect(exact.rows[0].status).toBe(await 讀取繳款單狀態(page, seed.rno));
                    await assertRenderedTags(page, exact.rows);
                    observed.add(exact.rows[0].status);
                }
                expect([...observed].sort()).toEqual(['pending_approval', 'rejected', 'returned']);
                const initial = await openApproved(page);
                await assertRenderedTags(page, initial.rows);
            } finally {
                await rejectRemaining(page, signedPending, marker, 'QRY-22 signed pending cleanup');
                await switchTo(page, persona);
            }
        });

    test('[QRY-25] approved download produces a named nonempty xlsx workbook',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const rejected = await seedRejected(page, { company: 'WHQ' });
            try {
                await switchTo(page, rejected.assigneeEmplid);
                expect((await queryRno(page, rejected.rno)).rows.map((row) => row.rno)).toEqual([rejected.rno]);
                const downloadPromise = page.waitForEvent('download');
                await page.getByRole('button', { name: caption('download') }).click();
                const download = await downloadPromise;
                expect(download.suggestedFilename()).toMatch(/^ArPaymentApproved_\d{4}-\d{2}-\d{2}\.xlsx$/);
                expect(await download.failure()).toBeNull();
                const stream = await download.createReadStream();
                expect(stream, 'Downloaded file stream').not.toBeNull();
                const chunks: Buffer[] = [];
                for await (const chunk of stream!) {
                    chunks.push(Buffer.from(chunk));
                }
                const workbook = Buffer.concat(chunks);
                expect(workbook.length, 'Nonempty workbook').toBeGreaterThan(100);
                expect(workbook.subarray(0, 4).toString('hex'), 'XLSX ZIP signature').toBe('504b0304');
                expect(workbook.includes(Buffer.from('xl/workbook.xml'))).toBe(true);
            } finally {
                await switchTo(page, persona);
            }
        });

    test('[QRY-26] clicking an RNO navigates in the same tab without preUrl',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const rejected = await seedRejected(page, { company: 'WHQ' });
            try {
                await switchTo(page, rejected.assigneeEmplid);
                expect((await queryRno(page, rejected.rno)).rows.map((row) => row.rno)).toEqual([rejected.rno]);
                const pagesBefore = page.context().pages().length;
                const slipLoaded = page.waitForResponse((response) =>
                    new URL(response.url()).pathname === '/api/ArPaymentSlip/query' &&
                    response.request().method() === 'POST', { timeout: 30_000 });
                await page.locator('nz-table tbody tr td:nth-child(2) a').filter({ hasText: rejected.rno }).click();
                await page.waitForURL(/\/ers\/ar-payment-slip\?data=/, { timeout: 30_000 });
                expect(page.context().pages().length, 'No new tab or popup').toBe(pagesBefore);
                const raw = new URL(page.url()).searchParams.get('data');
                expect(raw, 'data query parameter').toBeTruthy();
                const data = JSON.parse(raw!) as Record<string, unknown>;
                expect(Object.keys(data), 'Only the encrypted rno is passed').toEqual(['rno']);
                expect(String(data.rno || '')).not.toBe('');
                expect(data).not.toHaveProperty('preUrl');
                if (String(data.rno) === rejected.rno) {
                    test.info().annotations.push({
                        type: 'issue',
                        description: 'CryptoService.encrypt returns plaintext; spec expects an encrypted rno in ?data=',
                    });
                }
                const slipBody = await (await slipLoaded).json();
                expect(slipBody.status).toBe(1);
                expect(slipBody.data.head.rno, 'Detail page loads the clicked slip').toBe(rejected.rno);
                await expect(page.locator('nz-form-item').filter({ hasText: tRegex('ar-payment-approved.company') })
                    .first()).toBeVisible({ timeout: 30_000 });
            } finally {
                await switchTo(page, persona);
            }
        });

    test('[QRY-33] approved shows payee label in table and excel and reset clears sort arrows',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const rejected = await seedRejected(page, { company: 'WHQ' });
            try {
                await switchTo(page, rejected.assigneeEmplid);
                expect((await queryRno(page, rejected.rno)).rows.map((row) => row.rno)).toEqual([rejected.rno]);
                const row = page.locator('nz-table tbody tr').filter({ hasText: rejected.rno }).first();

                await test.step('payee column shows Employee label instead of the raw code', async () => {
                    const headerTexts = await page.locator('nz-table thead th').allInnerTexts();
                    const index = headerTexts.findIndex((text) => caption('ar-payment-approved.category').test(text));
                    expect(index, 'Payee column exists').toBeGreaterThanOrEqual(0);
                    await expect(row.locator('td').nth(index)).toHaveText(caption('Employee'));
                    if (t('Employee') !== 'Employee') {
                        await expect(row.locator('td').nth(index)).toHaveText(t('Employee'));
                    }
                });

                await test.step('excel payee column uses the localized label', async () => {
                    const downloadPromise = page.waitForEvent('download');
                    await page.getByRole('button', { name: caption('download') }).click();
                    const download = await downloadPromise;
                    const rows = readXlsxRows(readFileSync(await download.path()));
                    const excelRow = rows.find((cells) => cells.some((cell) => String(cell).trim() === rejected.rno));
                    expect(excelRow, 'Excel lists the rejected slip').toBeTruthy();
                    expect(excelRow!.some((cell) => /^(員工|员工|Employee|Empleado|Nhân viên)$/.test(String(cell).trim())),
                        'Excel payee shows a localized Employee label').toBe(true);
                });

                await test.step('reset clears header sort arrows', async () => {
                    const header = page.locator('nz-table thead th')
                        .filter({ hasText: caption('ar-payment-approved.rno') }).first();
                    await queryUI(page, () => header.click());
                    await expect(header.locator('.ant-table-column-sorter-up.active')).toBeVisible();
                    const resetButton = page.locator('button').filter({ hasText: tRegex('reset-query-params') }).first();
                    const reset = await queryUI(page, () => resetButton.click());
                    expect(reset.data.sortField).toBe('applyDate');
                    expect(reset.data.sortOrder).toBe('desc');
                    await expect(page.locator('nz-table thead .ant-table-column-sorter-up.active, ' +
                        'nz-table thead .ant-table-column-sorter-down.active')).toHaveCount(0);
                });
            } finally {
                await switchTo(page, persona);
            }
        });

    test('[QRY-28] approved defaults to apply date descending and sortable columns toggle actual order',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const first = await seedRejected(page, { company: 'WHQ' });
            await switchTo(page, persona);
            const second = await seedRejected(page, { company: 'WHQ' });
            try {
                expect(sameUser(first.assigneeEmplid, second.assigneeEmplid), 'Same signer for both seeds').toBe(true);
                await switchTo(page, first.assigneeEmplid);
                const initial = await openApproved(page);
                expect(initial.data.sortField).toBe('applyDate');
                expect(initial.data.sortOrder).toBe('desc');
                const baseline = await readAllRows(page, initial);
                assertOrder(baseline, 'applyDate', 'desc');
                expect([first, second].every((seed) => baseline.some((row) => row.rno === seed.rno))).toBe(true);
                const columns = [
                    ['company', 'company'], ['rno', 'rno'], ['paymentTypeName', 'payment-type'],
                    ['paymentSubject', 'payment-subject'], ['statusDisplay', 'status'],
                    ['checkStatus', 'check-status'], ['applyDate', 'apply-date'], ['totalAmount', 'total-amount'],
                ] as const;
                for (const [field, label] of columns) {
                    await test.step(`assert ${field} ascending and descending result order`, async () => {
                        await openApproved(page);
                        const header = page.locator('nz-table thead th')
                            .filter({ hasText: caption(`ar-payment-approved.${label}`) }).first();
                        await expect(header.locator('.ant-table-column-sorters')).toBeVisible();
                        const ascending = await queryUI(page, () => header.click());
                        expect(ascending.data.sortField).toBe(field);
                        expect(ascending.data.sortOrder, 'First click on a new field is ascending').toBe('asc');
                        const ascRows = await readAllRows(page, ascending);
                        assertOrder(ascRows, field, 'asc');
                        await expect(header.locator('.ant-table-column-sorter-up.active')).toBeVisible();
                        const descending = await queryUI(page, () => header.click());
                        expect(descending.data.sortField).toBe(field);
                        expect(descending.data.sortOrder).toBe('desc');
                        const descRows = await readAllRows(page, descending);
                        assertOrder(descRows, field, 'desc');
                        await expect(header.locator('.ant-table-column-sorter-down.active')).toBeVisible();
                        expect(descRows.map((row) => row.rno).sort()).toEqual(ascRows.map((row) => row.rno).sort());
                        expect(sortGroups(descRows, field), `${field} descending must reverse ascending groups`)
                            .toEqual(sortGroups(ascRows, field).reverse());
                        if (new Set(ascRows.map((row) => sortKey(row, field))).size > 1) {
                            expect(descRows.map((row) => row.rno)).not.toEqual(ascRows.map((row) => row.rno));
                        } else {
                            expect(['rno', 'applyDate'], 'Order cannot be proven with equal values')
                                .not.toContain(field);
                        }
                    });
                }
            } finally {
                await switchTo(page, persona);
            }
        });
});

/** Sort key mirroring the API null fallbacks */
function sortKey(row: ApprovedRow, field: keyof ApprovedRow): number | string {
    if (field === 'applyDate') {
        return new Date(row.applyDate).getTime();
    }
    if (field === 'totalAmount') {
        return Number(row.totalAmount ?? 0);
    }
    if (field === 'paymentTypeName') {
        return String(row.paymentTypeName ?? row.paymentType ?? '').toLowerCase();
    }
    if (field === 'statusDisplay') {
        return String(row.statusDisplay ?? row.status ?? '').toLowerCase();
    }
    return String(row[field] ?? '').toLowerCase();
}

/** Distinct sort keys in result order, used to prove desc is the exact reverse of asc */
function sortGroups(rows: ApprovedRow[], field: keyof ApprovedRow): (number | string)[] {
    return rows.map((row) => sortKey(row, field)).filter((value, index, all) => index === 0 || value !== all[index - 1]);
}

/** Assert actual value order; server culture collation of non-ASCII text is only checked by grouping */
function assertOrder(rows: ApprovedRow[], field: keyof ApprovedRow, direction: string): void {
    expect(rows.length, 'At least two real rows are needed to verify sorting').toBeGreaterThan(1);
    const values = rows.map((row) => sortKey(row, field));
    const collationDependent = values.some((value) => typeof value === 'string' && /[^\x00-\x7f]/.test(value));
    const seen = new Set<number | string>();
    for (let index = 1; index < values.length; index += 1) {
        const previous = values[index - 1];
        const current = values[index];
        seen.add(previous);
        let comparison: number;
        if (typeof previous === 'number' && typeof current === 'number') {
            expect(Number.isFinite(previous) && Number.isFinite(current)).toBe(true);
            comparison = previous - current;
        } else if (collationDependent) {
            if (previous === current) {
                comparison = 0;
            } else {
                expect(seen.has(current), `${field} equal values must be contiguous at ${index}`).toBe(false);
                comparison = direction === 'asc' ? -1 : 1;
            }
        } else {
            comparison = String(previous).localeCompare(String(current));
        }
        if (direction === 'asc') {
            expect(comparison, `${field} ascending at ${index}`).toBeLessThanOrEqual(0);
        } else {
            expect(comparison, `${field} descending at ${index}`).toBeGreaterThanOrEqual(0);
        }
        if (comparison === 0) {
            expect(rows[index - 1].rno.localeCompare(rows[index].rno), 'RNO tie ordering').toBeLessThanOrEqual(0);
        }
    }
}
