import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { seedPendingApproval, SeededSlip } from '../../../steps/ar/seed';
import {
    以API駁回,
    以Stub設定收款狀態,
    呼叫產生第二階段,
    讀取單據待簽核人,
    讀取繳款單狀態,
} from '../../../steps/ar/approval';

const STAGE2_STEPS = ['Fund', 'Treasury', 'Person In Charge 2nd', 'Finance 1', 'Finance 2'];

type FlowRow = Record<string, unknown> & {
    id?: string;
    Id?: string;
    status?: string;
    step?: number;
    order?: number;
    stepname?: string;
    aassignedemplid?: string;
};

/** Read complete flow rows without dropping identifiers or other API fields */
async function readFullFlows(page: Page, rno: string): Promise<FlowRow[]> {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const response = await page.request.get(
        `${apiBase}/api/ArPaymentApproval/flows?rno=${encodeURIComponent(rno)}`,
        { headers: await apiSessionHeaders(page) },
    );
    expect(response.ok(), `flows HTTP ${response.status()}`).toBeTruthy();
    const body = await response.json();
    expect(body?.status, `flows: ${body?.message || 'unknown'}`).toBe(1);
    expect(Array.isArray(body?.data), 'flows should return an array').toBeTruthy();
    return body.data as FlowRow[];
}

/** Read the stable identity supplied by the flow DTO */
function flowId(flow: FlowRow): string {
    return String(flow.id ?? flow.Id ?? '').trim();
}

/** Require unique persistent identities before comparing full snapshots */
function snapshotFlows(flows: FlowRow[]): FlowRow[] {
    const identities = flows.map(flowId);
    expect(identities.every((identity) => !!identity), 'every flow must expose an ID').toBeTruthy();
    expect(identities).not.toContain('00000000-0000-0000-0000-000000000000');
    expect(new Set(identities).size, 'duplicate flow IDs are not allowed').toBe(flows.length);
    return [...flows].sort((left, right) => flowId(left).localeCompare(flowId(right)));
}

/** Assert Stage1 is preserved and recognized Stage2 rows remain future */
async function assertFutureStage2(page: Page, rno: string, before: FlowRow[], after: FlowRow[]): Promise<void> {
    const pendingStage1 = before.filter((flow) => flow.status === 'pending_approval');
    expect(pendingStage1.length, 'seed must have a pending Stage1').toBeGreaterThan(0);
    expect(before.some((flow) => STAGE2_STEPS.includes(String(flow.stepname)))).toBeFalsy();
    snapshotFlows(before);
    snapshotFlows(after);
    for (const original of before) {
        const preserved = after.find((flow) => flowId(flow) === flowId(original));
        expect(preserved, 'Stage1 identity must be preserved').toBeTruthy();
        expect([
            flowId(preserved!), preserved!.step, preserved!.stepname,
            preserved!.order, preserved!.status, preserved!.aassignedemplid,
        ], 'Stage1 routing must be preserved').toEqual([
            flowId(original), original.step, original.stepname,
            original.order, original.status, original.aassignedemplid,
        ]);
    }
    expect(after.filter((flow) => flow.status === 'pending_approval').map(flowId).sort())
        .toEqual(pendingStage1.map(flowId).sort());
    const stage1Ids = new Set(before.map(flowId));
    const stage2 = after.filter((flow) => !stage1Ids.has(flowId(flow)));
    expect(stage2.length, 'stage2 must add flow rows').toBeGreaterThan(0);
    expect(stage2.some((flow) => flow.stepname === 'Finance 1')).toBeTruthy();
    const lastStage1Order = Math.max(...before.map((flow) => Number(flow.order)));
    expect(Number.isFinite(lastStage1Order), 'Stage1 order must be numeric').toBeTruthy();
    const shapes: string[] = [];
    for (const flow of stage2) {
        expect(STAGE2_STEPS).toContain(flow.stepname);
        expect(flow.status).toBe('future_approval');
        expect(Number.isFinite(flow.step), 'Stage2 step must be numeric').toBeTruthy();
        expect(Number.isFinite(flow.order), 'Stage2 order must be numeric').toBeTruthy();
        expect(Number(flow.order)).toBeGreaterThan(lastStage1Order);
        shapes.push(JSON.stringify([flow.step, flow.order, flow.stepname, flow.aassignedemplid]));
    }
    expect(new Set(shapes).size, 'duplicate Stage2 routing rows are not allowed').toBe(stage2.length);
    expect(await 讀取繳款單狀態(page, rno)).toBe('pending_approval');
}

/** Reject only this seed through its real current pending assignee after UI switching */
async function cleanupSeed(
    page: Page,
    seeded: SeededSlip,
    caseId: string,
    runId: string,
    checkStatus: string,
): Promise<void> {
    await test.step('cleanup seed by current pending assignee rejection', async () => {
        const pending = await 讀取單據待簽核人(page, seeded.rno);
        expect(pending?.emplid, 'cleanup requires a real current pending assignee').toBeTruthy();
        await 切換用戶(page, pending!.emplid, { emplid: pending!.emplid });
        await 以API駁回(page, seeded.rno, pending!.emplid, `[PW ${caseId} ${runId}] stage2 stub cleanup`);
        expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('rejected');
        recordRno({
            rno: seeded.rno,
            source: `${caseId} stage2 generation cleanup`,
            expectedStatus: 'rejected',
            nextStage: nextStageForStatus('rejected'),
            persona: pending!.emplid,
            company: seeded.company,
            checkStatus,
            notes: `[PW ${caseId} ${runId}] DEBUG stub path; own save/submit seed rejected; no statements consumed`,
        });
        const after = await readFullFlows(page, seeded.rno);
        expect(after.some((flow) => ['pending_approval', 'future_approval'].includes(String(flow.status))))
            .toBeFalsy();
    });
}

test('[APV-13] @ar @partial IncorrectAmount generates Stage2 future preserving pending Stage1', async ({ page }) => {
    const runId = new Date().toISOString().replace(/\D/g, '');
    let checkStatus = 'Unpaid';
    const seeded = await seedPendingApproval(page, {
        company: 'WHQ', paymentType: 'AR03', requireFinance1: true, checkStatus: 'Unpaid',
    });
    try {
        recordRno({
            rno: seeded.rno,
            source: 'APV-13 own save/submit seed',
            expectedStatus: 'pending_approval',
            nextStage: nextStageForStatus('pending_approval'),
            persona: seeded.persona,
            company: seeded.company,
            checkStatus,
            notes: `[PW APV-13 ${runId}] DEBUG stub target IncorrectAmount; no statements consumed`,
        });
        const before = await readFullFlows(page, seeded.rno);
        await 以Stub設定收款狀態(page, seeded.rno, 'IncorrectAmount');
        checkStatus = 'IncorrectAmount';
        await 呼叫產生第二階段(page, seeded.rno);
        await test.step('assert IncorrectAmount adds future Stage2 without advancing Stage1', async () => {
            await assertFutureStage2(page, seeded.rno, before, await readFullFlows(page, seeded.rno));
        });
    } finally {
        await cleanupSeed(page, seeded, 'APV-13', runId, checkStatus);
    }
});

test('[APV-15] @ar @partial repeat Stage2 is idempotent for full flow identities and shape', async ({ page }) => {
    const runId = new Date().toISOString().replace(/\D/g, '');
    let checkStatus = 'Unpaid';
    const seeded = await seedPendingApproval(page, {
        company: 'WHQ', paymentType: 'AR03', requireFinance1: true, checkStatus: 'Unpaid',
    });
    try {
        recordRno({
            rno: seeded.rno,
            source: 'APV-15 own save/submit seed',
            expectedStatus: 'pending_approval',
            nextStage: nextStageForStatus('pending_approval'),
            persona: seeded.persona,
            company: seeded.company,
            checkStatus,
            notes: `[PW APV-15 ${runId}] DEBUG stub target Paid; no statements consumed`,
        });
        const stage1 = await readFullFlows(page, seeded.rno);
        await 以Stub設定收款狀態(page, seeded.rno, 'Paid');
        checkStatus = 'Paid';
        await 呼叫產生第二階段(page, seeded.rno);
        const before = await readFullFlows(page, seeded.rno);
        await assertFutureStage2(page, seeded.rno, stage1, before);
        const snapshot = snapshotFlows(before);
        await 呼叫產生第二階段(page, seeded.rno);
        await test.step('assert repeat Stage2 preserves every flow ID and complete row', async () => {
            const after = await readFullFlows(page, seeded.rno);
            expect(after).toHaveLength(before.length);
            expect(snapshotFlows(after)).toEqual(snapshot);
            await assertFutureStage2(page, seeded.rno, stage1, after);
        });
    } finally {
        await cleanupSeed(page, seeded, 'APV-15', runId, checkStatus);
    }
});