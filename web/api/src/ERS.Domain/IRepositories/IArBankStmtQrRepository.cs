using ERS.Entities.Bank;
using Volo.Abp.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IRepositories
{
    /// <summary>
    /// QR Code Bank Statement Repository Interface
    /// </summary>
    public interface IArBankStmtQrRepository : IRepository<ArBankStmtQr, Guid>
    {
        /// <summary>
        /// 按單號查詢
        /// </summary>
        Task<ArBankStmtQr> GetByRnoAsync(string rno);

        /// <summary>
        /// 按狀態查詢多筆記錄
        /// </summary>
        Task<List<ArBankStmtQr>> GetByStatusAsync(string status, List<string> company , string rno);

        /// <summary>
        /// 批量查詢
        /// </summary>
        Task<(List<ArBankStmtQr> items, int total)> QueryAsync(List<string> companies, string status, string rno, int pageIndex, int pageSize);

        /// <summary>
        /// 批量更新狀態
        /// </summary>
        Task UpdateStatusAsync(List<Guid> ids, string newStatus, string userid);

        /// <summary>
        /// 查詢已支付銀行單據（按日期和公司查詢，只取 unposted 狀態 ）
        /// </summary>
        Task<List<ArBankStmtQr>> QueryPaidDocumentsAsync(DateTime paymentDate, string slipCode, string company);

        /// <summary>
        /// 依據 ID 查詢
        /// </summary>
        Task<ArBankStmtQr> GetByidAsync(Guid id);

        /// <summary>
        /// 檔案上傳 Key Value 查詢：回傳資料庫中已存在的工行訂單號
        /// </summary>
        Task<HashSet<string>> GetExistingOrderNosAsync(List<string> orderNos);
    }
}
