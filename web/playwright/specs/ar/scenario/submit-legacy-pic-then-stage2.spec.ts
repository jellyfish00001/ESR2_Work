import { test, expect } from '@playwright/test';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import {
  開立送出並切至簽核人,
  待簽核點進並同意,
  查詢單據簽核流程,
  讀取繳款單狀態,
  以Stub設定收款狀態,
  呼叫產生第二階段,
} from '../../../steps/ar/approval';

const LEGACY_PIC_COMPANY = process.env.ERS_AR_LEGACY_PIC_COMPANY || 'WHQ';
const LEGACY_PIC_SUBJECT = process.env.ERS_AR_LEGACY_PIC_SUBJECT || '高雄-識別證/門禁卡';
const STAGE2_STEPS = ['Fund', 'Treasury', 'Person In Charge 2nd', 'Finance 1', 'Finance 2'];

type FlowRow = { status?: string; stepname?: string; order?: number; aassignedemplid?: string };

function statusOf(row?: FlowRow): string {
  return String(row?.status || '').toLowerCase();
}

function sortByOrder(rows: FlowRow[]): FlowRow[] {
  return [...rows].sort((a, b) => Number(a.order || 0) - Number(b.order || 0));
}

/**
 * 劇本：承辦人存「工號 姓名;」舊格式仍可送出；第一階段未完成先產第二階段為 future，承辦同意後推進
 */
test('[APV-08] @ar @scenario submit legacy pic then stage2', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, {
    source: '承辦舊格式送出後產第二階段',
    headerOverrides: { company: LEGACY_PIC_COMPANY, paymentSubject: LEGACY_PIC_SUBJECT },
  });
  expect(ctx.header.paymentSubject).toBe(LEGACY_PIC_SUBJECT);

  await test.step('assert person in charge step parsed to emplids only', async () => {
    const flows = (await 查詢單據簽核流程(page, ctx.rno)) as FlowRow[];
    const pic = flows.find((f) => f.stepname === 'Person In Charge');
    expect(pic, 'Person In Charge 關存在').toBeTruthy();
    expect(statusOf(pic)).toBe('pending_approval');
    expect(String(pic!.aassignedemplid || '')).not.toMatch(/\s/);
    expect(String(pic!.aassignedemplid || '').split(';').length).toBeGreaterThan(1);
  });

  await 以Stub設定收款狀態(page, ctx.rno, 'Paid');
  await 呼叫產生第二階段(page, ctx.rno);

  await test.step('assert stage2 created as future while stage1 pending', async () => {
    const flows = (await 查詢單據簽核流程(page, ctx.rno)) as FlowRow[];
    const stage2 = sortByOrder(flows.filter((f) => STAGE2_STEPS.includes(String(f.stepname))));
    expect(stage2.length).toBeGreaterThan(0);
    expect(stage2.every((f) => statusOf(f) === 'future_approval')).toBeTruthy();
    const pic = flows.find((f) => f.stepname === 'Person In Charge');
    expect(statusOf(pic)).toBe('pending_approval');
    expect(Number(stage2[0].order)).toBeGreaterThan(Number(pic!.order));
  });

  await 待簽核點進並同意(page, ctx.rno);

  await test.step('assert stage2 first step activated after stage1 approve', async () => {
    const flows = (await 查詢單據簽核流程(page, ctx.rno)) as FlowRow[];
    const stage2 = sortByOrder(flows.filter((f) => STAGE2_STEPS.includes(String(f.stepname))));
    expect(statusOf(stage2[0])).toBe('pending_approval');
    expect(stage2.slice(1).every((f) => statusOf(f) === 'future_approval')).toBeTruthy();
    expect(await 讀取繳款單狀態(page, ctx.rno)).toBe('pending_approval');
  });

  recordRno({
    rno: ctx.rno,
    source: '承辦舊格式送出後產第二階段',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona: ctx.assigneeEmplid,
    company: ctx.company,
    checkStatus: 'Paid',
  });
});
