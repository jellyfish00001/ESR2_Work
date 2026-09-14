using System.Collections.Generic;

namespace ERS.DTO.ArBankStmt
{
    public class ArBankStmtQueryParamDto
    {
        /// <summary>
        /// 公司別
        /// </summary>
        public List<string> companyList { get; set; }

        /// <summary>
        /// 帳單類型 (qr/icbc/ccb/unified)
        /// </summary>
        public string stmtType { get; set; }

        /// <summary>
        /// 狀態 (unposted/posted/exempt)
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 單號
        /// </summary>
        public string rno { get; set; }
    }
}
