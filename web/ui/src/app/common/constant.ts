export const ERSConstants = {
  COPYRIGHT: 'Copyright ©2023 WISTRON Corporation. All Rights Reserved.',
  /**
   * 發票來源
   */
  InvoiceSource: {
    InvoicePool: 'invoice pool',
    OCR: 'ocr',
    Manual: 'manual'
  },
  /**
   * 發票類型
   */
  InvoiceCategory: {
    A: 'A',
    B: 'B',
    C: 'C',
    D: 'D',
    E: 'E',
  },
  /**
   * 數據字典
   */
  DataDictionary: {
    ResponsibleParty: 'responsible_party',
    TaxType: 'tax_type',
    SenarioCategory: 'senario_category',
    CalMethod: 'senario_calmethod',
    ExtraFormCode: 'senario_extraformcode',
    FinApproverCategory: 'financial_approver_category',
    FinApprovalStepName: 'financial_approval_step_name',
    reimbursement: 'reimbursement_type',
    PaymentMethod: 'payment_method',
    ArApproverCategory: 'ar_approver_category',
    ArApprovalStepName: 'ar_approval_step_name',
  },
  /**
   * 簽核步驟名稱
   */
  FlowStep: {
    AddSignBefore: 'AddSignBefore',
    Auditor: 'Auditor',
    AddSignAfter: 'AddSignAfter',
    Department: 'Department',
    Finance2: 'Finance 2',
    Finance: 'Finance',
    CorpFuncBG: 'Corp. Func./BG',
    BDCorpFuncII: 'B.D./Corp. Func. II',
    Finance1: 'Finance 1',
    Fund: 'Fund',
    Division: 'Division',
    Payee: 'Payee',
    Section: 'Section',
    PaymentReview: 'Payment Review',
    ReverseReview: 'Reverse Review',
    PostReview: 'Post Review',
    ApplicantCheck: 'Applicant Check',
    ApplicantSupplement: 'Applicant Supplement',
    UberApplyer: 'UberApplyer',
    ReverseReturnApplicant: 'Reverse Return Applicant', //回转专用，
    Finance1ReverseReject: 'Finance1 Reverse Reject', //回转专用，
    Finance1ReverseReturn: 'Finance1 Reverse Return', //回转专用，
    Finance1AllReverseReturn: 'Finance1 AllReverse Return', //全部回转返回专用，
    Finance1ReverseResend: 'Finance1 Confirm Reverse Resend', //回转专用，会计返回不仅加签申请人还需要加签fin1
    Finance1Confirm: 'Finance1 Confirm', // 財務
  },

  InvoiceTaxType: {
    Taxable: 'taxable'
  },

  BooleanDisplayValue: {
    Y: 'Y',
    N: 'N',
  },
  /**
   * 地區別
   */
  Area: {
    CN: 'CN',
    TW: 'TW',
    MX: 'MX',
    US: 'US',
    MY: 'MY',
    VN: 'VN',
    PH: 'PH',
    SG: 'SG',
  },
  /**
   * 授權角色名稱
   */
    AuthRole:
  {
    CashReceiver: 'CashReceiver',
    Admin: 'Admin',
    FinanceAdmin: 'FinanceAdmin',
    Finance: 'Finance',
    AR_FinanceAdmin: 'AR_FinanceAdmin',
    AR_Finance: 'AR_Finance',
    AR_Barcode: 'AR_Barcode',
  },
  /**
   * 表單狀態
   */
  FormStatus:
  {
    Temporary: 'temporary',
    // 簽核中
    PendingApproval: 'pending_approval',
    // 未來簽核
    FutureApproval: 'future_approval',
    // 同意
    Approved: 'approved',
    // 駁回
    Rejected: 'rejected',
    // 取消
    Canceled: 'canceled',
    // 已入帳
    Posted: 'posted',
    // 已確認入帳
    // ConfirmedPosted: 'confirmed_posted',
    //入賬結果簽核同意
    ConfirmedPostedApproved: 'confirmed_posted_approved',
    //入賬結果簽核駁回
    ConfirmedPostedRejected: 'confirmed_posted_rejected',
    // 帶付款簽核
    PendingPaymentApproval: 'pending_payment_approval',
    // 付款簽核完成
    PaymentApproved: 'payment_approved',
    // 返回
    Returned: 'returned',
  },
  FormCode:
  {
    CASH_1: 'CASH_1',
    CASH_2: 'CASH_2',
    CASH_2A: 'CASH_2A',
    CASH_4: 'CASH_4',
    CASH_5: 'CASH_5',
    CASH_6: 'CASH_6',
  },
  SenarioCategory: {
    Entertainment: 'default-entertainment-A1',
    Banquet: 'default-entertainment-A1-2',
  },

  /*
  * 请款状态
  */
  PayType: {
    UnRequested: 'unrequested', //未请款
    Requested: 'requested', //已请款
    Recorded: 'recorded' //已入账
  },
  CompanyList: {
    WVN: 'WVN',
    WTX: 'WTX',
    WMX: 'WMX',
    WHQ: 'WHQ',
    WIH: 'WIH',
    WTVN: 'WTVN',
    WGVN: 'WGVN',
    WPVN: 'WPVN'
  },
  /*
  * 入账状态
  */
  PostStatus: {
    Unposted: 'Unposted', //未入账
    Posting: 'Posting', //入账中
    PostingFail: 'PostingFail', //入账失败
    PostFail: 'PostFail', //入账失败
    Posted: 'Posted', //已入账
    Reversing: 'Reversing', //回转中
    ApprovedReversed: 'ApprovedReversed', //回转签核同意
    Reversed: 'Reversed', //已回转
    NoNeedPost: 'NoNeedPost' //不需入账
  },

  /*
  * 廠商報銷類型
  */
  Expensetype: {
    vendor: 'vendor',
    workingCapital: 'working_capital',
  },

  /*
  * 簽核相關
  */
  operableType: {
    CanReturn: 'CanReturn',
    CanReject: 'CanReject',
    CanReturnAndReject: 'CanReturnAndReject',
    CanReturnAndReview: 'CanReturnAndReview',
  },


  /*
  * Uber方案
  */
  UberProgramType: {
    GENERAL_BUSINESS: '一般車資',
    DOMESTIC_TRIP: '國內出差',
    LATE_NIGHT_OVERTIME: '夜間加班',
    FULL_SHUTTLE: '交通車無法搭乘',
    TW_AIRPORT_TRANSFER: '台灣機場接送',
    BUSINESS_TRIP_ABROAD: '國外出差',
    reasonList: {
      FULL_SHUTTLE: [
        'TheShuttleBusWasFull',
        'TheShuttleBusDidNotArrive',
      ],
      GENERAL_BUSINESS: [
        'HolidayOvertime',
        'BusinessTrip',
        'Other'
      ],
      WIH: [
        'BusinessTrip',
        'DormitoryShuttleBusUnavailable',
        'OuterStationShuttleBusUnavailable',
        'Other'
      ]
    }
  }
}
