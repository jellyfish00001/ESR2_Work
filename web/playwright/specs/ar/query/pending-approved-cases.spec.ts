import { expect, Page, Response, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { selectNzOption } from '../../../utils/nz-form';
import { loadRnoLedger, nextStageForStatus, recordRno, releaseRnoClaim } from '../../../utils/rno-ledger';
import { RnoLedgerEntry } from '../../../utils/rno-ledger.types';
import { seedPendingApproval, SeededSlip } from '../../../steps/ar/seed';
import { 切換用戶 } from '../../../steps/common/switch-user';

type PendingRow = {
    rno: string;
    company: string;
    applicantEmplid: string;
    applyDate: string;
    paymentType: string;
    paymentTypeName: string;
    paymentSubject: string;
    pendingDays: number;
};
type Flow = {
    status: string;
    step: number;
    order: number;
    stepname: string;
    aassignedemplid: string;
    approveremplid?: string;
};
type PendingResult = { data: PendingRow[]; total: number };
type Filters = Record<string, string | null>;

test.describe('pending approved cases', () => {
    test.describe.configure({ mode: 'default' });
    test.setTimeout(240_000);

    test('[QRY-02] pending UI filters narrow results', { tag: ['@ar', '@query'] }, async ({ page }) => {
        const runId = `${Date.now()}-${test.info().workerIndex}`;
        await openExistingPending(page);
        const baseline = await queryPending(page);
        expect(baseline.total).toBeGreaterThan(0);
        const target = baseline.data[0];
        expect(target, 'pending response should contain a first-page row').toBeTruthy();
        const filters: Filters = {};
        let previousTotal = baseline.total;
        const applyDate = await browserDate(page, target.applyDate);

        /** Check cumulative filters against the request, response and rendered rows */
        async function assertNarrowed(): Promise<void> {
            const result = await queryPending(page, filters);
            expect(result.total, 'positive filters must retain matching data').toBeGreaterThan(0);
            expect(result.total, 'adding a condition must not increase total').toBeLessThanOrEqual(previousTotal);
            for (const row of result.data) {
                expect(row.company).toBe(target.company);
                if (filters.applicantEmplid) expect(row.applicantEmplid).toBe(target.applicantEmplid);
                if (filters.startDate) expect(await browserDate(page, row.applyDate)).toBe(applyDate);
                if (filters.paymentType) expect(row.paymentType).toBe(target.paymentType);
                if (filters.paymentSubject) expect(row.paymentSubject).toContain(target.paymentSubject);
            }
            previousTotal = result.total;
        }

        await test.step('filter company', async () => {
            await selectNzOption(page, tRegex('ar-payment-pending.company'), exactText(target.company));
            filters.company = target.company;
            await assertNarrowed();
        });
        await test.step('filter applicant', async () => {
            const select = page.locator('nz-select[formcontrolname="applicantEmplid"]');
            await select.click();
            const searchResponse = page.waitForResponse((response) =>
                /QueryEmployeeInfos/i.test(response.url()) && response.request().method() === 'GET' &&
                new URL(response.url()).searchParams.get('keyword') === target.applicantEmplid,
            );
            await select.locator('input').fill(target.applicantEmplid);
            const response = await searchResponse;
            expect(response.ok(), 'employee lookup HTTP must succeed').toBeTruthy();
            const employeeBody = await response.json();
            expect(employeeBody.status, 'legacy employee lookup leaves Result status at its default').toBe(0);
            const employees = employeeBody.data;
            expect(Array.isArray(employees), 'employee lookup must return the actual array contract').toBeTruthy();
            expect(employees.some((employee: { emplid: string }) => employee.emplid === target.applicantEmplid))
                .toBeTruthy();
            await page.locator('.cdk-overlay-pane:visible nz-option-item')
                .filter({ hasText: new RegExp(`^\\s*${escapeRegex(target.applicantEmplid)}\\s`) }).first().click();
            filters.applicantEmplid = target.applicantEmplid;
            await assertNarrowed();
        });
        await test.step('filter application date range', async () => {
            for (const control of ['startDate', 'endDate']) {
                const input = page.locator(`nz-date-picker[formcontrolname="${control}"] input`);
                await input.fill(applyDate);
                await input.press('Enter');
                await page.keyboard.press('Escape');
                filters[control] = applyDate;
            }
            await assertNarrowed();
        });
        await test.step('filter payment type', async () => {
            await selectNzOption(page, tRegex('ar-payment-pending.payment-type'),
                exactText(target.paymentTypeName || target.paymentType));
            filters.paymentType = target.paymentType;
            await assertNarrowed();
        });
        await test.step('filter payment subject and exclude unmatched rows', async () => {
            expect(target.paymentSubject, 'fixture must expose its real payment subject').toBeTruthy();
            const input = page.locator('input[formcontrolname="paymentSubject"]');
            await input.fill(target.paymentSubject);
            filters.paymentSubject = target.paymentSubject;
            await assertNarrowed();
            filters.paymentSubject = `${target.paymentSubject} [PW QRY-02 ${runId}] no matching subject`;
            await input.fill(filters.paymentSubject);
            const excluded = await queryPending(page, filters);
            expect(excluded.total).toBe(0);
            expect(excluded.data).toEqual([]);
            expect(excluded.total).toBeLessThan(baseline.total);
        });
    });

    test('[QRY-03] pending days are ordered descending', { tag: ['@ar', '@query'] }, async ({ page }) => {
        await openExistingPending(page);
        let result = await queryPending(page);
        test.skip(result.total < 2, 'DATA_NOT_AVAILABLE: pending signer has fewer than two rows');
        const days: number[] = [];
        const total = result.total;
        let pageIndex = 1;
        await test.step('compare network pendingDays with the actual table column across pages', async () => {
            const header = page.locator('nz-table thead th')
                .filter({ hasText: tRegex('ar-payment-pending.pending-days') });
            await expect(header).toHaveCount(1);
            const columnIndex = await header.evaluate((element) => Array.from(element.parentElement!.children)
                .indexOf(element));
            do {
                const rows = page.locator('nz-table tbody tr').filter({ has: page.locator('td a') });
                for (const [index, row] of result.data.entries()) {
                    expect(Number.isInteger(row.pendingDays) && row.pendingDays >= 0).toBeTruthy();
                    await expect(rows.nth(index).locator('td').nth(columnIndex)).toHaveText(String(row.pendingDays));
                    days.push(row.pendingDays);
                }
                assertDescending(days);
                expect(days.length).toBeLessThanOrEqual(total);
                if (days.length === total) break;
                const response = page.waitForResponse(isPendingQuery);
                await page.locator('nz-table .ant-pagination-next:not(.ant-pagination-disabled)').click();
                const nextResponse = await response;
                pageIndex += 1;
                expect(nextResponse.request().postDataJSON().pageIndex).toBe(pageIndex);
                result = await readPendingResponse(page, nextResponse);
                expect(result.total, 'pending total must stay stable while reading pages').toBe(total);
                expect(result.data.length, 'next page must advance, not silently return empty rows').toBeGreaterThan(0);
            } while (true);
        });
        test.skip(new Set(days).size < 2, 'DATA_NOT_AVAILABLE: pending rows all have the same pendingDays');
    });

    test('[QRY-04] peer approval removes slip from original assignee pending list',
        { tag: ['@ar', '@query'] }, async ({ page }) => {
            const runId = `${Date.now()}-${test.info().workerIndex}`;
            const previousRnos = new Set(loadRnoLedger().entries.map((entry) => entry.rno));
            const startedAt = Date.now();
            let seeded: SeededSlip | undefined;
            let applicantEmplid = '';
            try {
                seeded = await seedPendingApproval(page, {
                    company: 'WHQ', paymentType: 'AR03', requireMultiplePic: true,
                });
                applicantEmplid = await currentUserId(page);
                expect(applicantEmplid, 'capture the actual seed applicant before switching signers').toBeTruthy();
                recordSeed(seeded, runId, 'pending_approval', 'fresh multiPIC seed');
                const before = await readFlows(page, seeded.rno);
                const pending = pendingFlows(before);
                expect(pending.length, 'fresh seed must have an active pending step').toBeGreaterThan(0);
                const original = pending[0];
                const assignees = assigneeIds(original);
                expect(assignees.length, 'requireMultiplePic must create actual same-step assignees').toBeGreaterThan(1);
                const originalEmplid = assignees[0];
                const alternateEmplid = assignees[1];
                expect(alternateEmplid).not.toBe(originalEmplid);

                await test.step('original assignee sees the fresh pending slip', async () => {
                    await switchSigner(page, originalEmplid);
                    await openPending(page);
                    await page.locator('input[formcontrolname="rno"]').fill(seeded!.rno);
                    const result = await queryPending(page, { rno: seeded!.rno });
                    expect(result.data.map((row) => row.rno)).toContain(seeded!.rno);
                });
                await test.step('alternate assignee approves the same active step', async () => {
                    await switchSigner(page, alternateEmplid);
                    await openPending(page);
                    await page.locator('input[formcontrolname="rno"]').fill(seeded!.rno);
                    const result = await queryPending(page, { rno: seeded!.rno });
                    expect(result.data.map((row) => row.rno)).toContain(seeded!.rno);
                    const current = pendingFlows(await readFlows(page, seeded!.rno));
                    expect(current.some((flow) => flow.step === original.step && flow.order === original.order &&
                        flow.stepname === original.stepname && assigneeIds(flow).includes(alternateEmplid))).toBeTruthy();
                    await appRequest(page, '/api/ArPaymentApproval/approve', {
                        rno: seeded!.rno, approveremplid: alternateEmplid,
                        comment: `[PW QRY-04 ${runId}] alternate same-step assignee agrees`,
                    });
                    await page.waitForLoadState('networkidle');
                    const after = await readFlows(page, seeded!.rno);
                    expect(after.some((flow) => flow.step === original.step && flow.order === original.order &&
                        flow.stepname === original.stepname && flow.status.toLowerCase() === 'approved')).toBeTruthy();
                });
                await test.step('original assignee pending response and DOM exclude the slip', async () => {
                    await switchSigner(page, originalEmplid);
                    await openPending(page);
                    await page.locator('input[formcontrolname="rno"]').fill(seeded!.rno);
                    const result = await queryPending(page, { rno: seeded!.rno });
                    expect(result.total).toBe(0);
                    expect(result.data).toEqual([]);
                    await expect(page.locator('nz-table tbody a').filter({ hasText: exactText(seeded!.rno) }))
                        .toHaveCount(0);
                });
            } catch (error) {
                if (error instanceof Error &&
                    /^DATA_NOT_AVAILABLE：WHQ 無符合承辦多人指派的事項或繳款方式$/.test(error.message)) {
                    test.skip(true, error.message);
                }
                throw error;
            } finally {
                const owned = loadRnoLedger().entries.filter((entry) =>
                    !previousRnos.has(entry.rno) && Date.parse(entry.createdAt) >= startedAt &&
                    entry.persona === getSwitchUserKeyword() &&
                    (entry.source === 'save seed draft before submit' || entry.source === 'save/submit seed stage1 pending') &&
                    /\[PW SEED \d+\]/.test(entry.notes || ''),
                );
                if (seeded && !owned.some((entry) => entry.rno === seeded!.rno)) {
                    const entry = loadRnoLedger().entries.find((candidate) => candidate.rno === seeded!.rno);
                    expect(entry, 'returned seed must be registered in ledger').toBeTruthy();
                    owned.push(entry!);
                }
                expect(owned.length, 'isolated seed must own at most one new RNO; do not clean unrelated runs')
                    .toBeLessThanOrEqual(1);
                if (owned.length && !applicantEmplid) applicantEmplid = await currentUserId(page);
                for (const entry of owned) {
                    releaseRnoClaim(entry.rno, `[PW QRY-04 ${runId}] owned seed cleanup started`);
                    await cleanupSeed(page, entry, runId, applicantEmplid);
                }
            }
        });
});

/** Escape real API values used as exact UI labels */
function escapeRegex(value: string): string {
    return value.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

/** Match a complete rendered label rather than a substring */
function exactText(value: string): RegExp {
    return new RegExp(`^\\s*${escapeRegex(value)}\\s*$`);
}

/** Convert application dates in the browser timezone used by the table */
async function browserDate(page: Page, value: string): Promise<string> {
    return page.evaluate((raw) => {
        const date = new Date(raw);
        if (Number.isNaN(date.getTime())) throw new Error('Invalid application date');
        return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}` +
            `-${String(date.getDate()).padStart(2, '0')}`;
    }, value);
}

/** Identify only the actual UI POST query, not preflight or dropdown requests */
function isPendingQuery(response: Response): boolean {
    return /\/api\/ArPaymentPending\/query(?:\?|$)/i.test(response.url()) &&
        response.request().method() === 'POST';
}

/** Check HTTP, result contract and DOM without turning product errors into missing data */
async function readPendingResponse(page: Page, response: Response): Promise<PendingResult> {
    expect(response.ok(), 'pending query HTTP must succeed').toBeTruthy();
    const body = await response.json();
    expect(body.status, body.message || 'pending query application status').toBe(1);
    expect(Array.isArray(body.data)).toBeTruthy();
    expect(Number.isInteger(body.total) && body.total >= 0).toBeTruthy();
    await expect(page.getByRole('button', { name: tRegex('query') })).toBeEnabled();
    await expect(page.locator('.ant-spin-spinning')).toHaveCount(0);
    const rows = page.locator('nz-table tbody tr').filter({ has: page.locator('td a') });
    await expect(rows).toHaveCount(body.data.length);
    for (const [index, row] of (body.data as PendingRow[]).entries()) {
        await expect(rows.nth(index).locator('td').nth(1)).toHaveText(row.rno);
        await expect(rows.nth(index).locator('td').nth(0)).toHaveText(row.company);
        await expect(rows.nth(index).locator('td').nth(3)).toHaveText(row.paymentTypeName || row.paymentType);
        await expect(rows.nth(index).locator('td').nth(4)).toHaveText(row.paymentSubject);
        await expect(rows.nth(index).locator('td').nth(7)).toHaveText(row.applicantEmplid);
        await expect(rows.nth(index).locator('td').nth(10)).toHaveText(await browserDate(page, row.applyDate));
    }
    return body;
}

/** Query through UI and prove that controls reached the real network payload */
async function queryPending(page: Page, expected: Filters = {}): Promise<PendingResult> {
    const responsePromise = page.waitForResponse(isPendingQuery);
    await page.getByRole('button', { name: tRegex('query') }).click();
    const response = await responsePromise;
    const payload = response.request().postDataJSON();
    expect(payload.pageIndex).toBe(1);
    expect(payload.data.rno).toBe(expected.rno || null);
    for (const [key, value] of Object.entries(expected)) {
        if (key === 'startDate' || key === 'endDate') {
            expect(await browserDate(page, payload.data[key])).toBe(value);
        } else {
            expect(payload.data[key]).toBe(value);
        }
    }
    return readPendingResponse(page, response);
}

/** Wait for initialization before any explicit query to prevent response races */
async function openPending(page: Page): Promise<void> {
    const response = page.waitForResponse(isPendingQuery);
    await page.goto('/ers/ar-payment-report-pending-approval');
    await readPendingResponse(page, await response);
    await expect(page.locator('input[formcontrolname="rno"]')).toHaveValue('');
}

/** Read or mutate only existing App APIs under the current page identity */
async function appRequest(page: Page, path: string, data?: unknown): Promise<any> {
    const headers = await apiSessionHeaders(page);
    const currentUser = await currentUserId(page);
    expect(currentUser, 'AppAPI requires the actual current page user').toBeTruthy();
    headers.MockUserId = currentUser;
    const url = `${getApiBaseUrl().replace(/\/$/, '')}${path}`;
    let response;
    if (data === undefined) {
        response = await page.request.get(url, { headers });
    } else {
        response = await page.request.post(url, { headers, data });
    }
    expect(response.ok(), `AppAPI HTTP ${response.status()}`).toBeTruthy();
    const body = await response.json();
    expect(body.status, body.message || 'AppAPI application status').toBe(1);
    return body;
}

/** Obtain strict AppAPI flow evidence instead of claiming unavailable DB verification */
async function readFlows(page: Page, rno: string): Promise<Flow[]> {
    const body = await appRequest(page, `/api/ArPaymentApproval/flows?rno=${encodeURIComponent(rno)}`);
    expect(Array.isArray(body.data)).toBeTruthy();
    return body.data;
}

/** Return real active steps in their workflow order */
function pendingFlows(flows: Flow[]): Flow[] {
    return flows.filter((flow) => flow.status.toLowerCase() === 'pending_approval')
        .sort((left, right) => (left.order ?? left.step) - (right.order ?? right.step));
}

/** Parse actual multiPIC assignment without inventing a peer */
function assigneeIds(flow: Flow): string[] {
    return [...new Set(String(flow.aassignedemplid || '').split(/[;,]/).map((id) => id.trim()).filter(Boolean))];
}

/** Verify the switched page identity rather than trusting header display names */
async function switchSigner(page: Page, emplid: string): Promise<void> {
    await 切換用戶(page, emplid, { emplid });
    await expect.poll(() => currentUserId(page)).toBe(emplid);
}

/** Read only the active identity from the current page context */
async function currentUserId(page: Page): Promise<string> {
    return page.evaluate(() => localStorage.getItem('sessionChangeUserNo') ||
        localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '');
}

/** Reuse read-only pending fixtures, never seed for filter or ordering coverage */
async function openExistingPending(page: Page): Promise<RnoLedgerEntry> {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    const candidates = loadRnoLedger().entries.filter((entry) => entry.expectedStatus === 'pending_approval' &&
        entry.lifecycle === 'available');
    for (const entry of candidates) {
        const flow = pendingFlows(await readFlows(page, entry.rno))[0];
        if (!flow) continue;
        const signer = assigneeIds(flow)[0];
        expect(signer, 'active workflow must identify its real signer').toBeTruthy();
        await switchSigner(page, signer);
        await openPending(page);
        return entry;
    }
    test.skip(true, 'DATA_NOT_AVAILABLE: ledger has no available slip with an actual AppAPI pending signer');
    throw new Error('DATA_NOT_AVAILABLE: no pending fixture');
}

/** Fail on ascending pairs, including server-side page boundaries */
function assertDescending(days: number[]): void {
    for (let index = 1; index < days.length; index += 1) {
        expect(days[index], `pendingDays at position ${index}`).toBeLessThanOrEqual(days[index - 1]);
    }
}

/** Keep the exact case marker in the existing ledger at runtime */
function recordSeed(seed: SeededSlip, runId: string, status: string, note: string): void {
    recordRno({
        rno: seed.rno, company: seed.company, persona: seed.persona,
        source: 'QRY-04 owned multiPIC seed', expectedStatus: status, nextStage: nextStageForStatus(status),
        checkStatus: 'Unpaid', notes: `[PW QRY-04 ${runId}] ${note}`,
    });
}

/** Clean only this invocation's seed by the current pending signer or its applicant after idle */
async function cleanupSeed(
    page: Page, entry: RnoLedgerEntry, runId: string, applicantEmplid: string,
): Promise<void> {
    await test.step('cleanup owned seed after idle', async () => {
        await page.waitForLoadState('networkidle');
        const pending = pendingFlows(await readFlows(page, entry.rno));
        let status: string;
        if (pending.length) {
            const signer = assigneeIds(pending[0])[0];
            expect(signer, 'cleanup must use an actual pending signer').toBeTruthy();
            await switchSigner(page, signer);
            await appRequest(page, '/api/ArPaymentApproval/reject', {
                rno: entry.rno, approveremplid: signer, comment: `[PW QRY-04 ${runId}] owned seed cleanup`,
            });
            status = 'rejected';
        } else {
            expect(applicantEmplid, 'cancellation must use the captured seed applicant identity').toBeTruthy();
            await switchSigner(page, applicantEmplid);
            await page.waitForLoadState('networkidle');
            const slip = await appRequest(page, '/api/ArPaymentSlip/query', { rno: entry.rno });
            status = String(slip.data.head.status).toLowerCase();
            if (status !== 'canceled' && status !== 'rejected') {
                expect(['temporary', 'pending_approval', 'returned']).toContain(status);
                await appRequest(page, `/api/ArPaymentSubmitted/cancel?rno=${encodeURIComponent(entry.rno)}`, {});
                status = 'canceled';
            }
        }
        const finalSlip = await appRequest(page, '/api/ArPaymentSlip/query', { rno: entry.rno });
        expect(String(finalSlip.data.head.status).toLowerCase()).toBe(status);
        expect(pendingFlows(await readFlows(page, entry.rno))).toEqual([]);
        recordSeed({
            rno: entry.rno, company: entry.company || 'WHQ', persona: entry.persona || getSwitchUserKeyword(),
            assigneeEmplid: '',
        }, runId, status, `cleanup verified by AppAPI: ${status}`);
    });
}