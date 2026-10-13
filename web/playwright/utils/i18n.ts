import fs from 'fs';
import path from 'path';

export type UiLocale = 'zh_TW' | 'zh_CN' | 'en' | 'es_ES';

const LOCALE_FILES: Record<UiLocale, string> = {
  zh_TW: 'zh_TW.json',
  zh_CN: 'zh_CN.json',
  en: 'en.json',
  es_ES: 'es_ES.json',
};

const I18N_DIR = path.resolve(__dirname, '../../ui/src/assets/i18n');

type Dict = Record<string, string>;

const catalogs: Partial<Record<UiLocale, Dict>> = {};
let preferred: UiLocale = normalizeLocale(process.env.ERS_UI_LANG) || 'zh_TW';

/**
 * 正規化語言代碼
 */
export function normalizeLocale(raw?: string | null): UiLocale | undefined {
  if (!raw) {
    return undefined;
  }
  const v = raw.trim().replace('-', '_');
  if (v === 'zh_TW' || v === 'zh-TW' || v.toLowerCase() === 'zh_tw') {
    return 'zh_TW';
  }
  if (v === 'zh_CN' || v === 'zh-CN' || v.toLowerCase() === 'zh_cn') {
    return 'zh_CN';
  }
  if (v === 'en' || v.toLowerCase() === 'en_us' || v === 'en_US') {
    return 'en';
  }
  if (v === 'es_ES' || v === 'es' || v.toLowerCase() === 'es_mx') {
    return 'es_ES';
  }
  return undefined;
}

/**
 * 設定腳本偏好語系（仍建議 locator 用 tRegex 涵蓋全語系）
 */
export function setPreferredLocale(locale: UiLocale): void {
  preferred = locale;
}

/**
 * 讀取單一語系字典（快取）
 */
export function loadLocale(locale: UiLocale): Dict {
  const existing = catalogs[locale];
  if (existing) {
    return existing;
  }
  const file = path.join(I18N_DIR, LOCALE_FILES[locale]);
  if (!fs.existsSync(file)) {
    catalogs[locale] = {};
    return catalogs[locale]!;
  }
  const raw = JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, '')) as Dict;
  catalogs[locale] = raw;
  return raw;
}

/**
 * 預載常用語系（zh_TW／zh_CN／en）
 */
export function preloadI18n(locales: UiLocale[] = ['zh_TW', 'zh_CN', 'en']): void {
  for (const locale of locales) {
    loadLocale(locale);
  }
}

/**
 * 取偏好語系文案；缺 key 時回傳 key 本身
 */
export function t(key: string, locale: UiLocale = preferred): string {
  const dict = loadLocale(locale);
  const value = dict[key];
  if (value != null && String(value).trim() !== '') {
    return String(value);
  }
  return key;
}

/**
 * 同一 key 在各語系的文案（去重）；UI i18n 混用時用此比對
 */
export function tAll(key: string, locales: UiLocale[] = ['zh_TW', 'zh_CN', 'en', 'es_ES']): string[] {
  const values: string[] = [];
  const seen = new Set<string>();
  for (const locale of locales) {
    const dict = loadLocale(locale);
    const value = dict[key];
    if (value == null) {
      continue;
    }
    const text = String(value).trim();
    if (!text || seen.has(text)) {
      continue;
    }
    seen.add(text);
    values.push(text);
  }
  if (values.length === 0) {
    values.push(key);
  }
  return values;
}

/**
 * 建 RegExp：匹配任一語系文案（自動 escape）
 */
export function tRegex(key: string, flags = 'i'): RegExp {
  const parts = tAll(key).map(escapeRegExp);
  return new RegExp(parts.join('|'), flags);
}

/**
 * 建 RegExp：整段文字等於任一語系文案（避免「社保代扣人」誤中「社保代扣人部門」）
 */
export function tExactRegex(key: string, flags = 'i'): RegExp {
  const parts = tAll(key).map(escapeRegExp);
  return new RegExp(`^\\s*(?:${parts.join('|')})\\s*$`, flags);
}

/**
 * Playwright getByRole name：多語系 exact 名稱陣列的第一個＋regex 備援用 tRegex
 */
export function tRoleName(key: string): RegExp {
  return tRegex(key);
}

function escapeRegExp(value: string): string {
  return value.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

// 模組載入時預讀，避免第一個 step 同步讀檔延遲
preloadI18n();
