using System;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
namespace ERS.Repositories
{
    public class SubBankinfoRepository : EfCoreRepository<ERSDbContext, SubBankinfo, Guid>, ISubBankinfoRepository
    {
        public SubBankinfoRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task SyncBankinfo()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_bankinfo_to_bankinfo()"
             );
        }

        public async Task TruncateSubBankinfo()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlRawAsync("TRUNCATE TABLE sub_bankinfo");
        }
        public async Task<SubBankinfo> GetSubBankInfoByEmplid(string emplid)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.SubBankinfo.Where(x => x.emplid == emplid).FirstOrDefaultAsync();
        }

    }
}