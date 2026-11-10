import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword, loadIssueDetailFromEnv } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { selectNzOption } from '../../../utils/nz-form';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 開啟開立頁, 新增一筆明細, 讀取開立事項選項, 選取開立事項, type PaymentOption } from '../../../steps/ar/issue';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';

async function openIssue(page: Page): Promise<void> {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 開啟開立頁(page);
}

async function selectA00(page: Page, company: string): Promise<void> {
    const options = await 讀取開立事項選項(page);
    const item = options.find(
        (option) => option.company === company && String(option.module || '').toUpperCase() === 'A00',
    );
    缺測資則略過(!item, `DATA_NOT_AVAILABLE：${company} 無 A00 繳款事項`);
    await 選取開立事項(page, item as PaymentOption);
}

async function addDetailModal(page: Page) {
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();
    const modal = page.locator('.ant-modal:visible').last();
    await expect(modal).toBeVisible();
    return modal;
}

test('[ISS-45] @ar @issue QR detail requires slip code', async ({ page }) => {
    await openIssue(page);
    await selectA00(page, 'WHQ');

    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const headers = await apiSessionHeaders(page);
    const methodsResponse = await page.request.get(
        `${apiBase}/api/ArPaymentSlip/methods?company=WHQ`,
        { headers },
    );
    const methodsBody = await methodsResponse.json().catch(() => null);
    const qrMethod = (methodsBody?.data || []).find((method: { code?: string }) => method.code === 'QR');
    缺測資則略過(!methodsResponse.ok() || !qrMethod, 'DATA_NOT_AVAILABLE：WHQ 無 QR 繳款方式');
    await selectNzOption(page, tRegex('payment-method'), qrMethod!.name);

    const modal = await addDetailModal(page);
    const slipCode = modal.locator('[formcontrolname="slip_code"]');
    await expect(slipCode).toBeVisible();
    await expect(slipCode.locator('xpath=ancestor::nz-form-item[1]').locator('.ant-form-item-required'))
        .toBeVisible();
    await modal.locator('[formcontrolname="payer_name"]').fill('PW-ISS-45');
    await modal.locator('[formcontrolname="amount"] input').fill('100');

    await modal.locator('.ant-modal-footer button.ant-btn-primary, button.ant-btn-primary').last().click();
    await expect(page.locator('.ant-message-error, .ant-notification-notice-error').first()).toBeVisible();
    await expect(modal).toBeVisible();
    await slipCode.fill('PW-QR-ISS45');
    await modal.locator('.ant-modal-footer button.ant-btn-primary, button.ant-btn-primary').last().click();
    await expect(modal).toBeHidden();
    await expect(page.locator('nz-table tbody tr.ant-table-row').filter({ hasText: 'PW-ISS-45' })).toBeVisible();
});

test('[ISS-65] @ar @issue editing a detail updates the selected row', async ({ page }) => {
    await openIssue(page);
    await selectA00(page, 'WHQ');
    await 新增一筆明細(page, {
        ...loadIssueDetailFromEnv(),
        payerName: 'PW-ISS-65-BEFORE',
    });

    const originalRow = page.locator('nz-table tbody tr.ant-table-row').filter({ hasText: 'PW-ISS-65-BEFORE' });
    await originalRow.getByRole('button', { name: tRegex('edit') }).click();
    const modal = page.locator('.ant-modal:visible').last();
    await expect(modal).toBeVisible();
    await modal.locator('[formcontrolname="payer_name"]').fill('PW-ISS-65-AFTER');
    await modal.locator('.ant-modal-footer button.ant-btn-primary, button.ant-btn-primary').last().click();

    await expect(modal).toBeHidden();
    const updatedRow = page.locator('nz-table tbody tr.ant-table-row').filter({ hasText: 'PW-ISS-65-AFTER' });
    await expect(updatedRow).toBeVisible();
    await expect(page.locator('nz-table tbody tr.ant-table-row').filter({ hasText: 'PW-ISS-65-BEFORE' }))
        .toHaveCount(0);
});

test('[ISS-66] @ar @issue deleting one detail preserves the other row', async ({ page }) => {
    await openIssue(page);
    await selectA00(page, 'WHQ');
    await 新增一筆明細(page, { ...loadIssueDetailFromEnv(), payerName: 'PW-ISS-66-KEEP' });
    await 新增一筆明細(page, { ...loadIssueDetailFromEnv(), payerName: 'PW-ISS-66-DELETE' });

    const rows = page.locator('nz-table tbody tr.ant-table-row').filter({ hasNot: page.locator('[nz-table-measure-row]') });
    await expect(rows).toHaveCount(2);
    const deleteRow = rows.filter({ hasText: 'PW-ISS-66-DELETE' });
    await deleteRow.getByRole('button', { name: tRegex('delete') }).click();

    await expect(rows).toHaveCount(1);
    await expect(rows.first()).toContainText('PW-ISS-66-KEEP');
    await expect(rows.first()).not.toContainText('PW-ISS-66-DELETE');
});