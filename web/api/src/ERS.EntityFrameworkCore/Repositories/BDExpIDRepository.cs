using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class BDExpIDRepository : EfCoreRepository<ERSDbContext, BDExpID, Guid>, IBDExpIDRepository
    {
        public BDExpIDRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<BDExpID>> GetBDExpIDList(string company)
        {
            return await (await GetDbSetAsync()).Where(e => e.company == company).AsNoTracking().ToListAsync();
        }
    }
}