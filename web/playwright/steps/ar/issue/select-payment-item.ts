/** 原中文檔名：選取繳款事項 — 從目前使用者可用選項挑選事項 */
import { expect, Page } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl } from '../../../utils/env';
import { selectNzOption, selectNzOptionByI18nKey } from '../../../utils/nz-form';
import { tRegex } from '../../../utils/i18n';

export type PaymentOption = {
    code: string;
    name: string;
    company: string;
    paymentTypeCode?: string;
    paymentTypeNameZhcn?: string;
    paymentTypeNameZhtw?: string;
    paymentTypeNameEn?: string;
    paymentTypeNameEs?: string;
    module?: string;
    customerCode?: string;
    sop_path_url?: string;
};

/**
 * 讀取開立頁實際提供的事項選項
 */
export async function 讀取開立事項選項(page: Page): Promise<PaymentOption[]> {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const response = await page.request.get(`${apiBase}/api/ArPaymentSlip/options`, {
        headers: await apiSessionHeaders(page),
    });
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `payment options failed: ${body?.message || response.status()}`)
        .toBeTruthy();
    return (body?.data?.paymentOptions || []) as PaymentOption[];
}

/**
 * 依 API 選項在開立頁選取公司、繳款方式、類別與事項
 */
export async function 選取開立事項(page: Page, item: PaymentOption): Promise<void> {
    await selectNzOptionByI18nKey(page, 'company', item.company);
    await selectNzOptionByI18nKey(page, 'payment-method');
    const typeNames = [
        item.paymentTypeNameZhtw,
        item.paymentTypeNameZhcn,
        item.paymentTypeNameEn,
        item.paymentTypeNameEs,
        item.paymentTypeCode,
    ].filter((name): name is string => !!name?.trim());
    const typePattern = new RegExp(typeNames.map(escapeRegExp).join('|'), 'i');
    await selectNzOption(page, tRegex('payment-type'), typePattern);
    await selectNzOptionByI18nKey(page, 'payment-item', item.name);
}

function escapeRegExp(value: string): string {
    return value.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}