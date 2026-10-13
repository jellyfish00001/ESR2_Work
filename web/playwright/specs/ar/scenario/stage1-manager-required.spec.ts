import { expect, Page, test } from '@playwright/test';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { formItemByI18nKey } from '../../../utils/nz-form';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 開啟開立頁, 讀取開立事項選項 } from '../../../steps/ar/issue';
import { 以API駁回 } from '../../../steps/ar/approval';
import {
    查詢單據簽核流程,
    讀取單據待簽核人,
    讀取繳款單狀態,
    待簽核點進並同意,
    簽核流程是否含主管關,
} from '../../../steps/ar/approval';

/** Step names come from bd_treelevel.levelname (Department／Division) with Department Manager as fallback */
const MANAGER_STEP = /^(Department|Division)$|Dept.?Manager|Department Manager|主管/i;

type PaymentItemRow = Record<string, unknown> & {
    Id?: string; id?: string; company?: string; person_in_charge?: string; payment_type_code?: string;
    payment_subject?: string; customer_code?: string; isenable?: string;
};

/**
 * AGENT-TEST non-TW item with a person in charge, copied from an enabled item of the company
 * Kept after the run: approved slips still resolve their stage 2 approvers from it, and later runs reuse it
 */
async function createNonTwItem(page: Page, items: PaymentItemRow[], company: string): Promise<PaymentItemRow | null> {
    const base = items.find((row) => row.company === company && row.isenable === 'Y' && !row.customer_code
        && !/^AGENT-TEST/.test(String(row.payment_subject)));
    if (!base) {
        return null;
    }
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const headers = { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' };
    const subject = 'AGENT-TEST APV03 non-TW PIC';
    const payload = {
        company, payment_type_code: base.payment_type_code, payment_subject: subject,
        payment_subject_module: base.payment_subject_module, invoice_name: base.invoice_name || 'AGENT-TEST invoice',
        gl_account: base.gl_account, tax_gl_account: '', tax_code: '', assignment: '', cost_center: '', profit_center: '',
        customer_code: '', finance1_pic: base.finance1_pic, finance2_pic: '',
        person_in_charge: process.env.ERS_AR_APPROVER_EMPLID || '10004032', comments: 'AGENT-TEST APV-03 fixture',
        isenable: 'Y', clear_sop: false, assignSteps: [],
    };
    const created = await (await page.request.post(`${apiBase}/api/ArSysPaymentItem`, { headers, data: payload })).json();
    expect(created?.status, `Create ${subject}: ${created?.message}`).toBe(1);
    const query = await (await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
        headers, data: { pageIndex: 1, pageSize: 50, data: { company, companyList: [company], payment_subject: subject } },
    })).json();
    return ((query?.data || []) as PaymentItemRow[]).find((row) => row.payment_subject === subject) || null;
}

test('[APV-02] @ar @scenario loss compensation requires manager approval', async ({ page }) => {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 開啟開立頁(page);
    const applicantDept = await formItemByI18nKey(page, 'applied-dept').locator('input').inputValue();
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const managerResponse = await page.request.get(
        `${apiBase}/api/ApprovalFlow/GetOrganizationHeadList?deptid=${encodeURIComponent(applicantDept)}&levelFrom=100&levelTo=-99&coHeadRequired=true`,
        { headers: await apiSessionHeaders(page) },
    );
    const managers = await managerResponse.json().catch(() => []);
    const hasDepartmentManager = Array.isArray(managers) && managers.some(
        (manager: { emplid?: string; treeLevelNum?: number }) =>
            Number(manager.treeLevelNum) <= 9 && !!String(manager.emplid || '').trim(),
    );
    缺測資則略過(
        !managerResponse.ok() || !hasDepartmentManager,
        `DATA_NOT_AVAILABLE：部門 ${applicantDept} 查無部級主管候選人`,
    );

    const options = await 讀取開立事項選項(page);
    const item = options.find((option) => {
        const labels = [
            option.name,
            option.paymentTypeNameZhtw,
            option.paymentTypeNameZhcn,
            option.paymentTypeNameEn,
        ]
            .filter(Boolean)
            .join(' ');
        return option.company === 'WHQ' && /遺失賠償|遗失赔偿|loss compensation|lost compensation/i.test(labels);
    });
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：目前可用 WHQ options 無遺失賠償事項');

    const seeded = await seedPendingApproval(page, {
        company: 'WHQ',
        paymentType: item!.paymentTypeCode,
        paymentSubject: item!.code,
    });
    const before = await 查詢單據簽核流程(page, seeded.rno);
    expect(before.some((flow) => /^Person In Charge$/i.test(String(flow.stepname || '')))).toBeTruthy();
    const managerBefore = before.find((flow) => MANAGER_STEP.test(String(flow.stepname || '')));
    if (!managerBefore) {
        const cleanupRunId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
        await 切換至簽核人若可(page, { rno: seeded.rno });
        await 以API駁回(
            page,
            seeded.rno,
            seeded.assigneeEmplid,
            `[PW SEED ${cleanupRunId}] APV-02 manager fixture unavailable cleanup`,
        );
        recordRno({
            rno: seeded.rno,
            source: 'APV-02 manager fixture unavailable cleanup',
            expectedStatus: 'rejected',
            nextStage: nextStageForStatus('rejected'),
            persona: seeded.assigneeEmplid,
            company: seeded.company,
            checkStatus: 'Unpaid',
            notes: 'DATA_NOT_AVAILABLE: orgchart head exists but approval EmpOrg.manager_id did not produce manager flow',
        });
        缺測資則略過(true, `DATA_NOT_AVAILABLE：${seeded.rno} EmpOrg.manager_id 未產生部級主管 flow`);
    }

    const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
    expect(await 切換至簽核人若可(page, { rno: seeded.rno })).toBeTruthy();
    await 待簽核點進並同意(page, seeded.rno, `[PW APV-02 ${runId}] loss handler approved`);

    const afterHandler = await 查詢單據簽核流程(page, seeded.rno);
    const pendingManager = afterHandler.find(
        (flow) =>
            MANAGER_STEP.test(String(flow.stepname || '')) &&
            String(flow.status || '').toLowerCase() === 'pending_approval',
    );
    expect(pendingManager, '承辦同意後應進入主管待簽').toBeTruthy();
    expect(await 讀取單據待簽核人(page, seeded.rno)).toBeTruthy();

    expect(await 切換至簽核人若可(page, { rno: seeded.rno })).toBeTruthy();
    await 待簽核點進並同意(page, seeded.rno, `[PW APV-02 ${runId}] manager approved`);
    const finalFlows = await 查詢單據簽核流程(page, seeded.rno);
    expect(finalFlows.some((flow) => String(flow.status || '').toLowerCase() === 'pending_approval'))
        .toBeFalsy();
    const status = await 讀取繳款單狀態(page, seeded.rno);
    expect(status).toBe('pending_approval');
    recordRno({
        rno: seeded.rno,
        source: 'APV-02 loss compensation manager approval',
        expectedStatus: status,
        nextStage: nextStageForStatus(status),
        persona: seeded.persona,
        company: seeded.company,
        checkStatus: 'Unpaid',
        notes: `[PW APV-02 ${runId}] handler and manager signed`,
    });
});

test('[APV-03] @ar @scenario non TW stage1 includes department manager approval', async ({ page }) => {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    const response = await page.request.post(`${getApiBaseUrl().replace(/\/$/, '')}/api/ArSysPaymentItem/query`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
        data: { pageIndex: 1, pageSize: 200, data: {} },
    });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, '非 TW 事項主檔查詢失敗').toBeTruthy();
    const items = (body?.data || []) as PaymentItemRow[];
    let item = items.find((candidate) =>
        !!candidate.company && !/^(WHQ|WIH)|TW/i.test(candidate.company) &&
        (!process.env.ERS_AR_NON_TW_COMPANY || candidate.company === process.env.ERS_AR_NON_TW_COMPANY) &&
        !!String(candidate.person_in_charge || '').trim() &&
        !!candidate.payment_type_code && !!candidate.payment_subject,
    );
    if (!item) {
        item = (await createNonTwItem(page, items, process.env.ERS_AR_NON_TW_COMPANY || 'WCD')) || undefined;
    }
    缺測資則略過(!item, 'DATA_NOT_AVAILABLE：DEV 主檔無非 TW 且含承辦的繳款事項，且無法新增 AGENT-TEST 事項');
    const company = item!.company!;
    expect(company).not.toMatch(/^(WHQ|WIH)|TW/i);
    const seeded = await seedPendingApproval(page, {
        company,
        paymentType: item!.payment_type_code,
        paymentSubject: item!.payment_subject,
        skipIfMissingDepartmentManager: true,
    });
    const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 14);
    try {
        expect(await 簽核流程是否含主管關(page, seeded.rno), '非 TW 應有主管關').toBeTruthy();
        for (let stepIndex = 0; stepIndex < 6; stepIndex += 1) {
            const pending = await 讀取單據待簽核人(page, seeded.rno);
            if (!pending) {
                break;
            }
            expect(await 切換至簽核人若可(page, { rno: seeded.rno })).toBeTruthy();
            await 待簽核點進並同意(page, seeded.rno, `[PW APV-03 ${runId}] stage1 step ${stepIndex + 1}`);
        }
        const finalFlows = await 查詢單據簽核流程(page, seeded.rno);
        expect(finalFlows.length).toBeGreaterThan(0);
        expect(finalFlows.every((flow) => flow.status === 'approved'), '非 TW 第一階段關卡應全部同意').toBeTruthy();
        expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('pending_approval');
        recordRno({
            rno: seeded.rno,
            source: 'APV-03 non TW manager stage1 complete',
            expectedStatus: 'pending_approval',
            nextStage: nextStageForStatus('pending_approval'),
            persona: seeded.persona,
            company: seeded.company,
            checkStatus: 'Unpaid',
            notes: `[PW APV-03 ${runId}] ST-S1-DONE-UNPAID no pending stage1 assignee`,
        });
    } finally {
        const pending = await 讀取單據待簽核人(page, seeded.rno);
        if (pending) {
            await 切換用戶(page, pending.name, { emplid: pending.emplid });
            await 以API駁回(page, seeded.rno, pending.emplid, `[PW SEED ${runId}] APV-03 cleanup`);
            recordRno({
                rno: seeded.rno,
                source: 'APV-03 non TW manager failure cleanup',
                expectedStatus: 'rejected',
                nextStage: nextStageForStatus('rejected'),
                persona: pending.emplid,
                company: seeded.company,
                checkStatus: 'Unpaid',
                notes: `[PW SEED ${runId}] cleaned incomplete non TW approval`,
            });
        }
    }
});