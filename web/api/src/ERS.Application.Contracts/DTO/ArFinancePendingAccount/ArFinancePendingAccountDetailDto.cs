using System;

namespace ERS.DTO.ArFinancePendingAccount
{
    /// <summary>
    /// 入賬明細列（對齊報銷 Detail 欄位語意）
    /// </summary>
    public class ArFinancePendingAccountDetailDto
    {
        /// <summary>
        /// 序號
        /// </summary>
        public int? Seq { get; set; }

        /// <summary>
        /// 項目序號
        /// </summary>
        public int? Item { get; set; }

        /// <summary>
        /// 申請單號
        /// </summary>
        public string Rno { get; set; }

        /// <summary>
        /// 憑證編號
        /// </summary>
        public string DocNo { get; set; }

        /// <summary>
        /// 憑證日期
        /// </summary>
        public DateTime? DocDate { get; set; }

        /// <summary>
        /// 過賬日期
        /// </summary>
        public DateTime? PostDate { get; set; }

        /// <summary>
        /// SAP 公司代碼
        /// </summary>
        public string CompanySap { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string BaseCurr { get; set; }

        /// <summary>
        /// 匯率
        /// </summary>
        public decimal? Rate { get; set; }

        /// <summary>
        /// 參考號
        /// </summary>
        public string Ref { get; set; }

        /// <summary>
        /// 憑證抬頭
        /// </summary>
        public string DocHead { get; set; }

        /// <summary>
        /// 憑證類型
        /// </summary>
        public string DocTyp { get; set; }

        /// <summary>
        /// 過賬碼
        /// </summary>
        public string PostKey { get; set; }

        /// <summary>
        /// 會計科目
        /// </summary>
        public string AcctCode { get; set; }

        /// <summary>
        /// 特別總賬標識
        /// </summary>
        public string SpecGl { get; set; }

        /// <summary>
        /// 外幣金額
        /// </summary>
        public string Actamt2 { get; set; }

        /// <summary>
        /// 本幣金額
        /// </summary>
        public string Actamt1 { get; set; }

        /// <summary>
        /// 付款條件
        /// </summary>
        public string PayTerm { get; set; }

        /// <summary>
        /// 付款方式
        /// </summary>
        public string PayTyp { get; set; }

        /// <summary>
        /// 基準日期
        /// </summary>
        public DateTime? BasLinDate { get; set; }

        /// <summary>
        /// 稅碼
        /// </summary>
        public string TxtCode { get; set; }

        /// <summary>
        /// 外幣稅基
        /// </summary>
        public string TaxAmt2 { get; set; }

        /// <summary>
        /// 本幣稅基
        /// </summary>
        public string TaxAmt1 { get; set; }

        /// <summary>
        /// 預扣稅類型
        /// </summary>
        public string WTaxTyp { get; set; }

        /// <summary>
        /// 預扣稅代碼
        /// </summary>
        public string WTaxCode { get; set; }

        /// <summary>
        /// 預扣稅基（外幣）
        /// </summary>
        public string WTaxAmt2 { get; set; }

        /// <summary>
        /// 預扣稅額（本幣）
        /// </summary>
        public string WTaxAmt1 { get; set; }

        /// <summary>
        /// 成本中心
        /// </summary>
        public string CostCenter { get; set; }

        /// <summary>
        /// 訂單號
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 行文本
        /// </summary>
        public string LineText { get; set; }

        /// <summary>
        /// 資產分配
        /// </summary>
        public string Asinmnt { get; set; }

        /// <summary>
        /// 利潤中心
        /// </summary>
        public string ProfiCenter1 { get; set; }

        /// <summary>
        /// 夥伴利潤中心
        /// </summary>
        public string ProfiCenter2 { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string CusterCode { get; set; }

        /// <summary>
        /// 工廠
        /// </summary>
        public string Plant { get; set; }

        /// <summary>
        /// 業務類型
        /// </summary>
        public string BusiTyp { get; set; }

        /// <summary>
        /// 終端客戶
        /// </summary>
        public string ECuster { get; set; }

        /// <summary>
        /// 入賬編號
        /// </summary>
        public string CarryNo { get; set; }

        /// <summary>
        /// Sap 訊息
        /// </summary>
        public string SapMessage { get; set; }

        /// <summary>
        /// 入賬項次，區分不同 ar_payment_detail
        /// </summary>
        public int? CarryItem { get; set; }

        /// <summary>
        /// 參考號 1
        /// </summary>
        public string Ref1 { get; set; }

        /// <summary>
        /// 參考號 2
        /// </summary>
        public string Ref2 { get; set; }

        /// <summary>
        /// 參考號 3
        /// </summary>
        public string Ref3 { get; set; }

        /// <summary>
        /// 物料部門
        /// </summary>
        public string MtrlDiv { get; set; }

        /// <summary>
        /// 銷售部門
        /// </summary>
        public string SalsDiv { get; set; }

        /// <summary>
        /// 交易夥伴
        /// </summary>
        public string TradingPartner { get; set; }

        /// <summary>
        /// 表單代碼
        /// </summary>
        public string FormCode { get; set; }

        /// <summary>
        /// SAP PNAME
        /// </summary>
        public string Pname { get; set; }

        /// <summary>
        /// SAP LIEYI
        /// </summary>
        public string Lieyi { get; set; }

        /// <summary>
        /// SAP ZLHYD
        /// </summary>
        public string Zlhyd { get; set; }

        /// <summary>
        /// 入賬會計
        /// </summary>
        public string Acctant { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        public string Company { get; set; }
    }
}
