import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { loadRnoLedger, nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟已簽核頁, 點查詢 } from '../../../steps/ar/query';
import { resolve } from 'node:path';
import {
    查詢單據簽核流程,
    讀取繳款單狀態,
    以API駁回,
    待簽核點進並同意,
    以Stub設定收款狀態,
    呼叫產生第二階段,
} from '../../../steps/ar/approval';

async function cleanupOrphanedBeforeInvites(page: Page): Promise<void> {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    const seeds = loadRnoLedger().entries
        .filter((entry) => entry.rno === '202610120000324' && entry.source === 'save/submit seed stage1 pending');
    for (const entry of seeds) {
        const flows = await 查詢單據簽核流程(page, entry.rno).catch(() => []);
        const pendingInvite = flows.find((flow) =>
            /^Invite(?:\(Before\)|Before)(?:\[|$)/i.test(String(flow.stepname || '')) &&
            String(flow.status || '').toLowerCase() === 'pending_approval',
        );
        if (!pendingInvite) {
            continue;
        }
        const inviteeEmplid = String(pendingInvite.aassignedemplid || '').split(/[;,]/)[0].trim();
        if (!inviteeEmplid) {
            continue;
        }
        const cleanupRunId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
        await 切換用戶(page, inviteeEmplid, { emplid: inviteeEmplid });
        await 以API駁回(page, entry.rno, inviteeEmplid, `[PW SEED ${cleanupRunId}] orphan invite cleanup`);
        recordRno({
            rno: entry.rno,
            source: 'APV-20 orphan invite cleanup',
            expectedStatus: 'rejected',
            nextStage: nextStageForStatus('rejected'),
            persona: inviteeEmplid,
            company: entry.company,
            checkStatus: 'Unpaid',
            notes: `[PW SEED ${cleanupRunId}] cleaned orphan InviteBefore flow`,
        });
        break;
    }
}

test('[APV-20] @ar @scenario before invite returns to original approval step', async ({ page }) => {
    await cleanupOrphanedBeforeInvites(page);
    const seeded = await seedPendingApproval(page, { company: 'WHQ', paymentType: 'AR03' });
    const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
    try {
        const invitedEmplid = await page
            .evaluate(() => localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '')
            .catch(() => '');
        缺測資則略過(!invitedEmplid, 'DATA_NOT_AVAILABLE：無法讀取 seed 申請人真實工號作為邀簽人');
        expect(invitedEmplid).not.toBe(seeded.assigneeEmplid);

        const beforeFlows = await 查詢單據簽核流程(page, seeded.rno);
        const original = beforeFlows.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
        expect(original).toBeTruthy();
        const approverEmplid = String(original!.aassignedemplid || '').split(/[;,]/)[0].trim();
        expect(await 切換至簽核人若可(page, { rno: seeded.rno })).toBeTruthy();

        const apiBase = getApiBaseUrl().replace(/\/$/, '');
        const inviteResponse = await page.request.post(`${apiBase}/api/ArPaymentApproval/approve`, {
            headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
            data: {
                rno: seeded.rno,
                approveremplid: approverEmplid,
                comment: `[PW APV-20 ${runId}] before invite`,
                inviteEmplid: invitedEmplid,
                inviteMethod: -1,
            },
        });
        const inviteBody = await inviteResponse.json().catch(() => null);
        expect(inviteResponse.ok() && inviteBody?.status === 1, `before invite failed: ${inviteBody?.message}`)
            .toBeTruthy();

        const afterInvite = await 查詢單據簽核流程(page, seeded.rno);
        expect(afterInvite.some((flow) =>
            /^Invite(?:\(Before\)|Before)(?:\[|$)/i.test(String(flow.stepname || '')) &&
            String(flow.status || '').toLowerCase() === 'pending_approval' &&
            String(flow.aassignedemplid || '').includes(invitedEmplid),
        )).toBeTruthy();
        expect(afterInvite.some((flow) =>
            String(flow.stepname || '') === String(original!.stepname || '') &&
            String(flow.status || '').toLowerCase() === 'future_approval',
        )).toBeTruthy();

        await 切換用戶(page, invitedEmplid, { emplid: invitedEmplid });
        await 待簽核點進並同意(page, seeded.rno, `[PW APV-20 ${runId}] invitee agrees`);
        const afterInvitee = await 查詢單據簽核流程(page, seeded.rno);
        const originalAfter = afterInvitee.find((flow) =>
            String(flow.stepname || '') === String(original!.stepname || '') &&
            String(flow.status || '').toLowerCase() === 'pending_approval' &&
            String(flow.aassignedemplid || '').includes(approverEmplid),
        );
        expect(originalAfter, '受邀人同意後原始承辦關應返回 pending').toBeTruthy();
        expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('pending_approval');
    } finally {
        const current = await 查詢單據簽核流程(page, seeded.rno);
        const pending = current.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
        if (pending) {
            const cleanupApprover = String(pending.aassignedemplid || '').split(/[;,]/)[0].trim();
            await 切換用戶(page, cleanupApprover, { emplid: cleanupApprover });
            await 以API駁回(page, seeded.rno, cleanupApprover, `[PW SEED ${runId}] APV-20 cleanup`);
            recordRno({
                rno: seeded.rno,
                source: 'APV-20 before invite cleanup',
                expectedStatus: 'rejected',
                nextStage: nextStageForStatus('rejected'),
                persona: cleanupApprover,
                company: seeded.company,
                checkStatus: 'Unpaid',
                notes: `[PW SEED ${runId}] cleaned after before invite test`,
            });
        }
    }
});

test('[APV-21] @ar @scenario after invite advances to the next approval step', async ({ page }) => {
    const seeded = await seedPendingApproval(page, {
        company: 'WHQ', paymentType: 'AR03', checkStatus: 'Unpaid', requireFinance1: true,
    });
    await 以Stub設定收款狀態(page, seeded.rno, 'Paid');
    await 呼叫產生第二階段(page, seeded.rno);
    const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
    try {
        const invitedEmplid = await page.evaluate(() =>
            localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '',
        );
        expect(invitedEmplid).toBeTruthy();
        expect(invitedEmplid).not.toBe(seeded.assigneeEmplid);
        const before = await 查詢單據簽核流程(page, seeded.rno);
        const original = before.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
        expect(original).toBeTruthy();
        const futureSteps = before.filter((flow) => String(flow.status || '').toLowerCase() === 'future_approval');
        expect(futureSteps.length, 'Paid 單應有第二階段 future 關').toBeGreaterThan(0);
        expect(await 切換至簽核人若可(page, { rno: seeded.rno })).toBeTruthy();
        const response = await page.request.post(`${getApiBaseUrl().replace(/\/$/, '')}/api/ArPaymentApproval/approve`, {
            headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
            data: {
                rno: seeded.rno,
                approveremplid: seeded.assigneeEmplid,
                comment: `[PW APV-21 ${runId}] after invite`,
                inviteEmplid: invitedEmplid,
                inviteMethod: 1,
            },
        });
        const body = await response.json().catch(() => null);
        expect(response.ok() && body?.status === 1, `after invite failed: ${body?.message}`).toBeTruthy();
        const invited = await 查詢單據簽核流程(page, seeded.rno);
        expect(invited.some((flow) =>
            String(flow.stepname || '') === String(original!.stepname || '') &&
            String(flow.status || '').toLowerCase() === 'approved' &&
            flow.approveremplid === seeded.assigneeEmplid,
        ), 'after 邀簽應視同原簽核人同意').toBeTruthy();
        expect(invited.some((flow) =>
            /^Invite\(After\)(?:\[|$)/i.test(String(flow.stepname || '')) &&
            String(flow.status || '').toLowerCase() === 'pending_approval' &&
            flow.aassignedemplid === invitedEmplid,
        ), '受邀關應待簽').toBeTruthy();
        await 切換用戶(page, invitedEmplid, { emplid: invitedEmplid });
        await 待簽核點進並同意(page, seeded.rno, `[PW APV-21 ${runId}] invitee agrees`);
        const after = await 查詢單據簽核流程(page, seeded.rno);
        expect(after.some((flow) =>
            /^Invite\(After\)(?:\[|$)/i.test(String(flow.stepname || '')) &&
            String(flow.status || '').toLowerCase() === 'approved',
        )).toBeTruthy();
        expect(after.some((flow) =>
            String(flow.status || '').toLowerCase() === 'pending_approval' &&
            futureSteps.some((future) => future.stepname === flow.stepname),
        ), '受邀同意後應推進原本 future 的下一關').toBeTruthy();
    } finally {
        const current = await 查詢單據簽核流程(page, seeded.rno);
        const pending = current.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
        if (pending) {
            const cleanupApprover = String(pending.aassignedemplid || '').split(/[;,]/)[0].trim();
            await 切換用戶(page, cleanupApprover, { emplid: cleanupApprover });
            await 以API駁回(page, seeded.rno, cleanupApprover, `[PW SEED ${runId}] APV-21 cleanup`);
            expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('rejected');
            recordRno({
                rno: seeded.rno,
                source: 'APV-21 after invite cleanup',
                expectedStatus: 'rejected',
                nextStage: nextStageForStatus('rejected'),
                persona: cleanupApprover,
                company: seeded.company,
                checkStatus: 'Paid',
                notes: `[PW SEED ${runId}] cleaned after after invite test`,
            });
        }
    }
});

for (const invitation of [{ method: -1, name: 'before' }, { method: 1, name: 'after' }]) {
    test(`[APV-22] @ar @scenario ${invitation.name} invitation appears in inviter approved list`, async ({ page }) => {
        const seeded = await seedPendingApproval(page, { company: 'WHQ', paymentType: 'AR03' });
        const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 14);
        try {
            const invitedEmplid = await page.evaluate(() =>
                localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '',
            );
            expect(invitedEmplid).toBeTruthy();
            expect(invitedEmplid).not.toBe(seeded.assigneeEmplid);
            expect(await 切換至簽核人若可(page, { rno: seeded.rno })).toBeTruthy();
            const response = await page.request.post(
                `${getApiBaseUrl().replace(/\/$/, '')}/api/ArPaymentApproval/approve`, {
                headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
                data: {
                    rno: seeded.rno,
                    approveremplid: seeded.assigneeEmplid,
                    comment: `[PW APV-22 ${runId}] ${invitation.name} invite history`,
                    inviteEmplid: invitedEmplid,
                    inviteMethod: invitation.method,
                },
            },
            );
            const body = await response.json().catch(() => null);
            expect(response.ok() && body?.status === 1, `invite failed: ${body?.message}`).toBeTruthy();
            const flows = await 查詢單據簽核流程(page, seeded.rno);
            expect(flows.some((flow) =>
                flow.status === 'invited' && flow.approveremplid === seeded.assigneeEmplid,
            ), '邀簽歷史應歸屬邀簽人').toBeTruthy();
            await 開啟已簽核頁(page);
            await page.locator('input[formcontrolname="rno"]').first().fill(seeded.rno);
            await 點查詢(page);
            const row = page.locator('nz-table tbody tr').filter({ hasText: seeded.rno }).first();
            await expect(row, '邀簽人已簽核列表應可見該單').toBeVisible();
            await page.screenshot({
                path: resolve(__dirname, '../../../../.copilot/temp/screenshots', `APV-22-${invitation.name}-${runId}.png`),
                fullPage: true,
            });
        } finally {
            const current = await 查詢單據簽核流程(page, seeded.rno);
            const pending = current.find((flow) => String(flow.status || '').toLowerCase() === 'pending_approval');
            if (pending) {
                const cleanupApprover = String(pending.aassignedemplid || '').split(/[;,]/)[0].trim();
                await 切換用戶(page, cleanupApprover, { emplid: cleanupApprover });
                await 以API駁回(page, seeded.rno, cleanupApprover, `[PW SEED ${runId}] APV-22 cleanup`);
                expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('rejected');
                recordRno({
                    rno: seeded.rno,
                    source: 'APV-22 invitation history cleanup',
                    expectedStatus: 'rejected',
                    nextStage: nextStageForStatus('rejected'),
                    persona: cleanupApprover,
                    company: seeded.company,
                    checkStatus: 'Unpaid',
                    notes: `[PW SEED ${runId}] cleaned ${invitation.name} invitation`,
                });
            }
        }
    });
}