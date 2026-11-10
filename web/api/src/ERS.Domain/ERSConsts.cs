using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using static ERS.ERSConsts;

namespace ERS;

public static class ERSConsts
{
    public const string Company_All = "All";
    public const string DbTablePrefix = "App";
    public const string DbSchema = null;

    public const string Value_F = "F";
    public const string Value_Y = "Y";
    public const string Value_N = "N";
    public const string Value_NG = "NG";

    /// <summary>
    /// 高鐵
    /// </summary>
    public const string Invoice_Type_Name_TW_Ticket_HighSpeedRail = "高鐵";

    /// <summary>
    /// 台鐵
    /// </summary>
    public const string Invoice_Type_Name_TW_Ticket_Railways = "台鐵";

    /// <summary>
    /// 捷運,客運,國內機票登機證
    /// </summary>
    public const string Invoice_Type_Name_TW_Ticket_Others = "台鐵,悠遊卡,一卡通,公車,客運,捷運,機票";

    /// <summary>
    /// '快遞費收據', '其他收據', '昇恆昌收據', '采盟收據', '停車費(收據)','機打計程車​證明收據'
    /// </summary>
    public const string Invoice_Type_Name_TW_Ticket_Others_Two = "快遞費收據,其他收據,昇恆昌收據,采盟收據,停車費(收據),機打計程車​證明收據";

    /// <summary>
    /// 發票池Lock狀態不可報銷的ExpCode清單，其他可當做異常發票報銷
    /// </summary>

    /// <summary>
    /// 增值稅普通發票(其他),Value-Added Tax (VAT)
    /// </summary>
    public const string Invoice_Type_Name_CN_VAT_Others = "增值稅普通發票(其他)";

    /// <summary>
    /// 維護事項客製模組代碼（payment_subject_module）
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> PaymentSubjectModuleLabels =
        new Dictionary<string, string>
        {
            { "A00", "無客製" },
            { "A01", "預支金繳回" },
            { "A02", "代收社保款（個人部分)、社保款（公司部分）" },
            { "A03", "停車費/水費/電費/房租(含雜費)/車棚電費/燃氣費/駐廠保證金/駐廠證/補辦駐廠證" },
            { "A04", "僱主責任險理賠" },
            { "A05", "員工外訓繳回" },
            { "A06", "來料賠償款" },
            { "A07", "政府補助" },
            { "A08", "內部銷售" },
            { "A09", "薪資繳回以SA分錄入帳" },
        };

    /// <summary>
    /// 16446274
    /// </summary>
    public const string Sales_Tax_No_TW_HighSpeedRail = "16446274";

    /// <summary>
    /// 07524729
    /// </summary>
    public const string Sales_Tax_No_TW_Railways = "07524729";

    /// <summary>
    /// 00000000
    /// </summary>
    public const string Sales_Tax_No_TW_Receipt = "00000000";

    /// <summary>
    /// 90322431 Uber 統編
    /// </summary>
    public const string Uber_Tax_No = "90322431";

    /// <summary>
    /// taxable
    /// </summary>
    public const string Invoice_TaxType_TW_B = "taxable";

    /// <summary>
    /// WIHB 
    /// </summary>
    public const string Company_Code_WIHB = "WIHB";

    /// <summary>
    /// WIH
    /// </summary>
    public const string Company_Code_WIH = "WIH";

    /// <summary>
    /// WHQ
    /// </summary>
    public const string Company_Code_WHQ = "WHQ";

    /// <summary>
    /// 繳款類別 AR01：會計初審一由 system 結案，入賬明細狀態 NoNeedPost
    /// </summary>
    public const string ArPaymentType_NoNeedPost = "AR01";

    /// <summary>
    /// 繳款類別 AR02：專案遺失賠償，TW 亦需部級主管關
    /// </summary>
    public const string ArPaymentType_ProjectLoss = "AR02";

    /// <summary>
    /// 繳款系統自動簽核人
    /// </summary>
    public const string ArSystemApprover = "system";

    /// <summary>
    /// 承辦二次補繳同意固定簽核意見
    /// </summary>
    public const string ArMakeupApproveComment = "金額短缺需補繳";

    /// <summary>
    /// NO Bank 
    /// </summary>
    public const string NO_Bank = "NO Bank";

    /// <summary>
    /// 廠商報銷 報銷類別
    /// </summary>
    public const string CASH5_working_capital = "working_capital";

    /// <summary>
    /// 廠商報銷 報銷類別
    /// </summary>
    public const string CASH5_vendor = "vendor";

    /// <summary>
    /// 按鈕狀態
    /// </summary>
    public const string Button_Return = "CanReturn";

    /// <summary>
    /// 按鈕狀態
    /// </summary>
    public const string Button_Reject = "CanReject";

    /// <summary>
    /// 按鈕狀態
    /// </summary>
    public const string Button_ReturnAndReject = "CanReturnAndReject";

    /// <summary>
    /// 按鈕狀態
    /// </summary>
    public const string Button_ReturnAndReview = "CanReturnAndReview";

    /// <summary>
    /// Uber 月結
    /// </summary>
    public const string Job_Name_MonthyJob = "MonthyJob";

    /// <summary>
    /// Uber 交易類型 Adjustment
    /// </summary>
    public const string Uber_TransactionType_Adjustment = "Adjustment";

    public enum InvoiceArea
    {
        CN,
        TW,
        MX,
        VN,
        SG,
        MY,
        US
    }

    public enum InvoiceCategory
    {
        A,
        B,
        C,
        D,
        E,
    }

    public enum RegionEnum
    {
        CN,
    }

    public enum CurrencyEnum
    {
        RMB,
    }

    public enum UserRole
    {
        /// <summary>
        /// 管理員
        /// </summary>
        Admin,
        /// <summary>
        /// 财务管理员
        /// </summary>
        FinanceAdmin,
        /// <summary>
        /// 会计
        /// </summary>
        Finance,
        /// <summary>
        /// 薪资
        /// </summary>
        HR,
        /// <summary>
        /// Cash Receiver
        /// </summary>
        CashReceiver,
        /// <summary>
        /// 廠商/總務
        /// </summary>
        VendorOrGeneralAffairs,
        /// <summary>
        /// Uber管理員
        /// </summary>
        UberAdmin,
        /// <summary>
        /// AR 財務管理員
        /// </summary>
        AR_FinanceAdmin,
        /// <summary>
        /// AR 會計
        /// </summary>
        AR_Finance
    }

    /// <summary>
    /// auth_role.module 適用模組
    /// </summary>
    public enum AuthRoleModule
    {
        /// <summary>
        /// 全部模組（可維護所有角色）
        /// </summary>
        ALL,
        /// <summary>
        /// 應付 Accounts Payable
        /// </summary>
        AP,
        /// <summary>
        /// 應收 Accounts Receivable
        /// </summary>
        AR
    }

    /// <summary>
    /// mailtemple.module（AP 費用報銷／AR 線上繳款）
    /// </summary>
    public static class MailTemplateModule
    {
        public const string Ap = "AP";
        public const string Ar = "AR";
    }

    /// <summary>
    /// 繳款入賬明細（ar_cash_carryhead／ar_cash_carrydetail）常數，不共用請款 SAPPostingKeyEnum／SAPDocumentTypeEnum
    /// </summary>
    public static class ArCashCarry
    {
        /// <summary>
        /// 地區 TW（bd_company_category.area）
        /// </summary>
        public const string AreaTw = "TW";

        /// <summary>
        /// 地區 CN（bd_company_category.area）
        /// </summary>
        public const string AreaCn = "CN";

        /// <summary>
        /// 憑證類型：當月收款
        /// </summary>
        public const string DocTypeDr = "DR";

        /// <summary>
        /// 憑證類型：跨月收款（貸方 50 後加總產借方 40）
        /// </summary>
        public const string DocTypeSa = "SA";

        /// <summary>
        /// cd.formcode
        /// </summary>
        public const string FormCode = "CASH_AR";

        /// <summary>
        /// TW 借方過帳碼（DR）
        /// </summary>
        public const string PostKeyDebitTw = "01";

        /// <summary>
        /// CN 借方過帳碼（DR）
        /// </summary>
        public const string PostKeyDebitCn = "09";

        /// <summary>
        /// SA 借方過帳碼（全公司別一律 40）
        /// </summary>
        public const string PostKeyDebitSa = "40";

        /// <summary>
        /// 貸方過帳碼（50 會科／50 稅金）
        /// </summary>
        public const string PostKeyCredit = "50";

        /// <summary>
        /// CN 借方特殊總帳標識
        /// </summary>
        public const string SpecGlDebitCn = "O";

        /// <summary>
        /// 須填客戶代碼與 Trading Partner 的會科
        /// </summary>
        public const string AcctCodeRequireCustomer = "42180000";

        /// <summary>
        /// TW ref1
        /// </summary>
        public const string Ref1Tw = "1";

        /// <summary>
        /// TW 遺失賠償／特賣未填 Project Code 時的 order
        /// </summary>
        public const string OrderDefaultDept = "DEPT";

        /// <summary>
        /// 薪資溢領退回事項模組
        /// </summary>
        public const string ModuleSalaryRefund = "A09";

        /// <summary>
        /// SA A09 Assignment 前綴
        /// </summary>
        public const string SalaryRefundAssignmentPrefix = "XINZI";

        /// <summary>
        /// 多筆檢核錯誤合併回傳的分隔（前端 message 以 innerHTML 顯示）
        /// </summary>
        public const string ErrorSeparator = "<br/>";

        /// <summary>
        /// 填單年月與收款年月比對格式
        /// </summary>
        public const string YearMonthKeyFormat = "yyyyMM";

        /// <summary>
        /// CN linetext 年月格式
        /// </summary>
        public const string LineTextMonthFormat = "yyyy/MM";

        /// <summary>
        /// 入賬編號長度（左補 0）
        /// </summary>
        public const int CarryNoLength = 5;

        /// <summary>
        /// TW ref2 取 rno 後幾碼
        /// </summary>
        public const int Ref2TailLength = 11;

        /// <summary>
        /// TW 金額小數位
        /// </summary>
        public const int TwAmountDecimals = 0;

        /// <summary>
        /// CN 金額小數位
        /// </summary>
        public const int CnAmountDecimals = 2;

        /// <summary>
        /// cd.linetext 欄寬
        /// </summary>
        public const int LineTextMaxLength = 50;

        /// <summary>
        /// cd.history_update 欄寬
        /// </summary>
        public const int HistoryUpdateMaxLength = 200;

        /// <summary>
        /// TW 50 會科 order 帶 Project Code 的繳款類別名稱關鍵字（遺失賠償／特賣）
        /// </summary>
        public static readonly List<string> ProjectOrderKeywords = new List<string> { "遺失賠償", "遗失赔偿", "特賣", "特卖" };

        /// <summary>
        /// SAP 欄寬，key 為 ArCashCarrydetail 屬性名稱（沿用請款 CashCarrydetailFieldLengthLimits，Finance1 同意前檢核）
        /// </summary>
        public static readonly Dictionary<string, int> SapFieldLengths = new()
        {
            { "Item", 3 },
            { "Ref", 16 },
            { "Ref1", 12 },
            { "Ref2", 12 },
            { "Ref3", 20 },
            { "PostKey", 2 },
            { "AcctCode", 10 },
            { "SpecGl", 1 },
            { "TxtCode", 2 },
            { "CostCenter", 10 },
            { "OrderNo", 12 },
            { "LineText", 50 },
            { "Asinmnt", 18 },
            { "ProfiCenter1", 10 },
            { "CusterCode", 10 },
        };

        /// <summary>
        /// 會計可編輯白名單欄寬，key 為 ArCashCarrydetailEditDto 字串屬性名稱（SAP 欄寬；TradingPartner 無 SAP 欄寬取 DB 長度）
        /// </summary>
        public static readonly Dictionary<string, int> EditableFieldLengths = new()
        {
            { "PostKey", 2 },
            { "AcctCode", 10 },
            { "TxtCode", 2 },
            { "CusterCode", 10 },
            { "TradingPartner", 20 },
            { "LineText", 50 },
            { "Asinmnt", 18 },
            { "CostCenter", 10 },
            { "ProfiCenter1", 10 },
        };
    }

    /// <summary>
    /// 繳款客戶代碼（ar_sys_sd_customer／ar_payment_head.category）常數
    /// </summary>
    public static class ArCustomer
    {
        /// <summary>
        /// 客戶凍結註記（ar_sys_sd_customer.is_block）
        /// </summary>
        public const string BlockedFlag = "X";

        /// <summary>
        /// 繳款對象：員工（ar_payment_head.category）
        /// </summary>
        public const string CategoryEmployee = "Employee";
    }

    /// <summary>
    /// 繳款事項維護（ar_sys_payment_item）常數
    /// </summary>
    public static class ArPaymentItem
    {
        /// <summary>
        /// 下拉查詢筆數上限
        /// </summary>
        public const int LookupTake = 10;

        /// <summary>
        /// 發票品名長度上限
        /// </summary>
        public const int InvoiceNameMaxLength = 256;
    }

    /// <summary>
    /// mailtemple.mailtype
    /// </summary>
    public enum MailTemplateType
    {
        NextApply = 1,
        FinishApply = 2,
        RejectApply = 3,
        Payment = 4,
        PaymentPending = 5,
        Canceled = 6,
        SapError = 7,
        Remind = 8,
        ConfirmPostedApprove = 9,
        ConfirmPostedReject = 10,
        OverThreeDayRemind = 11,
        PaymentReject = 12,
        ErrorMail = 13,
        PaperRemind = 14,
        ReturnApply = 15,
        NotifyPostingFail = 16,
        ReminderPostedFail = 17,
        ReverseReject = 18,
        ReverseReturn = 19,
        ApprovedReversing = 20,
        RejectReversing = 21,
        WayTwoError = 22,
        Resigned = 23,
        /// <summary>
        /// 繳款 TW 虛擬帳號／QR 通知
        /// </summary>
        ArVirtualAccount = 24,
        /// <summary>
        /// 繳款短缺補繳通知（虛擬帳號／補繳金額／QR）
        /// </summary>
        ArMakeupShortfall = 25,
    }

    /// <summary>
    /// 銀行對帳單
    /// </summary>
    public enum ArBankStmtTypeList
    { 
        /// <summary>
        /// 二維碼對帳單
        /// </summary>
        qr,

        /// <summary>
        /// 工行對賬單
        /// </summary>
        icbc,

        /// <summary>
        /// 建行對賬單
        /// </summary>
        ccb,

        /// <summary>
        /// 統一對賬單
        /// </summary>
        unified
    }

    /// <summary>
    /// 繳款方式
    /// </summary>
    public enum ArPaymentMethod
    {
        /// <summary>
        /// 二維碼支付
        /// </summary>
        QR,

        /// <summary>
        /// 銀行匯款
        /// </summary>
        REMIT,

        /// <summary>
        /// 現金
        /// </summary>
        CASH,
    }

    public enum FormCode
    {
        /// <summary>
        /// 一般费用報銷
        /// </summary>
        CASH_1,
        /// <summary>
        /// 交際費報銷
        /// </summary>
        CASH_2,
        /// <summary>
        /// 宴客费用
        /// </summary>
        CASH_2A,
        /// <summary>
        /// 预支金
        /// </summary>
        CASH_3,
        /// <summary>
        /// 批量报销
        /// </summary>
        CASH_4,
        /// <summary>
        /// 廠商與總務報銷
        /// </summary>
        CASH_5,
        /// <summary>
        /// 返台會議申請
        /// </summary>
        CASH_6,
        /// <summary>
        /// 薪資請款申請
        /// </summary>
        CASH_X,
        /// <summary>
        /// UBER
        /// </summary>
        CASH_UBER,

        /// <summary>
        /// 繳款單
        /// </summary>
        AR_1,
    }

    /// <summary>
    /// 發票來源
    /// </summary>
    public enum InvoiceSourceEnum
    {
        //Description是对应的value
        [Description("invoice pool")]
        InvoicePool, //不能修改發票資料
        [Description("ocr")]
        OCR, //可以修改發票資料，改了之後就變成manual
        [Description("manual")]
        Manual
    }

    public enum InvoicePayTypeEnum
    {
        /// <summary>
        /// 已請款
        /// </summary>
        [Description("requested")]
        Requested,
        /// <summary>
        /// 待請款
        /// </summary>
        [Description("unrequested")]
        Unrequested,
        /// <summary>
        /// 已入賬
        /// </summary>
        [Description("recorded")]
        Recorded,
        /// <summary>
        /// 被鎖(異常發票)
        /// </summary>
        [Description("Lock")]
        Lock
    }

    /// <summary>
    /// 数据字典
    /// </summary>
    public enum DataDictionaryEnum
    {
        [Description("responsible_party")]
        ResponsibleParty,
        [Description("tax_type")]
        TaxType,
        [Description("senario_category")]
        SenarioCategory,
        [Description("senario_calmethod")]
        CalMethod,
        [Description("senario_extraformcode")]
        ExtraFormCode,
        [Description("financial_approver_category")]
        FinanceApproverCategory,
    }

    public enum SenarioCategoryEnum
    {
        /// <summary>
        /// 報銷
        /// </summary>
        [Description("reimbursement")]
        Reimbursement,
        /// <summary>
        /// 預支
        /// </summary>
        [Description("advance")]
        Advance,
        /// <summary>
        /// 薪資請款
        /// </summary>
        [Description("payroll")]
        Payroll,
        /// <summary>
        /// 廠商與總務報銷
        /// </summary>
        [Description("mass")]
        MassReimbersement,
        ///<summary>
        /// 交际费
        /// </summary>
        [Description("default-entertainment-A1")]
        DefaultEntertainment1,
        /// <summary>
        /// 宴客费
        /// </summary>
        [Description("default-entertainment-A1-2")]
        DefaultEntertainment2,
        /// <summary>
        /// 報銷
        /// </summary>
        [Description("uber")]
        Uber,
    }

    /// <summary>
    /// 報銷費用代碼（對應 CashDetail.expcode，以 ToString() 取得字串）
    /// </summary>
    public enum ExpenseCodeEnum
    {

        /// <summary>大眾運輸</summary>
        EXP01,
        /// <summary>高鐵</summary>
        EXP03,
        /// <summary>廠商郵政</summary>
        EXP20,
        /// <summary>WIH 交通車</summary>
        EXP24,
        /// <summary>返台會議報銷情景</summary>
        EXP35,
        /// <summary>除了 WMT-HQ & WIH 交通車</summary>
        EXP38,
        /// <summary>WMT-HQ 交通車</summary>
        EXP49,
        /// <summary>折讓單</summary>
        EXP56,
    }

    /// <summary>
    /// SAP过账码
    /// </summary>
    public enum SAPPostingKeyEnum
    {
        /// <summary>
        /// 借方
        /// </summary>
        [Description("40")]
        Debit,
        /// <summary>
        /// 借方稅金
        /// </summary>
        [Description("40")]
        DebitTax,
        /// <summary>
        /// 贷方
        /// </summary>
        [Description("31")]
        Credit,
        /// <summary>
        /// 贷方
        /// </summary>
        [Description("39")]
        Credit2,
        /// <summary>
        /// 預支金
        /// </summary>
        [Description("50")]
        Advance,
        /// <summary>
        /// 折讓單借方（KG 傳票，對應原 40）
        /// </summary>
        [Description("50")]
        CreditNoteDebit,
        /// <summary>
        /// 折讓單貸方（KG 傳票，對應原 31）
        /// </summary>
        [Description("21")]
        CreditNoteCredit,
    }

    /// <summary>
    /// SAP系统中过账的参考代码Document Type，凭证类型
    /// </summary>
    public enum SAPDocumentTypeEnum
    {
        /// <summary>
        /// 借方:AP入賬費用
        /// ZAP015
        /// </summary>
        KR,
        /// <summary>
        /// SA 總帳
        /// ZFI012
        /// </summary>
        SA,
        /// <summary>
        /// SA 折讓單
        /// ZFI012
        /// </summary>
        KG,
    }
    public enum SAPPaymentTermEnum
    {
        YTTP,
    }
    public enum CashCarryDetailStatusEnum
    {
        /// <summary>
        /// ToSap
        /// </summary>
        Posting,
        /// <summary>
        /// 已入帳
        /// </summary>
        Posted,
        /// <summary>
        /// 迴轉签核中
        /// </summary>
        Reversing,
        /// <summary>
        /// 迴轉签核同意
        /// </summary>
        ApprovedReversed,
        /// <summary>
        /// 已迴轉
        /// </summary>
        Reversed,
        /// <summary>
        /// 未入帳
        /// </summary>
        Unposted,
        /// <summary>
        /// 入賬失敗
        /// </summary>
        PostFail,
        /// 抛送失敗
        /// </summary>
        PostingFail,
        /// 无需抛送
        /// </summary>
        NoNeedPost,
    }

    public enum checkCashStatus
    {
        // 財務主管駁回
        ConfirmedPostedRejected,
        // 財務主管駁回,財務簽核同意
        ConfirmedPostedRejectedFinance1ConfirmAgree,
        // 預設
        checkError,
        // Uber 總務簽核
        UberGeneralAffairs,
        // Uber 主管 & 總務簽核
        UberManagerGeneralAffairs,
        // Uber 主管 & 差旅簽核
        UberManagerTravel,
    }
    public enum FormStatus
    {
        // 暫存
        [Description("temporary")]
        Temporary,
        // 簽核中
        [Description("pending_approval")]
        PendingApproval,
        // 未來簽核
        [Description("future_approval")]
        FutureApproval,
        // 同意
        [Description("approved")]
        Approved,
        // 駁回
        [Description("rejected")]
        Rejected,
        // 返回
        [Description("returned")]
        Returned,
        // 取消
        [Description("canceled")]
        Canceled,
        // 已入帳
        [Description("posted")]
        Posted,
        // 入賬結果簽核同意
        [Description("confirmed_posted_approved")]
        ConfirmedPostedApproved,
        // 入賬結果簽核駁回
        [Description("confirmed_posted_rejected")]
        ConfirmedPostedRejected,
        // 帶付款簽核
        [Description("pending_payment_approval")]
        PendingPaymentApproval,
        // 付款簽核完成
        [Description("payment_approved")]
        PaymentApproved,
        // 邀簽
        [Description("invited")]
        Invited,
        // 關閉
        [Description("closed")]
        Closed,
        // Uber 部門資料為存在 ERS 系統
        [Description("nullData_deptid")]
        nullDataDeptid,
        // Uber 交易類型 Adjustment (以退款) 
        [Description("refunded")]
        Refunded,
        // Uber 不認列
        [Description("unrecognized")]
        Unrecognized,
        // Uber 月結調整
        [Description("monthAdjustment")]
        MonthAdjustment,
    }

    /// <summary>
    /// uber_witravel_signlist.status_code 對照 ERS 簽核狀態 (FormStatus)
    /// </summary>
    public static readonly Dictionary<string, string> UberWitravelStatusMap = new()
    {
        ["0"] = FormStatus.Temporary.ToValue(),
        ["1"] = FormStatus.PendingApproval.ToValue(),
        ["2"] = FormStatus.Rejected.ToValue(),
        ["3"] = FormStatus.Approved.ToValue(),
        ["4"] = FormStatus.Unrecognized.ToValue(),
    };
    public enum FinanceSignType
    {
        /// <summary>
        /// 會計初审一
        /// </summary>
        [Description("Finance 1")]
        Finance1,
        /// <summary>
        /// 會計初审二
        /// </summary>
        [Description("Finance 2")]
        Finance2,
        /// <summary>
        /// 入账审核主管
        /// </summary>
        [Description("Post Review")]
        PostReview,
        /// <summary>
        /// Reverse审核主管
        /// </summary>
        [Description("Reverse Review")]
        ReverseReview,
        /// <summary>
        /// 付款审核主管
        /// </summary>
        [Description("Payment Review")]
        PaymentReview,
        //会计申请回转
        [Description("Finance Reverse")]
        FinanceReverse,
        /// <summary>
        /// 申請人簽核
        /// </summary>
        [Description("Applicant Check")]
        ApplicantCheck,
        /// <summary>
        /// 申請人補充資料
        /// </summary>
        [Description("Applicant Supplement")]
        ApplicantSupplement,
        /// <summary>
        /// 申請人補充資料--回转返回专用
        /// </summary>
        [Description("Reverse Return Applicant")]
        ReverseReturnApplicant,
        /// <summary>
        /// 部分回转后会计返回记录--回转返回专用
        /// </summary>
        [Description("Finance1 Reverse Return")]
        Finance1ReverseReturn,
        /// <summary>
        /// 全部回转后会计返回记录--回转返回专用
        /// </summary>
        [Description("Finance1 AllReverse Return")]
        Finance1AllReverseReturn,
        /// <summary>
        /// 回转后会计驳回记录--回转驳回专用
        /// </summary>
        [Description("Finance1 Reverse Reject")]
        Finance1ReverseReject,
        /// <summary>
        /// 回转后会计确认重抛--回转专用
        /// </summary>
        [Description("Finance1 Confirm Reverse Resend")]
        Finance1ReverseResend,
        /// <summary>
        ///薪资的Way2返回Finance1
        /// </summary>
        [Description("FinanceAdmin Return Finance1")]
        Way2ReturnFinance1,
        /// <summary>
        /// 邀請人簽核(之前)
        /// </summary>
        [Description("Invite(Before)")]
        InviteBefore,
        /// <summary>
        /// 邀請人簽核(之後)
        /// </summary>
        [Description("Invite(After)")]
        InviteAfter,
        /// <summary>
        /// 申請人正常簽核
        /// </summary>
        [Description("Applicant")]
        Applicant,

        /// <summary>
        /// Uber 交通車滿載只需要總務簽核
        /// </summary>
        [Description("General Affairs")]
        GeneralAffairs,

        /// <summary>
        /// Uber 
        /// </summary>
        [Description("UberApplyer")]
        UberApplyer,
        /// <summary>
        /// 后会计确认資料補充正確
        /// </summary>
        [Description("Finance1 Confirm")]
        Finance1Confirm,
        /// <summary>
        /// 繳款承辦人簽核
        /// </summary>
        [Description("Person In Charge")]
        PersonInCharge,
        /// <summary>
        /// 繳款部級主管簽核
        /// </summary>
        [Description("Department Manager")]
        DepartmentManager,
        /// <summary>
        /// 繳款資金簽核（flow／ar_approver）
        /// </summary>
        [Description("Fund")]
        Fund,
        /// <summary>
        /// 繳款資金簽核（ar_approver 暫代鍵）
        /// </summary>
        [Description("Treasury")]
        Treasury,
        /// <summary>
        /// 繳款承辦人二次簽核
        /// </summary>
        [Description("Person In Charge 2nd")]
        PersonInCharge2nd,
    }

    /// <summary>
    /// 繳款單表頭 check_status（ar_payment_head）
    /// </summary>
    public enum ArPaymentCheckStatus
    {
        /// <summary>
        /// 未繳款
        /// </summary>
        [Description("Unpaid")]
        Unpaid,

        /// <summary>
        /// 已繳款
        /// </summary>
        [Description("Paid")]
        Paid,

        /// <summary>
        /// 金額不符
        /// </summary>
        [Description("IncorrectAmount")]
        IncorrectAmount,

        /// <summary>
        /// 金額一致
        /// </summary>
        [Description("Even")]
        Even,

        /// <summary>
        /// 短缺
        /// </summary>
        [Description("Shortfall")]
        Shortfall,

        /// <summary>
        /// 溢繳
        /// </summary>
        [Description("Overpaid")]
        Overpaid,
    }

    /// <summary>
    /// 繳款單明細 check_status（ar_payment_detail）
    /// </summary>
    public enum ArPaymentDetailCheckStatus
    {
        [Description("Unpaid")]
        Unpaid,
        [Description("Even")]
        Even,
        [Description("Overpaid")]
        Overpaid,
        [Description("Shortfall")]
        Shortfall,
    }

    /// <summary>
    /// 對帳單狀態
    /// </summary>
    public enum ArPaymentBankStmtStatus
    {
        /// <summary>
        /// 未開單
        /// </summary>
        unposted,

        /// <summary>
        /// 已開單
        /// </summary>
        posted,

        /// <summary>
        /// 無須開單
        /// </summary>
        exempt,
    }

    public enum FinancialApproverType
    {
        /// <summary>
        /// 報銷/預支
        /// </summary>
        [Description("reimbursement_advance")]
        ReimbursementAdvance,
        /// <summary>
        /// 薪資請款
        /// </summary>
        [Description("payroll")]
        Payroll,
        /// <summary>
        /// 廠商與總務報銷
        /// </summary>
        [Description("mass")]
        MassReimbersement,
        /// <summary>
        /// 入账付款
        /// </summary>
        [Description("post_payment")]
        PostPayment,
    }
    public enum UberProgram
    {
        [Description("一般車資")]
        GENERAL_BUSINESS,

        [Description("國內出差")]
        DOMESTIC_TRIP,

        [Description("夜間加班")]
        LATE_NIGHT_OVERTIME,

        [Description("交通車無法搭乘")]
        FULL_SHUTTLE,

        [Description("國外出差")]
        DOMESTIC_BUSINESS_TRIP,

        //[Description("台灣機場接送")]
        [Description("台灣機場接送機")]
        TAIWAN_AIRPORT_SHUTTLE,

        [Description("交通車滿載")]
        ReasonList_Carfull,

        [Description("交通車因故未到")]
        ReasonList_Other,

        [Description("車資(計程車)")]
        Taxi_fare,

        [Description("公司交通車費")]
        Company_shuttle_bus,

        [Description("公司交通車費(廠商)")]
        Company_shuttle_bus_manufacturer,
    }
    public enum UberMonthlyStatus
    {
        /// <summary>
        /// 待比對
        /// </summary>
        [Description("PendingComparison")]
        Pending_Comparison,
        /// <summary>
        /// 已比對
        /// </summary>
        [Description("Matched")]
        Matched,
        /// <summary>
        /// 已確認
        /// </summary>
        [Description("Confirmed")]
        Confirmed,
        /// <summary>
        /// 資料不符
        /// </summary>
        [Description("DataMismatch")]
        DataMismatch,
        /// <summary>
        /// 符合 (detaile 中使用)
        /// </summary>
        [Description("Match")]
        Match,
        /// <summary>
        /// 不符合 (detaile 中使用)
        /// </summary>
        [Description("Mismatch")]
        Mismatch,
        /// <summary>
        /// 不符合 (detaile 中使用)
        /// </summary>
        [Description("Pending")]
        Pending,
    }
    public enum InvoiceTypeEnum
    {
        /// <summary>
        /// 免用統一發票​收據
        /// </summary>
        INV020,
    }

    public enum InvoiceTypeMappingEnum
    {
        [Description("autopa")]
        AutoPA,
    }
    public enum AppconfigKeyEnum
    {
        //判断申请单页面是否初始化时提醒没有预支金明细的
        Advanced_Cash_Control,
        //判断申请单开单时是否需要检查user银行账户信息的
        no_needBankInfo
    }
    public static readonly Dictionary<string, string> TWInvTypeMap = new()
    {           
        {"退回", "INV031"}, //折讓單
        {"進貨", "INV031"}, //折讓單
        {"折讓", "INV031"}, //折讓單
        {"台灣高鐵", "INV012"},  //高鐵
        {"單程", "INV012"},  //高鐵
        {"去程", "INV012"},  //高鐵
        {"回程", "INV012"},  //高鐵
        {"車次", "INV012"},  //高鐵
        {"自由座", "INV012"},  //高鐵
        {"悠遊", "INV035"}, //高鐵一卡通
        {"聯名", "INV035"}, //高鐵一卡通
        {"UBER", "INV013"},  //機打計程車​證明收據
        {"計程車", "INV013"},  //機打計程車​證明收據
        {"電子發票證明聯", "INV014"},  // 電子發票證明聯
        {"電子發票", "INV014"}, // 電子發票證明聯
        {"證明聯", "INV014"}, // 電子發票證明聯
        {"三聯式", "INV016"},  // 三一手開
        {"三聯",   "INV016"},  // 三一手開      
        {"收銀機統一發票", "INV017"},  // 三一收銀        
        {"中華民國", "INV019"},  // 二一收銀
        {"民國", "INV019"},// 二一收銀
        {"免用", "INV020"},  // 免用統一發票​收據
        {"臺鐵", "INV021"},  //台鐵
        {"鐵路", "INV021"},  //台鐵
        {"捷運", "INV022"},  //捷運
        {"捷", "INV022"},  //捷運
        {"Metro", "INV022"},  //捷運
        {"metro", "INV022"},  //捷運
        {"購票", "INV022"},  //捷運
        //{"SF", "INV023"},  //快遞費收據
        //{"EXPRESS", "INV023"},  //快遞費收據
        {"國光", "INV025"},  //公車/客運
        {"航空", "INV027"}  //國內機票登機證
    };
}
public static class FormStatusHelper
{
    // 簽核完成的狀態
    public static readonly List<string> ApprovedStatuses = new List<string>
    {
        FormStatus.Closed.ToValue(),
        FormStatus.Approved.ToValue(),
        FormStatus.Posted.ToValue(),
        FormStatus.ConfirmedPostedApproved.ToValue(),
        FormStatus.ConfirmedPostedRejected.ToValue(),
        FormStatus.PendingPaymentApproval.ToValue(),
        FormStatus.PaymentApproved.ToValue()
    };
}
public static class InvoiceSourceEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this InvoiceSourceEnum value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}
public static class InvoicePayTypeEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this InvoicePayTypeEnum value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class DataDictionaryEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this DataDictionaryEnum value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class SenarioCategoryEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this SenarioCategoryEnum value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class SAPPostingKeyEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this SAPPostingKeyEnum value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class FormStatusEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this FormStatus value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class FinanceSignTypeEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this FinanceSignType value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class ArPaymentCheckStatusEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this ArPaymentCheckStatus value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class ArPaymentDetailCheckStatusEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this ArPaymentDetailCheckStatus value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class FinancialApproverTypeEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this FinancialApproverType value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class InvoiceTypeMappingEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this InvoiceTypeMappingEnum value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class UberMonthlyTypeMappingEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this UberMonthlyStatus value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }
}

public static class UberProgramEnumExtensions
{
    /// <summary>
    /// 转换为对应的字符串值
    /// </summary>
    public static string ToValue(this UberProgram value)
    {
        // 通过反射获取枚举字段
        var field = value.GetType().GetField(value.ToString());

        // 获取 DescriptionAttribute 特性
        var attribute = (DescriptionAttribute)field
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault();

        // 返回特性描述或抛出异常
        return attribute?.Description ?? throw new ArgumentOutOfRangeException();
    }

    /// <summary>
    /// 将 UberProgram 转换为 CheckCashStatus
    /// </summary>
    public static checkCashStatus ToCheckCashStatus(string program)
    {
        // 定义映射字典：将 UberProgram 映射到 CheckCashStatus
        var programToStatusMapping = new Dictionary<string, checkCashStatus>
        {
            { UberProgram.GENERAL_BUSINESS.ToValue(), checkCashStatus.UberManagerGeneralAffairs },
            { UberProgram.DOMESTIC_TRIP.ToValue(), checkCashStatus.UberManagerTravel },
            { UberProgram.LATE_NIGHT_OVERTIME.ToValue(), checkCashStatus.UberManagerGeneralAffairs },
            { UberProgram.FULL_SHUTTLE.ToValue(), checkCashStatus.UberGeneralAffairs },
            { UberProgram.DOMESTIC_BUSINESS_TRIP.ToValue(), checkCashStatus.UberManagerTravel },
            { UberProgram.TAIWAN_AIRPORT_SHUTTLE.ToValue(), checkCashStatus.UberManagerTravel },
        };

        // 使用字典映射
        if (programToStatusMapping.TryGetValue(program, out var status))
        {
            return status;
        }

        // 映射失败时抛出异常或返回默认值
        return ERSConsts.checkCashStatus.checkError;
    }
}