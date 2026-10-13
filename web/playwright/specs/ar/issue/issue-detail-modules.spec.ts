import { expect, Page, test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { tExactRegex, tRegex } from '../../../utils/i18n';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟開立頁, 讀取開立事項選項, 選取開立事項 } from '../../../steps/ar/issue';

/** Label i18n keys of every module-specific detail field (ui table-column.ts titles) */
const MODULE_FIELD_TITLES = [
    'advance-agent', 'advance-item', 'advance-rno', 'social-agent', 'social-agent-dept', 'ar-vendor-name',
    'claim-person', 'claim-person-dept', 'training-dept', 'material-no', 'scrap-rno', 'gov-unit', 'subsidy-item',
    'order-no', 'product-name',
];

async function openModuleDetail(page: Page, module: string): Promise<void> {
    test.setTimeout(180_000);
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 開啟開立頁(page);

    const options = await 讀取開立事項選項(page);
    const item = options.find((option) => String(option.module || '').trim().toUpperCase() === module);
    缺測資則略過(!item, `DATA_NOT_AVAILABLE：目前可用公司無 ${module} 事項`);
    await 選取開立事項(page, item!);
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();

    const modal = page.locator('.ant-modal:visible').last();
    await expect(modal).toBeVisible();
}

/** Detail modal form item whose label equals the translated title */
function moduleFormItem(page: Page, titleKey: string) {
    return page.locator('.ant-modal:visible').last().locator('nz-form-item')
        .filter({ has: page.locator('nz-form-label', { hasText: tExactRegex(titleKey) }) });
}

/** Module fields bind [formControlName], which renders no formcontrolname attribute, so match by label */
async function assertModuleFields(page: Page, titleKeys: string[]): Promise<void> {
    for (const titleKey of titleKeys) {
        const formItem = moduleFormItem(page, titleKey);
        await expect(formItem.locator('input'), `${titleKey} should be visible`).toBeVisible();
        await expect(formItem.locator('.ant-form-item-required'), `${titleKey} should be required`).toBeVisible();
    }
}

test('[ISS-20] @ar @issue A01 fields are visible and required', async ({ page }) => {
    await openModuleDetail(page, 'A01');
    await assertModuleFields(page, ['advance-agent', 'advance-item', 'advance-rno']);
});

test('[ISS-21] @ar @issue A02 fields are visible and required', async ({ page }) => {
    await openModuleDetail(page, 'A02');
    await assertModuleFields(page, ['social-agent', 'social-agent-dept']);
});

test('[ISS-22] @ar @issue A03 vendor field is visible and required', async ({ page }) => {
    await openModuleDetail(page, 'A03');
    await assertModuleFields(page, ['ar-vendor-name']);
});

test('[ISS-23] @ar @issue A04 fields are visible and required', async ({ page }) => {
    await openModuleDetail(page, 'A04');
    await assertModuleFields(page, ['claim-person', 'claim-person-dept']);
});

test('[ISS-24] @ar @issue A05 field is visible and required', async ({ page }) => {
    await openModuleDetail(page, 'A05');
    await assertModuleFields(page, ['training-dept']);
});

test('[ISS-25] @ar @issue A06 fields are visible and required', async ({ page }) => {
    await openModuleDetail(page, 'A06');
    await assertModuleFields(page, ['material-no', 'scrap-rno']);
});

test('[ISS-26] @ar @issue A07 fields are visible and required', async ({ page }) => {
    await openModuleDetail(page, 'A07');
    await assertModuleFields(page, ['gov-unit', 'subsidy-item']);
});

test('[ISS-27] @ar @issue A08 fields are visible and required', async ({ page }) => {
    await openModuleDetail(page, 'A08');
    await assertModuleFields(page, ['order-no', 'product-name']);
});

test('[ISS-29] @ar @issue A00 has no module-specific fields', async ({ page }) => {
    await openModuleDetail(page, 'A00');
    for (const titleKey of MODULE_FIELD_TITLES) {
        await expect(moduleFormItem(page, titleKey), `${titleKey} should not render for A00`).toHaveCount(0);
    }
    await page.keyboard.press('Escape');
});
