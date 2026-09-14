using System;

namespace ERS.DTO.ArCashCarryDetail
{
    /// <summary>
    /// 繳款入賬明細 Dto
    /// </summary>
    public class ArCashCarrydetailDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 入賬編號
        /// </summary>
        public string CarryNo { get; set; }

        /// <summary>
        /// 入賬頭ID
        /// </summary>
        public Guid CashCarryHeadId { get; set; }

        /// <summary>
        /// 入賬項目
        /// </summary>
        public int CarryItem { get; set; }

        /// <summary>
        /// 序號
        /// </summary>
        public int Seq { get; set; }

        /// <summary>
        /// 項目序號
        /// </summary>
        public int Item { get; set; }

        /// <summary>
        /// 關聯繳款單號
        /// </summary>
        public string Rno { get; set; }

        /// <summary>
        /// 憑證日期
        /// </summary>
        public DateTime? DocDate { get; set; }

        /// <summary>
        /// 過賬日期
        /// </summary>
        public DateTime? PostDate { get; set; }

        /// <summary>
        /// SAP公司代碼
        /// </summary>
        public string CompanySap { get; set; }

        /// <summary>
        /// 基準幣別
        /// </summary>
        public string BaseCurr { get; set; }

        /// <summary>
        /// 匯率
        /// </summary>
        public decimal Rate { get; set; }

        /// <summary>
        /// 參考號
        /// </summary>
        public string Ref { get; set; }

        /// <summary>
        /// 參考1
        /// </summary>
        public string Ref1 { get; set; }

        /// <summary>
        /// 參考2
        /// </summary>
        public string Ref2 { get; set; }

        /// <summary>
        /// 參考3
        /// </summary>
        public string Ref3 { get; set; }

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
        /// 會計科目代碼
        /// </summary>
        public string AcctCode { get; set; }

        /// <summary>
        /// 特別總賬標識
        /// </summary>
        public string SpecGl { get; set; }

        /// <summary>
        /// 本幣金額
        /// </summary>
        public decimal Actamt1 { get; set; }

        /// <summary>
        /// 外幣金額
        /// </summary>
        public decimal Actamt2 { get; set; }

        /// <summary>
        /// 本幣稅額
        /// </summary>
        public decimal? TaxAmt1 { get; set; }

        /// <summary>
        /// 外幣稅額
        /// </summary>
        public decimal? TaxAmt2 { get; set; }

        /// <summary>
        /// 預扣稅類型
        /// </summary>
        public string WTaxTyp { get; set; }

        /// <summary>
        /// 預扣稅代碼
        /// </summary>
        public string WTaxCode { get; set; }

        /// <summary>
        /// 本幣預扣稅額
        /// </summary>
        public decimal? WTaxAmt1 { get; set; }

        /// <summary>
        /// 外幣預扣稅額
        /// </summary>
        public decimal? WTaxAmt2 { get; set; }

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
        /// 文本代碼
        /// </summary>
        public string TxtCode { get; set; }

        /// <summary>
        /// 行文本
        /// </summary>
        public string LineText { get; set; }

        /// <summary>
        /// 成本中心
        /// </summary>
        public string CostCenter { get; set; }

        /// <summary>
        /// 訂單號
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 利潤中心1
        /// </summary>
        public string ProfiCenter1 { get; set; }

        /// <summary>
        /// 利潤中心2
        /// </summary>
        public string ProfiCenter2 { get; set; }

        /// <summary>
        /// 工廠
        /// </summary>
        public string Plant { get; set; }

        /// <summary>
        /// 業務類型
        /// </summary>
        public string BusiTyp { get; set; }

        /// <summary>
        /// 物料部門
        /// </summary>
        public string MtrlDiv { get; set; }

        /// <summary>
        /// 銷售部門
        /// </summary>
        public string SalsDiv { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string CusterCode { get; set; }

        /// <summary>
        /// 終端客戶
        /// </summary>
        public string ECuster { get; set; }

        /// <summary>
        /// 貿易夥伴
        /// </summary>
        public string TradingPartner { get; set; }

        /// <summary>
        /// 資產分配
        /// </summary>
        public string Asinmnt { get; set; }

        /// <summary>
        /// 表單代碼
        /// </summary>
        public string FormCode { get; set; }

        /// <summary>
        /// 過賬項目
        /// </summary>
        public int PstItem { get; set; }

        /// <summary>
        /// 狀態
        /// </summary>
        public string Stat { get; set; }

        /// <summary>
        /// Excel行號
        /// </summary>
        public string ExcelLine { get; set; }

        /// <summary>
        /// 會計人員
        /// </summary>
        public string Acctant { get; set; }

        /// <summary>
        /// 銀行
        /// </summary>
        public string Bank { get; set; }

        /// <summary>
        /// 統一編號
        /// </summary>
        public string UnifyCode { get; set; }

        /// <summary>
        /// 憑證號
        /// </summary>
        public string Certificate { get; set; }

        /// <summary>
        /// 憑證編號
        /// </summary>
        public string DocNo { get; set; }

        /// <summary>
        /// SAP消息
        /// </summary>
        public string SapMessage { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public string cuser { get; set; }

        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime? mdate { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string muser { get; set; }

        /// <summary>
        /// 歷史更新
        /// </summary>
        public string HistoryUpdate { get; set; }
    }
}
