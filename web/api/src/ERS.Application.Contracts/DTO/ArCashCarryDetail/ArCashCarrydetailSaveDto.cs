using System;
using System.Collections.Generic;

namespace ERS.DTO.ArCashCarryDetail
{
    /// <summary>
    /// 會計入賬明細存檔（白名單更新／自來源列複製新增／刪除）
    /// </summary>
    public class ArCashCarrydetailSaveDto
    {
        /// <summary>
        /// 既有列白名單欄位更新（null 欄位表示不變更）
        /// </summary>
        public List<ArCashCarrydetailEditDto> Updates { get; set; }

        /// <summary>
        /// 自來源列複製新增
        /// </summary>
        public List<ArCashCarrydetailInsertDto> Inserts { get; set; }

        /// <summary>
        /// 要 soft-delete 的明細 Id
        /// </summary>
        public List<Guid> Deletes { get; set; }
    }
}
