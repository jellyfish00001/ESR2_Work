import { test, expect } from '@playwright/test';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import {
  開立送出並切至簽核人,
  待簽核點進並同意,
  斷言同意後關卡與虛擬帳號,
  查詢單據簽核流程,
  讀取繳款單狀態,
} from '../../../steps/ar/approval';

/**
 * 劇本：開立送出後由待簽人同意（關卡推進＋TW／主管關 VA 邏輯）
 */
test('[APV-07] @ar @scenario submit then approve', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, { source: '開立送出後同意' });

  const beforeFlows = await 查詢單據簽核流程(page, ctx.rno);
  const beforePending = beforeFlows.filter(
    (f) => String(f.status || '').toLowerCase() === 'pending_approval',
  ).length;

  await 待簽核點進並同意(page, ctx.rno);

  await test.step('assert pending step advanced after approve', async () => {
    const afterFlows = await 查詢單據簽核流程(page, ctx.rno);
    const afterPending = afterFlows.filter(
      (f) => String(f.status || '').toLowerCase() === 'pending_approval',
    ).length;
    const hadFuture = beforeFlows.some(
      (f) => String(f.status || '').toLowerCase() === 'future_approval',
    );
    if (beforePending === 1 && !hadFuture) {
      expect(afterPending).toBe(0);
    } else {
      expect(afterPending).toBeLessThanOrEqual(Math.max(beforePending, 1));
    }
  });

  const result = await 斷言同意後關卡與虛擬帳號(page, ctx.rno, {
    companyHint: ctx.company,
    source: '開立送出後同意',
    persona: ctx.assigneeEmplid,
  });

  await test.step('write back ledger status', async () => {
    const status = result.status || (await 讀取繳款單狀態(page, ctx.rno));
    recordRno({
      rno: ctx.rno,
      source: '開立送出後同意',
      expectedStatus: status,
      nextStage: nextStageForStatus(status),
      persona: ctx.assigneeEmplid,
      company: ctx.company,
      checkStatus: 'Unpaid',
    });
  });
});
