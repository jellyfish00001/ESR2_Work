using System;
using System.Collections.Generic;

namespace ERS.DTO.ArBankStmt
{
    public class ArBankStmtDto
    {
        public List<ArBankStmtCcbQueryDto> ArBankStmtCc { get; set; }

        public List<ArBankStmtIcbcQueryDto> ArBankStmtIcbe { get; set; }

        public List<ArBankStmtQrQueryDto> ArBankStmtQr { get; set; }

        public List<ArBankStmtUnifiedQueryDto> ArBankStmtUnified { get; set; }
    }
}
