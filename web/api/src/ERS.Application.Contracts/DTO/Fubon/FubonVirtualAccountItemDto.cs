namespace ERS.DTO.Fubon
{
    /// <summary>
    /// 富邦虛擬帳號與 TWQRP 組裝結果（單筆）
    /// </summary>
    public class FubonVirtualAccountItemDto
    {
        /// <summary>
        /// 16 碼虛擬帳號
        /// </summary>
        public string BankAccount { get; set; }

        /// <summary>
        /// 此帳號對應繳款金額（逾 3 萬拆帳後的單筆）
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 組成繳款人識別碼後 6 碼的流水
        /// </summary>
        public int BankAcctSeq { get; set; }

        /// <summary>
        /// 規則 M 檢查碼（1 碼）
        /// </summary>
        public string CheckDigit { get; set; }

        /// <summary>
        /// 可開啟富邦 App 轉帳的 TWQRP 字串
        /// </summary>
        public string TwqrpPayload { get; set; }
    }
}
