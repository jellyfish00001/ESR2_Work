namespace ERS.DTO.ArBankStmt
{
    /// <summary>
    /// 對賬單 Excel 上傳未儲存的資料列說明
    /// </summary>
    public class ArBankStmtUploadErrorDto
    {
        /// <summary>
        /// Excel 列號（與 Excel 左側列號一致，標題列為 1）
        /// </summary>
        public int rowNumber { get; set; }

        /// <summary>
        /// 錯誤類型：DuplicateInFile（檔案內 Key 重複）、DuplicateInDb（資料庫已存在相同 Key）、
        /// InvalidFieldCount（欄位數不足）、ParseError（資料無法解析）
        /// </summary>
        public string errorType { get; set; }

        /// <summary>
        /// 重複的 Key 值（僅 Key 重複類型有值）
        /// </summary>
        public string keyValue { get; set; }

        /// <summary>
        /// 與之重複的檔案內第一筆 Excel 列號（僅 DuplicateInFile 有值）
        /// </summary>
        public int? duplicateOfRowNumber { get; set; }
    }
}
