import { NzUploadFile } from 'ng-zorro-antd/upload';

export type PaymentSlipStatus = 'temporary' | 'pending_approval' | 'approved' | 'rejected' | 'returned' | 'canceled';

export interface ArPaymentHeadDto {
  Id?: string;
  rno?: string;
  formcode?: string;
  company?: string;
  payment_method?: string;
  payment_type?: string;
  /** 繳款事項（最大 100 字元） */
  payment_subject?: string;
  category?: string;
  customer_code?: string;
  applicant_dept?: string;
  applicant_name?: string;
  mobile_barcode?: string;
  donate_invoice?: string;
  print_invoice?: string;
  charity_id?: string;
  total_amount?: number;
  status?: PaymentSlipStatus | string;
  check_status?: string;
  cdate?: string;
  cuser?: string;
  mdate?: string;
  muser?: string;
}

export interface ArPaymentDetailDto {
  Id?: string;
  rno?: string;
  line_no?: string;
  item_desc?: string;
  payee_dept?: string;
  stmt_id?: string;
  amount?: number;
  exchange_rate?: number;
  amount_lc?: number;
  amount_before_tax_lc?: number;
  tax_amount?: number;
  payer_name?: string;
  advance_agent?: string;
  advance_item?: string;
  advance_rno?: string;
  social_agent?: string;
  social_agent_dept?: string;
  vendor_name?: string;
  claim_person?: string;
  claim_person_dept?: string;
  training_dept?: string;
  material_no?: string;
  scrap_rno?: string;
  gov_unit?: string;
  subsidy_item?: string;
  order_no?: string;
  product_name?: string;
  issue_receipt?: string;
  payment_date?: string;
  check_status?: string;
  currency?: string;
  bank_name?: string;
  bank_account?: string;
  project_code?: string;
  description?: string;
  payroll_month?: string;
  actual_amount?: string;
  /** UI-only：個人支付編碼（QR），不持久化 */
  slip_code?: string;
  cdate?: string;
  cuser?: string;
  mdate?: string;
  muser?: string;
}

export interface ArPaymentFileDto {
  Id?: string;
  rno?: string;
  seq?: number;
  item?: number;
  category?: string;
  filetype?: string;
  path?: string;
  filename?: string;
  tofn?: string;
  status?: string;
  ishead?: string;
  cdate?: string;
  cuser?: string;
  mdate?: string;
  muser?: string;
}

export interface ArPaymentProjectDto {
  Id?: string;
  rno?: string;
  line_no?: string;
  project_code?: string;
  deptid?: string;
  amount?: number;
  tax_amount?: number;
  net_amount?: number;
  company?: string;
  cdate?: string;
  cuser?: string;
  mdate?: string;
  muser?: string;
}

export interface ArPaymentSlipResponse {
  head: ArPaymentHeadDto;
  details: ArPaymentDetailDto[];
  files: ArPaymentFileDto[];
  projects?: ArPaymentProjectDto[];
  uploadedFiles?: File[];
}

export interface ArPaymentSlipOptions {
  companies: ArPaymentCompanyOption[];
  paymentOptions: ArPaymentOption[];
}

export interface ArPaymentCompanyOption {
  companyCategory: string;
  companyDesc?: string;
  area?: string;
  baseCurrency?: string;
  primary?: boolean;
}

export interface ArPaymentOption {
  code: string;
  name: string;
  company?: string;
  paymentTypeCode?: string;
  paymentTypeNameZhcn?: string;
  paymentTypeNameZhtw?: string;
  paymentTypeNameEn?: string;
  paymentTypeNameEs?: string;
  module?: string;
  customerCode?: string;
  costCenter?: string;
  sop_path_url?: string;
}

export interface ArPaymentSlipFile extends NzUploadFile {
  persisted?: boolean;
}

export interface FubonQrPreviewItem {
  bankAccount?: string;
  twqrpPayload?: string;
  qrPngBase64?: string;
}

/** 繳款簽核流程列（對齊 API ArApprovalFlowDto；畫面列見 sign-off/classes） */
export interface ArApprovalFlowDto {
  id?: string;
  rno?: string;
  step?: number;
  stepname?: string;
  aassignedemplid?: string;
  assignedname?: string;
  assigneddeptid?: string;
  status?: string;
  nextflowid?: string;
  company?: string;
  comment?: string;
  approveremplid?: string;
  approverdeptid?: string;
  approvername?: string;
  approvedate?: string;
  count?: number;
  order?: number;
}
