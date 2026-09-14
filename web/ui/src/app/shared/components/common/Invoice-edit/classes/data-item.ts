/**
 * 發票編輯資料介面（支援任意屬性）
 */
export interface InvoiceEditData {
  id: string | number;
  sellertaxid: string;
  invno: string;
  invdate: string;
  /** 對應報銷明細費用日期（cash_detail.rdate），與 invdate 一併更新 */
  rdate?: string | Date;
  /** 對應報銷明細賣方統編（cash_detail.unifycode） */
  unifycode?: string;
  [key: string]: any; // 允許其他任意屬性
}

/**
 * API 回應介面
 */
export interface InvoiceEditResponse {
  status: number;
  message: string;
  data?: InvoiceEditData[];
}
