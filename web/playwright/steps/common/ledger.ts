/** 原中文檔名：單號Ledger — 單號 Ledger 認領、釋放、更新狀態 */
import {
  claimRno,
  reconcileRnoAgainstDb,
  releaseRnoClaim,
  markRnoConsumed,
  markRnoStale,
  recordRno,
  nextStageForStatus,
} from '../../utils/rno-ledger';
import type {
  DbSnapshot,
  PickRnoOptions,
  RecordRnoInput,
  RnoLedgerEntry,
} from '../../utils/rno-ledger.types';

/**
 * 從 ledger 認領一筆測資；找不到回 null（呼叫端應視為 DATA_NOT_AVAILABLE）
 */
export function 從Ledger認領單號(options: PickRnoOptions): RnoLedgerEntry | null {
  return claimRno(options);
}

/**
 * 以查庫快照排除被人工中途使用的單；不符則標 stale 並回 false
 */
export function 核對Ledger單號與庫(rno: string, snapshot: DbSnapshot, expectedStatus?: string): boolean {
  return reconcileRnoAgainstDb(rno, snapshot, expectedStatus);
}

/**
 * 劇本成功結束：標記 consumed
 */
export function 標記Ledger單號已用完(
  rno: string,
  patch?: { expectedStatus?: string; nextStage?: RnoLedgerEntry['nextStage']; notes?: string },
): void {
  markRnoConsumed(rno, patch);
}

/**
 * 劇本失敗／取消：釋放認領
 */
export function 釋放Ledger單號認領(rno: string, note?: string): void {
  releaseRnoClaim(rno, note);
}

/**
 * 標記廢棄（stale）：人工改單／勿再當測資；可改開新單
 */
export function 標記Ledger單號廢棄(rno: string, reason: string): void {
  markRnoStale(rno, reason);
}

/**
 * 更新單號預期狀態並重設為 available（取消後→canceled、再開後→temporary 等）
 */
export function 更新Ledger單號狀態(
  rno: string,
  patch: Omit<RecordRnoInput, 'rno' | 'source'> & { source?: string },
): RnoLedgerEntry {
  return recordRno({
    rno,
    source: patch.source || '劇本更新狀態',
    expectedStatus: patch.expectedStatus,
    nextStage: patch.nextStage ?? nextStageForStatus(patch.expectedStatus),
    persona: patch.persona,
    cuser: patch.cuser,
    company: patch.company,
    checkStatus: patch.checkStatus,
    notes: patch.notes,
  });
}
