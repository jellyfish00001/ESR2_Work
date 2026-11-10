using System;

namespace ERS.DTO.ArBankFubon
{
    /// <summary>
    /// 富邦 FTP 明細 Dto
    /// </summary>
    public class ArBankFubonDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 字串內容
        /// </summary>
        public string line_content { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        public DateTime txn_time { get; set; }

        /// <summary>
        /// 虛擬帳號
        /// </summary>
        public string bank_account { get; set; }

        /// <summary>
        /// 入賬金額
        /// </summary>
        public decimal amount { get; set; }

        /// <summary>
        /// 對應 detail
        /// </summary>
        public Guid? ar_payment_detail { get; set; }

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
    }
}
