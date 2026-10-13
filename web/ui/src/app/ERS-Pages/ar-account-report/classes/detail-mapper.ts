import { format } from 'date-fns';
import { AccountReportDetailItem } from './data-item';

/**
 * 表單狀態值對應 i18n key（與繳款報表 stateList 一致）
 */
export const FORM_STATUS_I18N_KEYS: Record<string, string> = {
  temporary: 'save-state',
  pending_approval: 'signing',
  approved: 'approved',
  rejected: 'reject',
  canceled: 'cancel',
  posted: 'posted',
  confirmed_posted_approved: 'confirmed_posted_approved',
  confirmed_posted_rejected: 'confirmed_posted_rejected',
  closed: 'closed'
};

/**
 * 日期轉 yyyy-MM-dd，空值或無效日期回空字串
 */
export function formatDetailDate(value: any): string {
  if (value == null || value === '') {
    return '';
  }
  const date = new Date(value);
  if (isNaN(date.getTime())) {
    return '';
  }
  return format(date, 'yyyy-MM-dd');
}

/**
 * 空值轉空字串，其餘轉字串
 */
function toText(value: any): string {
  if (value == null) {
    return '';
  }
  return String(value);
}

/**
 * 後端明細 DTO（API 序列化為 camelCase）轉畫面明細列
 */
export function toDetailItem(dto: any): AccountReportDetailItem {
  const d = dto ?? {};
  return {
    carryNo: toText(d.carryNo),
    seq: d.seq ?? null,
    item: d.item ?? null,
    rno: toText(d.rno),
    docNo: toText(d.docNo),
    docDate: formatDetailDate(d.docDate),
    postDate: formatDetailDate(d.postDate),
    companySap: toText(d.companySap),
    baseCurr: toText(d.baseCurr),
    rate: toText(d.rate),
    ref: toText(d.ref),
    docHead: toText(d.docHead),
    docTyp: toText(d.docTyp),
    postKey: toText(d.postKey),
    acctCode: toText(d.acctCode),
    specGl: toText(d.specGl),
    actamt2: toText(d.actamt2),
    actamt1: toText(d.actamt1),
    payTerm: toText(d.payTerm),
    payTyp: toText(d.payTyp),
    basLinDate: formatDetailDate(d.basLinDate),
    txtCode: toText(d.txtCode),
    taxAmt2: toText(d.taxAmt2),
    taxAmt1: toText(d.taxAmt1),
    wTaxTyp: toText(d.wTaxTyp),
    wTaxCode: toText(d.wTaxCode),
    wTaxAmt2: toText(d.wTaxAmt2),
    wTaxAmt1: toText(d.wTaxAmt1),
    costCenter: toText(d.costCenter),
    orderNo: toText(d.orderNo),
    lineText: toText(d.lineText),
    asinmnt: toText(d.asinmnt),
    profiCenter1: toText(d.profiCenter1),
    profiCenter2: toText(d.profiCenter2),
    custerCode: toText(d.custerCode),
    plant: toText(d.plant),
    busiTyp: toText(d.busiTyp),
    eCuster: toText(d.eCuster),
    sapMessage: toText(d.sapMessage),
    carryItem: d.carryItem ?? null,
    pstItem: d.pstItem ?? null,
    ref1: toText(d.ref1),
    ref2: toText(d.ref2),
    ref3: toText(d.ref3),
    mtrlDiv: toText(d.mtrlDiv),
    salsDiv: toText(d.salsDiv),
    tradingPartner: toText(d.tradingPartner),
    formCode: toText(d.formCode),
    stat: toText(d.stat),
    excelLine: toText(d.excelLine),
    acctant: toText(d.acctant),
    company: toText(d.company)
  };
}

/**
 * 表單狀態轉多語系標籤；未知狀態回原值
 */
export function toFormStatusLabel(status: string, translate: (key: string) => string): string {
  if (!status) {
    return '';
  }
  const key = FORM_STATUS_I18N_KEYS[status];
  if (!key) {
    return status;
  }
  return translate(key);
}
