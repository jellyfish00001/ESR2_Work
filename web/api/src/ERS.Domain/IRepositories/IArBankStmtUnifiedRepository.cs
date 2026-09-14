using ERS.Entities.Bank;
using Volo.Abp.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IRepositories
{
    /// <summary>
    /// Unified Bank Statement Repository Interface
    /// </summary>
    public interface IArBankStmtUnifiedRepository : IRepository<ArBankStmtUnified, Guid>
    {
        /// <summary>
        /// 按單號查詢
        /// </summary>
        Task<ArBankStmtUnified> GetByRnoAsync(string rno);

        /// <summary>
        /// 按狀態查詢多筆記錄
        /// </summary>
        Task<List<ArBankStmtUnified>> GetByStatusAsync(string status, List<string> companylist, string rno);

        /// <summary>
        /// 批量查詢
        /// </summary>
        Task<(List<ArBankStmtUnified> items, int total)> QueryAsync(List<string> companies, string status, string rno, int pageIndex, int pageSize);

        /// <summary>
        /// 批量更新狀態
        /// </summary>
        Task UpdateStatusAsync(List<Guid> ids, string newStatus, string userid);
    }
}
