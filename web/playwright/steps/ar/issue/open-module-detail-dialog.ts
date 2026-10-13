/** 原中文檔名：依模組開啟明細視窗 — 依公司與 module metadata 選繳款事項並開啟明細視窗 */
import { Locator, Page, expect, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { 切換用戶 } from '../../common/switch-user';
import { 缺測資則略過 } from '../../common/skip-if-no-data';
import { 開啟開立頁, 填寫開立表頭 } from './index';

type PaymentItemOption = {
    company?: string;
    name?: string;
    module?: string;
    paymentTypeNameZhcn?: string;
    paymentTypeNameZhtw?: string;
    paymentTypeNameEn?: string;
};

/**
 * 依 options API 的 module metadata 選取繳款事項並開啟明細視窗
 */
export async function 開啟指定模組明細視窗(
    page: Page,
    company: string,
    module: string,
    checkStatus = 'Unpaid',
): Promise<Locator> {
    return await test.step(`open ${module} detail for ${company}`, async () => {
        await page.goto('/ers/home');
        await 切換用戶(page, getSwitchUserKeyword());

        const apiBase = getApiBaseUrl().replace(/\/$/, '');
        const response = await page.request.get(`${apiBase}/api/ArPaymentSlip/options`, {
            headers: await apiSessionHeaders(page),
        });
        const body = await response.json().catch(() => null);
        const options = (body?.data?.paymentOptions || []) as PaymentItemOption[];
        const item = options.find((option) => option.company === company && option.module === module);
        缺測資則略過(
            !response.ok() || body?.status !== 1 || !item,
            `DATA_NOT_AVAILABLE：${company} 無啟用的 ${module} 繳款事項`,
        );

        await 開啟開立頁(page);
        await 填寫開立表頭(page, {
            company,
            paymentType: paymentTypeName(item!),
            paymentSubject: item!.name,
            checkStatus,
        });
        await page.getByRole('button', { name: tRegex('button.add') }).first().click();

        const modal = page
            .locator('.ant-modal-wrap')
            .filter({ has: page.locator('.ant-modal-title', { hasText: tRegex('AddNewCashCarryDetail') }) })
            .locator('.ant-modal')
            .first();
        await expect(modal).toBeVisible({ timeout: 15_000 });
        return modal;
    });
}

function paymentTypeName(item: PaymentItemOption): string {
    const language = (process.env.ERS_UI_LANG || 'zh_TW').toLowerCase().replace('-', '_');
    if (language === 'en' || language.startsWith('en_')) {
        return item.paymentTypeNameEn || '';
    }
    if (language === 'zh_cn') {
        return item.paymentTypeNameZhcn || item.paymentTypeNameEn || '';
    }
    return item.paymentTypeNameZhtw || item.paymentTypeNameEn || '';
}