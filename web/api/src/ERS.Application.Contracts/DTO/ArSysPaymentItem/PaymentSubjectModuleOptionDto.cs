namespace ERS.DTO.ArSysPaymentItem
{
    /// <summary>
    /// 維護事項客製模組下拉選項
    /// </summary>
    public class PaymentSubjectModuleOptionDto
    {
        /// <summary>
        /// 模組代碼
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 顯示字串（不含代碼）
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 下拉顯示（模組代碼:顯示字串）
        /// </summary>
        public string label { get; set; }
    }
}
