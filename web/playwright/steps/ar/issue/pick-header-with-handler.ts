/** 原中文檔名：挑選含承辦之開立表頭 — 挑選含承辦之開立表頭 */
import { Page } from '@playwright/test';
import { getApiBaseUrl, ArPaymentSlipHeaderInput } from '../../../utils/env';

type PaymentItemRow = {
  Id?: string;
  id?: string;
  company?: string;
  payment_type_code?: string;
  payment_subject?: string;
  person_in_charge?: string;
  payment_method?: string;
  payment_subject_module?: string;
  customer_code?: string;
  cost_center?: string;
  invoice_name?: string;
  finance1_pic?: string;
  finance2_pic?: string;
};

type PaymentTypeRow = {
  payment_type_code?: string;
  payment_type_name_zhtw?: string;
  payment_type_name_zhcn?: string;
  payment_type_name_en?: string;
  payment_type_name?: string;
};

/**
 * 查繳款事項主檔，優先回傳已設 person_in_charge 的一筆（供 Stage1 產生簽核清單）
 * paymentType 回傳畫面可選的顯示名（非 code）
 * 若目標公司無承辦：DEBUG 環境嘗試寫入測資承辦工號後再選
 */
export async function 挑選含承辦之開立表頭(
  page: Page,
  preferred: ArPaymentSlipHeaderInput = {},
): Promise<ArPaymentSlipHeaderInput> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const token = await page
    .evaluate(() => localStorage.getItem('accessToken') || sessionStorage.getItem('accessToken') || '')
    .catch(() => '');
  const headers: Record<string, string> = {
    Accept: 'application/json',
    'Content-Type': 'application/json',
  };
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  let rows = await queryPaymentItems(page, apiBase, headers);
  let withPic = rows.filter((r) => String(r.person_in_charge || '').trim().length > 0);

  // 優先有繳款方式主檔的公司（否則開立頁 payment-method 下拉為空）
  let withMethods: PaymentItemRow[] = [];
  for (const row of withPic) {
    const company = String(row.company || '').trim();
    if (!company) {
      continue;
    }
    if (preferred.company && company !== preferred.company) {
      continue;
    }
    const ok = await companyHasPaymentMethods(page, apiBase, headers, company);
    if (ok) {
      withMethods.push(row);
    }
  }

  if (withMethods.length === 0) {
    const seeded = await ensurePersonInChargeForCompany(
      page,
      apiBase,
      headers,
      preferred.company || 'WHQ',
      rows,
    );
    if (seeded) {
      rows = await queryPaymentItems(page, apiBase, headers);
      withPic = rows.filter((r) => String(r.person_in_charge || '').trim().length > 0);
      withMethods = [];
      for (const row of withPic) {
        const company = String(row.company || '').trim();
        if (preferred.company && company !== preferred.company) {
          continue;
        }
        if (await companyHasPaymentMethods(page, apiBase, headers, company)) {
          withMethods.push(row);
        }
      }
    }
  }

  const pool = withMethods.length > 0 ? withMethods : withPic;
  const matchPreferred = pool.find((r) => {
    if (preferred.company && r.company !== preferred.company) {
      return false;
    }
    if (preferred.paymentType && r.payment_type_code !== preferred.paymentType) {
      return false;
    }
    if (preferred.paymentSubject && r.payment_subject !== preferred.paymentSubject) {
      return false;
    }
    return true;
  });
  const picked = matchPreferred || pool[0];
  if (!picked) {
    throw new Error(
      `DATA_NOT_AVAILABLE：無含承辦之繳款事項（company=${preferred.company || '*'}）`,
    );
  }

  const typeLabel = await resolvePaymentTypeLabel(
    page,
    apiBase,
    headers,
    picked.company || '',
    picked.payment_type_code || '',
  );

  return {
    ...preferred,
    company: preferred.company || picked.company,
    paymentType: preferred.paymentType || typeLabel || picked.payment_type_code,
    paymentSubject: preferred.paymentSubject || picked.payment_subject,
    paymentMethod: preferred.paymentMethod || picked.payment_method,
    checkStatus: preferred.checkStatus || 'Unpaid',
  };
}

async function queryPaymentItems(
  page: Page,
  apiBase: string,
  headers: Record<string, string>,
): Promise<PaymentItemRow[]> {
  const res = await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
    headers,
    data: { pageIndex: 1, pageSize: 200, data: {} },
  });
  if (!res.ok()) {
    throw new Error(`DATA_NOT_AVAILABLE：查繳款事項 HTTP ${res.status()}`);
  }
  const body = await res.json().catch(() => null);
  if (!body || body.status !== 1) {
    throw new Error(`DATA_NOT_AVAILABLE：查繳款事項失敗：${body?.message || 'unknown'}`);
  }
  return Array.isArray(body?.data) ? (body.data as PaymentItemRow[]) : [];
}

async function resolvePaymentTypeLabel(
  page: Page,
  apiBase: string,
  headers: Record<string, string>,
  company: string,
  typeCode: string,
): Promise<string> {
  if (!company || !typeCode) {
    return typeCode;
  }
  const res = await page.request.get(
    `${apiBase}/api/ArSysPaymentItem/types?company=${encodeURIComponent(company)}`,
    { headers },
  );
  if (!res.ok()) {
    return typeCode;
  }
  const body = await res.json().catch(() => null);
  const types = Array.isArray(body?.data) ? (body.data as PaymentTypeRow[]) : [];
  const row = types.find((t) => t.payment_type_code === typeCode);
  if (!row) {
    return typeCode;
  }
  return (
    row.payment_type_name_zhtw ||
    row.payment_type_name_en ||
    row.payment_type_name ||
    row.payment_type_name_zhcn ||
    typeCode
  );
}

/**
 * 公司是否有可用繳款方式（開立下拉必要）
 */
async function companyHasPaymentMethods(
  page: Page,
  apiBase: string,
  headers: Record<string, string>,
  company: string,
): Promise<boolean> {
  const res = await page.request.get(
    `${apiBase}/api/ArPaymentSlip/methods?company=${encodeURIComponent(company)}`,
    { headers },
  );
  if (!res.ok()) {
    return false;
  }
  const body = await res.json().catch(() => null);
  return Array.isArray(body?.data) && body.data.length > 0;
}

/**
 * 測資補洞：目標公司事項無承辦時，寫入 ERS_AR_APPROVER_EMPLID（或預設 10004032）
 */
async function ensurePersonInChargeForCompany(
  page: Page,
  apiBase: string,
  headers: Record<string, string>,
  company: string,
  rows: PaymentItemRow[],
): Promise<boolean> {
  const approver = (
    process.env.ERS_AR_APPROVER_EMPLID ||
    process.env.ERS_SWITCH_EMPLID ||
    '10004032'
  ).trim();
  if (!approver) {
    return false;
  }

  const candidates = rows.filter((r) => String(r.company || '').trim() === company);
  let target = candidates[0];
  if (!target) {
    // 若 query 無該公司列，用 subjects 湊一筆再靠 edit 失敗則放棄
    const subjectsRes = await page.request.get(
      `${apiBase}/api/ArSysPaymentItem/subjects?company=${encodeURIComponent(company)}&paymentTypeCode=AR01`,
      { headers },
    );
    const subjectsBody = await subjectsRes.json().catch(() => null);
    const subject =
      Array.isArray(subjectsBody?.data) && subjectsBody.data.length > 0
        ? String(subjectsBody.data[0])
        : '';
    if (!subject) {
      return false;
    }
    target = {
      company,
      payment_type_code: 'AR01',
      payment_subject: subject,
      person_in_charge: '',
    };
  }

  const itemId = String(target.Id || target.id || '').trim();
  const payload: Record<string, unknown> = {
    ...target,
    Id: itemId || undefined,
    company: target.company,
    payment_type_code: target.payment_type_code,
    payment_subject: target.payment_subject,
    person_in_charge: approver,
  };

  // 無 Id 時先以 query 精確條件再取
  if (!itemId) {
    const res = await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
      headers,
      data: {
        pageIndex: 1,
        pageSize: 20,
        data: {
          company: target.company,
          payment_type_code: target.payment_type_code,
          payment_subject: target.payment_subject,
        },
      },
    });
    const body = await res.json().catch(() => null);
    const found = Array.isArray(body?.data) ? (body.data[0] as PaymentItemRow) : null;
    if (!found) {
      console.warn(`[挑選含承辦] 無法定位事項以寫入承辦 company=${company}`);
      return false;
    }
    Object.assign(payload, found, {
      Id: found.Id || found.id,
      person_in_charge: approver,
    });
  }

  const editRes = await page.request.post(`${apiBase}/api/ArSysPaymentItem/edit`, {
    headers,
    data: payload,
  });
  const editBody = await editRes.json().catch(() => null);
  if (!editRes.ok() || editBody?.status !== 1) {
    console.warn(
      `[挑選含承辦] 寫入承辦失敗：${editBody?.message || editRes.status()}`,
    );
    return false;
  }

  console.log(
    `[挑選含承辦] 已寫入測資承辦 ${approver} → ${payload.company}/${payload.payment_type_code}/${payload.payment_subject}`,
  );
  return true;
}
