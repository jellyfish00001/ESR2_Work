/**
 * 入賬明細列（ar_cash_carrydetail；後端 ArCashCarrydetailDto 的 camelCase JSON）
 */
export interface ArCarryDetailRow {
  id: string;
  carryNo?: string;
  cashCarryHeadId?: string;
  item?: number;
  postKey?: string;
  acctCode?: string;
  specGl?: string;
  actamt1?: number;
  actamt2?: number;
  taxAmt1?: number | null;
  taxAmt2?: number | null;
  txtCode?: string;
  payTyp?: string;
  costCenter?: string;
  orderNo?: string;
  profiCenter1?: string;
  lineText?: string;
  asinmnt?: string;
  custerCode?: string;
  tradingPartner?: string;
  ref?: string;
  ref1?: string;
  ref2?: string;
  ref3?: string;
  docNo?: string;
  sapMessage?: string;
  [key: string]: any;
}

/**
 * 入賬主檔（ar_cash_carryhead；後端 ArCashCarryheadDto 的 camelCase JSON）
 */
export interface ArCarryHeadRow {
  id: string;
  carryNo?: string;
  seq?: number;
  doctyp?: string;
  postStatus?: string;
  docNo?: string;
  companySap?: string;
  baseCurr?: string;
  rate?: number | null;
  postDate?: string | null;
  docDate?: string | null;
  reference?: string;
  acctant?: string;
  carryDetails: ArCarryDetailRow[];
}

/**
 * GET /api/ArCashCarry/detail 回應（ArCashCarryViewDto）
 */
export interface ArCarryView {
  heads: ArCarryHeadRow[];
  canView: boolean;
  canEdit: boolean;
  canRegenerate: boolean;
}

/**
 * 會計可編輯的白名單欄位
 */
export type ArCarryEditableKey =
  | 'custerCode'
  | 'tradingPartner'
  | 'lineText'
  | 'asinmnt'
  | 'costCenter'
  | 'orderNo'
  | 'profiCenter1';

/**
 * POST /api/ArCashCarry/update-detail 單筆（ArCashCarrydetailEditDto；未帶欄位表示不變更）
 */
export type ArCarryDetailEdit = { id: string } & Partial<Record<ArCarryEditableKey, string>>;

/**
 * 借貸合計（原幣／本幣）
 */
export interface ArCarryTotals {
  debit1: number;
  credit1: number;
  debit2: number;
  credit2: number;
}
