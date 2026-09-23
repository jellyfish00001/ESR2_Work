import { NzUploadFile } from 'ng-zorro-antd/upload';
export interface SalaryInfo {
  seq?: number;
  companyCategory: string;
  companyCode: string;
  expenseAttribDept: string;
  costdeptid?: string;
  sceneCode: string;
  scenarioTypeName: string;
  expcode?: string;
  acctcode?: string;
  acctname?: string;
  vendorCode?: string;
  vendorName?: string;
  feeDate: string;
  salaryMonth: string;
  bank: string;
  requestPayment: string;
  requestPaymentName: string;
  curr: string;
  appliedAmount: number;
  toLocalAmt: number;
  exchangeRate: number;
  digest: string;
  remarks: string;
  id: number;
  disabled: boolean;
  rdate?: string;
  requiresattachment: boolean;
}
// 新增：公司別清單
/** 選擇模板彈窗清單列（對應 API CashXTemplateList） */
export interface CashXTemplateListItem {
  templateName: string;
  rno: string;
  senarioName: string;
  company: string;
}

export interface CompanySummary {
  companyCategory: string;
  expenseAttribDept: string;
  rdate: string; // 新增需款日期欄位
  totalAmount: number;
  attachments: { name: string; url?: string }[];
  uploadList: NzUploadFile[];
  requiresAttachment?: boolean; // 是否需要上傳附件
}
