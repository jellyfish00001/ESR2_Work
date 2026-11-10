using System;

namespace ERS.DTO.ArCashCarryDetail
{
    /// <summary>
    /// 會計編輯入賬明細（僅白名單欄位，null 表示不變更）
    /// </summary>
    public class ArCashCarrydetailEditDto
    {
        /// <summary>
        /// 入賬明細 Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 文件日期
        /// </summary>
        public DateTime? DocDate { get; set; }

        /// <summary>
        /// 過帳日期
        /// </summary>
        public DateTime? PostDate { get; set; }

        /// <summary>
        /// 記帳碼
        /// </summary>
        public string PostKey { get; set; }

        /// <summary>
        /// 會計科目
        /// </summary>
        public string AcctCode { get; set; }

        /// <summary>
        /// 原幣金額
        /// </summary>
        public decimal? Actamt1 { get; set; }

        /// <summary>
        /// 本位幣金額
        /// </summary>
        public decimal? Actamt2 { get; set; }

        /// <summary>
        /// 稅碼
        /// </summary>
        public string TxtCode { get; set; }

        /// <summary>
        /// 稅基（原幣）
        /// </summary>
        public decimal? TaxAmt1 { get; set; }

        /// <summary>
        /// 稅基（本位幣）
        /// </summary>
        public decimal? TaxAmt2 { get; set; }

        /// <summary>
        /// 成本中心
        /// </summary>
        public string CostCenter { get; set; }

        /// <summary>
        /// 行項目文字
        /// </summary>
        public string LineText { get; set; }

        /// <summary>
        /// 指派
        /// </summary>
        public string Asinmnt { get; set; }

        /// <summary>
        /// 利潤中心
        /// </summary>
        public string ProfiCenter1 { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string CusterCode { get; set; }

        /// <summary>
        /// 交易夥伴
        /// </summary>
        public string TradingPartner { get; set; }
    }
}
