using System;
using System.Collections.Generic;
using ERS.Entities;

namespace ERS.Model.ArCashCarry
{
    /// <summary>
    /// 繳款入賬明細資料模型（共用資訊、繳款明細拆帳號、產出的 ch／cd 與檢核錯誤）
    /// </summary>
    public class ArCashCarryGeneralModel
    {
        /// <summary>
        /// 繳款單號
        /// </summary>
        public string Rno { get; set; }

        /// <summary>
        /// 產生 user Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 公司地區（bd_company_category.area，TW／CN）
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 依地區決定的金額小數位（TW 0、CN 2）
        /// </summary>
        public int AmountDecimals { get; set; }

        /// <summary>
        /// 繳款單頭
        /// </summary>
        public ArPaymentHead Head { get; set; }

        /// <summary>
        /// 繳款事項設定
        /// </summary>
        public ArSysPaymentItem Item { get; set; }

        /// <summary>
        /// 公司資訊（SAP 公司代碼、本位幣、地區）
        /// </summary>
        public BDCompanyCategory CompanyInfo { get; set; }

        /// <summary>
        /// 單據幣別（單內所有明細必須相同）
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// 寫入 ch／cd.rate 的原始匯率
        /// </summary>
        public decimal Rate { get; set; }

        /// <summary>
        /// 換算 actamt2 用的實際匯率
        /// </summary>
        public decimal ActualRate { get; set; }

        /// <summary>
        /// 申請人工號（TW asinmnt）
        /// </summary>
        public string ApplicantEmplid { get; set; }

        /// <summary>
        /// TW 50 會科 order 是否帶 Project Code（遺失賠償／特賣）
        /// </summary>
        public bool UseProjectOrder { get; set; }

        /// <summary>
        /// 繳款明細與其匯款帳號
        /// </summary>
        public List<CarryLine> Lines { get; set; } = new();

        /// <summary>
        /// 產出的入賬主檔（最多 DR、SA 各一筆）
        /// </summary>
        public List<ArCashCarryhead> CarryHeads { get; set; } = new();

        /// <summary>
        /// 產出的入賬明細（全部 ch，依 CashCarryHeadId 區分）
        /// </summary>
        public List<ArCashCarrydetail> CarryDetails { get; set; } = new();

        /// <summary>
        /// 貸方 cd.Id 對應的匯款帳號（貸方 linetext／assignment 取收款年月用）
        /// </summary>
        public Dictionary<Guid, CarryAccount> CreditAccounts { get; set; } = new();

        /// <summary>
        /// 檢核失敗的語系 key 與參數（依發生順序，全部回傳）
        /// </summary>
        public List<(string Key, object[] Args)> Errors { get; } = new();

        /// <summary>
        /// 資料檢核是否通過
        /// </summary>
        public bool IsValid => Errors.Count == 0;

        /// <summary>
        /// 記錄檢核失敗
        /// </summary>
        public void Fail(string key, params object[] args)
        {
            Errors.Add((key, args ?? Array.Empty<object>()));
        }

        /// <summary>
        /// 單筆繳款明細與其匯款帳號
        /// </summary>
        public class CarryLine
        {
            /// <summary>
            /// 繳款明細
            /// </summary>
            public ArPaymentDetail Detail { get; set; }

            /// <summary>
            /// 明細在單內的序號（1 起算，寫入 cd.carritem）
            /// </summary>
            public int CarryItem { get; set; }

            /// <summary>
            /// 文件類型（填單年月與收款年月同月為 DR、跨月為 SA）
            /// </summary>
            public string DocType { get; set; }

            /// <summary>
            /// 匯款帳號與分配金額
            /// </summary>
            public List<CarryAccount> Accounts { get; set; } = new();

            /// <summary>
            /// 溢繳（或舊 IncorrectAmount 且實繳＞應繳）時以富邦實繳入帳並依稅率重算稅金
            /// </summary>
            public bool BookActualAmount { get; set; }
        }

        /// <summary>
        /// 匯款帳號與該帳號分配金額、交易時間
        /// </summary>
        public class CarryAccount
        {
            /// <summary>
            /// 匯款帳號（虛擬帳號）
            /// </summary>
            public string BankAccount { get; set; }

            /// <summary>
            /// 分配金額
            /// </summary>
            public decimal Amount { get; set; }

            /// <summary>
            /// 收款交易時間
            /// </summary>
            public DateTime? TxnTime { get; set; }
        }
    }
}
