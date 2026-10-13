import { expect, test } from '@playwright/test';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { getApiBaseUrl } from '../../../utils/env';
import { apiSessionHeaders } from '../../../utils/api-session';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 查詢單據簽核流程, 以API駁回 } from '../../../steps/ar/approval';

test('[APV-23] @ar @scenario invite rejects an unknown employee', async ({ page }) => {
    const seeded = await seedPendingApproval(page, { company: 'WHQ', paymentType: 'AR03' });
    const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
    const invalidEmplid = `PW-NONEXISTENT-${runId}`;
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const before = await 查詢單據簽核流程(page, seeded.rno);
    const handler = before.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
    expect(handler).toBeTruthy();
    const approverEmplid = String(handler!.aassignedemplid || '').split(/[;,]/)[0].trim();

    try {
        const response = await page.request.post(`${apiBase}/api/ArPaymentApproval/approve`, {
            headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
            data: {
                rno: seeded.rno,
                approveremplid: approverEmplid,
                comment: `[PW APV-23 ${runId}] invalid invite target`,
                inviteEmplid: invalidEmplid,
                inviteMethod: -1,
            },
        });
        const body = await response.json().catch(() => null);
        expect(response.ok()).toBeTruthy();
        expect(body?.status).not.toBe(1);
        expect(String(body?.message || '')).toMatch(/InviteEmployeeNotFound|employee.*not found|查無員工/i);

        const after = await 查詢單據簽核流程(page, seeded.rno);
        expect(after.some((flow) => String(flow.stepname || '').includes('Invite'))).toBeFalsy();
        expect(after.some((flow) => String(flow.status || '').toLowerCase() === 'pending_approval')).toBeTruthy();
    } finally {
        await 以API駁回(page, seeded.rno, approverEmplid, `[PW SEED ${runId}] APV-23 cleanup`);
        recordRno({
            rno: seeded.rno,
            source: 'APV-23 invalid invite cleanup',
            expectedStatus: 'rejected',
            nextStage: nextStageForStatus('rejected'),
            persona: approverEmplid,
            company: seeded.company,
            checkStatus: 'Unpaid',
            notes: `[PW SEED ${runId}] cleaned after invalid invite test`,
        });
    }
});