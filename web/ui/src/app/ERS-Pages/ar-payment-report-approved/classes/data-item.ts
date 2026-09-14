/**
 * 繳款已簽核列表列
 */
export interface ApprovedListItem {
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
  applicantDept: string;
  applicantEmplid: string;
  applicantName: string;
  applyDate: string;
  currency: string;
  totalAmount: number | null;
}
