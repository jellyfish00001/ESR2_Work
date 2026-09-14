using System;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities.Bank;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class BDVenderCodeRepository : EfCoreRepository<ERSDbContext, BDVenderCode, Guid>, IBDVenderCodeRepository
    {
        public BDVenderCodeRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<string> GetVenderCode(string company, string bank)
        {
            return (await GetDbSetAsync()).Where(w => w.company == company && w.name == bank).Select(w => w.code).FirstOrDefault();
        }
    }
}