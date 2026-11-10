using System.Collections.Generic;

namespace ERS.DTO.ArCashCarryDetail
{
    /// <summary>
    /// 繳款單檢視頁入賬明細區域（主檔明細與操作權限）
    /// </summary>
    public class ArCashCarryViewDto
    {
        /// <summary>
        /// 入賬主檔（含明細，依 seq 排序）
        /// </summary>
        public List<ArCashCarryheadDto> Heads { get; set; } = new List<ArCashCarryheadDto>();

        /// <summary>
        /// 是否可檢視入賬明細區域
        /// </summary>
        public bool CanView { get; set; }

        /// <summary>
        /// 是否可編輯白名單欄位
        /// </summary>
        public bool CanEdit { get; set; }

        /// <summary>
        /// 是否可重產入賬明細
        /// </summary>
        public bool CanRegenerate { get; set; }

        /// <summary>
        /// 表頭客戶代碼（acctcode=42180000 時帶入 custercode 用）
        /// </summary>
        public string CustomerCode { get; set; }
    }
}
