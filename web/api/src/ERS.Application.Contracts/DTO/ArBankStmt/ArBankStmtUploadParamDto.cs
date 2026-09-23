using System;
using Microsoft.AspNetCore.Http;

namespace ERS.DTO.ArBankStmt
{
    public class ArBankStmtUploadParamDto
    {
        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 帳單類型 (qr/icbc/ccb/unified)
        /// </summary>
        public string stmtType { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 上傳的 Excel 文件
        /// </summary>
        public IFormFile file { get; set; }
    }
}
