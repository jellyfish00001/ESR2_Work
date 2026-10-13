import { readFileSync } from 'node:fs';
import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { t, tRegex } from '../../../utils/i18n';
import { readXlsxRows } from '../../../utils/xlsx';
import { selectNzOption } from '../../../utils/nz-form';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 開啟開立頁 } from '../../../steps/ar/issue';
import { 開啟已申請頁 } from '../../../steps/ar/query';
import { 讀取單據待簽核人 } from '../../../steps/ar/approval/read-pending-approvers';

type SlipHead = Record<string, unknown> & { rno: string; status: string; cuser: string };
type OwnSeed = {
    rno: string; owner: string; company: string; marker: string; handler: string;
    head: Record<string, unknown>; details: Record<string, unknown>[];
};
type Run = { caseId: string; marker: string; owner: string; seeds: OwnSeed[] };
type SubmittedRow = {
    rno: string; company: string; applicantEmplid: string | null; applyDate: string;
    paymentType: string; paymentTypeName: string; paymentSubject: string;
    status: string; statusDisplay: string; checkStatus: string; checkStatusDisplay: string; totalAmount: number;
};
type QueryData = {
    rno?: string | null; company: string[]; applicantEmplid?: string | null;
    startDate?: string | null; endDate?: string | null; paymentType?: string | null;
    paymentSubject?: string | null; sortField: string; sortOrder: string;
};
type QueryResult = { data: QueryData; rows: SubmittedRow[]; total: number };
type PaymentItem = {
    company: string;
    payment_type_code: string;
    payment_subject: string;
    person_in_charge?: string;
};
const apiBase = getApiBaseUrl().replace(/\/$/, '');

/** Employee IDs and AD accounts are case-insensitive identities */
function sameUser(left: string | null | undefined, right: string | null | undefined): boolean {
    return (left || '').trim().toLowerCase() === (right || '').trim().toLowerCase();
}

/** Start a case with the reused authenticated app session */
async function startRun(page: Page, caseId: string): Promise<Run> {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await page.goto('/ers/home');
    expect(new URL(page.url()).hostname, 'Only local DEV UI is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await 切換用戶(page, getSwitchUserKeyword());
    const owner = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') ||
        localStorage.getItem('userId') || '');
    expect(owner, 'Applicant identity is required').not.toBe('');
    return { caseId, marker: `[PW ${caseId} ${Date.now()}-${test.info().workerIndex}]`, owner, seeds: [] };
}

/** Record only a slip freshly saved by this run */
function recordSeed(seed: OwnSeed, status: string, note: string): void {
    recordRno({
        rno: seed.rno, source: `${seed.marker} submitted approved cases`, cuser: seed.owner,
        persona: seed.owner, company: seed.company, expectedStatus: status,
        nextStage: nextStageForStatus(status), checkStatus: 'Unpaid', notes: `${seed.marker} ${note}`,
    });
}

/** Read the complete real slip without fabricating a status */
async function readSnapshot(page: Page, seed: OwnSeed): Promise<Record<string, unknown> & { head: SlipHead }> {
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
        headers: await apiSessionHeaders(page), data: { rno: seed.rno },
    });
    expect(response.ok(), 'Read owned seed HTTP').toBeTruthy();
    const body = await response.json();
    expect(body.status).toBe(1);
    expect(body.data.head.rno).toBe(seed.rno);
    return body.data as Record<string, unknown> & { head: SlipHead };
}

/** Read the real head for ownership and lifecycle guards */
async function readHead(page: Page, seed: OwnSeed): Promise<SlipHead> {
    return (await readSnapshot(page, seed)).head;
}

/** Create a fresh draft through the same save endpoint used by the app */
async function createOwnSeed(page: Page, run: Run, amount = 101): Promise<OwnSeed> {
    await 切換用戶(page, run.owner, { emplid: run.owner });
    await 開啟開立頁(page);
    const headers = await apiSessionHeaders(page);
    const company = process.env.ERS_AR_COMPANY || 'WHQ';
    const itemsResponse = await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
        headers, data: { pageIndex: 1, pageSize: 200, data: { company } },
    });
    expect(itemsResponse.ok()).toBeTruthy();
    const itemsBody = await itemsResponse.json();
    expect(itemsBody.status).toBe(1);
    const item = (itemsBody.data as PaymentItem[]).find((candidate) => candidate.company === company &&
        !!candidate.person_in_charge?.trim() && !!candidate.payment_type_code && !!candidate.payment_subject);
    test.skip(!item, `DATA_NOT_AVAILABLE: ${company} has no existing payment item with a handler`);
    const methodsResponse = await page.request.get(
        `${apiBase}/api/ArPaymentSlip/methods?company=${encodeURIComponent(company)}`, { headers },
    );
    expect(methodsResponse.ok()).toBeTruthy();
    const methodsBody = await methodsResponse.json();
    expect(methodsBody.status).toBe(1);
    const method = methodsBody.data[0]?.code;
    test.skip(!method, `DATA_NOT_AVAILABLE: ${company} has no existing payment method`);
    const defaults = loadIssueDetailFromEnv();
    const head = {
        formcode: 'AR_1', company, payment_method: method, payment_type: item!.payment_type_code,
        payment_subject: item!.payment_subject, category: 'Employee', customer_code: '',
        applicant_name: await page.locator('[formcontrolname="applicant_name"]').inputValue(),
        applicant_dept: await page.locator('[formcontrolname="applicant_dept"]').inputValue(),
        donate_invoice: 'N', print_invoice: 'N', total_amount: amount, check_status: 'Unpaid',
    };
    const details = [{
        line_no: '1', item_desc: run.marker, payee_dept: head.applicant_dept, amount,
        payer_name: defaults.payerName, issue_receipt: 'N', check_status: 'Unpaid',
        currency: defaults.currency || 'NTD', description: run.marker,
    }];
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/save`, {
        headers, multipart: { head: JSON.stringify(head), details: JSON.stringify(details), files: '[]' },
    });
    expect(response.ok(), 'Real save HTTP').toBeTruthy();
    const body = await response.json();
    expect(body.status, `Real save: ${body.message}`).toBe(1);
    const seed: OwnSeed = {
        rno: String(body.message || '').trim(), owner: run.owner, company, marker: run.marker, head, details,
        handler: String(item!.person_in_charge).split(/[;,]/).map((value) => value.trim()).find(Boolean) || '',
    };
    expect(seed.rno, 'Server-generated RNO').not.toBe('');
    run.seeds.push(seed);
    recordSeed(seed, 'temporary', 'fresh save; no existing fixture claimed');
    const saved = await readHead(page, seed);
    expect(saved.status).toBe('temporary');
    expect(saved.cuser).toBe(run.owner);
    return seed;
}

/** Cancel only an owned temporary or pending slip through the app cancel action */
async function cancelOwnSeed(page: Page, seed: OwnSeed): Promise<void> {
    const head = await readHead(page, seed);
    expect(head.cuser, 'Cleanup ownership guard').toBe(seed.owner);
    expect(['temporary', 'pending_approval']).toContain(head.status);
    const response = await page.request.post(
        `${apiBase}/api/ArPaymentSubmitted/cancel?rno=${encodeURIComponent(seed.rno)}`,
        { headers: await apiSessionHeaders(page), data: {} },
    );
    expect(response.ok()).toBeTruthy();
    const body = await response.json();
    expect(body.status, `Owned cancel: ${body.message}`).toBe(1);
    expect((await readHead(page, seed)).status).toBe('canceled');
    recordSeed(seed, 'canceled', 'owned seed canceled');
}

/** Restore the applicant even after a failed assertion and clean only this run */
async function cleanupRun(page: Page, run: Run): Promise<void> {
    const failures: string[] = [];
    try {
        for (const seed of run.seeds) {
            try {
                await page.goto('/ers/home');
                await 切換用戶(page, seed.owner, { emplid: seed.owner });
                const head = await readHead(page, seed);
                expect(head.cuser).toBe(seed.owner);
                if (head.status === 'temporary' || head.status === 'pending_approval') {
                    await cancelOwnSeed(page, seed);
                } else {
                    expect(['rejected', 'canceled']).toContain(head.status);
                    recordSeed(seed, head.status, 'terminal owned seed retained');
                }
            } catch (error) {
                failures.push(`${seed.rno}: ${String(error)}`);
            }
        }
    } finally {
        await page.goto('/ers/home');
        await 切換用戶(page, run.owner, { emplid: run.owner });
    }
    expect(failures, 'All owned seeds must be accounted for after cleanup').toEqual([]);
}

/** Submit the owned saved payload and reject as its actual pending assignee */
async function rejectOwnSeed(page: Page, seed: OwnSeed): Promise<void> {
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/submit`, {
        headers: await apiSessionHeaders(page), multipart: {
            head: JSON.stringify({ ...seed.head, rno: seed.rno }),
            details: JSON.stringify(seed.details), files: '[]',
        },
    });
    expect(response.ok()).toBeTruthy();
    const body = await response.json();
    expect(body.status, `Real submit: ${body.message}`).toBe(1);
    expect(String(body.message).trim()).toBe(seed.rno);
    expect((await readHead(page, seed)).status).toBe('pending_approval');
    recordSeed(seed, 'pending_approval', 'real save then submit');
    const assignee = await 讀取單據待簽核人(page, seed.rno);
    expect(assignee?.emplid, 'Real submit must produce a pending assignee').toBeTruthy();
    await 切換用戶(page, assignee!.emplid, { emplid: assignee!.emplid });
    const reject = await page.request.post(`${apiBase}/api/ArPaymentApproval/reject`, {
        headers: await apiSessionHeaders(page),
        data: { rno: seed.rno, approveremplid: assignee!.emplid, comment: `${seed.marker} rejected seed` },
    });
    expect(reject.ok()).toBeTruthy();
    const rejected = await reject.json();
    expect(rejected.status, `Real assignee reject: ${rejected.message}`).toBe(1);
    expect((await readHead(page, seed)).status).toBe('rejected');
    recordSeed(seed, 'rejected', 'actual pending assignee rejected');
    await 切換用戶(page, seed.owner, { emplid: seed.owner });
}

/** Match translated captions exactly, without a single-language fallback */
function caption(key: string): RegExp {
    return new RegExp(`^\\s*(?:${tRegex(key).source})\\s*$`, 'i');
}

/** Capture the UI request and assert its rendered row order against the real response */
async function queryUI(page: Page, action?: () => Promise<void>): Promise<QueryResult> {
    const responsePromise = page.waitForResponse((response) =>
        new URL(response.url()).pathname === '/api/ArPaymentSubmitted/query' &&
        response.request().method() === 'POST');
    if (action) {
        await action();
    } else {
        await page.getByRole('button', { name: caption('query') }).click();
    }
    const response = await responsePromise;
    expect(response.ok(), 'Submitted UI query HTTP').toBeTruthy();
    const body = await response.json();
    expect(body.status).toBe(1);
    const rows = body.data as SubmittedRow[];
    const data = response.request().postDataJSON().data as QueryData;
    await expect.poll(async () => page.locator('nz-table tbody tr td:nth-child(2) a').allTextContents())
        .toEqual(rows.map((row) => row.rno));
    return { data, rows, total: Number(body.total) };
}

/** Finish the initial real query before changing any conditions */
async function openSubmitted(page: Page): Promise<void> {
    await queryUI(page, () => 開啟已申請頁(page));
}

/** Read every page with exactly the captured UI conditions, not only the first ten rows */
async function readAllRows(page: Page, query: QueryResult): Promise<SubmittedRow[]> {
    const rows: SubmittedRow[] = [];
    const headers = await apiSessionHeaders(page);
    for (let pageIndex = 1; rows.length < query.total; pageIndex += 1) {
        expect(pageIndex, 'Bounded pagination; refuse a changing or oversized fixture').toBeLessThanOrEqual(100);
        const response = await page.request.post(`${apiBase}/api/ArPaymentSubmitted/query`, {
            headers, data: { pageIndex, pageSize: 200, data: query.data },
        });
        expect(response.ok()).toBeTruthy();
        const body = await response.json();
        expect(body.status).toBe(1);
        expect(Number(body.total), 'Dataset must stay stable during pagination').toBe(query.total);
        expect(body.data.length, 'Nonempty page before reaching total').toBeGreaterThan(0);
        rows.push(...body.data as SubmittedRow[]);
    }
    expect(rows.length).toBe(query.total);
    expect(new Set(rows.map((row) => row.rno)).size).toBe(rows.length);
    return rows;
}

/** Resolve a real management persona or explicitly skip missing role fixtures */
async function switchToManager(page: Page, run: Run): Promise<string> {
    const origin = await page.evaluate(() => localStorage.getItem('sessionOriginUser') || '');
    const candidates = [...new Set([
        process.env.ERS_QRY_MANAGER_EMPLID || '', process.env.ERS_AR_MANAGER_EMPLID || '', origin,
    ].map((value) => value.trim()).filter((value) => !!value && !sameUser(value, run.owner)))];
    for (const candidate of candidates) {
        try {
            await 切換用戶(page, candidate, { emplid: candidate });
        } catch (error) {
            if (String(error).includes('DATA_NOT_AVAILABLE')) {
                continue;
            }
            throw error;
        }
        const identity = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') ||
            localStorage.getItem('userId') || '');
        expect(sameUser(identity, candidate), `Manager switch must actually change identity: ${identity}`).toBe(true);
        const permission = await page.request.post(`${apiBase}/api/Auth/isAuthRole`, {
            headers: await apiSessionHeaders(page), data: ['Admin', 'AR_Finance', 'AR_FinanceAdmin'],
        });
        expect(permission.ok(), 'Role lookup must succeed, not silently skip HTTP errors').toBeTruthy();
        if (await permission.json() === true) {
            await openSubmitted(page);
            await expect(page.locator('input[formcontrolname="applicantEmplid"]')).toBeEnabled();
            return identity;
        }
    }
    test.skip(true, 'MISSING_ROLE: no available distinct Admin/AR_Finance/AR_FinanceAdmin persona; ' +
        'provide ERS_QRY_MANAGER_EMPLID or a management sessionOriginUser fixture');
    throw new Error('MISSING_ROLE');
}

/** Set a real date-picker through the UI and commit its displayed date */
async function setDate(page: Page, control: string, date: string): Promise<void> {
    const input = page.locator(`nz-date-picker[formcontrolname="${control}"] input`);
    const dropdown = page.locator('.ant-picker-dropdown:visible');
    await input.click();
    await expect(dropdown, 'nz-date-picker only accepts typed dates while its panel is open').toHaveCount(1);
    await input.fill(date);
    await input.press('Enter');
    await expect(dropdown, 'Enter must commit and close the panel').toHaveCount(0);
    await expect(input).toHaveValue(date);
}

/** Select an authorized company checkbox without changing other query conditions */
async function selectCompany(page: Page, company: string): Promise<void> {
    const checkbox = page.locator('nz-checkbox-group[formcontrolname="company"] label')
        .filter({ hasText: new RegExp(`^\\s*${company.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')}\\s*$`) });
    await expect(checkbox).toHaveCount(1);
    await checkbox.locator('input[type="checkbox"]').check();
}

/** Convert a real application timestamp to a local date-picker value */
function dateOnly(value: string): string {
    const date = new Date(value);
    expect(Number.isNaN(date.getTime()), 'Valid application date').toBe(false);
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-` +
        String(date.getDate()).padStart(2, '0');
}

test.describe('submitted approved group08 cases', () => {
    test.setTimeout(300_000);

    test('[QRY-10] submitted temporary rejected and canceled rows expose edit links',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const run = await startRun(page, 'QRY-10');
            try {
                const temporary = await createOwnSeed(page, run);
                const rejected = await createOwnSeed(page, run);
                await rejectOwnSeed(page, rejected);
                const canceled = await createOwnSeed(page, run);
                await cancelOwnSeed(page, canceled);
                const observed: { status: string; edits: number }[] = [];
                for (const [seed, status] of [[temporary, 'temporary'], [rejected, 'rejected'],
                [canceled, 'canceled']] as const) {
                    await test.step(`assert ${status} row edit link`, async () => {
                        expect((await readHead(page, seed)).status).toBe(status);
                        await openSubmitted(page);
                        await page.locator('input[formcontrolname="rno"]').fill(seed.rno);
                        const result = await queryUI(page);
                        expect(result.rows.map((row) => [row.rno, row.status])).toEqual([[seed.rno, status]]);
                        const edit = page.locator('nz-table tbody tr').filter({ hasText: seed.rno })
                            .locator('a.action-link').filter({ hasText: caption('ar-payment-submitted.edit') });
                        observed.push({ status, edits: await edit.count() });
                        if (await edit.count()) {
                            await expect(edit).toBeVisible();
                        }
                    });
                }
                expect(observed, 'KG-09 documents returned only; it cannot excuse missing links for these states')
                    .toEqual(['temporary', 'rejected', 'canceled'].map((status) => ({ status, edits: 1 })));
            } finally {
                await cleanupRun(page, run);
            }
        });

    test('[QRY-15] manager changes applicant and queries another applicants own fresh slip',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const run = await startRun(page, 'QRY-15');
            try {
                const seed = await createOwnSeed(page, run);
                const manager = await switchToManager(page, run);
                expect(manager).not.toBe(seed.owner);
                const applicant = page.locator('input[formcontrolname="applicantEmplid"]');
                await expect(applicant).toHaveValue(manager);
                await applicant.fill(seed.owner);
                const result = await queryUI(page);
                expect(result.data.rno || '').toBe('');
                expect(result.data.applicantEmplid).toBe(seed.owner);
                const rows = await readAllRows(page, result);
                expect(rows.length).toBeGreaterThan(0);
                expect(rows.every((row) => (row.applicantEmplid || '').toLowerCase().includes(seed.owner.toLowerCase())))
                    .toBe(true);
                expect(rows.some((row) => row.rno === seed.rno)).toBe(true);
                await page.locator('input[formcontrolname="rno"]').fill(seed.rno);
                await applicant.fill(seed.owner);
                const exact = await queryUI(page);
                expect(exact.rows.map((row) => [row.rno, row.applicantEmplid])).toEqual([[seed.rno, seed.owner]]);
            } finally {
                await cleanupRun(page, run);
            }
        });

    test('[QRY-16] nonapplicant cancel is rejected and leaves own fresh slip unchanged',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const run = await startRun(page, 'QRY-16');
            try {
                const seed = await createOwnSeed(page, run);
                const before = await readSnapshot(page, seed);
                const origin = await page.evaluate(() => localStorage.getItem('sessionOriginUser') || '');
                const other = [process.env.ERS_QRY_NONAPPLICANT_EMPLID || '', origin, seed.handler]
                    .map((value) => value.trim()).find((value) => !!value && !sameUser(value, run.owner));
                test.skip(!other || sameUser(other, run.owner),
                    'MISSING_PERSONA: provide a distinct ERS_QRY_NONAPPLICANT_EMPLID or sessionOriginUser');
                await 切換用戶(page, other!, { emplid: other });
                expect(sameUser(await page.evaluate(() => localStorage.getItem('sessionChangeUserNo')), other))
                    .toBe(true);
                const response = await page.request.post(
                    `${apiBase}/api/ArPaymentSubmitted/cancel?rno=${encodeURIComponent(seed.rno)}`,
                    { headers: await apiSessionHeaders(page), data: {} },
                );
                expect(response.ok(), 'Application rejection must not be a network/auth failure').toBeTruthy();
                const body = await response.json();
                expect(body.status, 'Backend must explicitly reject cancellation').toBe(2);
                expect(String(body.message), 'Applicant-only rejection reason').toMatch(
                    /not.applicant|only.*applicant|applicant.*only|申請人|申请人|solicitante/i,
                );
                await 切換用戶(page, seed.owner, { emplid: seed.owner });
                expect(await readSnapshot(page, seed), 'Rejected cancel must not mutate the head or any slip data')
                    .toEqual(before);
                expect((await readHead(page, seed)).status).toBe('temporary');
                recordSeed(seed, 'temporary', 'nonapplicant cancel rejected; head unchanged');
            } finally {
                await cleanupRun(page, run);
            }
        });

    test('[QRY-18] submitted download produces a named nonempty xlsx workbook',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const run = await startRun(page, 'QRY-18');
            try {
                const seed = await createOwnSeed(page, run);
                await openSubmitted(page);
                await page.locator('input[formcontrolname="rno"]').fill(seed.rno);
                expect((await queryUI(page)).rows.map((row) => row.rno)).toEqual([seed.rno]);
                const downloadPromise = page.waitForEvent('download');
                await page.getByRole('button', { name: caption('download') }).click();
                const download = await downloadPromise;
                expect(download.suggestedFilename()).toMatch(/^ArPaymentSubmitted_\d{4}-\d{2}-\d{2}\.xlsx$/);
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
                expect(workbook.includes(Buffer.from('[Content_Types].xml'))).toBe(true);
                expect(workbook.includes(Buffer.from('xl/workbook.xml'))).toBe(true);
            } finally {
                await cleanupRun(page, run);
            }
        });

    test('[QRY-19] submitted company applicant date type and subject filters narrow with AND',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const run = await startRun(page, 'QRY-19');
            try {
                const seed = await createOwnSeed(page, run);
                const manager = await switchToManager(page, run);
                const managerRun: Run = { ...run, owner: manager, seeds: [] };
                try {
                    await createOwnSeed(page, managerRun, 203);
                } finally {
                    run.seeds.push(...managerRun.seeds);
                }
                await openSubmitted(page);
                await page.locator('input[formcontrolname="applicantEmplid"]').fill('');
                let result = await queryUI(page);
                let previous = await readAllRows(page, result);
                const target = previous.find((row) => row.rno === seed.rno);
                expect(target, 'Fresh target must be in the broad baseline').toBeTruthy();
                expect(previous.some((row) => sameUser(row.applicantEmplid, manager)), 'Controlled other-applicant distractor')
                    .toBe(true);
                await selectCompany(page, seed.company);
                result = await queryUI(page);
                expect(result.data.company).toEqual([seed.company]);
                previous = await assertNarrowing(page, result, previous, (row) => row.company === seed.company);
                await page.locator('input[formcontrolname="applicantEmplid"]').fill(seed.owner);
                result = await queryUI(page);
                expect(result.data.applicantEmplid).toBe(seed.owner);
                const beforeApplicant = previous.length;
                previous = await assertNarrowing(page, result, previous,
                    (row) => (row.applicantEmplid || '').toLowerCase().includes(seed.owner.toLowerCase()));
                expect(previous.length, 'Applicant condition must strictly remove the controlled distractor')
                    .toBeLessThan(beforeApplicant);
                const day = dateOnly(target!.applyDate);
                await setDate(page, 'startDate', day);
                await setDate(page, 'endDate', day);
                result = await queryUI(page);
                expect(dateOnly(result.data.startDate!)).toBe(day);
                expect(dateOnly(result.data.endDate!)).toBe(day);
                previous = await assertNarrowing(page, result, previous, (row) => dateOnly(row.applyDate) === day);
                await selectNzOption(page, tRegex('ar-payment-submitted.payment-type'), target!.paymentTypeName);
                result = await queryUI(page);
                expect(result.data.paymentType).toBe(target!.paymentType);
                previous = await assertNarrowing(page, result, previous, (row) => row.paymentType === target!.paymentType);
                await page.locator('input[formcontrolname="paymentSubject"]').fill(target!.paymentSubject);
                result = await queryUI(page);
                expect(result.data.paymentSubject).toBe(target!.paymentSubject);
                previous = await assertNarrowing(page, result, previous,
                    (row) => (row.paymentSubject || '').toLowerCase().includes(target!.paymentSubject.toLowerCase()));
                expect(previous.some((row) => row.rno === seed.rno)).toBe(true);
                expect(result.data.rno || '', 'No RNO priority bypass').toBe('');
                expect(result.data.company).toEqual([seed.company]);
                expect(result.data.applicantEmplid).toBe(seed.owner);
                expect(dateOnly(result.data.startDate!)).toBe(day);
                expect(result.data.paymentType).toBe(target!.paymentType);
                await page.locator('input[formcontrolname="paymentSubject"]').fill(run.marker);
                const empty = await queryUI(page);
                expect(empty.total, 'Nonmatching subject combined with all other conditions').toBe(0);
                expect(empty.rows).toEqual([]);
                await page.locator('input[formcontrolname="paymentSubject"]').fill(target!.paymentSubject);
                expect((await readAllRows(page, await queryUI(page))).map((row) => row.rno).sort())
                    .toEqual(previous.map((row) => row.rno).sort());
                const nextDay = new Date(target!.applyDate);
                nextDay.setDate(nextDay.getDate() + 1);
                const tomorrow = dateOnly(nextDay.toISOString());
                await setDate(page, 'endDate', tomorrow);
                await setDate(page, 'startDate', tomorrow);
                const outsideDate = await queryUI(page);
                expect(outsideDate.data.company).toEqual([seed.company]);
                expect(outsideDate.data.applicantEmplid).toBe(seed.owner);
                expect(outsideDate.data.paymentType).toBe(target!.paymentType);
                expect(outsideDate.data.paymentSubject).toBe(target!.paymentSubject);
                expect(outsideDate.rows.some((row) => row.rno === seed.rno)).toBe(false);
                expect((await readAllRows(page, outsideDate)).some((row) => row.rno === seed.rno)).toBe(false);
                await setDate(page, 'startDate', day);
                await setDate(page, 'endDate', day);
                expect((await readAllRows(page, await queryUI(page))).map((row) => row.rno).sort())
                    .toEqual(previous.map((row) => row.rno).sort());
            } finally {
                await cleanupRun(page, run);
            }
        });

    test('[QRY-32] submitted shows payee label, reset clears sort arrows and rno opens in the same tab',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const run = await startRun(page, 'QRY-32');
            try {
                const seed = await createOwnSeed(page, run);
                await openSubmitted(page);
                await page.locator('input[formcontrolname="rno"]').fill(seed.rno);
                expect((await queryUI(page)).rows.map((row) => row.rno)).toEqual([seed.rno]);
                const row = page.locator('nz-table tbody tr').filter({ hasText: seed.rno }).first();

                await test.step('payee column shows Employee label instead of the raw code', async () => {
                    const headerTexts = await page.locator('nz-table thead th').allInnerTexts();
                    const index = headerTexts.findIndex((text) => caption('ar-payment-submitted.category').test(text));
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
                    const excelRow = rows.find((cells) => cells.some((cell) => String(cell).trim() === seed.rno));
                    expect(excelRow, 'Excel lists the fresh slip').toBeTruthy();
                    expect(excelRow!.some((cell) => /^(員工|员工|Employee|Empleado|Nhân viên)$/.test(String(cell).trim())),
                        'Excel payee shows a localized Employee label').toBe(true);
                });

                await test.step('reset clears header sort arrows', async () => {
                    const header = page.locator('nz-table thead th')
                        .filter({ hasText: caption('ar-payment-submitted.rno') }).first();
                    await queryUI(page, () => header.click());
                    await expect(header.locator('.ant-table-column-sorter-up.active')).toBeVisible();
                    const resetButton = page.locator('button').filter({ hasText: tRegex('reset-query-params') }).first();
                    const reset = await queryUI(page, () => resetButton.click());
                    expect(reset.data.sortField).toBe('applyDate');
                    expect(reset.data.sortOrder).toBe('desc');
                    await expect(page.locator('nz-table thead .ant-table-column-sorter-up.active, ' +
                        'nz-table thead .ant-table-column-sorter-down.active')).toHaveCount(0);
                });

                await test.step('clicking rno navigates in the same tab with encrypted data and preUrl', async () => {
                    await page.locator('input[formcontrolname="rno"]').fill(seed.rno);
                    expect((await queryUI(page)).rows.map((item) => item.rno)).toEqual([seed.rno]);
                    let popupOpened = false;
                    page.context().once('page', () => {
                        popupOpened = true;
                    });
                    await page.locator('nz-table tbody tr').filter({ hasText: seed.rno }).first()
                        .locator('a').filter({ hasText: seed.rno }).first().click();
                    await page.waitForURL(/ar-payment-slip\?data=/, { timeout: 30_000 });
                    const data = JSON.parse(new URL(page.url()).searchParams.get('data') || '{}');
                    expect(data.rno, 'Encrypted rno is carried').toBeTruthy();
                    expect(data.preUrl, 'preUrl is carried for the back button').toBeTruthy();
                    expect(popupOpened, 'No new tab is opened').toBe(false);
                });
            } finally {
                await cleanupRun(page, run);
            }
        });

    test('[QRY-29] submitted defaults to date descending and sortable columns toggle actual order',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const run = await startRun(page, 'QRY-29');
            try {
                for (const amount of [103, 307, 211]) {
                    await createOwnSeed(page, run, amount);
                }
                await openSubmitted(page);
                const initial = await queryUI(page);
                expect(initial.data.sortField).toBe('applyDate');
                expect(initial.data.sortOrder).toBe('desc');
                const baseline = await readAllRows(page, initial);
                assertOrder(baseline, 'applyDate', 'desc');
                expect(run.seeds.every((seed) => baseline.some((row) => row.rno === seed.rno)),
                    'The default query must include all three owned fresh seeds').toBe(true);
                expect(new Set(baseline.map((row) => row.applyDate)).size, 'Distinct real application timestamps')
                    .toBeGreaterThan(1);
                const columns = [
                    ['company', 'company'], ['rno', 'rno'], ['paymentTypeName', 'payment-type'],
                    ['paymentSubject', 'payment-subject'], ['statusDisplay', 'status'],
                    ['checkStatusDisplay', 'check-status'], ['applyDate', 'apply-date'], ['totalAmount', 'total-amount'],
                ] as const;
                for (const [field, label] of columns) {
                    await test.step(`assert ${field} ascending and descending result order`, async () => {
                        await openSubmitted(page);
                        const header = page.locator('nz-table thead th')
                            .filter({ hasText: caption(`ar-payment-submitted.${label}`) }).first();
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
                        if (field === 'rno' || field === 'totalAmount' || field === 'applyDate') {
                            expect(new Set(ascRows.map((row) => row[field])).size, 'Order cannot be proven with equal values')
                                .toBeGreaterThan(1);
                            expect(descRows.map((row) => row.rno)).not.toEqual(ascRows.map((row) => row.rno));
                        }
                    });
                }
            } finally {
                await cleanupRun(page, run);
            }
        });
});

/** Verify each added condition gives exactly the independently filtered baseline subset */
async function assertNarrowing(
    page: Page, result: QueryResult, previous: SubmittedRow[], predicate: (row: SubmittedRow) => boolean,
): Promise<SubmittedRow[]> {
    expect(result.data.rno || '').toBe('');
    const rows = await readAllRows(page, result);
    expect(rows.map((row) => row.rno).sort()).toEqual(previous.filter(predicate).map((row) => row.rno).sort());
    expect(rows.length).toBeLessThanOrEqual(previous.length);
    expect(rows.every(predicate)).toBe(true);
    expect(rows.length, 'Positive filter must not pass with an empty result').toBeGreaterThan(0);
    return rows;
}

/** Sort key mirroring the API null fallbacks for display columns */
function sortKey(row: SubmittedRow, field: keyof SubmittedRow): number | string {
    if (field === 'applyDate') {
        return new Date(row.applyDate).getTime();
    }
    if (field === 'totalAmount') {
        return Number(row.totalAmount);
    }
    if (field === 'paymentTypeName') {
        return String(row.paymentTypeName ?? row.paymentType ?? '').toLowerCase();
    }
    if (field === 'statusDisplay') {
        return String(row.statusDisplay ?? row.status ?? '').toLowerCase();
    }
    if (field === 'checkStatusDisplay') {
        return String(row.checkStatusDisplay ?? row.checkStatus ?? '').toLowerCase();
    }
    return String(row[field] ?? '').toLowerCase();
}

/** Distinct sort keys in result order, used to prove desc is the exact reverse of asc */
function sortGroups(rows: SubmittedRow[], field: keyof SubmittedRow): (number | string)[] {
    return rows.map((row) => sortKey(row, field)).filter((value, index, all) => index === 0 || value !== all[index - 1]);
}

/** Assert actual value order; server culture collation of non-ASCII text is only checked by grouping */
function assertOrder(rows: SubmittedRow[], field: keyof SubmittedRow, direction: string): void {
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