import { expect, test } from '@playwright/test';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 查詢單據簽核流程, 讀取單據待簽核人, 讀取繳款單狀態, 待簽核點進並同意 } from '../../../steps/ar/approval';

test('[APV-01] @ar @scenario TW Unpaid first stage approval remains idle', async ({ page }) => {
    const seeded = await seedPendingApproval(page, { company: 'WHQ', paymentType: 'AR03' });
    const before = await 查詢單據簽核流程(page, seeded.rno);
    expect(before).toHaveLength(1);
    expect(before[0].stepname).toMatch(/^Person In Charge$/i);
    expect(String(before[0].status || '').toLowerCase()).toBe('pending_approval');

    const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
    const switched = await 切換至簽核人若可(page, { rno: seeded.rno });
    expect(switched, '應能切換至 flows 指派的承辦人').toBeTruthy();
    await 待簽核點進並同意(page, seeded.rno, `[PW APV-01 ${runId}] Unpaid stage1 idle`);

    const status = await 讀取繳款單狀態(page, seeded.rno);
    expect(status).toBe('pending_approval');
    const after = await 查詢單據簽核流程(page, seeded.rno);
    expect(after.filter((flow) => String(flow.status || '').toLowerCase() === 'approved')).toHaveLength(1);
    expect(after.filter((flow) => String(flow.status || '').toLowerCase() === 'pending_approval')).toHaveLength(0);
    expect(await 讀取單據待簽核人(page, seeded.rno)).toBeNull();

    recordRno({
        rno: seeded.rno,
        source: 'APV-01 TW Unpaid stage1 idle',
        expectedStatus: status,
        nextStage: nextStageForStatus(status),
        persona: seeded.assigneeEmplid,
        company: seeded.company,
        checkStatus: 'Unpaid',
        notes: `ST-S1-DONE-UNPAID [PW APV-01 ${runId}]`,
    });
});