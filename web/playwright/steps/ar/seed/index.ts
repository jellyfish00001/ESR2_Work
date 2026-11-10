/** 原中文檔名：API seed — 以本機 API 建立常用繳款簽核狀態 */
import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../common/switch-user';
import { 缺測資則略過 } from '../../common/skip-if-no-data';
import { 查詢單據簽核流程, 讀取單據待簽核人 } from '../approval/read-pending-approvers';
import { 讀取繳款單狀態 } from '../approval/read-slip-status';
import {
    以API駁回,
    以API返回,
    以Stub設定收款狀態,
    呼叫產生第二階段,
    連續同意至核准,
} from '../approval';
import { 啟動第二階段簽核, 簽核至會計一關, 簽核至指定關卡 } from '../carry/approve-to-finance1';
import { 開啟開立頁 } from '../issue';

type PaymentItemRow = {
    company?: string;
    payment_type_code?: string;
    payment_subject?: string;
    payment_method?: string;
    person_in_charge?: string;
    finance1_pic?: string;
    customer_code?: string;
};

type PaymentMethod = {
    code?: string;
};

type CompanyOption = {
    companyCategory?: string;
    baseCurrency?: string;
    area?: string;
};

type PaidStatement = {
    id: string;
    amount: number;
    currency?: string;
    slipCode?: string;
};

type SeedOptions = {
    company?: string;
    checkStatus?: string;
    requireFinance1?: boolean;
    requireMultiplePic?: boolean;
    paymentMethod?: string;
    paymentType?: string;
    paymentSubject?: string;
    /** 入賬產製必填；WHQ QR fixture 常用 0000680013 */
    customerCode?: string;
    skipIfMissingDepartmentManager?: boolean;
    /** Paid 送出必填：明細綁定的未過帳對帳單 id */
    stmtId?: string;
};

export type SeededSlip = {
    rno: string;
    company: string;
    persona: string;
    assigneeEmplid: string;
};

/**
 * 以正式 save/submit API 建立 Unpaid 待簽單，事項只讀既有主檔並需已設定承辦
 */
export async function seedPendingApproval(page: Page, options: SeedOptions = {}): Promise<SeededSlip> {
    const runId = createRunId();
    const persona = getSwitchUserKeyword();
    await page.goto('/ers/home');
    await 切換用戶(page, persona);

    const header = await resolveStage1Header(
        page,
        options.company || process.env.ERS_AR_COMPANY || 'WHQ',
        options,
    );
    await 開啟開立頁(page);
    const applicantName = await page.locator('[formcontrolname="applicant_name"]').inputValue();
    const applicantDept = await page.locator('[formcontrolname="applicant_dept"]').inputValue();
    const detail = loadIssueDetailFromEnv();
    const checkStatus = options.checkStatus || 'Unpaid';
    const companyMeta = await resolveCompanyMeta(page, header.company);
    const customerCode = await resolveCustomerCode(page, header.company, options.customerCode || header.customerCode);
    const statement = await resolvePaidStatement(page, header, companyMeta.isTw, checkStatus, options.stmtId);
    const amount = statement?.amount || detail.amount;
    const stmtId = options.stmtId || statement?.id;
    const head = {
        formcode: 'AR_1',
        company: header.company,
        payment_method: header.paymentMethod,
        payment_type: header.paymentType,
        payment_subject: header.paymentSubject,
        category: 'Employee',
        customer_code: customerCode,
        applicant_dept: applicantDept || process.env.ERS_AR_APPLICANT_DEPT || 'MLH810',
        applicant_name: applicantName || persona,
        donate_invoice: 'N',
        print_invoice: 'N',
        total_amount: amount,
        check_status: checkStatus,
    };
    const details = [
        {
            line_no: '1',
            item_desc: detail.description || 'Playwright test payment',
            payee_dept: head.applicant_dept,
            amount,
            payer_name: detail.payerName,
            issue_receipt: 'N',
            check_status: head.check_status,
            currency: statement?.currency || detail.currency || companyMeta.baseCurrency,
            description: detail.description || 'Playwright test payment',
            ...(statement?.slipCode ? { slip_code: statement.slipCode } : {}),
            ...(stmtId ? { stmt_id: stmtId } : {}),
        },
    ];
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const headers = await apiSessionHeaders(page);
    const multipart = {
        head: JSON.stringify(head),
        details: JSON.stringify(details),
        files: JSON.stringify([]),
    };
    const saveResponse = await page.request.post(`${apiBase}/api/ArPaymentSlip/save`, {
        headers,
        multipart,
    });
    const saveBody = await saveResponse.json().catch(() => null);
    expect(
        saveResponse.ok() && saveBody?.status === 1,
        `seed save failed: ${saveBody?.message || saveResponse.status()}`,
    ).toBeTruthy();
    const rno = String(saveBody?.message || '').trim();
    expect(rno, 'seed save should return generated rno').toBeTruthy();
    recordRno({
        rno,
        source: 'save seed draft before submit',
        expectedStatus: 'temporary',
        nextStage: nextStageForStatus('temporary'),
        persona,
        company: header.company,
        checkStatus: options.checkStatus || 'Unpaid',
        notes: `seed [PW SEED ${runId}] draft created before submit`,
    });

    const submitResponse = await page.request.post(`${apiBase}/api/ArPaymentSlip/submit`, {
        headers,
        multipart: {
            ...multipart,
            head: JSON.stringify({ ...head, rno }),
        },
    });
    const submitBody = await submitResponse.json().catch(() => null);
    if (options.skipIfMissingDepartmentManager && submitResponse.ok() && submitBody?.status !== 1 &&
        /找不到申請部門主管|找不到申请部门主管|applicant department manager not found/i.test(
            String(submitBody?.message || ''),
        )) {
        recordRno({
            rno,
            source: 'APV-03 missing department manager draft',
            expectedStatus: 'temporary',
            nextStage: nextStageForStatus('temporary'),
            persona,
            company: header.company,
            checkStatus: options.checkStatus || 'Unpaid',
            notes: `DATA_NOT_AVAILABLE: [PW SEED ${runId}] submit rejected because applicant department manager missing`,
        });
        缺測資則略過(true, `DATA_NOT_AVAILABLE：${header.company} ${rno} 找不到申請部門主管；暫存單已登錄 ledger`);
    }
    expect(
        submitResponse.ok() && submitBody?.status === 1,
        `seed submit failed: ${submitBody?.message || submitResponse.status()}`,
    ).toBeTruthy();
    expect(String(submitBody?.message || '').trim()).toBe(rno);

    const assignee = await 讀取單據待簽核人(page, rno);
    缺測資則略過(!assignee?.emplid, `DATA_NOT_AVAILABLE：seed 單 ${rno} 沒有第一階段待簽人`);

    recordRno({
        rno,
        source: 'save/submit seed stage1 pending',
        expectedStatus: 'pending_approval',
        nextStage: nextStageForStatus('pending_approval'),
        persona,
        company: header.company,
        checkStatus: options.checkStatus || 'Unpaid',
        notes: `seed [PW SEED ${runId}] ST-S1-PENDING`,
    });

    return {
        rno,
        company: header.company,
        persona,
        assigneeEmplid: assignee!.emplid,
    };
}

/**
 * 以本機 stub 建立 Paid 第二階段並簽核至 Finance1 待簽
 */
export async function seedFinance1Pending(page: Page, options: SeedOptions = {}): Promise<SeededSlip> {
    const seeded = await seedPendingApproval(page, {
        ...options,
        checkStatus: 'Unpaid',
        requireFinance1: true,
    });
    await 以Stub設定收款狀態(page, seeded.rno, 'Paid');
    await 呼叫產生第二階段(page, seeded.rno);

    let atFinance1 = await 簽核至會計一關(page, seeded.rno);
    if (!atFinance1) {
        await 啟動第二階段簽核(page, seeded.rno);
        atFinance1 = await 簽核至會計一關(page, seeded.rno);
    }
    缺測資則略過(!atFinance1, `DATA_NOT_AVAILABLE：${seeded.rno} 無人工 Finance1 待簽人`);

    const finance1 = await 讀取單據待簽核人(page, seeded.rno);
    expect(finance1?.emplid, `seed 單應有 Finance1 待簽人（${seeded.rno}）`).toBeTruthy();
    expect(finance1!.stepname).toMatch(/^Finance\s*1$/i);
    recordRno({
        rno: seeded.rno,
        source: 'API seed Finance1 pending',
        expectedStatus: 'pending_approval',
        nextStage: nextStageForStatus('pending_approval'),
        persona: finance1!.emplid,
        company: seeded.company,
        checkStatus: 'Paid',
        notes: 'seed ST-S2-F1',
    });

    return { ...seeded, assigneeEmplid: finance1!.emplid };
}

/**
 * AR04 內部銷售單以 stub Paid 進第二階段並簽到「Person In Charge 2nd」待簽（待簽核頁可分攤）
 */
export async function seedPic2AllocationPending(page: Page, options: SeedOptions = {}): Promise<SeededSlip> {
    const seeded = await seedPendingApproval(page, {
        ...options,
        paymentType: 'AR04',
        checkStatus: 'Unpaid',
    });
    await 以Stub設定收款狀態(page, seeded.rno, 'Paid');
    await 呼叫產生第二階段(page, seeded.rno);

    const pic2Step = /^person in charge 2nd$/i;
    let atPic2 = await 簽核至指定關卡(page, seeded.rno, pic2Step, 'Person In Charge 2nd');
    if (!atPic2) {
        await 啟動第二階段簽核(page, seeded.rno);
        atPic2 = await 簽核至指定關卡(page, seeded.rno, pic2Step, 'Person In Charge 2nd');
    }
    缺測資則略過(!atPic2, `DATA_NOT_AVAILABLE：${seeded.rno} 無 Person In Charge 2nd 待簽人`);

    const pic2 = await 讀取單據待簽核人(page, seeded.rno);
    expect(pic2?.stepname).toMatch(pic2Step);
    recordRno({
        rno: seeded.rno,
        source: 'API seed AR04 PIC2 pending',
        expectedStatus: 'pending_approval',
        nextStage: 'allocation',
        persona: pic2!.emplid,
        company: seeded.company,
        checkStatus: 'Paid',
        notes: 'seed ST-S2-PIC2 AR04 canAllocate',
    });

    return { ...seeded, assigneeEmplid: pic2!.emplid };
}

/**
 * 從 Finance1 待簽狀態連續同意至 approved
 * paidAtSubmit：開立即 Paid，送出時同產 Stage2（遠端 DEV 無 stub 時使用）
 */
export async function seedApproved(
    page: Page,
    options: SeedOptions & { paidAtSubmit?: boolean } = {},
): Promise<SeededSlip> {
    const { paidAtSubmit, ...seedOptions } = options;
    const runId = createRunId();
    let seeded: SeededSlip;
    if (paidAtSubmit) {
        seeded = await seedPendingApproval(page, { ...seedOptions, checkStatus: 'Paid' });
    } else {
        seeded = await seedPendingApproval(page, { ...seedOptions, checkStatus: 'Unpaid' });
        await 以Stub設定收款狀態(page, seeded.rno, 'Paid');
        await 呼叫產生第二階段(page, seeded.rno);
    }
    const status = await 連續同意至核准(page, seeded.rno, 6, `[PW SEED ${runId}] 核准`);
    expect(status).toBe('approved');
    recordRno({
        rno: seeded.rno,
        source: 'API seed approved',
        expectedStatus: status,
        nextStage: nextStageForStatus(status),
        persona: seeded.persona,
        company: seeded.company,
        checkStatus: 'Paid',
        notes: 'seed ST-APPROVED',
    });
    return seeded;
}

/**
 * 以 DEV return API 建立 returned 單
 */
export async function seedReturned(page: Page, options: SeedOptions = {}): Promise<SeededSlip> {
    const seeded = await seedPendingApproval(page, options);
    const runId = createRunId();
    await 切換至簽核人若可(page, { rno: seeded.rno });
    await 以API返回(page, seeded.rno, seeded.assigneeEmplid, `[PW SEED ${runId}] 返回`);
    expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('returned');
    recordRno({
        rno: seeded.rno,
        source: 'API seed returned',
        expectedStatus: 'returned',
        nextStage: nextStageForStatus('returned'),
        persona: seeded.assigneeEmplid,
        company: seeded.company,
        checkStatus: options.checkStatus || 'Unpaid',
        notes: 'seed ST-RETURNED',
    });
    return seeded;
}

/**
 * 以 DEV reject API 建立 rejected 單
 */
export async function seedRejected(page: Page, options: SeedOptions = {}): Promise<SeededSlip> {
    const seeded = await seedPendingApproval(page, options);
    const runId = createRunId();
    await 切換至簽核人若可(page, { rno: seeded.rno });
    await 以API駁回(page, seeded.rno, seeded.assigneeEmplid, `[PW SEED ${runId}] 駁回`);
    expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('rejected');
    recordRno({
        rno: seeded.rno,
        source: 'API seed rejected',
        expectedStatus: 'rejected',
        nextStage: nextStageForStatus('rejected'),
        persona: seeded.assigneeEmplid,
        company: seeded.company,
        checkStatus: options.checkStatus || 'Unpaid',
        notes: 'seed ST-REJECTED',
    });
    return seeded;
}

async function resolveStage1Header(
    page: Page,
    preferredCompany: string,
    options: SeedOptions,
): Promise<{
    company: string;
    paymentMethod: string;
    paymentType: string;
    paymentSubject: string;
    customerCode: string;
}> {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const headers = await apiSessionHeaders(page);
    const itemsResponse = await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
        headers: { ...headers, 'Content-Type': 'application/json' },
        data: { pageIndex: 1, pageSize: 200, data: {} },
    });
    const itemsBody = await itemsResponse.json().catch(() => null);
    const items = (itemsBody?.data || []) as PaymentItemRow[];
    const methodsResponse = await page.request.get(
        `${apiBase}/api/ArPaymentSlip/methods?company=${encodeURIComponent(preferredCompany)}`,
        { headers },
    );
    const methodsBody = await methodsResponse.json().catch(() => null);
    const methods = (methodsBody?.data || []) as PaymentMethod[];
    const item = items.find(
        (row) =>
            row.company === preferredCompany &&
            (!options.paymentType || row.payment_type_code === options.paymentType) &&
            (!options.paymentSubject || row.payment_subject === options.paymentSubject) &&
            !!String(row.person_in_charge || '').trim() &&
            (options.requireMultiplePic !== true ||
                String(row.person_in_charge || '').split(/[;,]/).filter((emplid) => !!emplid.trim()).length > 1) &&
            (options.requireFinance1 !== true || !!String(row.finance1_pic || '').trim()) &&
            !!row.payment_type_code &&
            !!row.payment_subject,
    );
    缺測資則略過(
        !itemsResponse.ok() ||
        itemsBody?.status !== 1 ||
        !methodsResponse.ok() ||
        !item ||
        methods.length === 0 ||
        (!!options.paymentMethod && !methods.some((method) => method.code === options.paymentMethod)),
        `DATA_NOT_AVAILABLE：${preferredCompany} 無符合承辦${options.requireFinance1 ? '與 Finance1' : ''}${options.requireMultiplePic ? '多人指派' : ''}的事項或繳款方式`,
    );

    const paymentMethod = options.paymentMethod || item!.payment_method || methods[0].code || '';
    expect(paymentMethod, 'seed 事項應有繳款方式').toBeTruthy();
    return {
        company: preferredCompany,
        paymentMethod,
        paymentType: item!.payment_type_code!,
        paymentSubject: item!.payment_subject!,
        customerCode: String(item!.customer_code || '').trim(),
    };
}

/**
 * 公司區域與本位幣，比照開立頁：TW 明細固定 NTD，其餘取公司本位幣
 */
async function resolveCompanyMeta(page: Page, company: string): Promise<{ isTw: boolean; baseCurrency: string }> {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const headers = await apiSessionHeaders(page);
    const response = await page.request.get(`${apiBase}/api/ArPaymentSlip/options`, { headers });
    const body = await response.json().catch(() => null);
    const companies = (body?.data?.companies || []) as CompanyOption[];
    const option = companies.find((row) => row.companyCategory === company);
    缺測資則略過(!option, `DATA_NOT_AVAILABLE：開立選項無公司別 ${company}`);
    const isTw = option!.area === 'TW';
    if (isTw) {
        return { isTw, baseCurrency: 'NTD' };
    }
    缺測資則略過(!option!.baseCurrency, `DATA_NOT_AVAILABLE：${company} 無本位幣`);
    return { isTw, baseCurrency: option!.baseCurrency! };
}

/**
 * 客戶代碼為開立頁必填且入賬產製必填：指定值 → 事項預設 → 客戶主檔第一筆
 */
async function resolveCustomerCode(page: Page, company: string, preferred?: string): Promise<string> {
    if (preferred) {
        return preferred;
    }
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const headers = await apiSessionHeaders(page);
    const response = await page.request.get(
        `${apiBase}/api/ArSysPaymentItem/customers?company=${encodeURIComponent(company)}&keyword=`,
        { headers },
    );
    const body = await response.json().catch(() => null);
    const rows = (body?.data || []) as Array<{ customer_code?: string }>;
    const customerCode = String(rows.find((row) => !!String(row.customer_code || '').trim())?.customer_code || '').trim();
    缺測資則略過(!customerCode, `DATA_NOT_AVAILABLE：${company} 客戶主檔無可用客戶代碼`);
    return customerCode;
}

/**
 * 非 TW 非現金的 Paid 單比照開立頁「選取已繳款單據」，自動綁一筆未過帳對帳單
 */
async function resolvePaidStatement(
    page: Page,
    header: { company: string; paymentMethod: string },
    isTw: boolean,
    checkStatus: string,
    stmtId?: string,
): Promise<PaidStatement | null> {
    if (stmtId || isTw || checkStatus !== 'Paid' || header.paymentMethod === 'CASH') {
        return null;
    }
    let stmtTypes: string[] = [];
    if (header.paymentMethod === 'QR') {
        stmtTypes = ['qr'];
    } else if (header.paymentMethod === 'REMIT') {
        stmtTypes = ['icbc', 'ccb', 'unified'];
    }
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const headers = { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' };
    for (const stmtType of stmtTypes) {
        const response = await page.request.post(`${apiBase}/api/ArBankStmt/query`, {
            headers,
            data: {
                pageIndex: 1,
                pageSize: 20,
                data: { stmtType, status: 'unposted', companyList: [header.company], rno: '' },
            },
        });
        const body = await response.json().catch(() => null);
        const rows = pickStatementRows(stmtType, body?.data);
        const row = rows.find((item) => !!item.id && statementAmount(stmtType, item) > 0);
        if (row) {
            return {
                id: String(row.id),
                amount: statementAmount(stmtType, row),
                currency: row.currency || undefined,
                slipCode: stmtType === 'qr' ? row.icbcOrderNo || undefined : undefined,
            };
        }
    }
    缺測資則略過(
        true,
        `DATA_NOT_AVAILABLE：${header.company} ${header.paymentMethod} 無未過帳對帳單，Paid 單無法產生入賬資料`,
    );
    return null;
}

/**
 * 對帳單查詢結果依類型取對應陣列
 */
function pickStatementRows(stmtType: string, data: any): any[] {
    switch (stmtType) {
        case 'qr':
            return data?.arBankStmtQr || [];
        case 'icbc':
            return data?.arBankStmtIcbe || [];
        case 'ccb':
            return data?.arBankStmtCc || [];
        case 'unified':
            return data?.arBankStmtUnified || [];
        default:
            return [];
    }
}

/**
 * 對帳單金額欄位比照開立頁：QR 取 totalAmount，Unified 取 amount，其餘取 creditAmount
 */
function statementAmount(stmtType: string, row: any): number {
    let value: unknown;
    if (stmtType === 'qr') {
        value = row.totalAmount;
    } else if (stmtType === 'unified') {
        value = row.amount;
    } else {
        value = row.creditAmount;
    }
    const amount = Number(value);
    if (Number.isFinite(amount)) {
        return amount;
    }
    return 0;
}

function createRunId(): string {
    return new Date().toISOString().replace(/\D/g, '').slice(0, 12);
}

