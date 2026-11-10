import { randomUUID } from 'crypto';
import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { apiTextRegex } from '../../../utils/api-i18n';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { formItemByI18nKey } from '../../../utils/nz-form';
import { markRnoStale, nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import {
    查詢單據簽核流程, 讀取單據待簽核人, 以Stub設定收款狀態, 呼叫產生第二階段取結果, 以API駁回,
} from '../../../steps/ar/approval';
import { 開啟開立頁, 填寫開立表頭, 挑選含承辦之開立表頭, 新增一筆明細, 暫存開立 } from '../../../steps/ar/issue';

type Row = Record<string, unknown>;
type ApiBody<T = unknown> = { status?: number; message?: string; data?: T };
type Slip = { head: Row; details: Row[]; files?: Row[] };
type Approver = { Id?: string; id?: string; step_name?: string; approver_emplid?: string; approver_name?: string };
type PaymentItem = {
    company?: string; payment_type_code?: string; payment_subject?: string; person_in_charge?: string; isenable?: string;
};
type CashFixture = { item: PaymentItem; cashName: string };

const apiBase = getApiBaseUrl().replace(/\/$/, '');
/** WHQ CASH is disabled in DEV; WCD keeps CASH and the reusable APV-03 item with a person in charge */
const COMPANY = process.env.ERS_AR_CASH_COMPANY || 'WCD';
const PREFERRED_SUBJECT = 'AGENT-TEST APV03 non-TW PIC';
const CASH = 'CASH';
const FUND_STEP_NAMES = ['Fund', 'Treasury', 'Treasure'];
const TEMP_APPROVER_NAME = 'AGENT-TEST APV-18';
const fixtureApprover = process.env.ERS_AR_APPROVER_EMPLID || '10004032';
const fundRequired = apiTextRegex('ArPaymentApproval-FundApproverRequired');

/** Build a unique marker shared by seed details, approvals and ledger notes */
function marker(caseId: string, runId: string): string {
    return `[PW ${caseId} ${runId}]`;
}

/** Call an API with the browser session and fail on transport errors */
async function callApi<T = unknown>(page: Page, method: 'GET' | 'POST', path: string, data?: unknown): Promise<ApiBody<T>> {
    const response = await page.request.fetch(`${apiBase}${path}`, {
        method, headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' }, data,
    });
    expect(response.ok(), `${method} ${path} HTTP ${response.status()}`).toBeTruthy();
    return (await response.json()) as ApiBody<T>;
}

/** Fund／Treasury／Treasure approvers of the test company */
async function readFundApprovers(page: Page): Promise<Approver[]> {
    const body = await callApi<Approver[]>(page, 'POST', '/api/ArApprover/query', {
        pageIndex: 1, pageSize: 200, data: { company: COMPANY, category: '-1', step_name: '-1' },
    });
    expect(body.status, `ArApprover query: ${body.message}`).toBe(1);
    return (body.data || []).filter((row) =>
        FUND_STEP_NAMES.includes(row.step_name || '') && !!String(row.approver_emplid || '').trim());
}

/** Remove one approver row by id; only AGENT-TEST rows created by this spec are passed in */
async function removeApprover(page: Page, id: string): Promise<void> {
    const body = await callApi(page, 'POST', '/api/ArApprover/delete', [id]);
    expect(body.status, `Remove temporary approver: ${body.message}`).toBe(1);
}

/**
 * Skip unless the company has CASH, a usable item and no real fund approver
 * Leftover AGENT-TEST APV-18 approvers from an aborted run are removed first
 */
async function prepareFixture(page: Page): Promise<CashFixture> {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    const methods = await callApi<Array<{ code?: string; name?: string }>>(
        page, 'GET', `/api/ArPaymentSlip/methods?company=${encodeURIComponent(COMPANY)}`);
    const cash = (methods.data || []).find((method) => method.code === CASH);
    缺測資則略過(!cash, `DATA_NOT_AVAILABLE：${COMPANY} 繳款方式未啟用 ${CASH}`);

    for (const leftover of (await readFundApprovers(page)).filter((row) => row.approver_name === TEMP_APPROVER_NAME)) {
        await removeApprover(page, String(leftover.Id ?? leftover.id ?? ''));
    }
    const configured = await readFundApprovers(page);
    缺測資則略過(configured.length > 0,
        `DATA_NOT_AVAILABLE：${COMPANY} 已設資金關人員（${configured.map((row) => row.approver_emplid).join(',')}），不刪真實主檔`);

    const items = await callApi<PaymentItem[]>(page, 'POST', '/api/ArSysPaymentItem/query', {
        pageIndex: 1, pageSize: 500, data: {},
    });
    expect(items.status, `Query payment items: ${items.message}`).toBe(1);
    const usable = (items.data || []).filter((row) => row.company === COMPANY && row.isenable !== 'N' &&
        !!row.payment_type_code && !!row.payment_subject && !!String(row.person_in_charge || '').trim());
    const item = usable.find((row) => row.payment_subject === PREFERRED_SUBJECT) || usable[0];
    缺測資則略過(!item, `DATA_NOT_AVAILABLE：${COMPANY} 無含承辦的繳款事項（先跑 APV-03 建 ${PREFERRED_SUBJECT}）`);
    return { item: item!, cashName: cash!.name || CASH };
}

/** Pick the first customer when the item has no default customer code (non-TW items leave it editable and required) */
async function pickCustomerIfEmpty(page: Page): Promise<void> {
    const select = formItemByI18nKey(page, 'customer-code').locator('nz-select').first();
    await expect(select).toBeVisible();
    const chosen = await select.locator('.ant-select-selection-item').count();
    const disabled = await select.evaluate((el) => el.classList.contains('ant-select-disabled'));
    if (chosen > 0 || disabled) {
        return;
    }
    await select.click();
    const option = page.locator('.cdk-overlay-pane:visible').last().locator('nz-option-item').first();
    const hasOption = await option.isVisible({ timeout: 15_000 }).catch(() => false);
    缺測資則略過(!hasOption, `DATA_NOT_AVAILABLE：${COMPANY} 開立頁客戶代碼無可選項`);
    await option.click();
    await expect(select.locator('.ant-select-selection-item').first()).not.toHaveText(/^\s*$/);
}

/** Read the saved slip through the query API */
async function readSlip(page: Page, rno: string): Promise<Slip> {
    const body = await callApi<Slip>(page, 'POST', '/api/ArPaymentSlip/query', { rno });
    expect(body.status, `Read slip ${rno}: ${body.message}`).toBe(1);
    return body.data as Slip;
}

/** Save or submit through the same multipart contract as the issue page */
async function persistSlip(page: Page, action: 'save' | 'submit', slip: Slip): Promise<ApiBody> {
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/${action}`, {
        headers: await apiSessionHeaders(page),
        multipart: {
            head: JSON.stringify(slip.head),
            details: JSON.stringify(slip.details),
            files: JSON.stringify(slip.files || []),
        },
    });
    expect(response.ok(), `${action} HTTP ${response.status()}`).toBeTruthy();
    return (await response.json()) as ApiBody;
}

/** Track a negative draft in the ledger and keep it out of the fixture pool */
function recordNegativeDraft(rno: string, caseId: string, runId: string, checkStatus: string, note: string): void {
    recordRno({
        rno, source: `${caseId} CASH without fund approver`, expectedStatus: 'temporary',
        nextStage: nextStageForStatus('temporary'), persona: getSwitchUserKeyword(), company: COMPANY, checkStatus,
        notes: `${marker(caseId, runId)} ${note}`,
    });
    markRnoStale(rno, `${caseId}: submit is expected to fail, do not reuse as a fixture`);
}

/** The slip stays temporary and no approval rows are written */
async function expectTemporaryWithoutFlows(page: Page, rno: string): Promise<void> {
    expect((await readSlip(page, rno)).head.status).toBe('temporary');
    expect(await 查詢單據簽核流程(page, rno), 'no approval rows are written').toHaveLength(0);
}

/** Cancel a slip that was submitted against expectations so it leaves no open flow */
async function cancelIfSubmitted(page: Page, body: ApiBody, rno: string, caseId: string, runId: string): Promise<void> {
    if (body.status !== 1) {
        return;
    }
    await callApi(page, 'POST', `/api/ArPaymentSubmitted/cancel?rno=${encodeURIComponent(rno)}`);
    recordRno({
        rno, source: `${caseId} unexpected submit cleanup`, expectedStatus: 'canceled',
        nextStage: nextStageForStatus('canceled'), persona: getSwitchUserKeyword(), company: COMPANY,
        checkStatus: 'Paid', notes: `${marker(caseId, runId)} submit unexpectedly succeeded; canceled`,
    });
}

test.describe('CASH requires a fund approver', () => {
    test.describe.configure({ mode: 'default' });
    test.setTimeout(240_000);

    test('[APV-09] @ar @scenario CASH unpaid submit blocked without fund approver', async ({ page }) => {
        const runId = `${Date.now()}`;
        const fixture = await prepareFixture(page);
        const header = await 挑選含承辦之開立表頭(page, {
            company: COMPANY, paymentSubject: fixture.item.payment_subject, paymentMethod: fixture.cashName,
            checkStatus: 'Unpaid',
        });
        await 開啟開立頁(page);
        await 填寫開立表頭(page, header);
        await expect(formItemByI18nKey(page, 'payment-method').locator('.ant-select-selection-item').first())
            .toHaveText(fixture.cashName);
        await pickCustomerIfEmpty(page);
        await 新增一筆明細(page, { ...loadIssueDetailFromEnv(), payerName: marker('APV-09', runId) });
        const rno = await 暫存開立(page);
        expect(rno, 'draft is saved before submit').toBeTruthy();
        recordNegativeDraft(rno!, 'APV-09', runId, 'Unpaid', 'UI CASH Unpaid draft before blocked submit');

        const submitResponse = page.waitForResponse(
            (res) => /ArPaymentSlip\/submit/i.test(res.url()) && res.request().method() === 'POST', { timeout: 60_000 });
        await page.getByRole('button', { name: '確認送出' }).click();
        const body = (await (await submitResponse).json()) as ApiBody;
        await cancelIfSubmitted(page, body, rno!, 'APV-09', runId);
        expect(body.status).not.toBe(1);
        expect(String(body.message)).toMatch(fundRequired);
        await expect(page.locator('.ant-message-error, .ant-modal-confirm-error, .ant-notification-notice')
            .filter({ hasText: fundRequired }).first()).toBeVisible({ timeout: 15_000 });
        await expectTemporaryWithoutFlows(page, rno!);
    });

    test('[APV-17] @ar @scenario CASH paid submit blocked without fund approver', async ({ page }) => {
        const runId = `${Date.now()}`;
        const fixture = await prepareFixture(page);
        await 開啟開立頁(page);
        const applicantDept = await page.locator('[formcontrolname="applicant_dept"]').inputValue();
        const applicantName = await page.locator('[formcontrolname="applicant_name"]').inputValue();
        const detail = loadIssueDetailFromEnv();
        const head: Row = {
            formcode: 'AR_1', company: COMPANY, payment_method: CASH,
            payment_type: fixture.item.payment_type_code, payment_subject: fixture.item.payment_subject,
            category: 'Employee', customer_code: '', applicant_dept: applicantDept,
            applicant_name: applicantName || getSwitchUserKeyword(), donate_invoice: 'N', print_invoice: 'N',
            total_amount: detail.amount, check_status: 'Paid',
        };
        const line: Row = {
            line_no: '1', item_desc: `${marker('APV-17', runId)} CASH Paid`, payee_dept: applicantDept,
            amount: detail.amount, payer_name: marker('APV-17', runId), issue_receipt: 'N', check_status: 'Paid',
            currency: detail.currency || 'NTD', description: `${marker('APV-17', runId)} CASH Paid without fund approver`,
        };
        const saved = await persistSlip(page, 'save', { head, details: [line] });
        expect(saved.status, `Save draft: ${saved.message}`).toBe(1);
        const rno = String(saved.message || '').trim();
        expect(rno).toMatch(/^[A-Z0-9]+$/);
        recordNegativeDraft(rno, 'APV-17', runId, 'Paid', 'API CASH Paid draft before blocked submit');

        // CASH 無對帳單可選（ISS-55），以不存在的 stmt_id 通過送出前必填檢核；Stage1 失敗時不會綁定
        const body = await persistSlip(page, 'submit', {
            head: { ...head, rno }, details: [{ ...line, stmt_id: randomUUID() }],
        });
        await cancelIfSubmitted(page, body, rno, 'APV-17', runId);
        expect(body.status).not.toBe(1);
        expect(String(body.message)).toMatch(fundRequired);
        await expectTemporaryWithoutFlows(page, rno);
    });

    test('[APV-18] @ar @scenario stage2 returns error when CASH fund approver is missing', async ({ page }) => {
        const runId = `${Date.now()}`;
        const fixture = await prepareFixture(page);
        let temporaryApproverId = '';
        let rno = '';
        try {
            const added = await callApi(page, 'POST', '/api/ArApprover/add', {
                company: COMPANY, plant: 'ALL', approver_emplid: fixtureApprover, approver_name: TEMP_APPROVER_NAME,
                category: 'payment', step_name: 'Treasure', signlevel: '',
            });
            expect(added.status, `Add ${COMPANY} Treasure approver: ${added.message}`).toBe(1);
            const created = (await readFundApprovers(page)).find((row) => row.approver_name === TEMP_APPROVER_NAME);
            expect(created, 'temporary Treasure approver is queryable').toBeTruthy();
            temporaryApproverId = String(created!.Id ?? created!.id ?? '');

            const seeded = await seedPendingApproval(page, {
                company: COMPANY, checkStatus: 'Unpaid', paymentMethod: CASH,
                paymentType: fixture.item.payment_type_code, paymentSubject: fixture.item.payment_subject,
                skipIfMissingDepartmentManager: true,
            });
            rno = seeded.rno;
            const stage1 = await 查詢單據簽核流程(page, rno);
            expect(stage1.length, 'CASH Unpaid with a fund approver passes Stage1').toBeGreaterThan(0);
            expect(stage1.some((flow) => FUND_STEP_NAMES.includes(String(flow.stepname || '')))).toBeFalsy();
            const pendingBefore = await 讀取單據待簽核人(page, rno);

            await 切換用戶(page, getSwitchUserKeyword());
            await removeApprover(page, temporaryApproverId);
            temporaryApproverId = '';
            expect(await readFundApprovers(page)).toHaveLength(0);

            await 以Stub設定收款狀態(page, rno, 'Paid');
            const result = await 呼叫產生第二階段取結果(page, rno);
            expect(result.status, 'Stage2 must fail when CASH has no fund approver').not.toBe(1);
            expect(String(result.message)).toMatch(fundRequired);

            const after = await 查詢單據簽核流程(page, rno);
            expect(after.map((flow) => `${flow.stepname}:${flow.status}`))
                .toEqual(stage1.map((flow) => `${flow.stepname}:${flow.status}`));
            expect((await readSlip(page, rno)).head.status).toBe('pending_approval');
            expect((await 讀取單據待簽核人(page, rno))?.emplid).toBe(pendingBefore?.emplid);
        } finally {
            if (temporaryApproverId) {
                await 切換用戶(page, getSwitchUserKeyword());
                await removeApprover(page, temporaryApproverId);
            }
            if (rno) {
                const pending = await 讀取單據待簽核人(page, rno);
                let finalStatus = 'pending_approval';
                if (pending) {
                    await 切換用戶(page, pending.name, { emplid: pending.emplid });
                    await 以API駁回(page, rno, pending.emplid, `${marker('APV-18', runId)} cleanup`);
                    finalStatus = 'rejected';
                }
                recordRno({
                    rno, source: 'APV-18 stage2 without fund approver', expectedStatus: finalStatus,
                    nextStage: nextStageForStatus(finalStatus), persona: getSwitchUserKeyword(),
                    company: COMPANY, checkStatus: 'Paid',
                    notes: `${marker('APV-18', runId)} stage2 blocked by missing fund approver; Stage1 rejected for cleanup`,
                });
            }
        }
    });
});
