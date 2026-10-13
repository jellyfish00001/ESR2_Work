/**
 * Playwright 個人本機：驗證產出單號控管（不進 Git）
 *
 * lifecycle:
 * - available：可供後續劇本優先取用
 * - claimed：已被某劇本認領、進行中
 * - consumed：已跑完目標階段（簽核／查詢等）
 * - stale：庫狀態與預期不符，或疑似被人工中途使用
 * - abandoned：認領逾時未完成
 */

export type RnoLifecycle = 'available' | 'claimed' | 'consumed' | 'stale' | 'abandoned';

/** 單據預期可銜接的下一測階段（便於腳本篩選） */
export type RnoNextStage =
  | 'temp_edit'
  | 'submit'
  | 'cancel'
  | 'reopen'
  | 'approval'
  | 'pending_list'
  | 'allocation'
  | 'detail_nav'
  | 'submitted_report'
  | 'approved_report'
  | 'any';

export interface RnoLedgerEntry {
  rno: string;
  createdAt: string;
  source: string;
  persona?: string;
  cuser?: string;
  company?: string;
  /** 寫入當下預期的 head.status（如 temporary／pending_approval） */
  expectedStatus: string;
  checkStatus?: string;
  /** 建議下一測階段 */
  nextStage: RnoNextStage;
  lifecycle: RnoLifecycle;
  claimedBy?: string;
  claimedAt?: string;
  lastKnownStatus?: string;
  lastVerifiedAt?: string;
  staleReason?: string;
  notes?: string;
}

export interface RnoLedgerFile {
  updatedAt: string;
  entries: RnoLedgerEntry[];
}

export interface RecordRnoInput {
  rno: string;
  source: string;
  expectedStatus: string;
  nextStage: RnoNextStage;
  persona?: string;
  cuser?: string;
  company?: string;
  checkStatus?: string;
  notes?: string;
}

export interface PickRnoOptions {
  rno?: string;
  nextStage?: RnoNextStage;
  expectedStatus?: string;
  company?: string;
  cuser?: string;
  /** 只取這些來源寫入的單號；避免拿到其他劇本保留的測資（如帶對帳單／入帳的單） */
  sources?: string[];
  claimBy?: string;
  /** claimed 超過此毫秒未更新則視為 abandoned（預設 4h） */
  claimTtlMs?: number;
}

export interface DbSnapshot {
  status?: string | null;
  checkStatus?: string | null;
  isDeleted?: boolean | null;
  cuser?: string | null;
}
