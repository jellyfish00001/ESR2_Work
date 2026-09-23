using System;
using System.Collections.Generic;
using ERS.DTO;
using ERS.Entities;

namespace ERS.Model.CashCarry
{
    /// <summary>
    /// 驗證資料結果類別
    /// </summary>
    public class ValidationData
    {
        public Result<string> ErrorResult { get; set; }
        public List<CashCarryhead> CarryHeads { get; set; }
        public BDCompanyCategory Company { get; set; }
        public bool IsSalary { get; set; }
        public List<CashDetail> CashDetails { get; set; }
        public Dictionary<Guid, CashCarrydetail> ExistingDetailDict { get; set; }

        /// <summary>
        /// 入賬 Head Id 對應的傳票序號（CashCarrydetail.seq），同 rno 下 seq 與 ref 一對一；CarryItem 為單據明細序號，勿與 seq 混淆
        /// </summary>
        public Dictionary<Guid, int> HeadIdToSeq { get; set; }

        /// <summary>
        /// 報銷單代碼
        /// </summary>
        public string ExpenseFormCode { get; set; }

        /// <summary>
        /// 同 RNO 發票明細
        /// </summary>
        public List<Invoice> Invoices { get; set; }

        public bool IsValid => ErrorResult == null;
    }
}

