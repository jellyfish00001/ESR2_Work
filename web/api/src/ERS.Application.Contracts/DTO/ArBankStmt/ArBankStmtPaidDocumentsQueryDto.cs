namespace ERS.DTO.ArBankStmt
{
    /// <summary>
    /// 查詢已支付銀行單據的參數 DTO
    /// 用於支付單據編輯時，根據支付方式查詢相應的已支付銀行單據
    /// </summary>
    public class ArBankStmtPaidDocumentsQueryDto
    {
        /// <summary>
        /// 支付方式 (QR / REMIT)
        /// </summary>
        public string PaymentMethod { get; set; }

        /// <summary>
        /// 支付日期 (YYYY-MM-DD 格式)
        /// </summary>
        public string PaymentDate { get; set; }

        /// <summary>
        /// 支付人名稱 (可選，用於模糊匹配)
        /// </summary>
        public string PayerName { get; set; }

        /// <summary>
        /// 公司代碼
        /// </summary>
        public string Company { get; set; }

        /// <summary>
        /// 個人支付編碼  QR
        /// </summary>
        public string slipCode { get; set; }
    }
}
