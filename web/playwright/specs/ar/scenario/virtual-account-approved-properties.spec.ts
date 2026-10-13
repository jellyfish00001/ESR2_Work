import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { recordRno, nextStageForStatus } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
    開啟開立頁, 開啟既有開立頁, 讀取開立事項選項, 選取開立事項, 新增一筆明細, 暫存開立,
} from '../../../steps/ar/issue';
import {
    查詢單據簽核流程, 讀取單據待簽核人, 待簽核點進並同意, 填寫簽核意見, 駁回簽核,
} from '../../../steps/ar/approval';

type SlipDetail = {
    line_no: string | number;
    amount: number | string;
    bank_account?: string | null;
    description?: string;
};

type SlipSnapshot = {
    head: { rno: string; company: string; status: string; check_status: string };
    details: SlipDetail[];
};

type QrPreview = { bankAccount: string; twqrpPayload: string; qrPngBase64: string };
type OwnSeed = {
    rno: string;
    caseId: string;
    runId: string;
    persona: string;
    applicantId: string;
    lastStatus: string;
    checksComplete: boolean;
    approvalDates: string[];
};

const apiBase = getApiBaseUrl().replace(/\/$/, '');

/** Read the active UI identity to verify applicant and real-assignee switching */
async function activeIdentity(page: Page): Promise<string> {
    return page.evaluate(() => localStorage.getItem('sessionChangeUserNo') ||
        localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '');
}

/** Record only the document created by this case, without claiming shared fixtures */
function recordSeed(seed: OwnSeed, notes: string): void {
    recordRno({
        rno: seed.rno,
        source: `${seed.caseId} own UI virtual account properties`,
        expectedStatus: seed.lastStatus,
        nextStage: nextStageForStatus(seed.lastStatus),
        persona: seed.persona,
        company: 'WHQ',
        checkStatus: 'Unpaid',
        notes: `[PW ${seed.caseId} ${seed.runId}] ${notes}; no statements consumed`,
    });
}

/** Read every saved detail, including zero amounts and empty bank accounts */
async function readSlip(page: Page, seed: OwnSeed): Promise<SlipSnapshot> {
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
        headers: await apiSessionHeaders(page), data: { rno: seed.rno },
    });
    expect(response.ok(), `query HTTP ${response.status()}`).toBeTruthy();
    const body = await response.json();
    expect(body.status, `query: ${body.message}`).toBe(1);
    expect(body.data?.head?.rno).toBe(seed.rno);
    expect(Array.isArray(body.data?.details)).toBeTruthy();
    seed.lastStatus = String(body.data.head.status).toLowerCase();
    return body.data as SlipSnapshot;
}

/** Select only existing TW options with real handlers; never patch a master record */
async function selectExistingTwFixture(page: Page): Promise<void> {
    const options = await 讀取開立事項選項(page);
    const response = await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
        headers: await apiSessionHeaders(page), data: { pageIndex: 1, pageSize: 200, data: { company: 'WHQ' } },
    });
    expect(response.ok(), `payment item query HTTP ${response.status()}`).toBeTruthy();
    const body = await response.json();
    expect(body.status, `payment items: ${body.message}`).toBe(1);
    expect(Array.isArray(body.data)).toBeTruthy();
    const masters = body.data as Array<{
        company?: string; payment_type_code?: string; payment_subject?: string; person_in_charge?: string;
    }>;
    const item = options.find((option) => option.company === 'WHQ' && masters.some((master) =>
        master.company === option.company && master.payment_type_code === option.paymentTypeCode &&
        master.payment_subject === option.code && !!String(master.person_in_charge || '').trim(),
    ));
    test.skip(!item, 'DATA_NOT_AVAILABLE: no accessible WHQ payment option with an existing handler');
    const methodsResponse = await page.request.get(`${apiBase}/api/ArPaymentSlip/methods?company=WHQ`, {
        headers: await apiSessionHeaders(page),
    });
    expect(methodsResponse.ok(), `methods HTTP ${methodsResponse.status()}`).toBeTruthy();
    const methods = await methodsResponse.json();
    expect(methods.status, `methods: ${methods.message}`).toBe(1);
    expect(Array.isArray(methods.data)).toBeTruthy();
    test.skip(methods.data.length === 0, 'DATA_NOT_AVAILABLE: WHQ has no payment method fixture');
    await 選取開立事項(page, item!);
}

/** Save and submit a real UI issue, capturing the saved RNO even if the save helper fails later */
async function issueOwnSeed(page: Page, seed: OwnSeed, includeZero: boolean): Promise<void> {
    await page.goto('/ers/home');
    await 切換用戶(page, seed.persona);
    await apiSessionHeaders(page);
    seed.applicantId = await activeIdentity(page);
    expect(seed.applicantId, 'applicant UI identity must be available').toBeTruthy();
    await 開啟開立頁(page);
    await selectExistingTwFixture(page);
    const detail = loadIssueDetailFromEnv();
    const marker = `[PW ${seed.caseId} ${seed.runId}]`;
    await 新增一筆明細(page, { ...detail, currency: 'NTD', amount: 70000, description: `${marker} nonzero` });
    if (includeZero) {
        await 新增一筆明細(page, { ...detail, currency: 'NTD', amount: 0, description: `${marker} zero` });
    }

    const saved = page.waitForResponse((response) =>
        /\/ArPaymentSlip\/save(?:\?|$)/i.test(response.url()) && response.request().method() === 'POST',
    ).then(async (response) => {
        const body = await response.json();
        if (response.ok() && body.status === 1 && body.message) {
            seed.rno = String(body.message).trim();
            recordSeed(seed, 'own draft saved; submit not yet confirmed');
        }
    });
    try {
        await 暫存開立(page);
    } finally {
        await saved;
    }
    expect(seed.rno, 'normal save must return the own RNO').toBeTruthy();
    await 開啟既有開立頁(page, JSON.stringify({ rno: seed.rno }));
    const draft = await readSlip(page, seed);
    expect(draft.head.company).toBe('WHQ');
    expect(draft.head.check_status).toBe('Unpaid');
    expect(draft.details.map((row) => Number(row.amount)).sort((left, right) => left - right))
        .toEqual(includeZero ? [0, 70000] : [70000]);
    expect(draft.details.every((row) => !String(row.bank_account || '').trim())).toBeTruthy();
    const submitted = page.waitForResponse((response) =>
        /\/ArPaymentSlip\/submit(?:\?|$)/i.test(response.url()) && response.request().method() === 'POST',
    ).catch(() => null);
    await page.getByRole('button', { name: tRegex('submit'), exact: true }).click();
    const submitResponse = await submitted;
    expect(submitResponse, 'normal submit response must arrive').not.toBeNull();
    expect(submitResponse!.ok(), `submit HTTP ${submitResponse!.status()}`).toBeTruthy();
    const body = await submitResponse!.json();
    expect(body.status, `submit: ${body.message}`).toBe(1);
    expect(String(body.message).trim()).toBe(seed.rno);
    await page.goto('/ers/home');
    const pending = await readSlip(page, seed);
    expect(pending.head.status).toBe('pending_approval');
    expect(pending.head.check_status).toBe('Unpaid');
    recordSeed(seed, 'own UI save/submit completed; ST-S1-PENDING');
}

/** Approve only real current Stage1 assignees and assert progression after every action */
async function approveOwnStage1(page: Page, seed: OwnSeed): Promise<void> {
    const initial = await 查詢單據簽核流程(page, seed.rno);
    expect(initial.length, 'normal submit must create Stage1 flows').toBeGreaterThan(0);
    for (let round = 0; round < 8; round += 1) {
        const flows = await 查詢單據簽核流程(page, seed.rno);
        const current = flows.filter((flow) => flow.status === 'pending_approval')
            .sort((left, right) => Number(left.order) - Number(right.order))[0];
        if (!current) {
            break;
        }
        const assignee = await 讀取單據待簽核人(page, seed.rno);
        expect(assignee?.emplid, 'pending flow must have an actual assignee').toBeTruthy();
        expect(String(current.aassignedemplid || '').split(/[;,]/).map((value) => value.trim()))
            .toContain(assignee!.emplid);
        await page.goto('/ers/home');
        await page.waitForLoadState('networkidle');
        await 切換用戶(page, assignee!.emplid, { emplid: assignee!.emplid });
        expect(await activeIdentity(page)).toBe(assignee!.emplid);
        const approved = page.waitForResponse((response) =>
            /\/ArPaymentApproval\/approve(?:\?|$)/i.test(response.url()) && response.request().method() === 'POST',
        ).catch(() => null);
        await 待簽核點進並同意(page, seed.rno, `[PW ${seed.caseId} ${seed.runId}] stage1 ${round + 1}`);
        const approvalResponse = await approved;
        expect(approvalResponse, 'real approval response must arrive').not.toBeNull();
        expect(approvalResponse!.ok()).toBeTruthy();
        const approvalBody = await approvalResponse!.json();
        expect(approvalBody.status, `approve: ${approvalBody.message}`).toBe(1);
        const serverDate = approvalResponse!.headers().date;
        if (serverDate) {
            seed.approvalDates.push(serverDate);
        }
        const after = await 查詢單據簽核流程(page, seed.rno);
        expect(after.some((flow) => flow.order === current.order && flow.step === current.step &&
            flow.status === 'approved' && String(flow.approveremplid || '').split(/[;,]/)
                .map((value) => value.trim()).includes(assignee!.emplid)), 'actual assignee must approve this gate')
            .toBeTruthy();
    }
    const finalFlows = await 查詢單據簽核流程(page, seed.rno);
    expect(finalFlows.length).toBeGreaterThan(0);
    expect(finalFlows.every((flow) => flow.status === 'approved'), 'all Stage1 flows must be approved').toBeTruthy();
    const slip = await readSlip(page, seed);
    expect(slip.head.check_status).toBe('Unpaid');
    expect(slip.head.status).toBe('pending_approval');
    recordSeed(seed, 'Stage1DoneUnpaid; ST-S1-DONE-UNPAID; no pending assignee; retained for VA checks');
}

/** Obtain real preview payloads and PNGs from the same API used by the issue UI */
async function readPreview(page: Page, detail: SlipDetail): Promise<QrPreview[]> {
    const response = await page.request.get(`${apiBase}/api/ArPaymentSlip/fubon/qr-preview`, {
        headers: await apiSessionHeaders(page),
        params: { amount: Number(detail.amount), bank_account: String(detail.bank_account || '') },
    });
    expect(response.ok(), `QR preview HTTP ${response.status()}`).toBeTruthy();
    const body = await response.json();
    expect(body.status, `QR preview: ${body.message}`).toBe(1);
    expect(Array.isArray(body.data)).toBeTruthy();
    return body.data as QrPreview[];
}

/** Preserve bank-account order and reject empty segments or duplicate accounts */
function accountsFor(detail: SlipDetail): string[] {
    const accounts = String(detail.bank_account || '').split(';').map((value) => value.trim());
    expect(accounts.every((account) => account.length > 0), 'no empty bank account segment').toBeTruthy();
    expect(new Set(accounts).size).toBe(accounts.length);
    return accounts;
}

/** Assert saved-account alignment and real D1/D5/D6 values for every 70000 split */
async function assertSplit(page: Page, detail: SlipDetail): Promise<QrPreview[]> {
    expect(Number(detail.amount)).toBe(70000);
    const accounts = accountsFor(detail);
    expect(accounts.length).toBeGreaterThanOrEqual(3);
    expect(accounts).toHaveLength(3);
    const preview = await readPreview(page, detail);
    expect(preview.map((item) => item.bankAccount)).toEqual(accounts);
    const amounts: number[] = [];
    for (const item of preview) {
        expect(item.twqrpPayload).toMatch(/^TWQRP:\/\//);
        const url = new URL(item.twqrpPayload);
        expect(decodeURIComponent(url.hostname)).toBe('\u500b\u4eba\u8f49\u5e33');
        expect(url.pathname).toBe('/158/02/V1');
        expect(url.searchParams.getAll('D1')).toHaveLength(1);
        expect(url.searchParams.getAll('D5')).toEqual(['012']);
        expect(url.searchParams.getAll('D6')).toEqual([item.bankAccount]);
        const amountText = url.searchParams.get('D1')!;
        expect(amountText).toMatch(/^\d+(?:\.\d{1,2})?$/);
        const amount = Number(amountText);
        expect(amount).toBeGreaterThan(0);
        expect(amount).toBeLessThanOrEqual(30000);
        amounts.push(amount);
    }
    expect(amounts).toEqual([30000, 30000, 10000]);
    expect(amounts.reduce((total, amount) => total + amount, 0)).toBe(70000);
    return preview;
}

/** Validate exact fields and the real left-to-right 3/7/1 algorithm from FubonDomainService */
function assertAccountFormat(account: string, serverDates: string[]): void {
    expect(account).toMatch(/^10942\d{11}$/);
    expect(account).toHaveLength(16);
    const mmdd = account.slice(5, 9);
    const month = Number(mmdd.slice(0, 2));
    const day = Number(mmdd.slice(2));
    const calendar = new Date(Date.UTC(2000, month - 1, day));
    expect(calendar.getUTCMonth() + 1).toBe(month);
    expect(calendar.getUTCDate()).toBe(day);
    expect(serverDates.length, 'approval HTTP Date required for issuance date validation').toBeGreaterThan(0);
    const possibleDates = new Set<string>();
    for (const serverDate of serverDates) {
        const timestamp = Date.parse(serverDate);
        expect(Number.isFinite(timestamp)).toBeTruthy();
        for (const offset of [-1, 0, 1]) {
            const date = new Date(timestamp + offset * 86400000);
            possibleDates.add(`${String(date.getUTCMonth() + 1).padStart(2, '0')}${String(date.getUTCDate()).padStart(2, '0')}`);
        }
    }
    expect(possibleDates.has(mmdd), 'MMdd must match fresh approval date allowing server timezone/day rollover').toBeTruthy();
    expect(account.slice(9, 15)).toMatch(/^\d{6}$/);
    const weights = [3, 7, 1];
    const sum = account.slice(0, 15).split('').reduce((total, digit, index) =>
        total + Number(digit) * weights[index % weights.length], 0);
    expect(account.slice(15)).toBe(String((10 - sum % 10) % 10));
}

/** Decode real API PNG bytes with proven libraries, never a fabricated QR decoder */
async function assertDecodedPng(item: QrPreview): Promise<void> {
    const { PNG } = await import('pngjs');
    const { default: jsQR } = await import('jsqr');
    expect(item.qrPngBase64, 'preview must supply the actual PNG').toBeTruthy();
    const bytes = Buffer.from(item.qrPngBase64, 'base64');
    expect(bytes.subarray(0, 8).equals(Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]))).toBeTruthy();
    const png = PNG.sync.read(bytes);
    expect(png.width).toBeGreaterThan(0);
    expect(png.height).toBeGreaterThan(0);
    expect(png.data.length).toBe(png.width * png.height * 4);
    const decoded = jsQR(new Uint8ClampedArray(png.data), png.width, png.height, { inversionAttempts: 'attemptBoth' });
    expect(decoded, 'actual API PNG must be decodable').not.toBeNull();
    expect(decoded!.data).toBe(item.twqrpPayload);
}

/** Cleanup only the own seed or explicitly retain an actual Stage1DoneUnpaid document */
async function cleanupOwnSeed(page: Page, seed: OwnSeed): Promise<void> {
    if (!seed.rno) {
        return;
    }
    try {
        const slip = await readSlip(page, seed);
        const flows = await 查詢單據簽核流程(page, seed.rno);
        const noOutstanding = flows.every((flow) => flow.status === 'approved');
        if (slip.head.status === 'pending_approval' && slip.head.check_status === 'Unpaid' &&
            flows.length > 0 && noOutstanding) {
            recordSeed(seed, `Stage1DoneUnpaid; ST-S1-DONE-UNPAID; retained; checksComplete=${seed.checksComplete}`);
            return;
        }
        const pending = await 讀取單據待簽核人(page, seed.rno);
        if (pending) {
            await page.goto('/ers/home');
            await 切換用戶(page, pending.emplid, { emplid: pending.emplid });
            expect(await activeIdentity(page)).toBe(pending.emplid);
            await 開啟既有開立頁(page, JSON.stringify({ rno: seed.rno, preUrl: 'ar-payment-report-pending-approval' }));
            await 填寫簽核意見(page, `[PW ${seed.caseId} ${seed.runId}] own pending seed cleanup`);
            await 駁回簽核(page);
            expect((await readSlip(page, seed)).head.status).toBe('rejected');
            const after = await 查詢單據簽核流程(page, seed.rno);
            expect(after.some((flow) => ['pending_approval', 'future_approval'].includes(String(flow.status))))
                .toBeFalsy();
            recordSeed(seed, 'own pending seed rejected by actual assignee');
            return;
        }
        if (['temporary', 'pending_approval', 'returned'].includes(slip.head.status)) {
            await page.goto('/ers/home');
            await 切換用戶(page, seed.persona, { emplid: seed.applicantId });
            expect(await activeIdentity(page)).toBe(seed.applicantId);
            const response = await page.request.post(`${apiBase}/api/ArPaymentSubmitted/cancel`, {
                headers: await apiSessionHeaders(page), params: { rno: seed.rno },
            });
            expect(response.ok(), `own applicant cancel HTTP ${response.status()}`).toBeTruthy();
            const body = await response.json();
            expect(body.status, `own applicant cancel: ${body.message}`).toBe(1);
            expect((await readSlip(page, seed)).head.status).toBe('canceled');
            recordSeed(seed, 'own seed canceled by original applicant via App cancel');
            return;
        }
        recordSeed(seed, `observed terminal status=${slip.head.status}; checksComplete=${seed.checksComplete}`);
        expect(['canceled', 'rejected']).toContain(slip.head.status);
    } catch (error) {
        recordSeed(seed, 'CLEANUP_FAILED; last observed status only; own RNO needs parent/manual review');
        throw error;
    }
}

/** Run each property case with its own independent issue path and complete cleanup boundary */
async function runPropertyCase(page: Page, caseId: string, includeZero = false): Promise<void> {
    const seed: OwnSeed = {
        rno: '', caseId, runId: new Date().toISOString().replace(/\D/g, ''),
        persona: getSwitchUserKeyword(), applicantId: '', lastStatus: 'temporary',
        checksComplete: false, approvalDates: [],
    };
    try {
        await test.step('issue own TW Unpaid seed through UI save and submit', async () => {
            await issueOwnSeed(page, seed, includeZero);
        });
        await test.step('approve own Stage1 using each current real assignee', async () => {
            await approveOwnStage1(page, seed);
        });
        await test.step('assert approved virtual account properties', async () => {
            const slip = await readSlip(page, seed);
            expect(slip.head.company).toBe('WHQ');
            const nonzero = slip.details.filter((row) => Number(row.amount) === 70000);
            expect(nonzero).toHaveLength(1);
            expect(slip.details).toHaveLength(includeZero ? 2 : 1);
            const preview = await assertSplit(page, nonzero[0]);
            if (caseId === 'APV-33') {
                const zero = slip.details.filter((row) => Number(row.amount) === 0);
                expect(zero).toHaveLength(1);
                expect(String(zero[0].bank_account || '').trim()).toBe('');
                expect(accountsFor(nonzero[0])).toHaveLength(3);
            }
            if (caseId === 'APV-37') {
                for (const account of accountsFor(nonzero[0])) {
                    assertAccountFormat(account, seed.approvalDates);
                }
            }
            if (caseId === 'APV-38') {
                for (const item of preview) {
                    await assertDecodedPng(item);
                }
            }
            seed.checksComplete = true;
        });
    } finally {
        await test.step('cleanup own seed or record Stage1DoneUnpaid retention', async () => {
            await cleanupOwnSeed(page, seed);
        });
    }
}

test('[APV-32] @ar @scenario split 70000 into nonzero virtual accounts capped at 30000', async ({ page }) => {
    await runPropertyCase(page, 'APV-32');
});

test('[APV-33] @ar @scenario zero detail has no virtual account while nonzero detail has accounts', async ({ page }) => {
    await runPropertyCase(page, 'APV-33', true);
});

test('[APV-37] @ar @scenario validate 16 digit virtual account fields and repository check digit', async ({ page }) => {
    await runPropertyCase(page, 'APV-37');
});

test('[APV-38] @ar @scenario decode real TWQRP PNG and match saved split account payload', async ({ page }) => {
    await runPropertyCase(page, 'APV-38');
});