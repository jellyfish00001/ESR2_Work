/**
 * 繳款待簽核列表列
 */
export interface PendingListItem {
  company: string;
  rno: string;
  formType: string;
  paymentType: string;
  paymentTypeName: string;
  paymentSubject: string;
  currency: string;
  amount: number | null;
  applicantEmplid: string;
  applicantName: string;
  applicantDept: string;
  applyDate: string;
  stepName: string;
  pendingDays: number;
  canAllocate: boolean;
}
