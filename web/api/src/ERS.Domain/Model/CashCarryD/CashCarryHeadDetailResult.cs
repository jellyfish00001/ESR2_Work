using System.Collections.Generic;
using ERS.Common;
using ERS.Entities;

namespace ERS.Model.CashCarry
{
    /// <summary>
    /// 產生 Header 與 Detail 的結果集合。
    /// </summary>
    public class CashCarryHeadDetailResult
    {
        /// <summary>
        /// Header 清單。
        /// </summary>
        public List<CashCarryhead> Heads { get; set; } = new();

        /// <summary>
        /// Detail 清單。
        /// </summary>
        public List<CashCarrydetail> Details { get; set; } = new();
        /// <summary>
        /// 檢核失敗時的結果
        /// </summary>
        public Result<string> FailResult { get; set; } = new();
    }
}