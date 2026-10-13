/** 原中文檔名：簽核關卡判斷 — 簽核關卡判斷：是否含主管關、是否承辦關 */
import { Page, test } from '@playwright/test';
import { 查詢單據簽核流程 } from './read-pending-approvers';

/**
 * 判斷簽核流程是否含主管關（Department Manager）或尚有 future 關
 */
export async function 簽核流程是否含主管關(page: Page, rno: string): Promise<boolean> {
  return await test.step(`flow has manager step ${rno}`, async () => {
    const flows = await 查詢單據簽核流程(page, rno);
    const stepNames = flows.map((f) => String(f.stepname || f.step_name || f.aapproverrole || '').toLowerCase());
    // 新版流程：承辦（Person In Charge）之後接 Department 即為主管關
    const hasHandler = stepNames.some((s) => s.includes('person in charge') || s.includes('承辦'));
    if (hasHandler && stepNames.some((s) => s === 'department' || s.includes('部門'))) {
      return true;
    }
    return flows.some((f) => {
      const step = String(f.stepname || f.step_name || f.aapproverrole || '').toLowerCase();
      const status = String(f.status || '').toLowerCase();
      if (step.includes('department manager') || step.includes('dept manager') || step.includes('主管')) {
        return true;
      }
      return status === 'future_approval' && (step.includes('manager') || step.includes('主管'));
    });
  });
}

/**
 * 目前 pending 關是否仍為 Person In Charge（承辦）
 */
export async function 目前待簽是否承辦關(page: Page, rno: string): Promise<boolean> {
  return await test.step(`current step is handler ${rno}`, async () => {
    const flows = await 查詢單據簽核流程(page, rno);
    const pending = flows.find(
      (f) => String(f.status || '').toLowerCase() === 'pending_approval',
    );
    if (!pending) {
      return false;
    }
    const step = String(pending.stepname || pending.step_name || '').toLowerCase();
    return step.includes('person in charge') || step.includes('承辦');
  });
}
