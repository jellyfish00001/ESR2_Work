/**
 * 繳款簽核畫面用列模型（與 API ArApprovalFlowDto 分離）
 */

/** 簽核紀錄列（已完成關卡） */
export interface ArSignLogRow {
  step: string;
  signUser: string;
  signDate: string;
  status: string;
  remark: string;
}

/** 簽核流程列（待簽／未來關） */
export interface ArSignFlowRow {
  step: string;
  signUser: string;
  deptid: string;
  status: string;
  company: string;
}

/** 同意／駁回／返回請求（對齊 ArApprovalFlowDto 精簡欄） */
export interface ArPaymentSignActionPayload {
  rno: string;
  comment?: string;
  approveremplid?: string;
}
