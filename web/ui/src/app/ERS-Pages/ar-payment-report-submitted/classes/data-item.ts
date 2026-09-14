/**
 * 繳款已申請列表列
 */
export interface SubmittedListItem {
  company: string;
  rno: string;
  paymentType: string;
  paymentTypeName: string;
  paymentSubject: string;
  category: string;
  status: string;
  statusDisplay: string;
  stepName: string;
  checkStatus: string;
  checkStatusDisplay: string;
  applicantDept: string;
  applicantEmplid: string;
  applicantName: string;
  applyDate: string;
  currency: string;
  totalAmount: number | null;
}
