/**
 * 入賬明細列（ar_cash_carrydetail；後端 ArCashCarrydetailDto 的 camelCase JSON）
 */
export interface ArCarryDetailRow {
  id: string;
  /** 複製列的來源既有明細 Id（僅 temp_ 列使用） */
  sourceId?: string;
  carryNo?: string;
  cashCarryHeadId?: string;
  seq?: number;
  carryItem?: number;
  item?: number;
  postStatus?: string;
  postKey?: string;
  acctCode?: string;
  specGl?: string;
  actamt1?: number;
  actamt2?: number;
  taxAmt1?: number | null;
  taxAmt2?: number | null;
  txtCode?: string;
  payTerm?: string;
  payTyp?: string;
  basLinDate?: string | null;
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
  docTyp?: string;
  docDate?: string | Date | null;
  postDate?: string | Date | null;
  companySap?: string;
  baseCurr?: string;
  rate?: number | null;
  docNo?: string;
  sapMessage?: string;
  pname?: string;
  lieyi?: string;
  zlhyd?: string;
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
  postDate?: string | Date | null;
  docDate?: string | Date | null;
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
  /** 表頭客戶代碼（42180000 帶入 custercode） */
  customerCode?: string;
}

/**
 * 會計可編輯的白名單欄位（Finance 1）
 */
export type ArCarryEditableKey =
  | 'docDate'
  | 'postDate'
  | 'postKey'
  | 'acctCode'
  | 'actamt1'
  | 'actamt2'
  | 'txtCode'
  | 'taxAmt1'
  | 'taxAmt2'
  | 'costCenter'
  | 'lineText'
  | 'asinmnt'
  | 'profiCenter1'
  | 'custerCode'
  | 'tradingPartner';

/**
 * POST /api/ArCashCarry/update-detail 單筆更新（ArCashCarrydetailEditDto；未帶欄位表示不變更）
 */
export type ArCarryDetailEdit = { id: string } & Partial<
  Record<ArCarryEditableKey, string | number | Date | null>
>;

/**
 * 複製新增（ArCashCarrydetailInsertDto）
 */
export type ArCarryDetailInsert = { sourceId: string } & Partial<
  Record<ArCarryEditableKey, string | number | Date | null>
>;

/**
 * POST /api/ArCashCarry/update-detail 存檔（ArCashCarrydetailSaveDto）
 */
export interface ArCarryDetailSave {
  updates: ArCarryDetailEdit[];
  inserts: ArCarryDetailInsert[];
  deletes: string[];
}

/**
 * 借貸合計（原幣／本幣）
 */
export interface ArCarryTotals {
  debit1: number;
  credit1: number;
  debit2: number;
  credit2: number;
}
