using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class CashCarryfolderRepository : EfCoreRepository<ERSDbContext, CashCarryfolder, Guid>, ICashCarryfolderRepository
    {
        public CashCarryfolderRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<CashCarryfolder>> QueryByCompany(string company)
        {
            return await(await GetDbSetAsync()).Where(w => w.company == company && w.isdeleted == false).ToListAsync();
        }
    }
}
