namespace ERS.DTO.Invoice
{
    public class CheckInvoiceDto
    {
        /// <summary>
        /// 是否為PDF
        /// </summary>
        public bool isFilePDF { get; set; } = false;

        /// <summary>
        /// 是否存在發票池
        /// </summary>
        public bool isPaInvoicing { get; set; } = false;

        /// <summary>
        /// 是否與發票池信息匹配
        /// </summary>
        public bool isMachiningPaInvoic { get; set; } = false;

        /// <summary>
        /// 是否為異常發票
        /// </summary>
        public bool isErrorInvoic { get; set; } = false;

        /// <summary>
        /// 是否有預知金
        /// </summary>
        public bool isHaveCash3 { get; set; } = false;

        /// <summary>
        /// 是否財務簽核 (2.0 前期要求都需要簽)
        /// </summary>
        public bool isFinancialSigin { get; set; } = true;

        /// <summary>
        /// 是否紙本單據
        /// </summary>
        public bool isPaper { get; set; } = false;
        
    }
}