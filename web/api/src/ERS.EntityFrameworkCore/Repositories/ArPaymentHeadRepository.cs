using System;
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
    public class ArPaymentHeadRepository : EfCoreRepository<ERSDbContext, ArPaymentHead, Guid>, IArPaymentHeadRepository
    {
        public ArPaymentHeadRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 根據繳款單號查詢 Head 資料
        /// </summary>
        public async Task<ArPaymentHead> GetByRnoAsync(string rno)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<ArPaymentHead>()
                .FirstOrDefaultAsync(x => x.rno == rno);
        }
    }
}
