using ERS.Entities.Uber;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class UberGroupRepository : EfCoreRepository<ERSDbContext, UberGroup, Guid>, IUberGroupRepository
    {
        public UberGroupRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<UberGroup>> GetUberGroupByConpanyAndSite(string company, string site)
        {
            List<UberGroup> query = await (await GetDbSetAsync()).Where(w => w.company == company).ToListAsync();

            if (!string.IsNullOrWhiteSpace(site)){
                query = query.Where(x => x.site.Contains(site)).ToList();
              
            }

            return query.OrderBy(x => x.seq).ToList();
        }

        public async Task<List<UberGroup>> GetAllUberGroup()
        {
            return await (await GetDbSetAsync()).Where(w => w.enable == true).ToListAsync();
        }

    }
}