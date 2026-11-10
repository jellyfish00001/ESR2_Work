using ERS.Entities.Bank;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    /// <summary>
    /// ICBC Bank Statement Repository Interface
    /// </summary>
    public interface IArBankStmtIcbcRepository : IRepository<ArBankStmtIcbc, Guid>
    {
        /// <summary>
        /// 按單號查詢
        /// </summary>
        Task<ArBankStmtIcbc> GetByRnoAsync(string rno);

        /// <summary>
        /// 按狀態查詢多筆記錄
        /// </summary>
        Task<List<ArBankStmtIcbc>> GetByStatusAsync(string status, List<string> companylist, string rno);

        /// <summary>
        /// 批量查詢
        /// </summary>
        Task<(List<ArBankStmtIcbc> items, int total)> QueryAsync(List<string> companies, string status, string rno, int pageIndex, int pageSize);

        /// <summary>
        /// 批量更新狀態
        /// </summary>
        Task UpdateStatusAsync(List<Guid> ids, string newStatus, string userid);

        /// <summary>
        /// 查詢已支付銀行單據（按日期、公司和支付人名稱查詢 ， 只取 unposted 狀態）
        /// </summary>
        Task<List<ArBankStmtIcbc>> QueryPaidDocumentsAsync(DateTime paymentDate, string company, string payerName = null);

        /// <summary>
        /// 檔案上傳 Key Value 查詢：回傳資料庫中已存在的 company + txnTime（分）+ balance 組合 Key（見 ArBankStmtKeyBuilder.Icbc）
        /// </summary>
        Task<HashSet<string>> GetExistingTxnTimeBalanceKeysAsync(List<ArBankStmtIcbc> items);
    }
}
