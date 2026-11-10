/** 原中文檔名：斷言信件連結 — 檢查 maillog HTML 的 href 是否為 AR deep link */
import { expect } from '@playwright/test';

export type MailLinkIssue =
  | 'bare_ers_root_likely_home'
  | 'pending_list_without_rno'
  | 'ap_report_page_not_ar'
  | 'missing_ar_slip_deeplink';

/**
 * 抽出 HTML 內所有 http(s) 連結
 */
export function extractHrefs(html: string): string[] {
  const s = String(html || '');
  const hrefs: string[] = [];
  const re = /href\s*=\s*["']([^"']+)["']/gi;
  let m: RegExpExecArray | null;
  while ((m = re.exec(s))) {
    hrefs.push(m[1]);
  }
  const bare = s.match(/https?:\/\/[^\s"'<>]+/gi) || [];
  for (const u of bare) {
    if (!hrefs.includes(u)) {
      hrefs.push(u);
    }
  }
  return hrefs;
}

/**
 * 分類單一 href 的已知缺陷
 */
export function classifyMailHref(href: string): MailLinkIssue[] {
  const h = String(href || '');
  const issues: MailLinkIssue[] = [];
  const pathOnly = h.replace(/[?#].*$/, '');
  if (/\/ers\/?$/i.test(pathOnly)) {
    issues.push('bare_ers_root_likely_home');
  }
  if (/report-applied-form-query/i.test(h)) {
    issues.push('ap_report_page_not_ar');
  }
  if (/ar-payment-report-pending-approval/i.test(h) && !/[?&]data=/i.test(h)) {
    issues.push('pending_list_without_rno');
  }
  return issues;
}

/**
 * 斷言內容含可開單 deep link（ar-payment-slip?data=… 且含 rno）
 */
export function assertArSlipDeepLink(html: string, rno: string, label: string): void {
  const hrefs = extractHrefs(html);
  const issues = [...new Set(hrefs.flatMap(classifyMailHref))];
  expect(issues, `${label} should not have known bad link classes: ${issues.join(',')}`).toEqual([]);
  const decoded = hrefs.map((h) => {
    try {
      return decodeURIComponent(h);
    } catch {
      return h;
    }
  });
  const hit = decoded.some(
    (h) => /ar-payment-slip/i.test(h) && /data=/i.test(h) && h.includes(rno),
  );
  expect(hit, `${label} should include ar-payment-slip?data=… with rno ${rno}; hrefs=${hrefs.join(' | ')}`).toBeTruthy();
}

/**
 * 斷言禁止裸 /ers/ 與 AP Report 頁
 */
export function assertNoHomeOrApReportLink(html: string, label: string): void {
  const hrefs = extractHrefs(html);
  const issues = [...new Set(hrefs.flatMap(classifyMailHref))];
  expect(
    issues.includes('bare_ers_root_likely_home'),
    `${label} must not use bare SignFormPage /ers/: ${hrefs.join(' | ')}`,
  ).toBeFalsy();
  expect(
    issues.includes('ap_report_page_not_ar'),
    `${label} must not use AP report-applied-form-query: ${hrefs.join(' | ')}`,
  ).toBeFalsy();
}
