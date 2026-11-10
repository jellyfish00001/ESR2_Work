import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟既有開立頁, 開啟開立頁, 填寫開立表頭, 挑選含承辦之開立表頭, 送出開立 } from '../../../steps/ar/issue';
import {
    待簽核點進並同意, 填寫簽核意見, 斷言可見簽核動作鈕, 查詢單據簽核流程, 讀取單據待簽核人, 讀取繳款單狀態,
} from '../../../steps/ar/approval';
import {
    切換至工號, 取得會計一關入帳測資, 啟動第二階段簽核, 斷言入帳借貸平衡, 新增已繳款對帳單明細, 查詢入帳主檔清單,
    重產入帳明細,
} from '../../../steps/ar/carry';
import type { 入帳主檔, 入帳明細列 } from '../../../steps/ar/carry';

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const COMPANY = 'WHQ';
const STATEMENT_DATE = '2026-10-12';
const FIXTURE_KEYWORDS = ['CRY-003', 'CRY-005', 'CRY-006'];
const INVITE_KEYWORDS = ['CRY-006', 'CRY-005', 'CRY-003'];
const FINANCE1_STEP = /^finance\s*1$/i;
const CREDIT = '50';
const DEBIT_TW = '01';
const TW_DECIMALS = 0;
const SAP_LINE_TEXT_WIDTH = 50;
const PROJECT_ORDER_TYPE = /遺失賠償|遗失赔偿|特賣|特卖/i;
const ORDER_DEFAULT_DEPT = 'DEPT';
const INVITE_SOURCE = 'CRY-42 invite after fixture';

type Slip = { head: Record<string, unknown>; details: Record<string, unknown>[] };
type Item = Record<string, string | null | undefined>;

/** Guard against pointing the suite to anything other than local DEV and return the applicant identity */
async function startLocal(page: Page): Promise<string> {
    expect(new URL(apiBase).hostname, 'Only local DEV API is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await page.goto('/ers/home');
    expect(new URL(page.url()).hostname, 'Only local DEV UI is permitted').toMatch(/^(localhost|127\.0\.0\.1)$/);
    await 切換用戶(page, getSwitchUserKeyword());
    const persona = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') || localStorage.getItem('userId') || '');
    expect(persona, 'Applicant identity is required').not.toBe('');
    return persona;
}

/** First non-empty value among snake_case / camelCase aliases */
function pick(source: Record<string, unknown>, ...keys: string[]): unknown {
    for (const key of keys) {
        const value = source[key];
        if (value !== undefined && value !== null && value !== '') {
            return value;
        }
    }
    return undefined;
}

/** Empty, null and undefined are the same "blank" for carry text columns */
function text(value: unknown): string {
    return value === undefined || value === null ? '' : String(value).trim();
}

/** Slip head and details through the same API the issue page uses */
async function readSlip(page: Page, rno: string): Promise<Slip> {
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' }, data: { rno },
    });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `Read slip ${rno}: ${body?.message}`).toBeTruthy();
    return { head: body.data.head, details: body.data.details || [] };
}

/** Payment item master row that the carry generator reads for this slip */
async function readItem(page: Page, head: Record<string, unknown>): Promise<Item> {
    const response = await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
        headers: await apiSessionHeaders(page), data: { pageIndex: 1, pageSize: 1000, data: {} },
    });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `Read payment items: ${body?.message}`).toBeTruthy();
    const item = (body.data as Item[]).find((row) => row.company === head.company &&
        row.payment_type_code === head.payment_type && row.payment_subject === head.payment_subject);
    expect(item, `Payment item ${head.company}/${head.payment_type}/${head.payment_subject}`).toBeTruthy();
    return item!;
}

/** Whether the slip payment type is a project-order type (loss compensation or special sale) */
async function isProjectOrderType(page: Page, head: Record<string, unknown>): Promise<boolean> {
    const response = await page.request.get(
        `${apiBase}/api/ArSysPaymentItem/types?company=${encodeURIComponent(String(head.company))}`,
        { headers: await apiSessionHeaders(page) });
    const body = await response.json().catch(() => null);
    const type = (body?.data || []).find((row: Item) => row.payment_type_code === head.payment_type) as Item | undefined;
    expect(type, `Payment type ${head.payment_type}`).toBeTruthy();
    const names = [type!.payment_type_name_zhtw, type!.payment_type_name_zhcn, type!.payment_type_name_en];
    return names.some((name) => PROJECT_ORDER_TYPE.test(text(name)));
}

/** Carry heads as the Finance 1 assignee */
async function readHeads(page: Page, rno: string): Promise<入帳主檔[]> {
    const heads = await 查詢入帳主檔清單(page, rno);
    expect(heads, `Carry query ${rno}`).not.toBeNull();
    return heads!;
}

/** Classify carry lines of one DR head into debit, gl credit and tax credit */
function classify(head: 入帳主檔, item: Item) {
    const lines = head.carryDetails || [];
    const debits = lines.filter((line) => String(line.postKey) !== CREDIT);
    const credits = lines.filter((line) => String(line.postKey) === CREDIT);
    const taxAccount = text(item.tax_gl_account);
    const glAccount = text(item.gl_account);
    const isTax = (line: 入帳明細列): boolean => {
        if (taxAccount === '') {
            return false;
        }
        if (taxAccount !== glAccount) {
            return line.acctCode === taxAccount;
        }
        return text(line.txtCode) !== '';
    };
    return {
        debits,
        glCredits: credits.filter((line) => !isTax(line)),
        taxCredits: credits.filter(isTax),
    };
}

/** Lines generated for one slip detail (carry item is the detail sequence) */
function linesOf(lines: 入帳明細列[], carryItem: number): 入帳明細列[] {
    return lines.filter((line) => Number(line.carryItem) === carryItem);
}

/** Click approve in the slip page and expect the Finance 1 validation to block it */
async function approveExpectBlocked(page: Page, rno: string, marker: string): Promise<string> {
    await 開啟既有開立頁(page, JSON.stringify({ rno, preUrl: 'ar-payment-report-pending-approval' }));
    await 斷言可見簽核動作鈕(page);
    await 填寫簽核意見(page, marker);
    const approved = page.waitForResponse((response) => /\/ArPaymentApproval\/approve$/i.test(new URL(response.url()).pathname),
        { timeout: 60_000 });
    await page.locator('app-ar-payment-sign-off').getByRole('button', { name: tRegex('approve') }).click();
    const body = await (await approved).json();
    expect(body.status, `Finance 1 approve must be blocked: ${body.message}`).not.toBe(1);
    await expect(page.locator('.ant-message-error').first()).toBeVisible({ timeout: 15_000 });
    const assignee = await 讀取單據待簽核人(page, rno);
    expect(assignee?.stepname, 'Slip stays at Finance 1').toMatch(FINANCE1_STEP);
    expect(await 讀取繳款單狀態(page, rno)).toBe('pending_approval');
    return String(body.message || '');
}

/** Restore a SQL-corrupted carry through the real regenerate API and prove it is balanced again */
async function restoreByRegenerate(page: Page, rno: string): Promise<void> {
    const regenerated = await 重產入帳明細(page, rno);
    expect(regenerated.status, `Regenerate restore: ${regenerated.message}`).toBe(1);
    const heads = await readHeads(page, rno);
    expect(heads.every((head) => head.postStatus === 'Unposted')).toBe(true);
    await 斷言入帳借貸平衡(heads[0], TW_DECIMALS);
}

/** SQL-seeded slip for the Finance 1 validation cases; must still be Finance 1 pending */
async function seededFinance1(page: Page, envKey: string): Promise<{ rno: string; finance1: string }> {
    const rno = (process.env[envKey] || '').trim();
    缺測資則略過(!rno, `DATA_NOT_AVAILABLE：${envKey} not set (apply the matching .cursor/temp/test-data/sql seed)`);
    const assignee = await 讀取單據待簽核人(page, rno);
    缺測資則略過(!assignee?.emplid || !FINANCE1_STEP.test(assignee.stepname), `DATA_NOT_AVAILABLE：${rno} is not Finance 1 pending`);
    await 切換至工號(page, assignee!.emplid);
    return { rno, finance1: assignee!.emplid };
}

test.describe.serial('carry generate and Finance 1 approve group11 cases', () => {
    test.setTimeout(10 * 60_000);

    test('[CRY-41] carry is generated when an approve moves the slip into Finance 1',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const fixture = await 取得會計一關入帳測資(page, { persona, statementKeywords: FIXTURE_KEYWORDS });
            const flows = await 查詢單據簽核流程(page, fixture.rno);
            const finance1 = flows.find((flow) => flow.status === 'pending_approval' && FINANCE1_STEP.test(text(flow.stepname)));
            expect(finance1, 'Finance 1 is the pending step').toBeTruthy();
            const previous = flows
                .filter((flow) => Number(flow.count) === Number(finance1!.count) && Number(flow.step) < Number(finance1!.step))
                .sort((left, right) => Number(right.step) - Number(left.step))[0];
            expect(previous?.status, 'The step before Finance 1 was approved (ActivateNextStep trigger)').toBe('approved');
            const heads = await readHeads(page, fixture.rno);
            expect(heads.length, 'Carry exists once Finance 1 is pending').toBeGreaterThan(0);
            const approvedAt = new Date(String(previous.approvedate)).getTime();
            const generatedAt = new Date(String(heads[0].cdate)).getTime();
            test.info().annotations.push({
                type: 'trigger', description: `previous step approved ${new Date(approvedAt).toISOString()}, ` +
                    `carry cdate ${new Date(generatedAt).toISOString()}`,
            });
            expect(generatedAt, 'Carry is created by that approve, not before it').toBeGreaterThanOrEqual(approvedAt - 5_000);
        });

    test('[CRY-30] TW DR carry fields follow the WHQ mapping',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const fixture = await 取得會計一關入帳測資(page, { persona, statementKeywords: FIXTURE_KEYWORDS });
            const regenerated = await 重產入帳明細(page, fixture.rno);
            expect(regenerated.status, `Regenerate to a pristine carry: ${regenerated.message}`).toBe(1);
            const slip = await readSlip(page, fixture.rno);
            const item = await readItem(page, slip.head);
            const heads = await readHeads(page, fixture.rno);
            await test.info().attach('carry-cry30.json', { body: JSON.stringify(heads, null, 2), contentType: 'application/json' });
            expect(heads, 'Same-month QR slip produces one DR head').toHaveLength(1);
            const head = heads[0];
            const rno = fixture.rno;
            expect(head.doctyp).toBe('DR');
            expect(head.postStatus).toBe('Unposted');
            expect(Number(head.seq)).toBe(1);
            expect(head.rno).toBe(rno);
            expect(head.companyCode).toBe(COMPANY);
            expect(head.company).toBe(COMPANY);
            expect(String(head.carryNo)).toMatch(/^\d{7}$/);
            expect(head.postDate ?? null, 'TW postdate is left to the posting job').toBeNull();
            expect(head.docDate ?? null, 'TW docdate is the slip cdate').not.toBeNull();
            const slipCdate = pick(slip.head, 'cdate', 'cDate');
            if (slipCdate) {
                expect(Math.abs(Date.parse(String(head.docDate)) - Date.parse(String(slipCdate))),
                    'TW docdate equals the slip cdate').toBeLessThan(1_000);
            } else {
                expect(Date.parse(String(head.docDate)), 'TW docdate is a valid date').not.toBeNaN();
            }
            expect(text(head.reference), 'TW reference is blank').toBe('');
            expect(text(head.baseCurr)).not.toBe('');
            expect(text(head.companySap)).not.toBe('');

            const { debits, glCredits } = classify(head, item);
            expect(debits, 'One debit per slip detail').toHaveLength(slip.details.length);
            const lines = head.carryDetails || [];
            expect(lines.map((line) => Number(line.item))).toEqual(lines.map((_, index) => index + 1));
            for (const line of lines) {
                expect(line.docTyp).toBe('DR');
                expect(line.carryNo).toBe(head.carryNo);
                expect(line.rno).toBe(rno);
                expect(line.docHead).toBe(rno);
                expect(line.formCode).toBe('CASH_AR');
                expect(line.payTyp).toBe(slip.head.payment_method);
                expect(text(line.profiCenter1)).toBe(text(item.profit_center));
                expect(text(line.ref), 'TW cd.ref is blank').toBe('');
                expect(text(line.lineText), 'TW line text is blank').toBe('');
                expect(text(line.specGl), 'TW specgl is blank').toBe('');
            }
            const ordered = [...slip.details].sort((left, right) =>
                Number(pick(left, 'line_no', 'lineNo')) - Number(pick(right, 'line_no', 'lineNo')));
            ordered.forEach((detail, index) => {
                const debit = linesOf(debits, index + 1)[0];
                expect(debit, `Debit for detail line ${index + 1}`).toBeTruthy();
                expect(String(debit.postKey)).toBe(DEBIT_TW);
                expect(debit.acctCode, 'Debit account is the customer code').toBe(slip.head.customer_code);
                expect(debit.ref1).toBe('1');
                expect(debit.ref2).toBe(rno.slice(-11));
                expect(debit.ref3).toBe(rno);
                expect(text(debit.txtCode)).toBe(text(item.tax_code));
                expect(text(debit.costCenter)).toBe(text(item.cost_center));
                expect(Number(debit.actamt1)).toBe(Math.round(Number(pick(detail, 'amount'))));
                expect(Number.isInteger(Number(debit.actamt1)), 'TW amounts are integers').toBe(true);
                expect(text(debit.asinmnt), 'Debit assignment is the applicant employee ID').not.toBe('');
            });
            expect(glCredits.length, 'At least one 50 credit per detail').toBeGreaterThanOrEqual(slip.details.length);
            for (const credit of glCredits) {
                expect(credit.acctCode, 'Credit account is the item GL account').toBe(item.gl_account);
                expect(credit.ref1).toBe('1');
                expect(credit.ref2).toBe(rno.slice(-11));
                expect(credit.ref3).toBe(rno);
                expect(text(credit.costCenter)).toBe(text(item.cost_center));
                expect(text(credit.txtCode), 'GL credit has no tax code').toBe('');
                const debit = linesOf(debits, Number(credit.carryItem))[0];
                expect(credit.asinmnt, 'Credit assignment equals the debit applicant ID').toBe(debit.asinmnt);
            }
            await 斷言入帳借貸平衡(head, TW_DECIMALS);
        });

    test('[CRY-35] tax credit lines and rounding land on the last credit',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const fixture = await 取得會計一關入帳測資(page, { persona, statementKeywords: FIXTURE_KEYWORDS });
            const slip = await readSlip(page, fixture.rno);
            const item = await readItem(page, slip.head);
            const taxed = slip.details.filter((detail) => Number(pick(detail, 'tax_amount', 'taxAmount') || 0) > 0);
            缺測資則略過(!text(item.tax_gl_account) || taxed.length === 0,
                `DATA_NOT_AVAILABLE：${fixture.rno} has no detail with tax_amount on a taxed item ` +
                `(tax_gl_account=${text(item.tax_gl_account) || '-'})`);
            const head = (await readHeads(page, fixture.rno))[0];
            const { debits, glCredits, taxCredits } = classify(head, item);
            const ordered = [...slip.details].sort((left, right) =>
                Number(pick(left, 'line_no', 'lineNo')) - Number(pick(right, 'line_no', 'lineNo')));
            ordered.forEach((detail, index) => {
                const carryItem = index + 1;
                const debit = linesOf(debits, carryItem)[0];
                const gl = linesOf(glCredits, carryItem);
                const tax = linesOf(taxCredits, carryItem);
                const taxAmount = Math.round(Number(pick(detail, 'tax_amount', 'taxAmount') || 0));
                const sum = (rows: 入帳明細列[], key: 'actamt1' | 'actamt2') => rows.reduce((acc, row) => acc + Number(row[key] || 0), 0);
                if (taxAmount > 0) {
                    expect(tax.length, `Tax credit for detail ${carryItem}`).toBe(gl.length);
                    expect(sum(tax, 'actamt1'), 'Tax credits add up to the detail tax').toBe(taxAmount);
                    for (let i = 0; i < tax.length; i++) {
                        const line = tax[i];
                        expect(text(line.txtCode)).toBe(text(item.tax_code));
                        expect(text(line.ref1), 'Tax credit ref1 is blank').toBe('');
                        // Tax Base＝未稅淨額（對應 50 會科 actamt），≠稅額 actamt1
                        expect(Number(line.taxAmt1), 'TW tax credit Tax Base is net amount').toBe(Number(gl[i].actamt1));
                        expect(Number(line.taxAmt2), 'LC Tax Base follows Tax Base').toBe(Number(gl[i].actamt2));
                        expect(Number(line.taxAmt1), 'Tax Base is not the tax amount').not.toBe(Number(line.actamt1));
                    }
                } else {
                    expect(tax, `No tax credit for untaxed detail ${carryItem}`).toHaveLength(0);
                }
                expect(sum([...gl, ...tax], 'actamt1'), `Credits balance detail ${carryItem}`).toBe(Number(debit.actamt1));
                expect(sum([...gl, ...tax], 'actamt2'), `LC credits balance detail ${carryItem}`).toBe(Number(debit.actamt2));
            });
        });

    test('[CRY-39] loss compensation credit carries the project code or DEPT as order',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const fixture = await 取得會計一關入帳測資(page, { persona, statementKeywords: FIXTURE_KEYWORDS });
            const slip = await readSlip(page, fixture.rno);
            const item = await readItem(page, slip.head);
            const projectOrder = await isProjectOrderType(page, slip.head);
            const head = (await readHeads(page, fixture.rno))[0];
            const { debits, glCredits, taxCredits } = classify(head, item);
            const ordered = [...slip.details].sort((left, right) =>
                Number(pick(left, 'line_no', 'lineNo')) - Number(pick(right, 'line_no', 'lineNo')));
            test.info().annotations.push({ type: 'payment-type', description: `${slip.head.payment_type} projectOrder=${projectOrder}` });
            ordered.forEach((detail, index) => {
                const projectCode = text(pick(detail, 'project_code', 'projectCode'));
                const expected = projectOrder ? (projectCode || ORDER_DEFAULT_DEPT) : '';
                for (const credit of linesOf(glCredits, index + 1)) {
                    expect(text(credit.orderNo), `50 GL credit order for detail ${index + 1}`).toBe(expected);
                }
            });
            for (const line of [...debits, ...taxCredits]) {
                expect(text(line.orderNo), 'Debit and tax lines leave order blank').toBe('');
            }
        });

    test('[CRY-51] 42180000 line without customer code blocks Finance 1 approve',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const fixture = await 取得會計一關入帳測資(page, { persona, statementKeywords: FIXTURE_KEYWORDS });
            const lines = (await readHeads(page, fixture.rno)).flatMap((head) => head.carryDetails || []);
            const target = lines.find((line) => line.acctCode === '42180000' &&
                (!text(line.custerCode) || !text(line.tradingPartner)));
            缺測資則略過(!target, `DATA_NOT_AVAILABLE：${fixture.rno} has no 42180000 line (WHQ items post to other accounts)`);
            const message = await approveExpectBlocked(page, fixture.rno, `[PW CRY-51 ${Date.now()}] blocked`);
            expect(message).toMatch(/42180000|custer|trading|客戶|交易夥伴/i);
        });

    test('[CRY-50] unbalanced carry blocks Finance 1 approve',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            await startLocal(page);
            const seeded = await seededFinance1(page, 'ERS_CARRY_UNBALANCED_RNO');
            const heads = await readHeads(page, seeded.rno);
            const lines = heads[0].carryDetails || [];
            const debit = lines.filter((line) => String(line.postKey) !== CREDIT).reduce((acc, line) => acc + Number(line.actamt1), 0);
            const credit = lines.filter((line) => String(line.postKey) === CREDIT).reduce((acc, line) => acc + Number(line.actamt1), 0);
            缺測資則略過(debit === credit, `DATA_NOT_AVAILABLE：${seeded.rno} carry is balanced (apply 05-carry-unbalanced.sql)`);
            try {
                const message = await approveExpectBlocked(page, seeded.rno, `[PW CRY-50 ${Date.now()}] blocked`);
                expect(message).toContain(seeded.rno);
            } finally {
                await restoreByRegenerate(page, seeded.rno);
            }
        });

    test('[CRY-52] over-width carry field blocks Finance 1 approve',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            await startLocal(page);
            const seeded = await seededFinance1(page, 'ERS_CARRY_OVERWIDTH_RNO');
            const lines = (await readHeads(page, seeded.rno)).flatMap((head) => head.carryDetails || []);
            const wide = lines.find((line) => text(line.lineText).length > SAP_LINE_TEXT_WIDTH);
            缺測資則略過(!wide, `DATA_NOT_AVAILABLE：${seeded.rno} has no over-width line text (apply 06-carry-overwidth.sql)`);
            try {
                const message = await approveExpectBlocked(page, seeded.rno, `[PW CRY-52 ${Date.now()}] blocked`);
                expect(message).toMatch(/LineText/i);
                expect(message).toContain(String(SAP_LINE_TEXT_WIDTH));
            } finally {
                await restoreByRegenerate(page, seeded.rno);
            }
        });

    test('[CRY-42] invite after the step before Finance 1 generates carry once the invitee approves',
        { tag: ['@ar', '@carry'] }, async ({ page }) => {
            const persona = await startLocal(page);
            const header = await 挑選含承辦之開立表頭(page, {
                company: COMPANY, paymentSubject: 'CPBG NB/DT', paymentMethod: '二維碼支付', checkStatus: 'Paid',
            });
            await 開啟開立頁(page);
            await 填寫開立表頭(page, header);
            let picked = '';
            for (const keyword of INVITE_KEYWORDS) {
                if (await 新增已繳款對帳單明細(page, {
                    paymentDate: STATEMENT_DATE, rowKeyword: keyword, payerName: 'AGENT-TEST CRY42', currency: 'NTD',
                })) {
                    picked = keyword;
                    break;
                }
            }
            缺測資則略過(!picked, 'DATA_NOT_AVAILABLE：no unbound AGENT-TEST-QR-20261012-CRY statement for CRY-42');
            const rno = await 送出開立(page);
            recordRno({
                rno, source: INVITE_SOURCE, expectedStatus: 'pending_approval', nextStage: nextStageForStatus('pending_approval'),
                persona, company: COMPANY, checkStatus: 'Paid', notes: `statement ${picked} consumed`,
            });

            // Sign stage 1, start stage 2, then stop at the step right before Finance 1
            await page.goto('/ers/home');
            let stage2Started = false;
            for (let round = 0; round < 6; round++) {
                const flows = await 查詢單據簽核流程(page, rno);
                const pending = flows.find((flow) => flow.status === 'pending_approval');
                if (!pending) {
                    expect(stage2Started, 'Stage 2 is started only once').toBe(false);
                    await 啟動第二階段簽核(page, rno);
                    stage2Started = true;
                    continue;
                }
                expect(FINANCE1_STEP.test(text(pending.stepname)), 'Invite must happen before Finance 1').toBe(false);
                const next = flows.filter((flow) => Number(flow.count) === Number(pending.count) &&
                    Number(flow.step) > Number(pending.step)).sort((left, right) => Number(left.step) - Number(right.step))[0];
                const assignee = String(pending.aassignedemplid || '').split(/[;,]/)[0].trim();
                if (!next || !FINANCE1_STEP.test(text(next.stepname))) {
                    await 切換至工號(page, assignee);
                    await 待簽核點進並同意(page, rno, `[PW CRY-42 ${Date.now()}] advance`);
                    continue;
                }
                expect(assignee.toLowerCase(), 'Invitee differs from inviter').not.toBe(persona.toLowerCase());
                await 切換至工號(page, assignee);
                const response = await page.request.post(`${apiBase}/api/ArPaymentApproval/approve`, {
                    headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
                    data: {
                        rno, approveremplid: assignee, comment: `[PW CRY-42 ${Date.now()}] invite after`,
                        inviteEmplid: persona, inviteMethod: 1,
                    },
                });
                const body = await response.json().catch(() => null);
                expect(response.ok() && body?.status === 1, `Invite after failed: ${body?.message}`).toBeTruthy();
                const invited = await 讀取單據待簽核人(page, rno);
                expect(invited?.emplid.toLowerCase(), 'Invitee is now pending').toBe(persona.toLowerCase());
                await 切換至工號(page, persona);
                await 待簽核點進並同意(page, rno, `[PW CRY-42 ${Date.now()}] invitee approve`);
                const finance1 = await 讀取單據待簽核人(page, rno);
                expect(finance1?.stepname, 'Invitee approve moves the slip into Finance 1').toMatch(FINANCE1_STEP);
                // API timestamps carry no zone, so compare them with each other instead of Date.now()
                const approvedTimes = (await 查詢單據簽核流程(page, rno))
                    .filter((flow) => flow.status === 'approved' && flow.approvedate)
                    .map((flow) => new Date(String(flow.approvedate)).getTime());
                const inviteeApprovedAt = Math.max(...approvedTimes);
                await 切換至工號(page, finance1!.emplid);
                const heads = await readHeads(page, rno);
                expect(heads.length, 'Carry is generated when Finance 1 becomes pending').toBeGreaterThan(0);
                const generatedAt = new Date(String(heads[0].cdate)).getTime();
                test.info().annotations.push({
                    type: 'trigger', description: `invitee approved ${new Date(inviteeApprovedAt).toISOString()}, ` +
                        `carry cdate ${new Date(generatedAt).toISOString()}`,
                });
                expect(generatedAt, 'Carry is created by the invitee approve').toBeGreaterThanOrEqual(inviteeApprovedAt - 5_000);
                await 斷言入帳借貸平衡(heads[0], TW_DECIMALS);
                recordRno({
                    rno, source: INVITE_SOURCE, expectedStatus: 'pending_approval',
                    nextStage: nextStageForStatus('pending_approval'), persona: finance1!.emplid, company: COMPANY,
                    checkStatus: 'Paid', notes: `Finance 1 pending after invite-after; statement ${picked}`,
                });
                return;
            }
            throw new Error(`${rno} never reached the step before Finance 1`);
        });
});
