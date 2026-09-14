// 簽核狀態列表
export const statusList: any[] = [
  {
    label: ('save-state'),
    value: "temporary",
    checked: false
  },
  {
    label: ('signing'),
    value: "pending_approval",
    checked: false
  },
  {
    label: ('approved'),
    value: "approved",
    checked: false
  },
  {
    label: ('reject'),
    value: "rejected",
    checked: false
  },
  {
    label: ('cancel'),
    value: "canceled",
    checked: false
  },
  {
    label: ('posted'),
    value: "posted",
    checked: false
  },
  {
    label: ('return'),
    value: "returned",
    checked: false
  },
  {
    label: ('confirmed_posted_approved'),
    value: "confirmed_posted_approved",
    checked: false
  },
  {
    label: ('confirmed_posted_rejected'),
    value: "confirmed_posted_rejected",
    checked: false
  },
  {
    label: ('pending_payment_approval'),
    value: "pending_payment_approval",
    checked: false
  },
  {
    label: ('payment_approved'),
    value: "payment_approved",
    checked: false
  },
  {
    label: ('closed'),
    value: "closed",
    checked: false
  },
]

// 簽核狀態列表
export const UserstatusList: any[] = [
  {
    label: ('save-state'),
    value: "temporary",
    checked: false
  },
  {
    label: ('signing'),
    value: "pending_approval",
    checked: false
  },
  {
    label: ('approved'),
    value: "approved",
    checked: false
  },
  {
    label: ('reject'),
    value: "rejected",
    checked: false
  },
  {
    label: ('cancel'),
    value: "canceled",
    checked: false
  },
  {
    label: ('return'),
    value: "returned",
    checked: false
  }
]

/** 憑證類型列表（簽核/查詢畫面用：電子發票、其他憑證、多筆報銷） */
export const voucherTypeListForQuery: any[] = [
  { label: ('electronic-invoice'), value: "N", checked: false },
  { label: ('other-voucher'), value: "H", checked: false },
  { label: ('many-reimbursement'), value: "CASH_5", checked: false },
];

// 報銷類別清單
export const formTypeList: any[] = [
  {
    label: ('general-expenses'),
    value: "CASH_1",
    checked: false
  },
  {
    label: ('entertainment-expenses'),
    value: "CASH_2",
    checked: false
  },
  {
    label: ('prepayments'),
    value: "CASH_3",
    checked: false
  },
  {
    label: ('batch-reimbursement'),
    value: "CASH_4",
    checked: false
  },
  {
    label: ('many-reimbursement'),
    value: "CASH_5",
    checked: false
  },
  {
    label: ('return-taiwan'),
    value: "CASH_6",
    checked: false
  },
  {
    label: ('salary-request'),
    value: "CASH_X",
    checked: false
  }
]
// 入賬狀態列表
export const cashcarryStatus: any[] = [
  {
    label: ('Unposted'),
    value: "Unposted",
    checked: false
  },
  {
    label: ('Posting'),
    value: "Posting",
    checked: false
  },
  {
    label: ('PostingFail'),
    value: "PostingFail",
    checked: false
  },
  {
    label: ('Posted'),
    value: "Posted",
    checked: false
  },
  {
    label: ('PostFail'),
    value: "PostFail",
    checked: false
  },
  {
    label: ('Reversing'),
    value: "Reversing",
    checked: false
  },
  {
    label: ('ApprovedReversed'),
    value: "ApprovedReversed",
    checked: false
  },
  {
    label: ('Reversed'),
    value: "Reversed",
    checked: false
  },
  {
    label: ('NoNeedPost'),
    value: "NoNeedPost",
    checked: false
  }
]
// UBER方案列表
export const UBER: any[] = [
  {
    label: ('GENERAL_BUSINESS'),
    value: "一般車資",
  },
  {
    label: ('DOMESTIC_TRIP'),
    value: "國內出差",
  },
  {
    label: ('LATE_NIGHT_OVERTIME'),
    value: "夜間加班",
  },
  {
    label: ('FULL_SHUTTLE'),
    value: "交通車無法搭乘",
  },
  {
    label: ('TW_AIRPORT_TRANSFER'),
    value: "台灣機場接送機",
  },
  {
    label: ('BUSINESS_TRIP_ABROAD'),
    value: "國外出差",
  },
]

// WitravelStatus方案列表
export const WitravelStatus: any[] = [
  {
    // 未送出 ==> temporary
    label: ('save-state'),
    value: "0",
  },
  {
    // 申請中 ==> pending_approval
    label: ('signing'),
    value: "1",
  },
  {
    // 駁回 ==> rejected
    label: ('reject'),
    value: "2",
  },
  {
    // 完成 ==> approved
    label: ('approved'),
    value: "3",
  },
  {
    // 不認列 ==> unrecognized
    label: ('unrecognized'),
    value: "4",
  },
]

export const UberStatusList: any[] = [
  {
    label: ('uber-save-state'),
    value: "temporary",
    checked: false
  },
  {
    label: ('signing'),
    value: "pending_approval",
    checked: false
  },
  {
    label: ('approved'),
    value: "approved",
    checked: false
  },
  {
    label: ('reject'),
    value: "rejected",
    checked: false
  },
  {
    label: ('cancel'),
    value: "canceled",
    checked: false
  },
  {
    label: ('posted'),
    value: "posted",
    checked: false
  },
  {
    label: ('return'),
    value: "returned",
    checked: false
  },
  {
    label: ('confirmed_posted_approved'),
    value: "confirmed_posted_approved",
    checked: false
  },
  {
    label: ('confirmed_posted_rejected'),
    value: "confirmed_posted_rejected",
    checked: false
  },
  {
    label: ('pending_payment_approval'),
    value: "pending_payment_approval",
    checked: false
  },
  {
    label: ('payment_approved'),
    value: "payment_approved",
    checked: false
  }, {
    label: ('closed'),
    value: "closed",
    checked: false
  }
]
