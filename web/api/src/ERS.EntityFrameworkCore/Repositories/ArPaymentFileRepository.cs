using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ERS.Repositories
{
    public class ArPaymentFileRepository : EfCoreRepository<ERSDbContext, ArPaymentFile, Guid>, IArPaymentFileRepository
    {
        public ArPaymentFileRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 根據繳款單號查詢所有附件，按序號和項目排序
        /// </summary>
        public async Task<List<ArPaymentFile>> GetByRnoAsync(string rno)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<ArPaymentFile>()
                .Where(x => x.rno == rno)
                .OrderBy(x => x.seq)
                .ThenBy(x => x.item)
                .ToListAsync();
        }
    }
}
