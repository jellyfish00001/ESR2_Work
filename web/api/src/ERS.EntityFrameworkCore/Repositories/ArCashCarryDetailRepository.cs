using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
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
    public class ArCashCarryDetailRepository : EfCoreRepository<ERSDbContext, ArCashCarrydetail, Guid>, IArCashCarryDetailRepository
    {
        public ArCashCarryDetailRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 依據 CarryNo 查詢 Detail
        /// </summary>
        public async Task<List<ArCashCarrydetail>> GetByCarryNoAsyncList(List<string> carryno)
        {
            return await (await GetDbSetAsync())
                .Where(w => carryno.Contains(w.CarryNo))
                .ToListAsync();
        }

        /// <summary>
        /// 依據 CarryNo 查詢 Detail
        /// </summary>
        public async Task<List<ArCashCarrydetail>> GetByCarryHeadIdAsyncList(Guid? headId)
        {
            if (!headId.HasValue)
            {
                return new List<ArCashCarrydetail>();
            }

            return await (await GetDbSetAsync())
                .Where(w => w.CashCarryHeadId == headId)
                .OrderBy(d => d.CarryNo)
                .ThenBy(d => d.Seq)
                .ThenBy(d => d.Item)
                .ToListAsync();
        }
        public async Task<List<ArCashCarrydetail>> GetListByCashHeadId(Guid cashHeadId)
        {
            return await (await GetDbSetAsync()).AsTracking()
                .Where(w => w.CashCarryHeadId == cashHeadId && !w.isdeleted)
                .ToListAsync();
        }

        public async Task<List<ArCashCarrydetail>> GetListByRnoAndRef(string rno, string reference)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.Rno == rno && w.Ref == reference && !w.isdeleted)
                .ToListAsync();
        }

        public async Task<List<ArCashCarrydetail>> GetListByCarryNosAndRnoAsync(List<string> carryNos, string rno)
        {
            if (carryNos == null || carryNos.Count == 0)
            {
                return new List<ArCashCarrydetail>();
            }

            return await (await GetDbSetAsync())
                .Where(w => carryNos.Contains(w.CarryNo) && w.Rno == rno && !w.isdeleted)
                .ToListAsync();
        }
    }
}
