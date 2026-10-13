using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArCashCarryheadRepository : IRepository<ArCashCarryhead, Guid>
    {
        /// <summary>
        /// 根據繳款單號查詢 Head 資料 (List)
        /// </summary>
        Task<List<ArCashCarryhead>> GetByRnoAsyncList(List<string> rnos);
        Task<List<ArCashCarryhead>> GetListByRno(string rno);
        Task<List<ArCashCarryhead>> GetListByRef(string rno, string reference);
        /// <summary>
        /// 查詢所有未過帳的 Head 資料
        /// </summary>
        Task<List<ArCashCarryhead>> GetUnpostedList();

        /// <summary>
        /// 根據繳款單號與過帳狀態查詢未過帳的 Head 資料
        /// </summary>
        Task<List<ArCashCarryhead>> GetUnpostedListByRno(string rno, string postStatus);

        /// <summary>
        /// 根據繳款單號與條件過濾查詢 Head 資料
        /// </summary>
        Task<List<ArCashCarryhead>> GetByRnoWithFiltersAsync(
            List<string> rnos,
            string company = null,
            string acctant = null,
            DateTime? startDate = null,
            DateTime? endDate = null);

        /// <summary>
        /// 根據過帳狀態查詢 Head 資料
        /// </summary>
        Task<List<ArCashCarryhead>> SapGetHead(string postStatus);
        /// <summary>
        /// 判斷指定繳款單號的 Head 資料是否全部已過帳
        /// </summary>
        Task<bool> IsPosted(string rno);
        /// <summary>
        /// 調用 SAP 存儲過程 (DR)
        /// </summary>
        Task<bool> CallInsertToSAPProcedure_DR(string rno, string approver,string reference);

        /// <summary>
        /// 調用 SAP 存儲過程 (SA)
        /// </summary>
        Task<bool> CallInsertToSAPProcedure_SA(string rno, string approver,string reference);
    }
}
