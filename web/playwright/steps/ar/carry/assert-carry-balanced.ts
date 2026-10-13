/** 中文名稱：斷言入帳借貸平衡 — postkey 50 為貸方、其餘為借方，actamt1／actamt2 各自平衡 */
import { expect, test } from '@playwright/test';
import type { 入帳主檔 } from './query-carry-detail';

const CREDIT_POST_KEY = '50';

/**
 * 斷言入帳明細存在且借貸平衡（decimals：TW 0、CN 2）
 */
export async function 斷言入帳借貸平衡(head: 入帳主檔, decimals: number): Promise<void> {
  await test.step(`assert carry balanced ${head.rno}`, async () => {
    const details = head.carryDetails || [];
    expect(details.length, '入帳明細至少 2 列（借＋貸）').toBeGreaterThanOrEqual(2);

    const sum = (credit: boolean, key: 'actamt1' | 'actamt2'): number =>
      details
        .filter((d) => (String(d.postKey || '') === CREDIT_POST_KEY) === credit)
        .reduce((acc, d) => acc + Number(d[key] || 0), 0);

    const factor = Math.pow(10, decimals);
    const round = (n: number): number => Math.round(n * factor) / factor;
    expect(round(sum(false, 'actamt1')), 'actamt1 借貸應平衡').toBe(round(sum(true, 'actamt1')));
    expect(round(sum(false, 'actamt2')), 'actamt2 借貸應平衡').toBe(round(sum(true, 'actamt2')));
  });
}
