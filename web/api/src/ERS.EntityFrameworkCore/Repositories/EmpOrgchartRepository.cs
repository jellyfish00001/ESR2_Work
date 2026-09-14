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
    public class EmpOrgchartRepository : EfCoreRepository<ERSDbContext, EmpOrgchart, Guid>, IEmpOrgchartRepository
    {
        public EmpOrgchartRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<EmpOrgchart>> GetDeptid(string deptid)
        {
            return (await GetDbSetAsync()).Where(b => b.deptid == deptid).AsNoTracking().ToList();
        }
    }
}
