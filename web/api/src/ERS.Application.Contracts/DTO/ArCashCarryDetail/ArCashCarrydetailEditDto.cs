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
        /// 客戶代碼
        /// </summary>
        public string CusterCode { get; set; }

        /// <summary>
        /// 交易夥伴
        /// </summary>
        public string TradingPartner { get; set; }

        /// <summary>
        /// 行項目文字
        /// </summary>
        public string LineText { get; set; }

        /// <summary>
        /// 指派
        /// </summary>
        public string Asinmnt { get; set; }

        /// <summary>
        /// 成本中心
        /// </summary>
        public string CostCenter { get; set; }

        /// <summary>
        /// 內部訂單
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 利潤中心
        /// </summary>
        public string ProfiCenter1 { get; set; }
    }
}
