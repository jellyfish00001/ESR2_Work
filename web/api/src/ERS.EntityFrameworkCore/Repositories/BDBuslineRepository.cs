using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class BDBuslineRepository : EfCoreRepository<ERSDbContext, BDBusLine, Guid>, IBDBuslineRepository
    {
        public BDBuslineRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<BDBusLine> GetBusLineNameById(string id) => await (await GetDbSetAsync()).Where(w => w.BuslineId == id).FirstOrDefaultAsync();
    }
}
