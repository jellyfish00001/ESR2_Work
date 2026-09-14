export interface SalaryInfo {
  seq?: number;
  company: string;
  sceneCode: string;
  scenarioTypeName: string;
  expenseAttribDept: string;
  costdeptid?: string;
  feeDate: string;
  salaryMonth: string;
  bank: string;
  requestPayment: string;
  requestPaymentName: string;
  curr: string;
  appliedAmount: number;
  actualAmount: any;
  digest: string;
  id: number;
  disabled: boolean;
  exchangeRate?: number;
  originalAppliedAmount?: number; // 原始申請金額
  vendorName: string;
}
