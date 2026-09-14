using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class DFcostcenterRepository : EfCoreRepository<ERSDbContext, DFcostcenter>, IDFcostcenterRepository
    {
        public DFcostcenterRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<bool> checkCostcenterStatus(string costcenter)
        {
            var pattern = $"%{costcenter}%";
            return await (await GetDbSetAsync()).AsNoTracking().AnyAsync(w => EF.Functions.Like(w.kostl, pattern));
        }

        public async Task<IEnumerable<DFcostcenter>> QueryVagues(string kostl)
        {
            return await(await GetDbSetAsync()).Where(b =>  b.kostl.Contains(kostl.ToUpper())).AsNoTracking().OrderBy(b => b.kostl).Take(100).ToListAsync();
        }
    }
}