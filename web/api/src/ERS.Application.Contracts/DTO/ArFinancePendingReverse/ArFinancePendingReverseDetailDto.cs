using System;

namespace ERS.DTO.ArFinancePendingReverse
{
    /// <summary>
    /// Reverse 入賬明細列（對齊入賬待簽 Detail 欄位語意）
    /// </summary>
    public class ArFinancePendingReverseDetailDto
    {
        /// <summary>
        /// 申請單號
        /// </summary>
        public string rNo { get; set; }

        /// <summary>
        /// 憑證編號
        /// </summary>
        public string docNo { get; set; }

        /// <summary>
        /// 憑證日期
        /// </summary>
        public DateTime? documentDate { get; set; }

        /// <summary>
        /// 過賬日期
        /// </summary>
        public DateTime? postingDate { get; set; }

        /// <summary>
        /// SAP 公司代碼
        /// </summary>
        public string companyCode { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string currencyKey { get; set; }

        /// <summary>
        /// 匯率
        /// </summary>
        public string exchangeRate { get; set; }

        /// <summary>
        /// 參考號
        /// </summary>
        public string reference { get; set; }

        /// <summary>
        /// 憑證抬頭
        /// </summary>
        public string documentHeaderText { get; set; }

        /// <summary>
        /// 憑證類型
        /// </summary>
        public string documentType { get; set; }

        /// <summary>
        /// 過賬碼
        /// </summary>
        public string postingKey { get; set; }

        /// <summary>
        /// 會計科目
        /// </summary>
        public string accountNumber { get; set; }

        /// <summary>
        /// 特別總賬標識
        /// </summary>
        public string specialGLIndicator { get; set; }

        /// <summary>
        /// 外幣金額
        /// </summary>
        public string amountInDocCurrency { get; set; }

        /// <summary>
        /// 本幣金額
        /// </summary>
        public string amountInLocalCurrency { get; set; }

        /// <summary>
        /// 付款條件
        /// </summary>
        public string paymentTerm { get; set; }

        /// <summary>
        /// 付款方式
        /// </summary>
        public string paymentMethod { get; set; }

        /// <summary>
        /// 基準日期
        /// </summary>
        public DateTime? baselineDate { get; set; }

        /// <summary>
        /// 稅碼
        /// </summary>
        public string taxCode { get; set; }

        /// <summary>
        /// 外幣稅基
        /// </summary>
        public string taxBaseAmount { get; set; }

        /// <summary>
        /// 本幣稅基
        /// </summary>
        public string lcTaxBaseAmount { get; set; }

        /// <summary>
        /// 預扣稅類型
        /// </summary>
        public string withholdingTaxType { get; set; }

        /// <summary>
        /// 預扣稅代碼
        /// </summary>
        public string withholdingTaxCode { get; set; }

        /// <summary>
        /// 預扣稅基（外幣）
        /// </summary>
        public string withholdingTaxBaseAmount { get; set; }

        /// <summary>
        /// 預扣稅額（本幣）
        /// </summary>
        public string withholdingTaxAmount { get; set; }

        /// <summary>
        /// 成本中心
        /// </summary>
        public string costCenter { get; set; }

        /// <summary>
        /// 訂單號
        /// </summary>
        public string order { get; set; }

        /// <summary>
        /// 行文本
        /// </summary>
        public string lineText { get; set; }

        /// <summary>
        /// 資產分配
        /// </summary>
        public string assignmentNumber { get; set; }

        /// <summary>
        /// 利潤中心
        /// </summary>
        public string profitCenter { get; set; }

        /// <summary>
        /// 夥伴利潤中心
        /// </summary>
        public string partnerProfitCenter { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string customerCode { get; set; }

        /// <summary>
        /// 工廠
        /// </summary>
        public string plant { get; set; }

        /// <summary>
        /// 業務類型
        /// </summary>
        public string businessType { get; set; }

        /// <summary>
        /// 終端客戶
        /// </summary>
        public string endCustomer { get; set; }

        /// <summary>
        /// 入賬編號
        /// </summary>
        public string carryNo { get; set; }
    }
}
