/** 列表列：客戶代碼主檔查詢結果 */
export interface detailInfo {
  /** 客戶代碼 */
  customer_code: string;
  /** 客戶名稱 */
  customer_name: string;
  /** account group */
  account_group?: string;
  /** 公司代碼 */
  company_code?: string;
  /** 增值稅登記號碼 */
  vat_no?: string;
}
