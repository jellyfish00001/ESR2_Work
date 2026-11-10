import { AssignStep } from 'src/app/shared/models/assign-step';

export interface ArSysPaymentItem {
  id?: string;
  Id?: string;
  company: string;
  payment_type_code: string;
  payment_type_name?: string;
  /** 繳款事項（最大 100 字元） */
  payment_subject: string;
  /** 維護事項客製模組代碼 */
  payment_subject_module?: string;
  /** 列表顯示：模組名稱（後端回傳） */
  payment_subject_module_text?: string;
  invoice_name?: string;
  gl_account?: string;
  tax_gl_account?: string;
  tax_rate?: number | null;
  tax_code?: string;
  assignment?: string;
  cost_center?: string;
  profit_center?: string;
  customer_code?: string;
  finance1_pic?: string;
  finance1_pic_name?: string;
  finance2_pic?: string;
  finance2_pic_name?: string;
  person_in_charge?: string;
  person_in_charge_name?: string;
  comments?: string;
  isenable?: string;
  sop_filename?: string;
  sopFilename?: string;
  clear_sop?: boolean;
  assignSteps?: AssignStep[];
}

/** 維護事項客製模組下拉選項（對應後端 subject-modules API） */
export interface PaymentSubjectModuleSelectOption {
  value: string;
  label: string;
}
