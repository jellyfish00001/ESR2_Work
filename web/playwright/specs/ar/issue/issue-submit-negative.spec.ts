import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { apiTextRegex } from '../../../utils/api-i18n';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { formItemByI18nKey } from '../../../utils/nz-form';
import { markRnoStale, nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 查詢單據簽核流程 } from '../../../steps/ar/approval';
import {
    開啟開立頁,
    開啟既有開立頁,
    填寫開立表頭,
    挑選含承辦之開立表頭,
    新增一筆明細,
    暫存開立,
} from '../../../steps/ar/issue';

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const COMPANY = 'WHQ';
/** Must not be a project loss type: TW adds a department manager step for those, which hides the missing PIC */
const NON_LOSS_TYPE = 'AR04';
const RUN = Date.now().toString(36).toUpperCase();
const NO_PIC_SUBJECT = `AGENT-TEST ISS70 ${RUN}`;
const BAD_FINANCE_SUBJECT = `AGENT-TEST ISS72 ${RUN}`;
const UNKNOWN_EMPLID = 'NOEMP0000';
const NON_TW_COMPANY = 'WCD';
const NO_MANAGER_DEPT = 'GT0AF0';
const BLOCKED_CUSTOMER = 'AGTBLK0973';
const ITEM_API = '/api/ArSysPaymentItem';
const SLIP_API = '/api/ArPaymentSlip';

type ApiBody<T = unknown> = { status?: number; message?: string; data?: T };
type Row = Record<string, unknown> & { id?: string; Id?: string };
type Slip = { head: Row; details: Row[]; files?: Row[] };

/** Guard against pointing the suite to anything other than local DEV, then act as the default admin persona */
async function startLocal(page: Page): Promise<void> {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await page.goto('/ers/home');
    expect(new URL(page.url()).hostname, 'Only local DEV UI is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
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

/** Payment items of one company, optionally narrowed to an exact subject */
async function queryItems(page: Page, company: string, subject = ''): Promise<Row[]> {
    const body = await callApi<Row[]>(page, 'POST', `${ITEM_API}/query`, {
        pageIndex: 1, pageSize: 1000, data: { company, companyList: [company], payment_subject: subject },
    });
    expect(body.status, `Query payment items: ${body.message}`).toBe(1);
    return (body.data || []).filter((row) => !subject || row.payment_subject === subject);
}

/** Id of a row regardless of JSON casing */
function idOf(row: Row): string {
    return String(row.id ?? row.Id ?? '');
}

/** Copy of the template item under a new subject, used as a negative precondition */
async function createItemFrom(page: Page, template: Row, subject: string, overrides: Record<string, unknown>): Promise<void> {
    const payload: Record<string, unknown> = {
        company: template.company, payment_type_code: template.payment_type_code, payment_subject: subject,
        payment_subject_module: template.payment_subject_module, invoice_name: template.invoice_name || 'AGENT-TEST invoice',
        gl_account: template.gl_account, tax_gl_account: '', tax_code: '', assignment: '', cost_center: '',
        profit_center: '', customer_code: '', finance1_pic: template.finance1_pic, finance2_pic: '',
        person_in_charge: template.person_in_charge, comments: `AGENT-TEST ${RUN}`, isenable: 'Y', clear_sop: false,
        assignSteps: [], ...overrides,
    };
    const body = await callApi(page, 'POST', ITEM_API, payload);
    expect(body.status, `Create ${subject}: ${body.message}`).toBe(1);
}

/** Soft delete this run's items and stale ones left by interrupted runs */
async function deleteAgentItems(page: Page, onlyThisRun: boolean): Promise<void> {
    const pattern = onlyThisRun ? new RegExp(`^AGENT-TEST ISS7[02] ${RUN}$`) : /^AGENT-TEST ISS7[02] /;
    for (const row of (await queryItems(page, COMPANY)).filter((item) => pattern.test(String(item.payment_subject)))) {
        await callApi(page, 'DELETE', ITEM_API, { Id: idOf(row) });
    }
}

/** Slip head, details and files read back through the query API */
async function readSlip(page: Page, rno: string): Promise<Slip> {
    const body = await callApi<Slip>(page, 'POST', `${SLIP_API}/query`, { rno });
    expect(body.status, `Read slip ${rno}: ${body.message}`).toBe(1);
    return body.data as Slip;
}

/** Save or submit through the same multipart contract as the issue page */
async function persistSlip(page: Page, action: 'save' | 'submit', slip: Slip): Promise<ApiBody> {
    const response = await page.request.post(`${apiBase}${SLIP_API}/${action}`, {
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

/** New-slip copy of a saved draft with ids removed so persist creates a fresh rno */
function newSlipFrom(template: Slip, headOverrides: Row): Slip {
    const head: Row = { ...template.head, rno: '', status: '', ...headOverrides };
    delete head.id;
    delete head.Id;
    const details = template.details.map((detail) => {
        const copy: Row = { ...detail, rno: '' };
        delete copy.id;
        delete copy.Id;
        return copy;
    });
    return { head, details, files: [] };
}

/** Save a new draft and return its rno, failing with the API message when the save is rejected */
async function saveDraft(page: Page, slip: Slip): Promise<string> {
    const body = await persistSlip(page, 'save', slip);
    expect(body.status, `Save draft: ${body.message}`).toBe(1);
    const rno = String(body.message || (body.data as Row | undefined)?.rno || '').trim();
    expect(rno, 'save returns the generated rno').toMatch(/^[A-Z0-9]+$/);
    return rno;
}

/** Track a negative draft in the ledger and keep it out of the fixture pool */
function recordNegativeDraft(rno: string, source: string, company: string, checkStatus: string): void {
    recordRno({
        rno,
        source,
        expectedStatus: 'temporary',
        nextStage: nextStageForStatus('temporary'),
        persona: getSwitchUserKeyword(),
        company,
        checkStatus,
        notes: `[PW ${source.split(' ')[0]} ${RUN}] negative submit precondition`,
    });
    markRnoStale(rno, `${source}: submit is expected to fail, do not reuse as a fixture`);
}

/** Keep a slip that was submitted against expectations out of the fixture pool before the assertion fails */
function retireIfSubmitted(body: ApiBody, rno: string, source: string, company: string, checkStatus: string): void {
    if (body.status !== 1) {
        return;
    }
    recordRno({
        rno, source, expectedStatus: 'pending_approval', nextStage: nextStageForStatus('pending_approval'),
        persona: getSwitchUserKeyword(), company, checkStatus, notes: `[PW ${RUN}] submit unexpectedly succeeded`,
    });
    markRnoStale(rno, `${source}: negative precondition did not hold, do not reuse`);
}

/** The slip stays temporary and has no pending approval rows */
async function expectStillTemporary(page: Page, rno: string): Promise<void> {
    expect((await readSlip(page, rno)).head.status).toBe('temporary');
    const flows = await 查詢單據簽核流程(page, rno);
    expect(flows.filter((flow) => /pending/i.test(String(flow.status ?? ''))).length,
        'no pending approval rows are written').toBe(0);
}

test.describe('issue submit negative cases', () => {
    test.describe.configure({ mode: 'serial', timeout: 5 * 60_000 });
    let template: Row = {};
    let draftRno = '';
    let draft: Slip | null = null;

    test.afterAll(async ({ browser }) => {
        const page = await browser.newPage();
        try {
            await startLocal(page);
            await deleteAgentItems(page, true);
        } finally {
            await page.close();
        }
    });

    test('[ISS-70] submitting a TW slip whose item has no person in charge keeps it temporary',
        { tag: ['@ar', '@issue'] }, async ({ page }) => {
            await startLocal(page);
            await deleteAgentItems(page, false);
            const templates = (await queryItems(page, COMPANY)).filter((row) => row.payment_type_code === NON_LOSS_TYPE
                && row.isenable === 'Y' && String(row.person_in_charge || '').trim() && !/^AGENT-TEST/.test(String(row.payment_subject)));
            缺測資則略過(templates.length === 0, `DATA_NOT_AVAILABLE：${COMPANY} ${NON_LOSS_TYPE} item with a person in charge is missing`);
            template = templates[0];
            await createItemFrom(page, template, NO_PIC_SUBJECT, { person_in_charge: '' });

            const header = await 挑選含承辦之開立表頭(page, {
                company: COMPANY, paymentSubject: String(template.payment_subject), checkStatus: 'Unpaid',
            });
            await 開啟開立頁(page);
            await 填寫開立表頭(page, { ...header, paymentSubject: NO_PIC_SUBJECT });
            await 新增一筆明細(page, loadIssueDetailFromEnv());
            const rno = await 暫存開立(page);
            expect(rno, 'draft is saved before submit').toBeTruthy();
            draftRno = rno!;
            recordNegativeDraft(draftRno, 'ISS-70 submit without person in charge', COMPANY, 'Unpaid');

            const submitResponse = page.waitForResponse(
                (res) => /ArPaymentSlip\/submit/i.test(res.url()) && res.request().method() === 'POST', { timeout: 60_000 });
            await page.getByRole('button', { name: '確認送出' }).click();
            const body = await (await submitResponse).json();
            retireIfSubmitted(body, draftRno, 'ISS-70 submit without person in charge', COMPANY, 'Unpaid');
            expect(body.status).not.toBe(1);
            expect(String(body.message)).toMatch(apiTextRegex('ArPaymentApproval-TwPersonInChargeRequired', [draftRno]));
            await expect(page.locator('.ant-message-error, .ant-modal-confirm-error, .ant-notification-notice').first())
                .toBeVisible({ timeout: 15_000 });
            await expectStillTemporary(page, draftRno);
            draft = await readSlip(page, draftRno);
            expect(draft.head.payment_subject).toBe(NO_PIC_SUBJECT);
        });

    test('[ISS-75] a draft whose submit failed reopens editable and can be saved again',
        { tag: ['@ar', '@issue'] }, async ({ page }) => {
            缺測資則略過(!draftRno, 'DATA_NOT_AVAILABLE：ISS-70 draft was not created');
            await startLocal(page);
            await 開啟既有開立頁(page, JSON.stringify({ rno: draftRno, preUrl: 'form104' }));
            await expect(page.getByText(NO_PIC_SUBJECT).first()).toBeVisible({ timeout: 30_000 });
            await expect(formItemByI18nKey(page, 'company').locator('nz-select').first()).not.toHaveClass(/ant-select-disabled/);
            const saveButton = page.getByRole('button', { name: tRegex('save') });
            await expect(saveButton).toBeEnabled();
            await expect(page.getByRole('button', { name: '確認送出' })).toBeEnabled();

            const saveResponse = page.waitForResponse(
                (res) => /ArPaymentSlip\/save/i.test(res.url()) && res.request().method() === 'POST', { timeout: 60_000 });
            await saveButton.click();
            const body = await (await saveResponse).json();
            expect(body.status, `Re-save: ${body.message}`).toBe(1);
            expect(String(body.message)).toBe(draftRno);
            expect((await readSlip(page, draftRno)).head.status).toBe('temporary');
        });

    test('[ISS-73] a blocked customer code rejects save and submit without creating a slip',
        { tag: ['@ar', '@issue'] }, async ({ page }) => {
            缺測資則略過(!draft, 'DATA_NOT_AVAILABLE：ISS-70 draft was not created');
            await startLocal(page);
            const blocked = newSlipFrom(draft!, {
                payment_subject: template.payment_subject, customer_code: BLOCKED_CUSTOMER, customer_name: 'AGENT-TEST blocked customer',
            });
            const blockedText = apiTextRegex('ArSysPaymentItem-CustomerCodeBlocked');
            for (const action of ['save', 'submit'] as const) {
                const body = await persistSlip(page, action, blocked);
                retireIfSubmitted(body, String(body.message || ''), `ISS-73 ${action} with blocked customer`, COMPANY, 'Unpaid');
                expect(body.status, `${action} with blocked customer`).not.toBe(1);
                expect(String(body.message), action).toMatch(blockedText);
            }

            const existing: Slip = { ...draft!, head: { ...draft!.head, customer_code: BLOCKED_CUSTOMER } };
            const resave = await persistSlip(page, 'save', existing);
            expect(resave.status).not.toBe(1);
            expect(String(resave.message)).toMatch(blockedText);
            const after = await readSlip(page, draftRno);
            expect(after.head.customer_code).toBe(draft!.head.customer_code);
            expect(after.head.status).toBe('temporary');
        });

    test('[ISS-72] a Paid slip whose finance 1 cannot be resolved stays temporary',
        { tag: ['@ar', '@issue'] }, async ({ page }) => {
            缺測資則略過(!draft, 'DATA_NOT_AVAILABLE：ISS-70 draft was not created');
            await startLocal(page);
            await createItemFrom(page, template, BAD_FINANCE_SUBJECT, { finance1_pic: UNKNOWN_EMPLID });
            test.info().annotations.push({
                type: 'note',
                description: 'Finance1Required cannot be built: finance1_pic is mandatory in master data, '
                    + 'so the unresolved assignee path (Finance1AssigneesNotFound) is used',
            });

            const rno = await saveDraft(page, newSlipFrom(draft!, {
                payment_subject: BAD_FINANCE_SUBJECT, check_status: 'Paid',
            }));
            recordNegativeDraft(rno, 'ISS-72 Paid submit with unresolved finance 1', COMPANY, 'Paid');
            const saved = await readSlip(page, rno);
            expect(saved.head.check_status).toBe('Paid');

            const body = await persistSlip(page, 'submit', saved);
            retireIfSubmitted(body, rno, 'ISS-72 Paid submit with unresolved finance 1', COMPANY, 'Paid');
            expect(body.status).not.toBe(1);
            expect(String(body.message)).toMatch(new RegExp(
                `${apiTextRegex('ArPaymentApproval-Finance1AssigneesNotFound').source}|`
                + `${apiTextRegex('ArPaymentApproval-Finance1Required').source}`));
            await expectStillTemporary(page, rno);
        });

    test('[ISS-71] a non-TW slip whose department manager cannot be resolved stays temporary',
        { tag: ['@ar', '@issue'] }, async ({ page }) => {
            缺測資則略過(!draft, 'DATA_NOT_AVAILABLE：ISS-70 draft was not created');
            await startLocal(page);
            const items = (await queryItems(page, NON_TW_COMPANY)).filter((row) => row.isenable === 'Y' && !row.customer_code);
            缺測資則略過(items.length === 0, `DATA_NOT_AVAILABLE：${NON_TW_COMPANY} has no enabled payment item`);
            const item = items[0];
            test.info().annotations.push({
                type: 'data',
                description: `${NON_TW_COMPANY} ${String(item.payment_subject)}; dept ${NO_MANAGER_DEPT} manager is not in employeeinfo`,
            });

            const methods = await callApi<Row[]>(page, 'GET',
                `${SLIP_API}/methods?company=${encodeURIComponent(NON_TW_COMPANY)}`);
            const method = (methods.data || [])[0];
            const methodCode = method ? String(method.payment_method ?? method.code ?? method.value ?? '') : '';

            const rno = await saveDraft(page, newSlipFrom(draft!, {
                company: NON_TW_COMPANY,
                payment_type: item.payment_type_code,
                payment_subject: item.payment_subject,
                applicant_dept: NO_MANAGER_DEPT,
                check_status: 'Unpaid',
                ...(methodCode ? { payment_method: methodCode } : {}),
            }));
            recordNegativeDraft(rno, 'ISS-71 non-TW submit without department manager', NON_TW_COMPANY, 'Unpaid');

            const body = await persistSlip(page, 'submit', await readSlip(page, rno));
            retireIfSubmitted(body, rno, 'ISS-71 non-TW submit without department manager', NON_TW_COMPANY, 'Unpaid');
            expect(body.status).not.toBe(1);
            expect(String(body.message)).toMatch(apiTextRegex('ArPaymentApproval-DeptManagerRequired', [rno]));
            await expectStillTemporary(page, rno);
        });
});
