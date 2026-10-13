import { expect, test } from '@playwright/test';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 查詢單據簽核流程, 待簽核點進並同意 } from '../../../steps/ar/approval';

test('[APV-04] @ar @scenario same-step assignees auto approve together', async ({ page }) => {
    const seeded = await seedPendingApproval(page, {
        company: 'WHQ',
        paymentType: 'AR03',
        requireMultiplePic: true,
    });
    const before = await 查詢單據簽核流程(page, seeded.rno);
    const handler = before.find((flow) => /^Person In Charge$/i.test(String(flow.stepname || '')));
    expect(handler, 'seed should create a Person In Charge flow').toBeTruthy();
    const assignees = String(handler!.aassignedemplid || '')
        .split(/[;,]/)
        .map((emplid) => emplid.trim())
        .filter(Boolean);
    expect(assignees.length, 'handler step should have multiple assignees').toBeGreaterThan(1);

    const switched = await 切換至簽核人若可(page, { rno: seeded.rno });
    expect(switched, 'should switch to the first assigned handler').toBeTruthy();
    const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
    await 待簽核點進並同意(page, seeded.rno, `[PW APV-04 ${runId}] first peer agrees`);

    const after = await 查詢單據簽核流程(page, seeded.rno);
    const afterHandler = after.find((flow) => /^Person In Charge$/i.test(String(flow.stepname || '')));
    expect(String(afterHandler?.status || '').toLowerCase()).toBe('approved');
    expect(after.some((flow) => String(flow.status || '').toLowerCase() === 'pending_approval')).toBeFalsy();
});