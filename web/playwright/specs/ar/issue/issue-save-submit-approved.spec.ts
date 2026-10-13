import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv, loadIssueHeaderFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { tRegex } from '../../../utils/i18n';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { seedPendingApproval } from '../../../steps/ar/seed';
import {
    開啟開立頁,
    填寫開立表頭,
    挑選含承辦之開立表頭,
    新增一筆明細,
    暫存開立,
} from '../../../steps/ar/issue';

async function readSlip(page: Page, rno: string) {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
        data: { rno },
    });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `read slip failed: ${body?.message || response.status()}`)
        .toBeTruthy();
    return body.data;
}

test('[ISS-74] @ar @issue duplicate stage1 on pending slip returns FlowOngoing', async ({ page }) => {
    const seeded = await seedPendingApproval(page);
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const slip = await readSlip(page, seeded.rno);
    const response = await page.request.post(`${apiBase}/api/ArPaymentApproval/stage1`, {
        headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
        data: slip.head,
    });
    const body = await response.json().catch(() => null);

    expect(response.ok()).toBeTruthy();
    expect(body?.status).not.toBe(1);
    expect(String(body?.message || '')).toMatch(/FlowOngoing|already in progress|簽核中|進行中/i);
    expect((await readSlip(page, seeded.rno)).head.status).toBe('pending_approval');
});

test('[ISS-76] @ar @issue saving a pending slip returns NotEditable', async ({ page }) => {
    const seeded = await seedPendingApproval(page);
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const slip = await readSlip(page, seeded.rno);
    const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/save`, {
        headers: await apiSessionHeaders(page),
        multipart: {
            head: JSON.stringify(slip.head),
            details: JSON.stringify(slip.details),
            files: JSON.stringify(slip.files || []),
        },
    });
    const body = await response.json().catch(() => null);

    expect(response.ok()).toBeTruthy();
    expect(body?.status).not.toBe(1);
    expect(String(body?.message || '')).toMatch(/NotEditable|不可編輯|不能編輯|not editable/i);
    expect((await readSlip(page, seeded.rno)).head.status).toBe('pending_approval');
});

test('[ISS-83] @ar @issue draft attachment is stored with the generated rno', async ({ page }) => {
    const persona = getSwitchUserKeyword();
    await page.goto('/ers/home');
    await 切換用戶(page, persona);
    const header = await 挑選含承辦之開立表頭(page, {
        ...loadIssueHeaderFromEnv(),
        checkStatus: 'Unpaid',
    });
    await 開啟開立頁(page);
    await 填寫開立表頭(page, header);
    await 新增一筆明細(page, loadIssueDetailFromEnv());

    const filename = `PW-ISS-83-${Date.now()}.txt`;
    await page.locator('app-upload input[type="file"]').first().setInputFiles({
        name: filename,
        mimeType: 'text/plain',
        buffer: Buffer.from('Playwright attachment association check', 'utf8'),
    });
    await expect(page.locator('.ant-upload-list-item-name').filter({ hasText: filename })).toBeVisible();

    const rno = await 暫存開立(page);
    expect(rno).toBeTruthy();
    const slip = await readSlip(page, rno!);
    const attachment = (slip.files || []).find((file: { filename?: string }) => file.filename === filename);
    expect(attachment, 'saved attachment should match the draft').toBeTruthy();
    expect(attachment.rno).toBe(rno);
    expect(attachment.path).toBeTruthy();
    recordRno({
        rno: rno!,
        source: 'ISS-83 draft attachment upload',
        expectedStatus: 'temporary',
        nextStage: nextStageForStatus('temporary'),
        persona,
        company: header.company || '',
        checkStatus: 'Unpaid',
        notes: `[PW ISS-83 ${new Date().toISOString().replace(/\D/g, '').slice(0, 12)}] attachment association`,
    });
});