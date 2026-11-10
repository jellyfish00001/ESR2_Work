import { expect, Page, Response, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { loadRnoLedger, nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟開立頁, 開啟既有開立頁, 填寫開立表頭, 挑選含承辦之開立表頭, 送出開立 } from '../../../steps/ar/issue';
import { 以API駁回, 待簽核點進並同意, 查詢單據簽核流程, 讀取單據待簽核人, 讀取繳款單狀態 } from '../../../steps/ar/approval';
import { seedFinance1Pending, seedPendingApproval, SeededSlip } from '../../../steps/ar/seed';
import {
    新增已繳款對帳單明細, 啟動第二階段簽核, 簽核至會計一關, 斷言入帳借貸平衡, 編輯入帳明細, 存檔入帳明細, 重產入帳明細,
} from '../../../steps/ar/carry';
import type { 入帳主檔, 入帳明細列 } from '../../../steps/ar/carry';

type CarryView = { canView: boolean; canEdit: boolean; canRegenerate: boolean; heads: 入帳主檔[] | null };
type CarryResult = { status: number; message: string; data: CarryView };
type CarryFixture = { rno: string; finance1: string };

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const COMPANY = 'WHQ';
const FIXTURE_SOURCE = 'CRY group10 carry fixture';
const SUBMITTED_SOURCE = `${FIXTURE_SOURCE} submitted`;
/** Consumable fixture statements, oldest first; each run that builds a fixture binds one for good */
const STATEMENT_CANDIDATES: { date: string; keyword: string }[] = [
    ...['CRY-001', 'CRY-002', 'CRY-003', 'CRY-004']
        .map((suffix) => ({ date: '2026-11-03', keyword: `AGENT-TEST-QR-20261103-B2-${suffix}` })),
    ...['CRY-001', 'CRY-002', 'CRY-003', 'CRY-005', 'CRY-006']
        .map((suffix) => ({ date: '2026-10-12', keyword: `AGENT-TEST-QR-20261012-${suffix}` })),
    ...['CRY-001', 'CRY-002', 'CRY-003', 'CRY-004']
        .map((suffix) => ({ date: '2026-10-13', keyword: `AGENT-TEST-QR-20261013-${suffix}` })),
];
/** CRY-01 cancels its slip so this statement returns to unposted and is reused */
const CRY01_STATEMENT = { date: '2026-10-13', slipCode: 'AGENT-TEST-QR-20261013-CRY01-001-ICBC' };
const FINANCE1_STEP = /^finance\s*1$/i;
const MANAGE_ROLES = ['Admin', 'AR_Finance', 'AR_FinanceAdmin'];
/** Column order of ArCarryDetailTableColumn, used to locate modal inputs */
const COLUMN_KEYS = [
    'carryNo', 'seq', 'carryItem', 'postStatus', 'docNo', 'sapMessage',
    'docDate', 'postDate', 'companySap', 'baseCurr', 'rate', 'ref', 'docTyp',
    'postKey', 'acctCode', 'specGl', 'actamt1', 'actamt2', 'payTerm', 'payTyp',
    'basLinDate', 'txtCode', 'taxAmt1', 'taxAmt2', 'costCenter', 'orderNo',
    'lineText', 'asinmnt', 'profiCenter1', 'custerCode', 'tradingPartner',
    'ref1', 'ref2', 'ref3', 'pname', 'lieyi', 'zlhyd',
];
/** String whitelist maxlength（金額／日期無 maxlength） */
const EDITABLE_MAX_LENGTH: Record<string, number> = {
    postKey: 2, acctCode: 10, txtCode: 2,
    custerCode: 10, tradingPartner: 20, lineText: 50, asinmnt: 18, costCenter: 10, profiCenter1: 10,
};

let fixture: CarryFixture | null = null;

/** Match translated captions exactly */
function caption(key: string): RegExp {
    return new RegExp(`^\\s*(?:${tRegex(key).source})\\s*$`, 'i');
}

/** Employee IDs and AD accounts are case-insensitive identities */
function sameUser(left: string | null | undefined, right: string | null | undefined): boolean {
    return (left || '').trim().toLowerCase() === (right || '').trim().toLowerCase();
}

/** Guard against pointing the suite to anything other than local DEV and return the applicant identity */
async function startLocal(page: Page): Promise<string> {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await page.goto('/ers/home');
    expect(new URL(page.url()).hostname, 'Only local DEV UI is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await 切換用戶(page, getSwitchUserKeyword());
    const persona = await currentIdentity(page);
    expect(persona, 'Applicant identity is required').not.toBe('');
    return persona;
}

/** Current switched identity */
async function currentIdentity(page: Page): Promise<string> {
    return page.evaluate(() => localStorage.getItem('sessionChangeUserNo') || localStorage.getItem('userId') || '');
}

/** Switch to a real persona and assert the session identity actually changed */
async function switchTo(page: Page, emplid: string): Promise<void> {
    await page.goto('/ers/home');
    await 切換用戶(page, emplid, { emplid });
    expect(sameUser(await currentIdentity(page), emplid), `Switch must change identity to ${emplid}`).toBe(true);
}

/** Whether the current identity holds a payment management role */
async function isManager(page: Page): Promise<boolean> {
    const response = await page.request.post(`${apiBase}/api/Auth/isAuthRole`, {
        headers: await apiSessionHeaders(page), data: MANAGE_ROLES,
    });
    expect(response.ok(), 'Role lookup HTTP').toBeTruthy();
    return (await response.json()) === true;
}

/** Read the carry view and access flags for the current identity */
async function carryView(page: Page, rno: string): Promise<CarryResult> {
    const response = await page.request.get(`${apiBase}/api/ArCashCarry/detail?rno=${encodeURIComponent(rno)}`, {
        headers: await apiSessionHeaders(page),
    });
    expect(response.ok(), 'Carry view HTTP').toBeTruthy();
    const body = await response.json();
    expect(body.status, `Carry view: ${body.message}`).toBe(1);
    return body as CarryResult;
}

/** All carry detail rows in the order the UI renders them */
function flatRows(view: CarryView): 入帳明細列[] {
    return (view.heads || []).flatMap((head) => head.carryDetails || []);
}

/** Open the slip page read-only and return the carry view response the component received */
async function openSlip(page: Page, rno: string): Promise<CarryResult> {
    const loaded = page.waitForResponse((response: Response) =>
        new URL(response.url()).pathname === '/api/ArCashCarry/detail', { timeout: 60_000 });
    await 開啟既有開立頁(page, JSON.stringify({ rno, preUrl: 'ar-payment-report-pending-approval' }));
    const body = await (await loaded).json() as CarryResult;
    expect(body.status).toBe(1);
    return body;
}

/** Carry section of the slip page */
function carrySection(page: Page) {
    return page.locator('app-ar-payment-carry-detail .ar-carry-section');
}

/** Visible carry edit modal */
function editModal(page: Page) {
    return page.locator('.ant-modal-wrap').filter({ has: page.locator('.ant-modal-title', {
        hasText: tRegex('ar-carry-detail.edit-title'),
    }) }).locator('.ant-modal').first();
}

/** Input of an editable column in a modal row（第 0 欄為操作：複製／刪除） */
function modalInput(page: Page, rowIndex: number, key: string) {
    const column = COLUMN_KEYS.indexOf(key);
    expect(column, `Known column ${key}`).toBeGreaterThanOrEqual(0);
    return editModal(page).locator('tbody tr.ant-table-row').nth(rowIndex).locator('td').nth(column + 1).locator('input');
}

/** Open the edit modal from the carry section */
async function openEditModal(page: Page): Promise<void> {
    await carrySection(page).getByRole('button', { name: caption('button.edit') }).click();
    await expect(editModal(page)).toBeVisible({ timeout: 15_000 });
}

/** Footer button of the edit modal */
function modalButton(page: Page, key: string) {
    return editModal(page).locator('.ant-modal-footer button').filter({ hasText: caption(key) });
}

/** Index of the first credit line, used as a stable editing target */
function creditIndex(rows: 入帳明細列[]): number {
    const index = rows.findIndex((row) => String(row.postKey) === '50');
    expect(index, 'Carry must have a credit line').toBeGreaterThanOrEqual(0);
    return index;
}

/** Restore a carry line text through the real update API when a test changed it */
async function restoreLineText(page: Page, rno: string, id: string, original: string): Promise<void> {
    const view = await carryView(page, rno);
    const row = flatRows(view.data).find((candidate) => String(candidate.id) === id);
    if (!row || String(row.lineText ?? '') === original) {
        return;
    }
    const restored = await 編輯入帳明細(page, rno, [{ id, lineText: original }]);
    expect(restored.status, `Restore line text: ${restored.message}`).toBe(1);
}

/** Verify a slip is still a usable fixture: Finance 1 pending with Unposted carry */
async function verifyFixture(page: Page, rno: string): Promise<CarryFixture | null> {
    const assignee = await 讀取單據待簽核人(page, rno).catch(() => null);
    if (!assignee?.emplid || !FINANCE1_STEP.test(assignee.stepname)) {
        return null;
    }
    await switchTo(page, assignee.emplid);
    if (!await isManager(page)) {
        return null;
    }
    const view = await carryView(page, rno);
    const heads = view.data.heads || [];
    if (!view.data.canEdit || heads.length === 0 || heads.some((head) => head.postStatus !== 'Unposted')) {
        return null;
    }
    return { rno, finance1: assignee.emplid };
}

/** Real flow: Paid QR slip bound to a fresh AGENT-TEST statement, signed until Finance 1 */
async function createFixture(page: Page, persona: string): Promise<CarryFixture> {
    await switchTo(page, persona);
    const header = await 挑選含承辦之開立表頭(page, {
        company: COMPANY, paymentSubject: 'CPBG NB/DT', paymentMethod: '二維碼支付', checkStatus: 'Paid',
    });
    await 開啟開立頁(page);
    await 填寫開立表頭(page, header);
    let picked = '';
    for (const candidate of STATEMENT_CANDIDATES) {
        // 幣別常已預設 NTD；再開下拉常無 nz-option（WHQ），略過 currency 選取
        if (await 新增已繳款對帳單明細(page, {
            paymentDate: candidate.date, rowKeyword: candidate.keyword, payerName: 'AGENT-TEST CRY',
        })) {
            picked = candidate.keyword;
            break;
        }
    }
    缺測資則略過(!picked, 'DATA_NOT_AVAILABLE：AGENT-TEST-QR CRY fixture statements are all bound; ' +
        'add a set to gen-whq-qr-statement.mjs and upload via SUP-01');
    const rno = await 送出開立(page);
    recordRno({
        rno, source: SUBMITTED_SOURCE, expectedStatus: 'pending_approval',
        nextStage: nextStageForStatus('pending_approval'), persona, company: COMPANY, checkStatus: 'Paid',
        notes: `statement ${picked} consumed`,
    });
    return await signToFinance1(page, rno, persona, `statement ${picked}`);
}

/** Sign a submitted fixture slip until Finance 1 and verify the carry is editable by a manager assignee */
async function signToFinance1(page: Page, rno: string, persona: string, note: string): Promise<CarryFixture> {
    // The issue page swallows the switch-user click right after submit, so leave it first
    await page.goto('/ers/home');
    let atFinance1 = await 簽核至會計一關(page, rno);
    if (!atFinance1) {
        await 啟動第二階段簽核(page, rno);
        atFinance1 = await 簽核至會計一關(page, rno);
    }
    expect(atFinance1, `Fixture ${rno} must reach Finance 1`).toBe(true);
    const verified = await verifyFixture(page, rno);
    expect(verified, `Fixture ${rno} must have a manager Finance 1 assignee and Unposted carry ` +
        '(see 04-finance1-manager-role.sql)').not.toBeNull();
    recordRno({
        rno, source: FIXTURE_SOURCE, expectedStatus: 'pending_approval',
        nextStage: nextStageForStatus('pending_approval'), persona: verified!.finance1, company: COMPANY,
        checkStatus: 'Paid', notes: `Finance 1 pending with Unposted carry; ${note}`,
    });
    return verified!;
}

/** Shared Finance 1 fixture: reuse a verified ledger entry, otherwise build one through the real flow */
async function carryFixture(page: Page, persona: string): Promise<CarryFixture> {
    if (fixture && await verifyFixture(page, fixture.rno)) {
        return fixture;
    }
    const candidates = [
        (process.env.ERS_CARRY_F1_RNO || '').trim(),
        ...loadRnoLedger().entries
            .filter((entry) => entry.source === FIXTURE_SOURCE && entry.lifecycle === 'available')
            .map((entry) => entry.rno),
    ].filter(Boolean);
    for (const rno of candidates) {
        const verified = await verifyFixture(page, rno);
        if (verified) {
            fixture = verified;
            return fixture;
        }
    }
    const submitted = loadRnoLedger().entries
        .filter((entry) => entry.source === SUBMITTED_SOURCE && entry.lifecycle === 'available')
        .map((entry) => entry.rno);
    for (const rno of submitted) {
        if (await 讀取繳款單狀態(page, rno) === 'pending_approval') {
            fixture = await signToFinance1(page, rno, persona, 'resumed from submitted ledger entry');
            return fixture;
        }
    }
    fixture = await createFixtureViaApi(page, persona);
    return fixture;
}

/** Reject any remaining pending step as its actual assignee so a stub seed ends terminal */
async function rejectRemaining(page: Page, seed: SeededSlip, caseId: string): Promise<void> {
    const flows = await 查詢單據簽核流程(page, seed.rno);
    const pending = flows.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
    if (!pending) {
        return;
    }
    const assignee = String(pending.aassignedemplid || '').split(/[;,]/)[0].trim();
    await switchTo(page, assignee);
    await 以API駁回(page, seed.rno, assignee, `[PW ${caseId} ${Date.now()}] cleanup`);
    expect(await 讀取繳款單狀態(page, seed.rno)).toBe('rejected');
    recordRno({
        rno: seed.rno, source: `${caseId} cleanup`, expectedStatus: 'rejected',
        nextStage: nextStageForStatus('rejected'), persona: assignee, company: seed.company,
        checkStatus: 'Paid', notes: `${caseId} stub seed rejected after assertions`,
    });
}

/** Id of the reusable CRY-01 QR statement while it is unposted, otherwise null */
async function findCry01Statement(page: Page): Promise<string | null> {
    const response = await page.request.post(`${apiBase}/api/ArBankStmt/query-paid-documents`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
        data: {
            paymentMethod: 'QR', paymentDate: CRY01_STATEMENT.date, payerName: '', company: COMPANY,
            slipCode: CRY01_STATEMENT.slipCode,
        },
    });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `Query CRY-01 statement: ${body?.message}`).toBeTruthy();
    const rows = (body?.data?.arBankStmtQr || []) as { id?: string; icbcOrderNo?: string }[];
    return rows.find((row) => row.icbcOrderNo === CRY01_STATEMENT.slipCode && !!row.id)?.id || null;
}

/** 找一筆未綁定的 fixture QR 對帳單 id（API，避開 UI 下拉） */
async function findUnpostedFixtureStatement(page: Page): Promise<string | null> {
    for (const candidate of STATEMENT_CANDIDATES) {
        const response = await page.request.post(`${apiBase}/api/ArBankStmt/query-paid-documents`, {
            headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
            data: {
                paymentMethod: 'QR', paymentDate: candidate.date, payerName: '', company: COMPANY,
                slipCode: candidate.keyword,
            },
        });
        const body = await response.json().catch(() => null);
        if (!response.ok() || body?.status !== 1) {
            continue;
        }
        const rows = (body?.data?.arBankStmtQr || []) as { id?: string; merchantOrderNo?: string; icbcOrderNo?: string }[];
        const hit = rows.find((row) => {
            const merchant = String(row.merchantOrderNo || '');
            const icbc = String(row.icbcOrderNo || '');
            return !!row.id && (merchant.includes(candidate.keyword) || icbc.includes(candidate.keyword));
        });
        if (hit?.id) {
            return hit.id;
        }
    }
    return null;
}

/** API Paid＋stmt 開單並簽到 Finance1，取得可編輯 Unposted 入賬 */
async function createFixtureViaApi(page: Page, persona: string): Promise<CarryFixture> {
    await switchTo(page, persona);
    const stmtId = await findUnpostedFixtureStatement(page);
    缺測資則略過(!stmtId, 'DATA_NOT_AVAILABLE：無未綁定 AGENT-TEST-QR CRY 對帳單；請 gen+SUP-01 上傳');
    const seed = await seedPendingApproval(page, {
        company: COMPANY,
        paymentSubject: 'CPBG NB/DT',
        paymentMethod: 'QR',
        checkStatus: 'Paid',
        requireFinance1: true,
        customerCode: '0000680013',
        stmtId: stmtId!,
    });
    recordRno({
        rno: seed.rno, source: SUBMITTED_SOURCE, expectedStatus: 'pending_approval',
        nextStage: nextStageForStatus('pending_approval'), persona, company: COMPANY, checkStatus: 'Paid',
        notes: `API seed with stmt ${stmtId}`,
    });
    return await signToFinance1(page, seed.rno, persona, `API stmt ${stmtId}`);
}

/** Applicant cancel closes open flows and releases the bound statement back to unposted */
async function cancelAsApplicant(page: Page, seed: SeededSlip, persona: string, caseId: string): Promise<void> {
    await switchTo(page, persona);
    const response = await page.request.post(
        `${apiBase}/api/ArPaymentSubmitted/cancel?rno=${encodeURIComponent(seed.rno)}`,
        { headers: await apiSessionHeaders(page) },
    );
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `Cancel ${seed.rno}: ${body?.message}`).toBeTruthy();
    expect(await 讀取繳款單狀態(page, seed.rno)).toBe('canceled');
    recordRno({
        rno: seed.rno, source: `${caseId} cleanup`, expectedStatus: 'canceled',
        nextStage: nextStageForStatus('canceled'), persona, company: seed.company,
        checkStatus: 'Paid', notes: `${caseId} seed canceled by applicant; statement released`,
    });
}

/** Pick an existing WHQ item whose Finance 1 PIC matches the predicate */
async function pickItemByFinance1(
    page: Page, predicate: (finance1: string) => Promise<boolean>,
): Promise<{ paymentType: string; paymentSubject: string; finance1: string } | null> {
    const response = await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
        data: { pageIndex: 1, pageSize: 300, data: {} },
    });
    const body = await response.json();
    const items = (body.data || []) as Record<string, string>[];
    const checked = new Map<string, boolean>();
    for (const item of items) {
        const finance1 = String(item.finance1_pic || '').split(/[;,]/)[0].trim();
        if (item.company !== COMPANY || !finance1 || !String(item.person_in_charge || '').trim()) {
            continue;
        }
        if (!checked.has(finance1)) {
            checked.set(finance1, await predicate(finance1));
        }
        if (checked.get(finance1)) {
            return { paymentType: item.payment_type_code, paymentSubject: item.payment_subject, finance1 };
        }
    }
    return null;
}

test.describe('carry view and edit group10 cases', () => {
    test.setTimeout(900_000);

    test('[CRY-01] carry section stays hidden before the slip reaches Finance 1',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const statement = await findCry01Statement(page);
            缺測資則略過(!statement, `DATA_NOT_AVAILABLE：${CRY01_STATEMENT.slipCode} is not unposted; ` +
                'upload ERS_QR_STATEMENT_SET=20261013CRY via SUP-01');
            const seed = await seedPendingApproval(page, {
                company: COMPANY, paymentSubject: 'CPBG NB/DT', checkStatus: 'Paid', requireFinance1: true,
                stmtId: statement!,
            });
            try {
                const flows = await 查詢單據簽核流程(page, seed.rno);
                const futureFinance1 = flows.find((flow) => FINANCE1_STEP.test(String(flow.stepname || '')));
                expect(futureFinance1, 'Paid slip carries a future Finance 1 step').toBeTruthy();
                expect(String(futureFinance1!.status)).toBe('future_approval');
                const finance1 = String(futureFinance1!.aassignedemplid || '').split(/[;,]/)[0].trim();
                await switchTo(page, finance1);
                缺測資則略過(!await isManager(page),
                    `DATA_NOT_AVAILABLE：Finance 1 ${finance1} lacks a manager role; apply 04-finance1-manager-role.sql`);
                const view = await carryView(page, seed.rno);
                expect(view.data, 'A manager listed on the future Finance 1 step still cannot view')
                    .toMatchObject({ canView: false, canEdit: false, canRegenerate: false });
                const ui = await openSlip(page, seed.rno);
                expect(ui.data.canView).toBe(false);
                await expect(carrySection(page)).toHaveCount(0);
            } finally {
                await cancelAsApplicant(page, seed, persona, 'CRY-01');
                expect(await findCry01Statement(page), 'Cancel releases the CRY-01 statement').not.toBeNull();
            }
        });

    test('[CRY-02] applicant with a manager role who is not a signer cannot view carry',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, persona);
            expect(await isManager(page), 'Applicant persona must hold a manager role for this case').toBe(true);
            const flows = await 查詢單據簽核流程(page, carry.rno);
            expect(flows.some((flow) => String(flow.aassignedemplid || '').split(/[;,]/)
                .some((id) => sameUser(id, persona)) || sameUser(flow.approveremplid, persona)),
            'Applicant is not a signer of the fixture').toBe(false);
            const view = await carryView(page, carry.rno);
            expect(view.data).toMatchObject({ canView: false, canEdit: false, canRegenerate: false });
            const ui = await openSlip(page, carry.rno);
            expect(ui.data.canView).toBe(false);
            await expect(carrySection(page)).toHaveCount(0);
        });

    test('[CRY-03] Finance 1 assignee without a manager role can view and operate carry',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            await startLocal(page);
            const item = await pickItemByFinance1(page, async (finance1) => {
                await switchTo(page, finance1);
                return !await isManager(page);
            });
            await startLocal(page);
            缺測資則略過(!item, 'DATA_NOT_AVAILABLE：no WHQ item has a non-manager Finance 1 PIC');
            const seed = await seedFinance1Pending(page, {
                company: COMPANY, paymentType: item!.paymentType, paymentSubject: item!.paymentSubject,
            });
            try {
                await switchTo(page, seed.assigneeEmplid);
                expect(await isManager(page), 'Precondition: Finance 1 assignee has no manager role').toBe(false);
                const view = await carryView(page, seed.rno);
                expect(view.data.canView).toBe(true);
                expect(
                    view.data.canEdit || view.data.canRegenerate,
                    'Finance 1 pending may edit existing carry or regenerate when empty',
                ).toBe(true);
                const ui = await openSlip(page, seed.rno);
                expect(ui.data.canView).toBe(true);
                await expect(carrySection(page)).toBeVisible();
            } finally {
                await rejectRemaining(page, seed, 'CRY-03');
            }
        });

    test('[CRY-07] manager Finance 1 assignee sees the not-generated empty state',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            await startLocal(page);
            const seed = await seedFinance1Pending(page, { company: COMPANY, paymentSubject: 'CPBG NB/DT' });
            try {
                await switchTo(page, seed.assigneeEmplid);
                缺測資則略過(!await isManager(page),
                    `DATA_NOT_AVAILABLE：Finance 1 ${seed.assigneeEmplid} lacks a manager role; apply 04-finance1-manager-role.sql`);
                const view = await carryView(page, seed.rno);
                缺測資則略過((view.data.heads || []).length > 0,
                    `DATA_NOT_AVAILABLE：stub Finance 1 slip ${seed.rno} auto-generated carry on open`);
                expect(view.data.canView).toBe(true);
                expect(view.data.canEdit, 'Nothing to edit without carry').toBe(false);
                await openSlip(page, seed.rno);
                await expect(carrySection(page)).toBeVisible();
                // 空狀態改為有表頭的空表，文案在 nzNoResult／表格內
                await expect(carrySection(page)).toContainText(tRegex('ar-carry-detail.not-generated'));
                await expect(carrySection(page).locator('thead th').first()).toBeVisible();
                await expect(carrySection(page).getByRole('button', { name: caption('button.edit') })).toHaveCount(0);
            } finally {
                await rejectRemaining(page, seed, 'CRY-07');
            }
        });

    test('[CRY-04] manager Finance 1 assignee can edit; regenerate hidden when carry exists',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            const view = await carryView(page, carry.rno);
            expect(view.data).toMatchObject({ canView: true, canEdit: true, canRegenerate: false });
            expect(flatRows(view.data).length).toBeGreaterThan(0);
            await openSlip(page, carry.rno);
            await expect(carrySection(page)).toBeVisible();
            await expect(carrySection(page).getByRole('button', { name: caption('button.edit') })).toBeVisible();
            await expect(carrySection(page).getByRole('button', { name: caption('button.regeneratedCarryDetail') }))
                .toHaveCount(0);
        });

    test('[CRY-10] edit dialog enforces whitelist string field lengths',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            const before = flatRows((await carryView(page, carry.rno)).data);
            await openSlip(page, carry.rno);
            await openEditModal(page);
            for (const [key, max] of Object.entries(EDITABLE_MAX_LENGTH)) {
                await expect(modalInput(page, 0, key), `${key} maxlength`).toHaveAttribute('maxlength', String(max));
            }
            const lineText = modalInput(page, 0, 'lineText');
            await lineText.fill('X'.repeat(60));
            expect((await lineText.inputValue()).length, 'Typed value is capped by maxlength').toBe(50);
            await modalButton(page, 'cancel').click();
            await expect(editModal(page)).toBeHidden();
            const tooLong = await 編輯入帳明細(page, carry.rno, [{ id: String(before[0].id), lineText: 'Y'.repeat(51) }]);
            expect(tooLong.status, 'API rejects a value over the whitelist width').not.toBe(1);
            expect(tooLong.message, 'Rejection must come from the width check').not.toMatch(/slip number is required/i);
            expect(flatRows((await carryView(page, carry.rno)).data)[0].lineText).toBe(before[0].lineText);
        });

    test('[CRY-11] saving trims leading and trailing spaces',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            const before = flatRows((await carryView(page, carry.rno)).data);
            const index = creditIndex(before);
            const original = String(before[index].lineText ?? '');
            const id = String(before[index].id);
            try {
                await openSlip(page, carry.rno);
                await openEditModal(page);
                await modalInput(page, index, 'lineText').fill('   AGENT-TEST CRY11   ');
                const saved = page.waitForResponse((response) =>
                    new URL(response.url()).pathname === '/api/ArCashCarry/update-detail');
                await modalButton(page, 'button.ok').click();
                const request = (await saved).request().postDataJSON() as Record<string, string>[];
                expect(request).toEqual([{ id, lineText: 'AGENT-TEST CRY11' }]);
                expect((await (await saved).json()).status).toBe(1);
                await expect(editModal(page)).toBeHidden();
                const after = flatRows((await carryView(page, carry.rno)).data).find((row) => String(row.id) === id);
                expect(after?.lineText).toBe('AGENT-TEST CRY11');
            } finally {
                await restoreLineText(page, carry.rno, id, original);
            }
        });

    test('[CRY-12] saving without changes shows the no-change hint',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            await openSlip(page, carry.rno);
            await openEditModal(page);
            const updates: string[] = [];
            page.on('request', (request) => {
                if (new URL(request.url()).pathname === '/api/ArCashCarry/update-detail') {
                    updates.push(request.url());
                }
            });
            await modalButton(page, 'button.ok').click();
            await expect(page.locator('.ant-message')).toContainText(tRegex('ar-carry-detail.no-change'));
            await expect(editModal(page), 'Dialog stays open').toBeVisible();
            expect(updates, 'No update request without changes').toEqual([]);
            await modalButton(page, 'cancel').click();
        });

    test('[CRY-13] cancelling the dialog discards edits',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            const before = flatRows((await carryView(page, carry.rno)).data);
            const index = creditIndex(before);
            await openSlip(page, carry.rno);
            await openEditModal(page);
            await modalInput(page, index, 'lineText').fill('AGENT-TEST CRY13');
            await modalButton(page, 'cancel').click();
            await expect(editModal(page)).toBeHidden();
            await openEditModal(page);
            await expect(modalInput(page, index, 'lineText')).toHaveValue(String(before[index].lineText ?? ''));
            await modalButton(page, 'cancel').click();
            const after = flatRows((await carryView(page, carry.rno)).data);
            expect(after.map((row) => [row.id, row.lineText])).toEqual(before.map((row) => [row.id, row.lineText]));
        });

    test('[CRY-14] 42180000 line missing customer code is highlighted but still saves',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            const rows = flatRows((await carryView(page, carry.rno)).data);
            const index = rows.findIndex((row) => row.acctCode === '42180000' &&
                (!String(row.custerCode ?? '').trim() || !String(row.tradingPartner ?? '').trim()));
            缺測資則略過(index < 0, `DATA_NOT_AVAILABLE：${carry.rno} has no 42180000 line missing customer code`);
            const original = String(rows[index].lineText ?? '');
            const id = String(rows[index].id);
            try {
                await openSlip(page, carry.rno);
                await openEditModal(page);
                const missingKey = String(rows[index].custerCode ?? '').trim() ? 'tradingPartner' : 'custerCode';
                await expect(modalInput(page, index, missingKey)).toHaveClass(/highlight-input/);
                await modalInput(page, index, 'lineText').fill('AGENT-TEST CRY14');
                const saved = page.waitForResponse((response) =>
                    new URL(response.url()).pathname === '/api/ArCashCarry/update-detail');
                await modalButton(page, 'button.ok').click();
                expect((await (await saved).json()).status, 'Highlight does not block saving').toBe(1);
            } finally {
                await restoreLineText(page, carry.rno, id, original);
            }
        });

    test('[CRY-15] editing appends a bounded history_update entry with user and field',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            const before = flatRows((await carryView(page, carry.rno)).data);
            const index = creditIndex(before);
            const original = String(before[index].lineText ?? '');
            const id = String(before[index].id);
            try {
                const edited = await 編輯入帳明細(page, carry.rno, [{ id, lineText: 'AGENT-TEST CRY15' }]);
                expect(edited.status, edited.message).toBe(1);
                const after = flatRows((await carryView(page, carry.rno)).data).find((row) => String(row.id) === id)!;
                const history = String(after.historyUpdate ?? '');
                expect(history.length, 'history_update is truncated to 200').toBeLessThanOrEqual(200);
                const latest = history.split('|')[0];
                expect(latest).toMatch(/^\d{12} \S+:/);
                expect(latest.toLowerCase()).toContain(`${carry.finance1.toLowerCase()}:`);
                expect(latest.toLowerCase()).toContain('linetext');
            } finally {
                await restoreLineText(page, carry.rno, id, original);
            }
        });

    test('[CRY-20] regenerate confirm appears after clearing all details',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            const before = (await carryView(page, carry.rno)).data;
            const ids = flatRows(before).map((row) => String(row.id));
            expect(ids.length, 'fixture must have carry rows to clear').toBeGreaterThan(0);
            const cleared = await 存檔入帳明細(page, carry.rno, { deletes: ids });
            expect(cleared.status, `clear all: ${cleared.message}`).toBe(1);
            const empty = (await carryView(page, carry.rno)).data;
            expect(empty.canRegenerate, 'empty carry shows regenerate').toBe(true);
            expect((empty.heads || []).length, 'heads cleared with details').toBe(0);
            await openSlip(page, carry.rno);
            const regenerations: string[] = [];
            page.on('request', (request) => {
                if (new URL(request.url()).pathname === '/api/ArCashCarry/regenerate') {
                    regenerations.push(request.url());
                }
            });
            await carrySection(page).getByRole('button', { name: caption('button.regeneratedCarryDetail') }).click();
            const popover = page.locator('.ant-popover:visible');
            await expect(popover).toContainText(tRegex('ar-carry-detail.regenerate-confirm'));
            await popover.locator('button:not(.ant-btn-primary)').first().click();
            await expect(popover).toHaveCount(0);
            expect(regenerations, 'Cancelling the confirm must not regenerate').toEqual([]);
            expect(((await carryView(page, carry.rno)).data.heads || []).length).toBe(0);
        });

    test('[CRY-21] clear all then confirmed regenerate rebuilds balanced Unposted carry',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            const before = (await carryView(page, carry.rno)).data;
            const ids = flatRows(before).map((row) => String(row.id));
            expect(ids.length).toBeGreaterThan(0);
            const cleared = await 存檔入帳明細(page, carry.rno, { deletes: ids });
            expect(cleared.status, `clear all: ${cleared.message}`).toBe(1);
            await openSlip(page, carry.rno);
            await carrySection(page).getByRole('button', { name: caption('button.regeneratedCarryDetail') }).click();
            const popover = page.locator('.ant-popover:visible');
            await expect(popover).toContainText(tRegex('ar-carry-detail.regenerate-confirm'));
            const regenerated = page.waitForResponse((response) =>
                new URL(response.url()).pathname === '/api/ArCashCarry/regenerate');
            await popover.locator('button.ant-btn-primary').first().click();
            const body = await (await regenerated).json();
            expect(body.status, `Regenerate: ${body.message}`).toBe(1);
            await expect(page.locator('.ant-message')).toContainText(tRegex('operate-successfully'));
            const after = (await carryView(page, carry.rno)).data;
            expect(after.canRegenerate, 'regenerate hidden again after rebuild').toBe(false);
            expect(after.heads!.length).toBeGreaterThan(0);
            for (const head of after.heads!) {
                expect(head.postStatus).toBe('Unposted');
                expect((head.carryDetails || []).length).toBeGreaterThan(0);
                if (String(head.doctyp).toUpperCase() === 'DR') {
                    await 斷言入帳借貸平衡(head, 0);
                }
            }
            test.info().annotations.push({
                type: 'ids',
                description: `before=${flatRows(before).map((row) => row.id).join(',')} ` +
                    `after=${flatRows(after).map((row) => row.id).join(',')}`,
            });
        });

    test('[CRY-25] @ar @carry clear all details succeeds and exposes regenerate',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            // API 綁 stmt，避開開立頁對帳單／幣別下拉
            const carry = await createFixtureViaApi(page, persona);
            fixture = carry;
            await switchTo(page, carry.finance1);
            const before = (await carryView(page, carry.rno)).data;
            expect(before.canRegenerate, '有明細時應隱藏重產').toBe(false);
            const ids = flatRows(before).map((row) => String(row.id));
            expect(ids.length, '需有入賬明細可刪').toBeGreaterThan(0);
            const cleared = await 存檔入帳明細(page, carry.rno, { deletes: ids });
            expect(cleared.status, `clear all: ${cleared.message}`).toBe(1);
            expect(cleared.message || '', 'must not block clear-all')
                .not.toMatch(/CannotClearAllDetails|不可刪除全部/i);
            const empty = (await carryView(page, carry.rno)).data;
            expect((empty.heads || []).length).toBe(0);
            expect(empty.canEdit).toBe(false);
            expect(empty.canRegenerate).toBe(true);
            await openSlip(page, carry.rno);
            await expect(carrySection(page).getByRole('button', { name: caption('button.regeneratedCarryDetail') }))
                .toBeVisible();
            const shotDir = 'd:/ERS2.0/web/.cursor/temp/screenshots';
            await page.screenshot({
                path: `${shotDir}/CRY-25-empty-regen-${carry.rno}.png`,
                fullPage: true,
            });
        });

    test('[CRY-05] after Finance 1 approves the carry section becomes read-only',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const carry = await carryFixture(page, persona);
            await switchTo(page, carry.finance1);
            await 待簽核點進並同意(page, carry.rno, `[PW CRY-05 ${Date.now()}] Finance 1 approve`);
            const flows = await 查詢單據簽核流程(page, carry.rno);
            expect(flows.some((flow) => FINANCE1_STEP.test(String(flow.stepname || '')) &&
                String(flow.status) === 'approved' && sameUser(flow.approveremplid, carry.finance1)),
            'Finance 1 approval recorded').toBe(true);
            const status = await 讀取繳款單狀態(page, carry.rno);
            recordRno({
                rno: carry.rno, source: 'CRY group10 fixture after Finance 1 approve', expectedStatus: status,
                nextStage: nextStageForStatus(status), persona: carry.finance1, company: COMPANY, checkStatus: 'Paid',
                notes: `Finance 1 approved by ${carry.finance1}; acctant should be ${carry.finance1}`,
            });
            fixture = null;
            const view = await carryView(page, carry.rno);
            expect(view.data).toMatchObject({ canView: true, canEdit: false, canRegenerate: false });
            await openSlip(page, carry.rno);
            await expect(carrySection(page)).toBeVisible();
            await expect(carrySection(page).getByRole('button', { name: caption('button.edit') })).toHaveCount(0);
            await expect(carrySection(page).getByRole('button', { name: caption('button.regeneratedCarryDetail') }))
                .toHaveCount(0);
        });
});
