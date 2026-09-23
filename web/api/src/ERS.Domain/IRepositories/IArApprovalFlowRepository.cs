using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities.Approval;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    /// <summary>
    /// 繳款簽核流程主檔 Repository
    /// </summary>
    public interface IArApprovalFlowRepository : IRepository<ArApprovalFlow, Guid>
    {
        /// <summary>
        /// 依單號取得全部流程（依 count／order）
        /// </summary>
        Task<List<ArApprovalFlow>> GetByRno(string rno);

        /// <summary>
        /// 依單號與狀態取得流程
        /// </summary>
        Task<List<ArApprovalFlow>> GetByRnoAndStatus(string rno, string status);

        /// <summary>
        /// 取得單號目前最大 count
        /// </summary>
        Task<decimal> GetMaxCount(string rno);
    }
}
