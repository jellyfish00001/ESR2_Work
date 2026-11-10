import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
    查詢單據簽核流程, 讀取單據待簽核人, 待簽核點進並同意,
    以Stub設定收款狀態, 呼叫產生第二階段, 以API駁回,
    填寫簽核意見, 駁回簽核,
} from '../../../steps/ar/approval';
import { 查詢入帳主檔清單 } from '../../../steps/ar/carry/query-carry-detail';
import { 啟動第二階段簽核, 新增已繳款對帳單明細, 簽核至會計一關 } from '../../../steps/ar/carry';
import {
    開啟開立頁, 開啟既有開立頁, 填寫開立表頭, 挑選含承辦之開立表頭, 新增一筆明細, 送出開立,
} from '../../../steps/ar/issue';

type CaseId = 'APV11' | 'APV12' | 'APV14';
type PaymentItem = {
    company: string;
    payment_type_code: string;
    payment_subject: string;
    person_in_charge?: string;
    finance1_pic?: string;
    finance2_pic?: string;
};
type Flow = Awaited<ReturnType<typeof 查詢單據簽核流程>>[number] & {
    id: string;
    rno: string;
    comment?: string;
    approvedate?: string;
};
type OwnSeed = {
    rno: string;
    caseId: CaseId;
    runId: string;
    persona: string;
    status: string;
    checkStatus: string;
    complete: boolean;
};
const apiBase = getApiBaseUrl().replace(/\/$/, '');
const pic2Name = 'Person In Charge 2nd';
const finance1Name = 'Finance 1';
const finance2Name = 'Finance 2';
/** Fund step approvers; the approver maintenance dictionary stores Treasure */
const fundStepNames = ['Fund', 'Treasury', 'Treasure'];
const fixtureApprover = process.env.ERS_AR_APPROVER_EMPLID || '10004032';
const finance2Subject = 'AGENT-TEST APV11 Finance2';
/** Carry generation on entering Finance 1 needs this item's customer code and a bound statement */
const carryBaseSubject = 'CPBG NB/DT';
const statementDate = '2026-01-15';
const statementKeyword = 'AGENT-TEST-QR-BNK';
type Approver = {
    Id?: string; id?: string; company?: string; step_name?: string; approver_emplid?: string; approver_name?: string;
};
/** ArApprover query treats a missing category／step_name as an exact null match; -1 means all */
const allWhqApprovers = { company: 'WHQ', category: '-1', step_name: '-1' };

/** Build a unique marker shared by seed details, approvals and ledger notes */
function marker(seed: OwnSeed): string {
    return `[PW ${seed.caseId} ${seed.runId}]`;
}

/** Split actual master and flow assignee lists without substituting a test identity */
function assignees(raw?: string): string[] {
    return String(raw || '').split(/[;,]/).map((value) => value.trim()).filter(Boolean);
}

/** Read all existing master pages; transport and business errors are failures, not fixture skips */
async function readMasterRows<Row>(page: Page, endpoint: string, filter: Record<string, unknown> = {}): Promise<Row[]> {
    const rows: Row[] = [];
    for (let pageIndex = 1; pageIndex <= 100; pageIndex += 1) {
        const response = await page.request.post(`${apiBase}/api/${endpoint}/query`, {
            headers: await apiSessionHeaders(page), data: { pageIndex, pageSize: 200, data: filter },
        });
        expect(response.ok(), `${endpoint} query HTTP ${response.status()}`).toBeTruthy();
        const body = await response.json();
        expect(body.status, `${endpoint}: ${body.message}`).toBe(1);
        expect(Array.isArray(body.data), `${endpoint} query rows`).toBeTruthy();
        rows.push(...body.data);
        if (body.data.length < 200) {
            return rows;
        }
    }
    throw new Error(`${endpoint} master pagination exceeded the safety limit`);
}

/** Select the exact existing WHQ item before creating any document */
async function selectFixture(page: Page, caseId: CaseId): Promise<PaymentItem> {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    const items = await readMasterRows<PaymentItem>(page, 'ArSysPaymentItem');
    const paymentType = caseId === 'APV14' ? 'AR01' : 'AR03';
    const candidates = items.filter((item) => item.company === 'WHQ' &&
        item.payment_type_code === paymentType && !!item.payment_subject &&
        assignees(item.person_in_charge).length > 0 && assignees(item.finance1_pic).length > 0);
    const item = candidates[0];
    test.skip(!item, `DATA_NOT_AVAILABLE: WHQ ${paymentType} requires existing PIC/Finance1; no seed created`);
    return item!;
}

/**
 * AGENT-TEST copy of WHQ CPBG NB/DT with Finance 2, kept for reuse because approved slips reference it
 * Rows of an older shape (no customer code, other type) are removed first
 */
async function ensureFinance2Item(page: Page): Promise<PaymentItem> {
    const headers = { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' };
    const items = await readMasterRows<PaymentItem & Record<string, unknown>>(page, 'ArSysPaymentItem');
    const base = items.find((row) => row.company === 'WHQ' && row.payment_subject === carryBaseSubject);
    test.skip(!base || !base.customer_code || assignees(base.person_in_charge).length === 0,
        `DATA_NOT_AVAILABLE: WHQ ${carryBaseSubject} with customer code and PIC is missing`);
    const customerCode = await resolveCustomerCode(page, String(base!.customer_code));
    const existing = items.find((row) => row.company === 'WHQ' && row.payment_subject === finance2Subject);
    if (existing && existing.payment_type_code === base!.payment_type_code && existing.customer_code === customerCode
        && existing.finance2_pic === fixtureApprover) {
        return existing;
    }
    if (existing) {
        await page.request.fetch(`${apiBase}/api/ArSysPaymentItem`, {
            method: 'DELETE', headers, data: { Id: String(existing.Id ?? existing.id ?? '') },
        });
    }
    const response = await page.request.post(`${apiBase}/api/ArSysPaymentItem`, {
        headers,
        data: {
            company: 'WHQ', payment_type_code: base!.payment_type_code, payment_subject: finance2Subject,
            payment_subject_module: base!.payment_subject_module, invoice_name: base!.invoice_name || 'AGENT-TEST invoice',
            gl_account: base!.gl_account, tax_gl_account: base!.tax_gl_account || '', tax_code: base!.tax_code || '',
            assignment: base!.assignment || '', cost_center: base!.cost_center || '', profit_center: base!.profit_center || '',
            customer_code: customerCode, finance1_pic: base!.finance1_pic, finance2_pic: fixtureApprover,
            person_in_charge: base!.person_in_charge, comments: 'AGENT-TEST APV-11 fixture', isenable: 'Y',
            clear_sop: false, assignSteps: [],
        },
    });
    const body = await response.json();
    expect(body.status, `Create ${finance2Subject}: ${body.message}`).toBe(1);
    const created = (await readMasterRows<PaymentItem>(page, 'ArSysPaymentItem'))
        .find((row) => row.company === 'WHQ' && row.payment_subject === finance2Subject);
    expect(created, `${finance2Subject} is queryable after create`).toBeTruthy();
    return created!;
}

/** The base item's customer code when it exists in the customer master (item save checks it), else the first unblocked one */
async function resolveCustomerCode(page: Page, preferred: string): Promise<string> {
    const headers = { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' };
    const query = async (code: string) => {
        const response = await page.request.post(`${apiBase}/api/ArSysVcfCustomer/query`, {
            headers, data: { pageIndex: 1, pageSize: 50, data: { company_code: '', customer_code: code, customer_name: '' } },
        });
        const body = await response.json();
        expect(body.status, `Query customers: ${body.message}`).toBe(1);
        return (body.data || []) as Array<{ customer_code?: string; customer_name?: string; is_block?: string }>;
    };
    const usable = (rows: Array<{ customer_code?: string; customer_name?: string; is_block?: string }>) =>
        rows.find((row) => !!row.customer_code && !row.is_block && !/^AGENT-TEST/.test(row.customer_name || ''));
    const exact = usable((await query(preferred)).filter((row) => row.customer_code === preferred));
    const picked = exact || usable(await query(''));
    test.skip(!picked, 'DATA_NOT_AVAILABLE: no unblocked customer code for the Finance 2 item');
    return String(picked!.customer_code);
}

/** Add a temporary WHQ Treasure approver when none is configured; returns its id for removal */
async function ensureFundApprover(page: Page): Promise<string> {
    const configured = (await readMasterRows<Approver>(page, 'ArApprover', allWhqApprovers))
        .filter((row) => fundStepNames.includes(row.step_name || '') && assignees(row.approver_emplid).length > 0);
    const leftover = configured.find((row) => /^AGENT-TEST/.test(row.approver_name || ''));
    if (leftover) {
        return String(leftover.Id ?? leftover.id ?? '');
    }
    if (configured.length > 0) {
        return '';
    }
    const headers = { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' };
    const response = await page.request.post(`${apiBase}/api/ArApprover/add`, {
        headers,
        data: {
            company: 'WHQ', plant: 'ALL', approver_emplid: fixtureApprover, approver_name: 'AGENT-TEST APV-12',
            category: 'payment', step_name: 'Treasure', signlevel: '',
        },
    });
    const body = await response.json();
    expect(body.status, `Add WHQ Treasure approver: ${body.message}`).toBe(1);
    const added = (await readMasterRows<Approver>(page, 'ArApprover', allWhqApprovers)).find((row) =>
        row.step_name === 'Treasure' && row.approver_emplid === fixtureApprover);
    expect(added, 'added Treasure approver is queryable').toBeTruthy();
    return String(added!.Id ?? added!.id ?? '');
}

/** Remove the temporary approver so other WHQ CASH slips in DEV are not routed to it */
async function removeApprover(page: Page, id: string): Promise<void> {
    if (!id) {
        return;
    }
    await 切換用戶(page, getSwitchUserKeyword());
    const response = await page.request.post(`${apiBase}/api/ArApprover/delete`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' }, data: [id],
    });
    const body = await response.json();
    expect(body.status, `Remove temporary approver: ${body.message}`).toBe(1);
}

/** Record only this case's saved RNO, retaining approved seeds even when later assertions fail */
function recordSeed(seed: OwnSeed, note: string): void {
    let stage = seed.status;
    if (seed.status === 'approved') {
        stage = 'ST-APPROVED';
    }
    recordRno({
        rno: seed.rno, source: `${seed.caseId} own stage2 chain`, expectedStatus: seed.status,
        nextStage: nextStageForStatus(seed.status), persona: seed.persona, company: 'WHQ',
        checkStatus: seed.checkStatus,
        notes: `${marker(seed)} ${stage}; ${note}; checksComplete=${seed.complete}; stub path; no statements`,
    });
}

/** Adapt only this page's seed POST calls to label details and capture a successful save before submit */
async function createOwnSeed(page: Page, seed: OwnSeed, item: PaymentItem): Promise<void> {
    const originalPost = page.request.post;
    const boundPost = originalPost.bind(page.request);
    page.request.post = async (url, options) => {
        let requestOptions = options;
        const isSeedWrite = /\/api\/ArPaymentSlip\/(save|submit)(?:\?|$)/i.test(url);
        if (isSeedWrite && options?.multipart && 'details' in options.multipart) {
            const details = JSON.parse(String(options.multipart.details)) as Array<Record<string, unknown>>;
            requestOptions = {
                ...options,
                multipart: {
                    ...options.multipart,
                    details: JSON.stringify(details.map((detail) => ({
                        ...detail, item_desc: `${marker(seed)} own Unpaid seed`,
                        description: `${marker(seed)} own Unpaid seed; stub Paid stage2`,
                    }))),
                },
            };
        }
        const response = await boundPost(url, requestOptions);
        if (/\/api\/ArPaymentSlip\/save(?:\?|$)/i.test(url) && response.ok()) {
            const body = await response.json();
            if (body.status === 1 && body.message) {
                seed.rno = String(body.message).trim();
                recordSeed(seed, 'formal save completed; submit not yet confirmed');
            }
        }
        return response;
    };
    try {
        const seeded = await seedPendingApproval(page, {
            company: 'WHQ', checkStatus: 'Unpaid', requireFinance1: true,
            paymentType: item.payment_type_code, paymentSubject: item.payment_subject,
            ...(seed.caseId === 'APV12' ? { paymentMethod: 'CASH' } : {}),
        });
        expect(seeded.rno).toBe(seed.rno);
        seed.persona = seeded.persona;
        const head = await readHead(page, seed);
        expect(head.company).toBe('WHQ');
        expect(head.payment_type).toBe(item.payment_type_code);
        expect(head.payment_subject).toBe(item.payment_subject);
        expect(head.check_status).toBe('Unpaid');
        expect(head.status).toBe('pending_approval');
        if (seed.caseId === 'APV12') {
            expect(head.payment_method).toBe('CASH');
        }
        recordSeed(seed, 'formal save/submit completed; ST-S1-PENDING');
    } finally {
        page.request.post = originalPost;
    }
}

/** Query the real head and update the cleanup state before asserting final behavior */
async function readHead(page: Page, seed: OwnSeed): Promise<Record<string, string>> {
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
        headers: await apiSessionHeaders(page), data: { rno: seed.rno },
    });
    expect(response.ok(), `slip query HTTP ${response.status()}`).toBeTruthy();
    const body = await response.json();
    expect(body.status, `slip query: ${body.message}`).toBe(1);
    expect(body.data?.head?.rno).toBe(seed.rno);
    seed.status = String(body.data.head.status).toLowerCase();
    seed.checkStatus = String(body.data.head.check_status);
    return body.data.head;
}

/** Reuse the flow query while validating the DTO metadata omitted by the helper's narrow type */
async function readFlows(page: Page, seed: OwnSeed): Promise<Flow[]> {
    const rows = await 查詢單據簽核流程(page, seed.rno);
    const flows = rows.map((row) => {
        const metadata = row as typeof row & { id?: string; Id?: string; rno?: string; comment?: string };
        const id = metadata.id || metadata.Id || '';
        expect(id, 'real flow ID required').toBeTruthy();
        expect(metadata.rno).toBe(seed.rno);
        return { ...row, id, rno: metadata.rno! } as Flow;
    });
    expect(new Set(flows.map((flow) => flow.id)).size).toBe(flows.length);
    return flows.sort((left, right) => Number(left.order) - Number(right.order));
}

/** Switch to the exact active flow assignee and verify that identity before any UI action */
async function switchAssignee(page: Page, emplid: string): Promise<void> {
    await 切換用戶(page, emplid, { emplid });
    const active = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') ||
        localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '');
    expect(active, 'UI must be the actual assignee').toBe(emplid);
    await apiSessionHeaders(page);
}

/** Approve an original pending flow via UI and assert its ID, name, approver, comment and progression */
async function approveFlow(page: Page, seed: OwnSeed, original: Flow): Promise<void> {
    const before = await readFlows(page, seed);
    const pending = before.filter((flow) => flow.status === 'pending_approval');
    expect(pending).toHaveLength(1);
    expect(pending[0].id).toBe(original.id);
    expect(pending[0].stepname).toBe(original.stepname);
    const assignee = await 讀取單據待簽核人(page, seed.rno);
    expect(assignee?.emplid, 'pending original flow requires a real assignee').toBeTruthy();
    expect(assignees(pending[0].aassignedemplid)).toContain(assignee!.emplid);
    expect(assignee!.stepname).toBe(original.stepname);
    await switchAssignee(page, assignee!.emplid);
    const comment = `${marker(seed)} approve ${original.stepname} order ${original.order}`;
    const responsePromise = page.waitForResponse((response) =>
        /\/ArPaymentApproval\/approve(?:\?|$)/i.test(response.url()) &&
        response.request().method() === 'POST').catch(() => null);
    const [actionResult, responseResult] = await Promise.allSettled([
        待簽核點進並同意(page, seed.rno, comment), responsePromise,
    ]);
    if (responseResult.status === 'rejected') {
        throw responseResult.reason;
    }
    const response = responseResult.value;
    if (!response && actionResult.status === 'rejected') {
        throw actionResult.reason;
    }
    expect(response, 'UI approve must send the actual approval request').not.toBeNull();
    expect(response!.ok(), `approve HTTP ${response!.status()}`).toBeTruthy();
    const body = await response!.json();
    expect(body.status, `approve ${original.stepname}: ${body.message}`).toBe(1);
    if (actionResult.status === 'rejected') {
        throw actionResult.reason;
    }
    const after = await readFlows(page, seed);
    const signed = after.find((flow) => flow.id === original.id);
    expect(signed?.stepname).toBe(original.stepname);
    expect(signed?.status).toBe('approved');
    expect(assignees(signed?.approveremplid)).toContain(assignee!.emplid);
    expect(signed?.comment).toBe(comment);
    expect(signed?.approvedate, 'actual approval timestamp').toBeTruthy();
    expect(after.map((flow) => flow.id)).toEqual(before.map((flow) => flow.id));
    const remaining = after.filter((flow) => flow.status === 'pending_approval');
    const head = await readHead(page, seed);
    if (head.status !== 'approved') {
        expect(remaining).toHaveLength(1);
        expect(Number(remaining[0].order)).toBeGreaterThan(Number(original.order));
    } else {
        expect(remaining).toHaveLength(0);
    }
    recordSeed(seed, `original ${original.stepname} approved by actual assignee`);
}

/** Reject only the current pending flow of the captured own seed; never destroy an approved document */
async function cleanupOwnSeed(page: Page, seed: OwnSeed): Promise<void> {
    if (!seed.rno) {
        return;
    }
    const head = await readHead(page, seed);
    if (head.status === 'approved') {
        recordSeed(seed, 'ST-APPROVED retained; no destructive cleanup');
        return;
    }
    const flows = await readFlows(page, seed);
    const current = flows.find((flow) => flow.status === 'pending_approval');
    if (head.status === 'pending_approval') {
        expect(current, 'incomplete own seed must expose its current pending gate for cleanup').toBeTruthy();
        const emplid = assignees(current!.aassignedemplid)[0];
        expect(emplid, 'cleanup requires the actual current pending assignee').toBeTruthy();
        await switchAssignee(page, emplid);
        await 以API駁回(page, seed.rno, emplid, `${marker(seed)} cleanup incomplete own seed`);
        expect((await readHead(page, seed)).status).toBe('rejected');
        recordSeed(seed, 'incomplete own seed rejected by current pending assignee');
        return;
    }
    expect(['temporary', 'rejected', 'returned', 'canceled']).toContain(head.status);
    recordSeed(seed, 'no pending flow; saved draft or terminal own seed only');
}

/**
 * 未完成單以 UI 駁回清理（APV-14 主路徑）；已核准保留
 */
async function cleanupOwnSeedViaUi(page: Page, seed: OwnSeed): Promise<void> {
    if (!seed.rno) {
        return;
    }
    const head = await readHead(page, seed);
    if (head.status === 'approved') {
        recordSeed(seed, 'ST-APPROVED retained; no destructive cleanup');
        return;
    }
    if (head.status !== 'pending_approval') {
        expect(['temporary', 'rejected', 'returned', 'canceled']).toContain(head.status);
        recordSeed(seed, 'no pending flow; saved draft or terminal own seed only');
        return;
    }
    const flows = await readFlows(page, seed);
    const current = flows.find((flow) => flow.status === 'pending_approval');
    expect(current, 'incomplete own seed must expose its current pending gate for cleanup').toBeTruthy();
    const emplid = assignees(current!.aassignedemplid)[0];
    expect(emplid, 'cleanup requires the actual current pending assignee').toBeTruthy();
    await switchAssignee(page, emplid);
    await 開啟既有開立頁(
        page,
        JSON.stringify({ rno: seed.rno, preUrl: 'ar-payment-report-pending-approval' }),
    );
    await 填寫簽核意見(page, `${marker(seed)} cleanup incomplete own seed via UI`);
    await 駁回簽核(page);
    expect((await readHead(page, seed)).status).toBe('rejected');
    recordSeed(seed, 'incomplete own seed rejected via UI by current pending assignee');
}

/**
 * APV-14：UI 開立 Unpaid AR01 → stub Paid＋產 Stage2（模擬 Job，非表單）→ UI 簽 Stage1／PIC2
 * 斷言讀 flows／head 僅作結果核對（帶畫面 session）；缺 AR01 主檔時 skip，由 DEV DB 補基本資料後重跑
 */
async function runAr01NoNeedPostUi(page: Page): Promise<void> {
    const fixture = await test.step('select readonly existing AR01 payment item', () =>
        selectFixture(page, 'APV14'));
    const seed: OwnSeed = {
        rno: '', caseId: 'APV14', runId: `${Date.now()}-${test.info().workerIndex}`,
        persona: getSwitchUserKeyword(), status: 'temporary', checkStatus: 'Unpaid', complete: false,
    };
    try {
        await test.step('create Unpaid AR01 through UI fill and submit', async () => {
            await page.goto('/ers/home');
            await 切換用戶(page, seed.persona);
            const header = await 挑選含承辦之開立表頭(page, {
                company: 'WHQ',
                paymentType: fixture.payment_type_code,
                paymentSubject: fixture.payment_subject,
                checkStatus: 'Unpaid',
            });
            await 開啟開立頁(page);
            await 填寫開立表頭(page, header);
            const detail = {
                ...loadIssueDetailFromEnv(),
                description: `${marker(seed)} UI Unpaid; stub Paid stage2`,
                payerName: `${marker(seed)} payer`,
            };
            await 新增一筆明細(page, detail);
            seed.rno = await 送出開立(page);
            expect(seed.rno, 'UI submit must return rno').toBeTruthy();
            const head = await readHead(page, seed);
            expect(head.company).toBe('WHQ');
            expect(head.payment_type).toBe(fixture.payment_type_code);
            expect(head.payment_subject).toBe(fixture.payment_subject);
            expect(head.check_status).toBe('Unpaid');
            expect(head.status).toBe('pending_approval');
            recordSeed(seed, 'UI save/submit completed; ST-S1-PENDING');
        });

        const stage1 = await readFlows(page, seed);
        expect(stage1.length, 'UI submit must create Stage1').toBeGreaterThan(0);
        expect(stage1.every((flow) => ['Person In Charge', 'Department Manager'].includes(flow.stepname || '')))
            .toBeTruthy();

        // 無對帳單路徑：Paid 與 Stage2 無法由開立表單產生，暫代 Job（非 UI 填表）
        await 以Stub設定收款狀態(page, seed.rno, 'Paid');
        await 呼叫產生第二階段(page, seed.rno);
        expect((await readHead(page, seed)).check_status).toBe('Paid');

        const generated = await readFlows(page, seed);
        const stage2 = generated.filter((flow) => !stage1.some((original) => original.id === flow.id));
        expect(stage2.length, 'Stage2 must have original generated gates').toBeGreaterThan(0);
        expect(stage2.every((flow) => flow.status === 'future_approval')).toBeTruthy();
        expect(Math.min(...stage2.map((flow) => Number(flow.order))))
            .toBeGreaterThan(Math.max(...stage1.map((flow) => Number(flow.order))));
        for (const original of stage1) {
            expect(generated.find((flow) => flow.id === original.id)).toEqual(original);
        }
        const expectedNames = [pic2Name, finance1Name];
        if (assignees(fixture.finance2_pic).length > 0) {
            expectedNames.push(finance2Name);
        }
        expect(stage2.map((flow) => flow.stepname)).toEqual(expectedNames);
        expect(assignees(stage2.find((flow) => flow.stepname === pic2Name)?.aassignedemplid).sort())
            .toEqual(assignees(fixture.person_in_charge).sort());
        expect(assignees(stage2.find((flow) => flow.stepname === finance1Name)?.aassignedemplid).sort())
            .toEqual(assignees(fixture.finance1_pic).sort());

        for (const original of stage1) {
            await test.step(`approve original stage1 ${original.stepname} via UI`, () =>
                approveFlow(page, seed, original));
        }

        const afterStage1 = await readFlows(page, seed);
        const pic2 = afterStage1.find((flow) => flow.stepname === pic2Name);
        expect(pic2, 'AR01 keeps Person In Charge 2nd for a real assignee').toBeTruthy();
        expect(pic2!.status).toBe('pending_approval');
        expect(assignees(pic2!.aassignedemplid).sort())
            .toEqual(assignees(fixture.person_in_charge).sort());
        expect(pic2!.aassignedemplid).not.toBe('system');
        await test.step('approve AR01 PIC2 via UI before system closes finance', () =>
            approveFlow(page, seed, pic2!));

        expect((await readHead(page, seed)).status).toBe('approved');
        const closed = await readFlows(page, seed);
        expect(closed.map((flow) => flow.id)).toEqual(generated.map((flow) => flow.id));
        for (const stepName of [finance1Name, finance2Name]) {
            const signed = closed.find((flow) => flow.stepname === stepName);
            if (!signed) {
                continue;
            }
            expect(signed.status).toBe('approved');
            expect(signed.aassignedemplid).toBe('system');
            expect(signed.approveremplid).toBe('system');
            expect(signed.comment).toBe('NoNeedPost');
        }
        const signedPic = closed.find((flow) => flow.id === pic2!.id);
        expect(signedPic?.status).toBe('approved');
        expect(signedPic?.aassignedemplid).not.toBe('system');
        expect(signedPic?.approveremplid).not.toBe('system');
        expect(closed.every((flow) => flow.status === 'approved')).toBeTruthy();
        seed.complete = true;
        recordSeed(seed, 'ST-AR01-CLOSED; UI approvals; Finance system NoNeedPost');
    } finally {
        await cleanupOwnSeedViaUi(page, seed);
    }
}

/** Execute a fresh formal seed, stub Stage2, real UI approvals and unconditional own-seed cleanup */
async function runCase(page: Page, caseId: CaseId): Promise<void> {
    const fixture = await test.step('select readonly existing payment item fixture', () => selectFixture(page, caseId));
    const seed: OwnSeed = {
        rno: '', caseId, runId: `${Date.now()}-${test.info().workerIndex}`,
        persona: getSwitchUserKeyword(), status: 'temporary', checkStatus: 'Unpaid', complete: false,
    };
    let temporaryApproverId = '';
    try {
        if (caseId === 'APV12') {
            temporaryApproverId = await ensureFundApprover(page);
        }
        await test.step('create own Unpaid seed through formal save and submit', () =>
            createOwnSeed(page, seed, fixture));
        const stage1 = await readFlows(page, seed);
        expect(stage1.length, 'formal submit must create Stage1').toBeGreaterThan(0);
        expect(stage1.every((flow) => ['Person In Charge', 'Department Manager'].includes(flow.stepname || '')))
            .toBeTruthy();
        await 以Stub設定收款狀態(page, seed.rno, 'Paid');
        await 呼叫產生第二階段(page, seed.rno);
        expect((await readHead(page, seed)).check_status).toBe('Paid');
        const generated = await readFlows(page, seed);
        const stage2 = generated.filter((flow) => !stage1.some((original) => original.id === flow.id));
        expect(stage2.length, 'Stage2 must have original generated gates').toBeGreaterThan(0);
        expect(stage2.every((flow) => flow.status === 'future_approval')).toBeTruthy();
        expect(Math.min(...stage2.map((flow) => Number(flow.order))))
            .toBeGreaterThan(Math.max(...stage1.map((flow) => Number(flow.order))));
        for (const original of stage1) {
            expect(generated.find((flow) => flow.id === original.id)).toEqual(original);
        }
        const fund = stage2.find((flow) => ['Fund', 'Treasury'].includes(flow.stepname || ''));
        if (caseId === 'APV12' && !fund) {
            const configured = await readMasterRows<Approver>(page, 'ArApprover', allWhqApprovers);
            const hasFund = configured.some((row) =>
                fundStepNames.includes(row.step_name || '') && assignees(row.approver_emplid).length > 0);
            expect(hasFund, 'configured Fund/Treasury missing from generated Stage2 is a bug, not a skip').toBe(false);
            await cleanupOwnSeed(page, seed);
            expect(seed.status, 'clean own seed before missing Fund fixture skip').toBe('rejected');
            test.skip(true, `DATA_NOT_AVAILABLE: WHQ has no configured Fund/Treasury; own ${seed.rno} rejected`);
        }
        const expectedNames = [pic2Name, finance1Name];
        if (assignees(fixture.finance2_pic).length > 0) {
            expectedNames.push(finance2Name);
        }
        if (fund) {
            expectedNames.unshift(fund.stepname!);
        }
        expect(stage2.map((flow) => flow.stepname)).toEqual(expectedNames);
        expect(assignees(stage2.find((flow) => flow.stepname === pic2Name)?.aassignedemplid).sort())
            .toEqual(assignees(fixture.person_in_charge).sort());
        expect(assignees(stage2.find((flow) => flow.stepname === finance1Name)?.aassignedemplid).sort())
            .toEqual(assignees(fixture.finance1_pic).sort());
        if (expectedNames.includes(finance2Name)) {
            expect(assignees(stage2.find((flow) => flow.stepname === finance2Name)?.aassignedemplid).sort())
                .toEqual(assignees(fixture.finance2_pic).sort());
        }
        for (const original of stage1) {
            await test.step(`approve original stage1 ${original.stepname}`, () => approveFlow(page, seed, original));
        }
        if (caseId === 'APV14') {
            const afterStage1 = await readFlows(page, seed);
            const pic2 = afterStage1.find((flow) => flow.stepname === pic2Name);
            expect(pic2, 'AR01 keeps Person In Charge 2nd for a real assignee').toBeTruthy();
            expect(pic2!.status).toBe('pending_approval');
            expect(assignees(pic2!.aassignedemplid).sort())
                .toEqual(assignees(fixture.person_in_charge).sort());
            expect(pic2!.aassignedemplid).not.toBe('system');
            await test.step('approve AR01 PIC2 before system closes finance', () => approveFlow(page, seed, pic2!));
            expect((await readHead(page, seed)).status).toBe('approved');
            const closed = await readFlows(page, seed);
            expect(closed.map((flow) => flow.id)).toEqual(generated.map((flow) => flow.id));
            for (const stepName of [finance1Name, finance2Name]) {
                const signed = closed.find((flow) => flow.stepname === stepName);
                if (!signed) {
                    continue;
                }
                expect(signed.status).toBe('approved');
                expect(signed.aassignedemplid).toBe('system');
                expect(signed.approveremplid).toBe('system');
                expect(signed.comment).toBe('NoNeedPost');
            }
            const signedPic = closed.find((flow) => flow.id === pic2!.id);
            expect(signedPic?.status).toBe('approved');
            expect(signedPic?.aassignedemplid).not.toBe('system');
            expect(signedPic?.approveremplid).not.toBe('system');
        } else {
            expect(fund, 'CASH requires a real Fund/Treasury flow').toBeTruthy();
            for (const original of stage2.filter((flow) => ![finance1Name, finance2Name].includes(flow.stepname || ''))) {
                await test.step(`approve original stage2 ${original.stepname}`, () => approveFlow(page, seed, original));
            }
            const afterFund = await readFlows(page, seed);
            expect(afterFund.find((flow) => flow.id === fund!.id)?.status).toBe('approved');
            expect(afterFund.find((flow) => flow.stepname === finance1Name)?.status).toBe('pending_approval');
            seed.complete = true;
            recordSeed(seed, 'Fund and PIC2 approved; stub path stops at Finance 1 because carry needs a bound statement');
            return;
        }
        expect((await readHead(page, seed)).status).toBe('approved');
        const finalFlows = await readFlows(page, seed);
        expect(finalFlows.map((flow) => flow.id)).toEqual(generated.map((flow) => flow.id));
        expect(finalFlows.every((flow) => flow.status === 'approved')).toBeTruthy();
        seed.complete = true;
        recordSeed(seed, 'ST-APPROVED; original flows and approval comments verified');
    } finally {
        try {
            await cleanupOwnSeed(page, seed);
        } finally {
            await removeApprover(page, temporaryApproverId);
        }
    }
}

/** Paid slip bound to an AGENT-TEST statement so Finance 1 gets a carry, then Finance 1 and Finance 2 approve */
async function runFinance2Chain(page: Page): Promise<void> {
    const seed: OwnSeed = {
        rno: '', caseId: 'APV11', runId: `${Date.now()}-${test.info().workerIndex}`,
        persona: getSwitchUserKeyword(), status: 'temporary', checkStatus: 'Paid', complete: false,
    };
    await page.goto('/ers/home');
    await 切換用戶(page, seed.persona);
    const item = await ensureFinance2Item(page);
    try {
        const header = await 挑選含承辦之開立表頭(page, {
            company: 'WHQ', paymentSubject: item.payment_subject, paymentMethod: '二維碼支付', checkStatus: 'Paid',
        });
        await 開啟開立頁(page);
        await 填寫開立表頭(page, header);
        const picked = await 新增已繳款對帳單明細(page, {
            paymentDate: statementDate, rowKeyword: statementKeyword, payerName: marker(seed), currency: 'NTD',
        });
        test.skip(!picked, `DATA_NOT_AVAILABLE: no unbound ${statementKeyword} statement on ${statementDate}; upload via BNK-01`);
        seed.rno = await 送出開立(page);
        recordSeed(seed, `statement ${statementKeyword} ${statementDate} bound; ST-S1-PENDING`);

        let atFinance1 = await 簽核至會計一關(page, seed.rno, 6);
        if (!atFinance1) {
            await 啟動第二階段簽核(page, seed.rno);
            atFinance1 = await 簽核至會計一關(page, seed.rno, 6);
        }
        expect(atFinance1, `${seed.rno} reaches Finance 1`).toBe(true);
        const flows = await readFlows(page, seed);
        const names = flows.map((flow) => flow.stepname);
        expect(names.slice(-3)).toEqual([pic2Name, finance1Name, finance2Name]);
        expect(flows.find((flow) => flow.stepname === pic2Name)?.status).toBe('approved');
        expect(assignees(flows.find((flow) => flow.stepname === finance1Name)?.aassignedemplid).sort())
            .toEqual(assignees(item.finance1_pic).sort());
        expect(assignees(flows.find((flow) => flow.stepname === finance2Name)?.aassignedemplid)).toEqual([fixtureApprover]);
        expect(await 查詢入帳主檔清單(page, seed.rno), 'carry is generated on entering Finance 1').not.toHaveLength(0);

        for (const name of [finance1Name, finance2Name]) {
            const original = (await readFlows(page, seed)).find((flow) => flow.stepname === name)!;
            await test.step(`approve ${name}`, () => approveFlow(page, seed, original));
        }
        expect((await readHead(page, seed)).status).toBe('approved');
        expect((await readFlows(page, seed)).every((flow) => flow.status === 'approved')).toBeTruthy();
        seed.complete = true;
        recordSeed(seed, 'ST-APPROVED; PIC2, Finance 1 and Finance 2 approved on a statement-bound Paid slip');
    } finally {
        await cleanupOwnSeed(page, seed);
    }
}

test.describe('stage2 own-seed approved chains', () => {
    test.describe.configure({ mode: 'default' });
    test.setTimeout(240_000);

    test('[APV-11] @ar @scenario stage2 chain PIC2 Finance1 Finance2 to approved', async ({ page }) => {
        test.setTimeout(420_000);
        await runFinance2Chain(page);
    });

    test('[APV-12] @ar @scenario CASH stage2 Fund approval', async ({ page }) => {
        await runCase(page, 'APV12');
    });

    test('[APV-14] @ar @scenario AR01 PIC2 approves then system closes finance NoNeedPost', async ({ page }) => {
        await runAr01NoNeedPostUi(page);
    });
});