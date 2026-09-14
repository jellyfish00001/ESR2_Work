using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities.Approval;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    /// <summary>
    /// 繳款簽核流程主檔 Repository
    /// </summary>
    public class ArApprovalFlowRepository : EfCoreRepository<ERSDbContext, ArApprovalFlow, Guid>, IArApprovalFlowRepository
    {
        public ArApprovalFlowRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 依單號取得全部流程（依 count／order）
        /// </summary>
        public async Task<List<ArApprovalFlow>> GetByRno(string rno)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.rno == rno)
                .OrderBy(w => w.count)
                .ThenBy(w => w.order)
                .ToListAsync();
        }

        /// <summary>
        /// 依單號與狀態取得流程
        /// </summary>
        public async Task<List<ArApprovalFlow>> GetByRnoAndStatus(string rno, string status)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.rno == rno && w.status == status)
                .OrderBy(w => w.count)
                .ThenBy(w => w.order)
                .ToListAsync();
        }

        /// <summary>
        /// 取得單號目前最大 count
        /// </summary>
        public async Task<decimal> GetMaxCount(string rno)
        {
            List<ArApprovalFlow> list = await (await GetDbSetAsync())
                .Where(w => w.rno == rno)
                .ToListAsync();
            if (list.Count == 0)
            {
                return 0;
            }

            return list.Max(w => w.count);
        }
    }
}
