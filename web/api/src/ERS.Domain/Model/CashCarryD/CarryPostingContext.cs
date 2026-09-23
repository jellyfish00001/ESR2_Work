using System;
using System.Collections.Generic;
using ERS.Entities;

namespace ERS.Model.CashCarry
{
    /// <summary>
    /// 入帳明細與表頭之 PostDate、DocDate、BasLinDate、linetext 調整之共用輸入（單一 model，避免多參數傳遞）。
    /// </summary>
    public sealed class CarryPostingContext
    {
        public CashCarryhead CarryHead { get; set; }
        public CashCarrydetail CarryDetail { get; set; }
        public BDCompanyCategory Company { get; set; }
        public IReadOnlyList<CashDetail> CashDetails { get; set; }
        public IReadOnlyList<Invoice> Invoices { get; set; }
        public string ExpenseFormCode { get; set; }
        public DateTime? PostSapTime { get; set; }
        public bool IsSalary { get; set; }
        public bool IsExp54 { get; set; }
    }
}
