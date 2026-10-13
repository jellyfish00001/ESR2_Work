/** 原中文檔名：缺測資則略過 — 缺測資則略過（DATA_NOT_AVAILABLE → test.skip） */
import { test } from '@playwright/test';
import type { RnoLedgerEntry } from '../../utils/rno-ledger.types';

/**
 * 無可用單號時略過案例（DATA_NOT_AVAILABLE；非功能 FAIL）
 */
export function 若無單號則略過(
  entry: RnoLedgerEntry | null | undefined,
  reason = 'DATA_NOT_AVAILABLE：ledger 無符合條件的單號；請先跑開立暫存／送出或補測資',
): asserts entry is RnoLedgerEntry {
  if (!entry) {
    test.skip(true, reason);
  }
}

/**
 * 通用缺測資略過（選單無權限、無可分攤事項、列表無列等）
 */
export function 缺測資則略過(condition: boolean, reason: string): void {
  if (condition) {
    test.skip(true, reason.startsWith('DATA_NOT_AVAILABLE') ? reason : `DATA_NOT_AVAILABLE：${reason}`);
  }
}
