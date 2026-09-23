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
    public class ArPaymentProjectRepository : EfCoreRepository<ERSDbContext, ArPaymentProject, Guid>, IArPaymentProjectRepository
    {
        public ArPaymentProjectRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 根據繳款單號查詢所有明細，按行號排序
        /// </summary>
        public async Task<List<ArPaymentProject>> GetProjectsByRnoAsync(string rno)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<ArPaymentProject>()
                .Where(x => x.rno == rno)
                .OrderBy(x => x.line_no)
                .ToListAsync();
        }
    }
}
