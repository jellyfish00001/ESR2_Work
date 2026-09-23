import { Page, test } from '@playwright/test';
import { 查詢單據簽核流程 } from './讀取單據待簽核人';

/**
 * 判斷簽核流程是否含主管關（Department Manager）或尚有 future 關
 */
export async function 簽核流程是否含主管關(page: Page, rno: string): Promise<boolean> {
  return await test.step(`簽核流程是否含主管關 ${rno}`, async () => {
    const flows = await 查詢單據簽核流程(page, rno);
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
  return await test.step(`目前待簽是否承辦關 ${rno}`, async () => {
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
