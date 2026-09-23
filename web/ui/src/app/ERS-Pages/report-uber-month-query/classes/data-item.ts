export interface UberMonthlyStatus {
  fileRno: string;
  fileName: string;
  monthly: string;
  path: string;
  status: string;
  cuser: string;
  cdate: Date;
  company: string;
  url: string;
}

export interface UberMonth {
  fileName: string;
  cDate: Date;
  cuser: string;
  checkUberDay: CheckStatusDetail;
  count: number;
  records: FormDetail;
  fileNameMonth: string;
  // 下方用於前端顯示用
  checkUberDaySummary: boolean;
  checkUberDayCount: number;
}

export interface CheckStatusDetail {
    status?: boolean; // 狀態 (允許為 null)
    dayTripId: string; // 日結ID
    monthTripId: string; // 月結ID
    day_TransactionAmountInHomeCurrency: number; // 日結 交易金額（本位幣）
    month_TransactionAmountInHomeCurrency: number; // 月結 交易金額（本位幣）
    signStatus: string; // 簽核狀態
    dropOffDate?: Date; // 下車日期 (允許為 null)
    email: string; // 乘客Email
    program: string; // 方案
    dept: string; // 費用歸屬部門
    islist?: boolean; // 是否認列
    seq?: number; // 序號
    rno?: string; // 單號
}

export interface FormDetail {
  tripId?: string;
  transactionTimestamp?: string;
  requestDateUtc?: string;
  requestTimeUtc?: string;
  requestDate?: string;
  requestTime?: string;
  dropOffDateUtc?: string;
  dropOffTimeUtc?: string;
  dropOffDate?: string;
  dropOffTime?: string;
  requestTimezoneOffsetFromUtc?: string;
  firstName?: string;
  lastName?: string;
  email?: string;
  employeeId?: string;
  service?: string;
  city?: string;
  distance?: number;
  duration?: number;
  pickupAddress?: string;
  dropOffAddress?: string;
  expenseCode?: string;
  expenseMemo?: string;
  invoices?: string;
  program?: string;
  group: string;
  paymentMethod?: string;
  transactionType?: string;
  fareInLocalCurrency?: number;
  taxesInLocalCurrency?: number;
  tipInLocalCurrency?: number;
  transactionAmountInLocalCurrency?: number;
  localCurrencyCode?: string;
  fareInHomeCurrency?: number;
  taxesInHomeCurrency?: number;
  tipInHomeCurrency?: number;
  transactionAmountInHomeCurrency?: number;
  estimatedServiceAndTechnologyFee?: number;
  rno?: string;
  status?: string;
  signStatus?: string;
  fileName?: string;
  country?: string;
}
