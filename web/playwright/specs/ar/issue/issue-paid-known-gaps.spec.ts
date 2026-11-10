import { test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';
import { selectInModalNzOption } from '../../../utils/nz-form';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟指定模組明細視窗 } from '../../../steps/ar/issue/open-module-detail-dialog';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';

const PAID_STATEMENT_REQUIRED = /paid document|已繳款單據|已缴款单据|documento pagado|chứng từ đã thanh toán/i;

test(
    '[ISS-56] Paid detail requires statement selection',
    { tag: ['@ar', '@issue'] },
    async ({ page }) => {
        const modal = await 開啟指定模組明細視窗(page, 'WHQ', 'A00', 'Paid');
        await assertPaidDocumentsButton(modal);
        await modal.locator('[formcontrolname="payer_name"]').fill('Playwright KG ISS-56');
        await selectInModalNzOption(page, modal, tRegex('currency'));
        const amount = modal.locator('[formcontrolname="amount"] input');
        if (!(await amount.isDisabled())) {
            await amount.fill('100');
        }

        await modal.locator('.ant-modal-footer button.ant-btn-primary').last().click();
        await expect(page.locator('.ant-message-error, .ant-notification-notice-error').first()).toBeVisible({
            timeout: 10_000,
        });
        await expect(modal).toBeVisible();
    },
);

test(
    '[ISS-67] Paid submit without statement is rejected by backend',
    { tag: ['@ar', '@issue'] },
    async ({ page }) => {
        await page.goto('/ers/home');
        await 切換用戶(page, getSwitchUserKeyword());
        const detail = loadIssueDetailFromEnv();
        const head = {
            formcode: 'AR_1',
            company: 'WHQ',
            category: 'Employee',
            customer_code: '',
            donate_invoice: 'N',
            print_invoice: 'N',
            total_amount: detail.amount,
            check_status: 'Paid',
        };
        const details = [
            {
                line_no: '1',
                item_desc: 'Playwright ISS-67',
                amount: detail.amount,
                payer_name: 'PW-ISS-67',
                issue_receipt: 'N',
                check_status: 'Paid',
                currency: detail.currency || 'NTD',
                description: 'Playwright ISS-67',
            },
        ];
        const apiBase = getApiBaseUrl().replace(/\/$/, '');
        const response = await page.request.post(`${apiBase}/api/ArPaymentSlip/submit`, {
            headers: await apiSessionHeaders(page),
            multipart: {
                head: JSON.stringify(head),
                details: JSON.stringify(details),
                files: JSON.stringify([]),
            },
        });
        const body = await response.json().catch(() => null);
        if (body?.status === 1 && body?.message) {
            recordRno({
                rno: String(body.message),
                source: 'ISS-67 Paid 無對帳單送出',
                expectedStatus: 'pending_approval',
                nextStage: nextStageForStatus('pending_approval'),
                persona: getSwitchUserKeyword(),
                company: 'WHQ',
                checkStatus: 'Paid',
                notes: 'KG-06 regression: backend accepted Paid submit without stmt_id',
            });
        }
        expect(body?.status, 'Paid submit without stmt_id must not succeed').not.toBe(1);
        expect(String(body?.message || '')).toMatch(PAID_STATEMENT_REQUIRED);
    },
);

async function assertPaidDocumentsButton(modal: Awaited<ReturnType<typeof 開啟指定模組明細視窗>>): Promise<void> {
    const paidDocumentsButton = modal.getByRole('button', { name: tRegex('select-paid-documents') });
    缺測資則略過(
        !(await paidDocumentsButton.isVisible().catch(() => false)),
        'DATA_NOT_AVAILABLE：Paid 明細未顯示已繳款單據選取按鈕',
    );
}