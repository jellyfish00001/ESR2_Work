using System;
using System.Collections.Generic;

namespace ERS.DTO.ArBankStmt
{
    public class ArBankStmtUpdateStatusParamDto
    {
        /// <summary>
        /// 要更新的記錄 ID 列表
        /// </summary>
        public List<Guid> ids { get; set; } = new List<Guid>();

        /// <summary>
        /// 新狀態 (unposted/posted/exempt)
        /// </summary>
        public string newStatus { get; set; }

        /// <summary>
        /// 帳單類型 (qr/icbc/ccb/unified)
        /// </summary>
        public string stmtType { get; set; }
    }
}
