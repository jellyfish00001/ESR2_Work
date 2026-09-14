using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class EmpClockeventRepository : EfCoreRepository<ERSDbContext, EmpClockevent, Guid>, IEmpClockeventRepository
    {
        public EmpClockeventRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
        public async Task<EmpClockevent> GetEmplidClock(string emplid, string baselineDate) => await (await GetDbSetAsync()).Where(b => b.emplid == emplid && b.baseline_date == baselineDate).AsNoTracking().FirstOrDefaultAsync();
        
    }
}

