export interface SignPreviewList {
  /** 報銷單號 */
  rno: string;
  /** 步驟順序 */
  step: number; // decimal 可用 number
  /** 步驟名稱 */
  stepname: string;
  /** 實際簽核人工號 */
  approveremplid: string;
  /** 實際簽核人姓名 */
  approvername: string;
  /** 實際簽核人部門代碼 */
  approverdeptid: string;
  /** 可簽核人工號 */
  aassignedemplid: string;
  /** 可簽核人姓名 */
  assignedname: string;
  /** 可簽核人部門代碼 */
  assigneddeptid: string;
  status: string;
  company: string;
  count: number;
  order: number;
  isCustomAddSign?: boolean;
  addSignPosition?: 'before' | 'after';
  isInlineEditing?: boolean;
  signerOptions?: Array<{
    emplid: string;
    name?: string;
    nameA?: string;
    cname?: string;
    deptid?: string;
    costdeptid?: string;
  }>;
}
