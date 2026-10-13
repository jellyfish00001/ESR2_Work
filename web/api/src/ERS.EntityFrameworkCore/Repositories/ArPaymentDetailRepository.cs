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
    public class ArPaymentDetailRepository : EfCoreRepository<ERSDbContext, ArPaymentDetail, Guid>, IArPaymentDetailRepository
    {
        public ArPaymentDetailRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 根據繳款單號查詢所有明細，按行號排序
        /// </summary>
        public async Task<List<ArPaymentDetail>> GetByRnoAsync(string rno)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<ArPaymentDetail>()
                .Where(x => x.rno == rno)
                .OrderBy(x => x.line_no)
                .ToListAsync();
        }

        public async Task<List<ArPaymentDetail>> GetByRnosAsync(List<string> rnos)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<ArPaymentDetail>()
                .Where(x => rnos.Contains(x.rno))
                .OrderBy(x => x.line_no)
                .ToListAsync();
        }
    }
}
