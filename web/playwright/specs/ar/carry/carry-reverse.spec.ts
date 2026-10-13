import { expect, Locator, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { t, tRegex } from '../../../utils/i18n';
import { loadRnoLedger, markRnoConsumed } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟繳款列表頁 } from '../../../steps/ar/query';
import { 切換至工號 } from '../../../steps/ar/carry';

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const COMPANY = 'WHQ';
const REVERSE_REVIEW = 'Reverse Review';
const SIGNER = process.env.ERS_AR_APPROVER_EMPLID || '10004032';
const APPROVED_SOURCES = ['進入會計一關產生入帳明細', 'CRY group10 fixture after Finance 1 approve'];
// Carry 0000186 is Posted with a voucher of unknown origin; keep it out of the reverse chain
const EXCLUDED_CARRIES = ['0000186'];
const REPORT_QUERY_API = '/api/ArAccountReport/query';
const PENDING_QUERY_API = '/api/ArReport/financePending/query/reverse';
const PENDING_DETAIL_API = '/api/ArReport/arCashCarrydetail';
const RUN = Date.now().toString(36);
const REVERSE_REASON = `AGENT-TEST CRY-66 ${RUN}`;
const REJECT_REMARK = `AGENT-TEST CRY-83 reject ${RUN}`;
const APPROVE_REMARK = `AGENT-TEST CRY-83 approve ${RUN}`;
type ReportRow = {
    carryNo: string; rno: string; docNo?: string | null; postStatus?: string; formStatus?: string;
    acctant?: string | null; canReverse: boolean; canUpdateDocNo: boolean;
};
type PendingRow = { carryHeadId: string; rno: string; postStatus?: string; reverseReason?: string };
type Flow = { stepname?: string; status?: string; aassignedemplid?: string; comment?: string; approveremplid?: string };
type Approver = {
    Id?: string; id?: string; company?: string; approver_emplid?: string; approver_name?: string; step_name?: string;
};
type Fixture = { rno: string; carryNo: string; acctant: string; docNo: string; formStatus: string };

const state: { fixture?: Fixture; approverId: string; signers: string[] } = { approverId: '', signers: [] };

/** Guard against pointing the suite to anything other than local DEV */
function startLocal(): void {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
}

/** Employee number before the slash of "emplid/name" */
function emplidOf(acctant: unknown): string {
    return String(acctant ?? '').split('/')[0].trim();
}

/** Split a semicolon or comma separated assignee list */
function assignees(value: unknown): string[] {
    return String(value ?? '').split(/[;,]/).map((item) => item.trim()).filter(Boolean);
}

/** POST with the browser session headers and return the parsed body */
async function postApi(page: Page, url: string, data: unknown): Promise<{ status?: number; message?: string; data?: any }> {
    const response = await page.request.post(`${apiBase}${url}`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
        data: JSON.stringify(data),
    });
    expect(response.ok(), `${url} HTTP ${response.status()}`).toBeTruthy();
    return response.json();
}

/** Account report rows through the same API the page uses; acctant null means no accountant filter */
async function queryReport(page: Page, rno: string | null, acctant: string | null): Promise<ReportRow[]> {
    const body = await postApi(page, REPORT_QUERY_API, { pageIndex: 1, pageSize: 100, data: { rno, acctant } });
    expect(body.status, `Account report query: ${body.message}`).toBe(1);
    return (body.data || []) as ReportRow[];
}

/** The fixture carry row as seen by the current identity */
async function fixtureRow(page: Page, acctant: string | null): Promise<ReportRow | undefined> {
    const fixture = state.fixture!;
    return (await queryReport(page, fixture.rno, acctant)).find((row) => row.carryNo === fixture.carryNo);
}

/** Approval flows of the slip */
async function readFlows(page: Page, rno: string): Promise<Flow[]> {
    const response = await page.request.get(`${apiBase}/api/ArPaymentApproval/flows?rno=${encodeURIComponent(rno)}`, {
        headers: await apiSessionHeaders(page),
    });
    const body = await response.json();
    expect(body?.status, `flows: ${body?.message}`).toBe(1);
    return (body.data || []) as Flow[];
}

/** Reverse Review flows of the slip, oldest first by API order */
async function reverseFlows(page: Page, rno: string): Promise<Flow[]> {
    return (await readFlows(page, rno)).filter((flow) => flow.stepname === REVERSE_REVIEW);
}

/** WHQ approver rows of every category and step */
async function whqApprovers(page: Page): Promise<Approver[]> {
    const body = await postApi(page, '/api/ArApprover/query', {
        pageIndex: 1, pageSize: 500, data: { company: COMPANY, category: '-1', step_name: '-1' },
    });
    expect(body.status, `ArApprover query: ${body.message}`).toBe(1);
    return (body.data || []) as Approver[];
}

/**
 * A previous run of this spec stopped while the carry was Reversing: reject its own pending flow as the
 * assigned signer through the app so the chain can start from Posted again
 */
async function resumeInterruptedReverse(page: Page, row: ReportRow, acctant: string): Promise<void> {
    const own = (await reverseFlows(page, row.rno)).find((flow) => flow.status === 'pending_approval' &&
        /^AGENT-TEST CRY-66 /.test(flow.comment || ''));
    if (!own) {
        return;
    }
    await 切換至工號(page, assignees(own.aassignedemplid)[0]);
    const body = await postApi(page,
        `/api/ArReport/financePending/reverse/reject?approveRemark=${encodeURIComponent(`AGENT-TEST resume ${RUN}`)}`,
        [row.rno]);
    expect(body.status, `Reject interrupted reverse: ${body.message}`).toBe(1);
    test.info().annotations.push({ type: 'resumed', description: `${row.carryNo} interrupted Reversing rejected` });
    await 切換至工號(page, acctant);
}

/** A WHQ carry past Finance 1 that SQL 11 moved to Posted, viewed as its accountant */
async function postedFixture(page: Page): Promise<Fixture> {
    if (state.fixture) {
        await 切換至工號(page, state.fixture.acctant);
        return state.fixture;
    }
    const entries = loadRnoLedger().entries
        .filter((entry) => APPROVED_SOURCES.includes(entry.source.trim()) && entry.expectedStatus === 'approved' &&
            (entry.company || COMPANY) === COMPANY && /^[A-Z]*\d+$/i.test(entry.persona || ''))
        .sort((left, right) => String(left.createdAt).localeCompare(String(right.createdAt)));
    for (const entry of entries) {
        await 切換至工號(page, entry.persona!);
        const candidate = (await queryReport(page, entry.rno, entry.persona!)).find((item) => item.rno === entry.rno &&
            !!item.docNo && !EXCLUDED_CARRIES.includes(item.carryNo));
        if (candidate?.postStatus === 'Reversing') {
            await resumeInterruptedReverse(page, candidate, entry.persona!);
        }
        const row = (await queryReport(page, entry.rno, entry.persona!)).find((item) =>
            item.carryNo === candidate?.carryNo && item.postStatus === 'Posted');
        if (row) {
            state.fixture = {
                rno: row.rno, carryNo: row.carryNo, acctant: emplidOf(row.acctant), docNo: row.docNo!,
                formStatus: row.formStatus || '',
            };
            return state.fixture;
        }
    }
    缺測資則略過(true, 'DATA_NOT_AVAILABLE：no ledger WHQ carry is Posted after Finance 1 (apply an 11-carry-*-posted.sql patch)');
    throw new Error('unreachable');
}

/** Open the account report as the current identity and filter the fixture rno */
async function openReportRow(page: Page): Promise<Locator> {
    const fixture = state.fixture!;
    await 開啟繳款列表頁(page, 'accountReport');
    await page.locator('app-ar-account-report input[formcontrolname="rno"]').first().fill(fixture.rno);
    const responsePromise = page.waitForResponse((response) => response.url().includes(REPORT_QUERY_API) &&
        response.request().method() === 'POST');
    await page.getByRole('button', { name: tRegex('query') }).click();
    await responsePromise;
    const row = page.locator('app-ar-account-report nz-table tbody tr:not(.ant-table-expanded-row)')
        .filter({ hasText: fixture.rno }).first();
    await expect(row).toBeVisible();
    return row;
}

/** Reverse and update-voucher buttons of a report row */
function rowButtons(row: Locator): { reverse: Locator; updateDocNo: Locator } {
    return {
        reverse: row.getByRole('button', { name: tRegex('button.Reverted') }),
        updateDocNo: row.getByRole('button', { name: tRegex('button.updateReverseDocno') }),
    };
}

/** Toast with the given text */
function toast(page: Page, text: string | RegExp): Locator {
    return page.locator('.ant-message-notice').filter({ hasText: text }).first();
}

/** Visible modal that holds the given form control */
function modalWith(page: Page, control: string): Locator {
    return page.locator('.ant-modal').filter({ has: page.locator(`input[formcontrolname="${control}"]`) }).first();
}

/** Open the pending reverse list as the current identity and filter the fixture rno */
async function openPendingRow(page: Page): Promise<{ row: Locator; data: PendingRow }> {
    const fixture = state.fixture!;
    await 開啟繳款列表頁(page, 'pendingReverse');
    await page.locator('app-ar-finance-pending-reverse-list input[formcontrolname="rno"]').first().fill(fixture.rno);
    const responsePromise = page.waitForResponse((response) => response.url().includes(PENDING_QUERY_API) &&
        response.request().method() === 'POST');
    await page.locator('app-ar-finance-pending-reverse-list .query-actions button').first().click();
    const body = await (await responsePromise).json();
    expect(body?.status, `Pending reverse query: ${body?.message}`).toBe(1);
    const data = ((body.data || []) as PendingRow[]).find((item) => item.rno === fixture.rno);
    expect(data, `${fixture.rno} is waiting in the signer pending reverse list`).toBeTruthy();
    const row = page.locator('app-ar-finance-pending-reverse-list nz-table tbody tr')
        .filter({ hasText: fixture.rno }).first();
    await expect(row).toBeVisible();
    return { row, data: data! };
}

/** Action bar of the pending reverse list */
function actionBar(page: Page): Locator {
    return page.locator('app-ar-finance-pending-reverse-list .action-bar');
}

/** Confirm the second-step modal of the pending list */
async function confirmModal(page: Page, title: RegExp): Promise<void> {
    const modal = page.locator('.ant-modal-confirm').filter({ hasText: title }).first();
    await expect(modal).toBeVisible();
    await modal.locator('.ant-modal-confirm-btns .ant-btn-primary').click();
}

/** Wait for the real request, not the CORS preflight that shares the URL */
function waitForCall(page: Page, url: string, method = 'POST') {
    return page.waitForResponse((response) => response.url().includes(url) && response.request().method() === method);
}

/** Text of a template whose interpolation is replaced by a wildcard */
function templateRegex(key: string): RegExp {
    const text = t(key).replace(/[.*+?^${}()|[\]\\]/g, '\\$&').replace(/\\\{\\\{\w+\\\}\\\}/g, '.*');
    return new RegExp(text.replace(/\s+/g, '\\s*'));
}

/** Reverse through the report API as the accountant */
async function reverseByApi(page: Page, reason: string): Promise<{ status?: number; message?: string }> {
    const carryNo = encodeURIComponent(state.fixture!.carryNo);
    return postApi(page, `/api/ArAccountReport/reverse?carryNo=${carryNo}`, { data: reason });
}

test.describe.serial('carry reverse chain', () => {
    test.describe.configure({ timeout: 5 * 60_000 });

    test.afterAll(async ({ browser }) => {
        if (!state.approverId) {
            return;
        }
        const page = await browser.newPage();
        try {
            await page.goto('/ers/home');
            await 切換用戶(page, getSwitchUserKeyword());
            const body = await postApi(page, '/api/ArApprover/delete', [state.approverId]);
            expect(body.status, `Remove temporary Reverse Review approver: ${body.message}`).toBe(1);
        } finally {
            await page.close();
        }
    });

    test('[CRY-66] Reverse is enabled only for Posted carries of the login accountant',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            const fixture = await postedFixture(page);
            const own = await queryReport(page, null, fixture.acctant);
            expect(own.length, 'Accountant has carries in the report').toBeGreaterThan(0);
            for (const row of own) {
                expect(row.canReverse, `${row.carryNo} ${row.postStatus} canReverse`).toBe(row.postStatus === 'Posted');
                expect(row.canUpdateDocNo, `${row.carryNo} ${row.postStatus} canUpdateDocNo`)
                    .toBe(row.postStatus === 'ApprovedReversed');
            }
            const nonPosted = own.filter((row) => row.postStatus !== 'Posted');
            test.info().annotations.push({ type: 'non-posted rows', description: String(nonPosted.length) });

            const buttons = rowButtons(await openReportRow(page));
            await expect(buttons.reverse, 'Posted + own carry: Reverse enabled').toBeEnabled();
            await expect(buttons.updateDocNo, 'Posted: update voucher disabled').toBeDisabled();
            if (nonPosted.length > 0) {
                const other = page.locator('app-ar-account-report nz-table tbody tr:not(.ant-table-expanded-row)');
                await page.locator('app-ar-account-report input[formcontrolname="rno"]').first().fill(nonPosted[0].rno);
                await page.getByRole('button', { name: tRegex('query') }).click();
                const otherRow = other.filter({ hasText: nonPosted[0].rno }).first();
                await expect(otherRow).toBeVisible();
                await expect(rowButtons(otherRow).reverse, `${nonPosted[0].postStatus}: Reverse disabled`).toBeDisabled();
            }

            await 切換至工號(page, SIGNER);
            const seenByOther = await fixtureRow(page, null);
            if (seenByOther) {
                expect(seenByOther.canReverse, 'Other user: canReverse false').toBe(false);
            } else {
                test.info().annotations.push({ type: 'other-user', description: `${SIGNER} cannot list ${fixture.rno}` });
            }
            const denied = await reverseByApi(page, REVERSE_REASON);
            expect(denied.status, 'Reverse by another user is rejected').not.toBe(1);
            await 切換至工號(page, fixture.acctant);
            expect((await fixtureRow(page, fixture.acctant))?.postStatus, 'Denied reverse keeps Posted').toBe('Posted');
        });

    test('[CRY-66] Reverse needs a reason and a Reverse Review signer, then moves the carry to Reversing',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            const fixture = await postedFixture(page);
            expect((await fixtureRow(page, fixture.acctant))?.postStatus, 'Chain starts from Posted').toBe('Posted');

            let signers = (await whqApprovers(page)).filter((row) => row.step_name === REVERSE_REVIEW)
                .flatMap((row) => assignees(row.approver_emplid));
            if (signers.length === 0) {
                const missing = await reverseByApi(page, REVERSE_REASON);
                expect(missing.status, `No WHQ Reverse Review signer: ${missing.message}`).not.toBe(1);
                expect((await fixtureRow(page, fixture.acctant))?.postStatus, 'Missing signer keeps Posted').toBe('Posted');
                expect((await reverseFlows(page, fixture.rno)).filter((flow) => flow.status === 'pending_approval'),
                    'Missing signer inserts no flow').toHaveLength(0);
                await page.goto('/ers/home');
                await 切換用戶(page, getSwitchUserKeyword());
                const added = await postApi(page, '/api/ArApprover/add', {
                    company: COMPANY, plant: 'ALL', approver_emplid: SIGNER, approver_name: 'AGENT-TEST CRY-66',
                    category: 'post', step_name: REVERSE_REVIEW, signlevel: '9',
                });
                expect(added.status, `Add WHQ Reverse Review approver: ${added.message}`).toBe(1);
                const row = (await whqApprovers(page)).find((item) => item.step_name === REVERSE_REVIEW &&
                    item.approver_emplid === SIGNER);
                expect(row, 'Added Reverse Review approver is queryable').toBeTruthy();
                state.approverId = String(row!.Id ?? row!.id ?? '');
                signers = [SIGNER];
                await 切換至工號(page, fixture.acctant);
            }
            state.signers = signers;

            const reportRow = await openReportRow(page);
            await rowButtons(reportRow).reverse.click();
            const modal = modalWith(page, 'reverseReason');
            await expect(modal).toBeVisible();
            await modal.locator('.ant-modal-footer .ant-btn-primary').click();
            await expect(toast(page, t('ar-account-report.reverse-reason-required')), 'Blank reason warning').toBeVisible();
            await expect(modal, 'Blank reason keeps the modal open').toBeVisible();
            const reverseResponse = waitForCall(page, '/api/ArAccountReport/reverse');
            await modal.locator('input[formcontrolname="reverseReason"]').fill(REVERSE_REASON);
            await modal.locator('input[formcontrolname="reverseReason"]').press('Enter');
            const reverseBody = await (await reverseResponse).json();
            expect(reverseBody.status, `Reverse: ${reverseBody.message}`).toBe(1);
            await expect(toast(page, fixture.docNo), 'Toast names the reversed voucher').toBeVisible();
            await expect(toast(page, templateRegex('ar-account-report.reverse-success'))).toBeVisible();

            const after = await fixtureRow(page, fixture.acctant);
            expect(after?.postStatus, 'Carry is Reversing').toBe('Reversing');
            expect(after?.canReverse, 'Reversing: Reverse disabled').toBe(false);
            expect(after?.canUpdateDocNo, 'Reversing: update voucher disabled').toBe(false);
            await expect(reportRow.locator('nz-tag').filter({ hasText: 'Reversing' }).first()).toBeVisible();
            const pending = (await reverseFlows(page, fixture.rno)).filter((flow) => flow.status === 'pending_approval');
            expect(pending, 'One pending Reverse Review flow').toHaveLength(1);
            expect(pending[0].comment, 'Flow keeps the reverse reason').toBe(REVERSE_REASON);
            expect(assignees(pending[0].aassignedemplid).sort(), 'Assigned to the maintained signers')
                .toEqual([...new Set(signers)].sort());
        });

    test('[CRY-83] pending reverse list: reject needs a remark and returns the carry to Posted',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            const fixture = await postedFixture(page);
            test.skip(state.signers.length === 0, 'Depends on the Reverse step of the previous case');
            await 切換至工號(page, state.signers[0]);
            const { row, data } = await openPendingRow(page);
            expect(data.postStatus, 'Pending reverse row is Reversing').toBe('Reversing');
            expect(data.reverseReason, 'Reverse reason comes from the flow comment').toBe(REVERSE_REASON);
            await expect(row.locator('nz-tag').filter({ hasText: 'Reversing' }).first()).toBeVisible();
            await expect(row, 'Reverse reason column').toContainText(REVERSE_REASON);

            const detailResponse = waitForCall(page, PENDING_DETAIL_API, 'GET');
            await row.locator('.ant-table-row-expand-icon').first().click();
            const detailBody = await (await detailResponse).json();
            expect(detailBody.status, `Pending reverse detail: ${detailBody.message}`).toBe(1);
            const lines = (detailBody.data || []) as unknown[];
            expect(lines.length, 'Carry has detail lines').toBeGreaterThan(0);
            const expanded = page.locator('app-ar-finance-pending-reverse-list tr.ant-table-expanded-row').first();
            const subRows = expanded.locator('nz-table tbody tr').filter({ hasText: fixture.carryNo });
            await expect(subRows, 'One sub-row per carry line with the carry no filled (KG-14)').toHaveCount(lines.length);
            await expect(subRows.first().locator('td').first()).toHaveText(fixture.carryNo);
            await expect(subRows.first(), 'Voucher no shown in the sub-row').toContainText(fixture.docNo);

            await actionBar(page).getByRole('button', { name: tRegex('audit.reject') }).click();
            await expect(toast(page, t('ar-finance-pending-reverse.select-reject')), 'No row selected').toBeVisible();
            await row.locator('label.ant-checkbox-wrapper').first().click();
            await actionBar(page).getByRole('button', { name: tRegex('audit.reject') }).click();
            await expect(toast(page, t('ar-finance-pending-reverse.reject-remark-required')), 'Remark required')
                .toBeVisible();
            await actionBar(page).locator('input').fill(REJECT_REMARK);
            const rejectResponse = waitForCall(page, '/api/ArReport/financePending/reverse/reject');
            await actionBar(page).getByRole('button', { name: tRegex('audit.reject') }).click();
            await confirmModal(page, templateRegex('ar-finance-pending-reverse.confirm-reject'));
            const rejectBody = await (await rejectResponse).json();
            expect(rejectBody.status, `Reverse reject: ${rejectBody.message}`).toBe(1);
            await expect(page.locator('app-ar-finance-pending-reverse-list nz-table tbody tr')
                .filter({ hasText: fixture.rno }), 'Rejected row leaves the list').toHaveCount(0);

            await 切換至工號(page, fixture.acctant);
            const after = await fixtureRow(page, fixture.acctant);
            expect(after?.postStatus, 'Reject returns the carry to Posted').toBe('Posted');
            expect(after?.formStatus, 'Reject keeps the slip status').toBe(fixture.formStatus);
            const rejected = (await reverseFlows(page, fixture.rno)).filter((flow) => flow.status === 'rejected');
            expect(rejected.some((flow) => flow.comment === REJECT_REMARK), 'Flow rejected with the remark').toBe(true);
        });

    test('[CRY-83] pending reverse list: approve moves the carry to ApprovedReversed',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            const fixture = await postedFixture(page);
            test.skip(state.signers.length === 0, 'Depends on the Reverse step of the first case');
            const again = await reverseByApi(page, REVERSE_REASON);
            expect(again.status, `Reverse again after reject: ${again.message}`).toBe(1);
            expect((await reverseFlows(page, fixture.rno)).filter((flow) => flow.status === 'pending_approval'),
                'Reverse after reject inserts a new pending flow').toHaveLength(1);

            await 切換至工號(page, state.signers[0]);
            const { row } = await openPendingRow(page);
            await actionBar(page).getByRole('button', { name: tRegex('approve') }).click();
            await expect(toast(page, t('ar-finance-pending-reverse.select-approve')), 'No row selected').toBeVisible();
            await row.locator('label.ant-checkbox-wrapper').first().click();
            await actionBar(page).locator('input').fill(APPROVE_REMARK);
            const approveResponse = waitForCall(page, '/api/ArReport/financePending/reverse/approve');
            await actionBar(page).getByRole('button', { name: tRegex('approve') }).click();
            await confirmModal(page, templateRegex('ar-finance-pending-reverse.confirm-approve'));
            const approveBody = await (await approveResponse).json();
            expect(approveBody.status, `Reverse approve: ${approveBody.message}`).toBe(1);
            await expect(page.locator('app-ar-finance-pending-reverse-list nz-table tbody tr')
                .filter({ hasText: fixture.rno }), 'Approved row leaves the list').toHaveCount(0);

            await 切換至工號(page, fixture.acctant);
            const after = await fixtureRow(page, fixture.acctant);
            expect(after?.postStatus, 'Approve moves the carry to ApprovedReversed').toBe('ApprovedReversed');
            expect(after?.formStatus, 'Approve marks the slip confirmed_posted_rejected')
                .toBe('confirmed_posted_rejected');
            const approved = (await reverseFlows(page, fixture.rno)).filter((flow) => flow.status === 'approved');
            expect(approved.some((flow) => flow.comment === APPROVE_REMARK && flow.approveremplid === state.signers[0]),
                'Flow approved by the signer with the remark').toBe(true);
        });

    test('[CRY-67] updating the reverse voucher moves ApprovedReversed to Reversed',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            startLocal();
            const fixture = await postedFixture(page);
            const before = await fixtureRow(page, fixture.acctant);
            test.skip(before?.postStatus !== 'ApprovedReversed', 'Depends on the approve case');
            expect(before?.canReverse, 'ApprovedReversed: Reverse disabled').toBe(false);
            expect(before?.canUpdateDocNo, 'ApprovedReversed + own carry: update voucher enabled').toBe(true);

            const reportRow = await openReportRow(page);
            const buttons = rowButtons(reportRow);
            await expect(buttons.reverse).toBeDisabled();
            await expect(buttons.updateDocNo).toBeEnabled();
            await buttons.updateDocNo.click();
            const modal = modalWith(page, 'reverseDocno');
            await expect(modal).toBeVisible();
            await modal.locator('.ant-modal-footer .ant-btn-primary').click();
            await expect(toast(page, t('ar-account-report.docno-required')), 'Blank voucher warning').toBeVisible();
            await expect(modal, 'Blank voucher keeps the modal open').toBeVisible();
            const reverseDocNo = `AGTRV${fixture.carryNo}`;
            const updateResponse = waitForCall(page, '/api/ArAccountReport/update-docno');
            await modal.locator('input[formcontrolname="reverseDocno"]').fill(reverseDocNo);
            await modal.locator('input[formcontrolname="reverseDocno"]').press('Enter');
            const updateBody = await (await updateResponse).json();
            expect(updateBody.status, `Update reverse voucher: ${updateBody.message}`).toBe(1);
            await expect(toast(page, reverseDocNo), 'Toast names the new voucher').toBeVisible();

            const after = await fixtureRow(page, fixture.acctant);
            expect(after?.postStatus, 'Carry is Reversed').toBe('Reversed');
            expect(after?.canReverse, 'Reversed: Reverse disabled').toBe(false);
            expect(after?.canUpdateDocNo, 'Reversed: update voucher disabled').toBe(false);
            expect(after?.formStatus, 'Voucher update keeps the slip status').toBe(fixture.formStatus);
            await expect(reportRow.locator('nz-tag').filter({ hasText: 'Reversed' }).first()).toBeVisible();
            markRnoConsumed(fixture.rno, {
                expectedStatus: fixture.formStatus,
                notes: `CRY-66/67/83 reverse chain ${RUN}: carry ${fixture.carryNo} Reversed, reverse_doc_no ${reverseDocNo}`,
            });
        });
});
