using System.Collections.Generic;
using ERS.Entities;

namespace ERS.Model.CashCarry
{
    /// <summary>
    /// 處理結果類別
    /// </summary>
    public class ProcessResult
    {
        public List<CashCarrydetail> AllNewDetails { get; set; }
        public List<CashCarryhead> HeadsToUpdate { get; set; }
        public bool HasAmountChanged { get; set; }
        public bool HasPostKey50Changed { get; set; }
        public List<(CashDetail detail, decimal oldAdvanceAmount, decimal newAdvanceAmount)> CashDetailsToUpdate { get; set; }
    }

}

