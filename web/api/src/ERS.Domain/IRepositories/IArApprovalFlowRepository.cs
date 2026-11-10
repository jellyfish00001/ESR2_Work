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
        /// 依單號取得最新一輪（最大 count）流程，排序同 GetByRno
        /// </summary>
        Task<List<ArApprovalFlow>> GetCurrentCountByRno(string rno);

        /// <summary>
        /// 依單號與狀態取得流程
        /// </summary>
        Task<List<ArApprovalFlow>> GetByRnoAndStatus(string rno, string status);

        /// <summary>
        /// 取得單號目前最大 count
        /// </summary>
        Task<decimal> GetMaxCount(string rno);

        /// <summary>
        /// 根據 步驟 & 簽核狀態 & 簽核人員查詢
        /// </summary>
        Task<List<ArApprovalFlow>> GetFlowByStepNameAndStepCount(string status, string stepname, string aassignedemplid, string rno);

        /// <summary>
        /// 根據 rnolist 並過濾步驟
        /// </summary>
        Task<List<ArApprovalFlow>> GetFlowRnoListCount(string status, string stepname, string aassignedemplid, List<string> rno);

        /// <summary>
        /// 簽核人過濾公司別
        /// </summary>
        Task<List<string>> GetCompanyListByEmplid(string approveremplid);

        /// <summary>
        /// 可簽核人過濾公司別
        /// </summary>
        Task<List<string>> GetCompanyListByEmplidAndStatus(string aassignedemplid , List<string> status);
    }
}
