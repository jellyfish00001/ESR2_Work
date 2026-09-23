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
    public class EmpOrgCoheadRepository : EfCoreRepository<ERSDbContext, EmpOrgCohead, Guid>, IEmpOrgCoheadRepository
    {
        public EmpOrgCoheadRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<EmpOrgCohead>> GeEmpOrgCoheadList(string deptid)
        {
            return await(await GetDbSetAsync())
                 .Where(w => deptid.Contains(w.deptid))
                 .AsNoTracking()
                 .ToListAsync();
        }
    }
}
