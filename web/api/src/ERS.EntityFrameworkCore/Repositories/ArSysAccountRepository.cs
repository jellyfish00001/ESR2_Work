using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class ArSysAccountRepository : EfCoreRepository<ERSDbContext, ArSysAccount, Guid>, IArSysAccountRepository
    {
        public ArSysAccountRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<ArSysAccount>> GetAcctcodeByCompany(string company)
        {
            return await (await GetDbSetAsync()).Where(w => w.company == company).ToListAsync();
        }

        public async Task<ArSysAccount> GetArSysAccount(string acctcode, string company)
        {
            return await (await GetDbSetAsync()).Where(w => w.acctcode == acctcode && w.company == company).FirstOrDefaultAsync();
        }
    }
}
