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
    public class BDAllowedDeptRepository : EfCoreRepository<ERSDbContext, BDAllowedDept, Guid>, IBDAllowedDeptRepository
    {
        public BDAllowedDeptRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<BDAllowedDept>> GetBDAllowedDeptByCompany(string company)
        {
            return await(await GetDbSetAsync()).Where(w => w.company == company).ToListAsync();
        }

        public async Task<List<BDAllowedDept>> GetBDAllowedDeptByCompanyAndDeptid(string company, string deptid)
        {
            return await (await GetDbSetAsync()).Where(b => b.company.Contains(company.ToUpper()) && b.deptid.Contains(deptid.ToUpper())).AsNoTracking().OrderBy(b => b.deptid).Take(10).ToListAsync();
        }

        public async Task<BDAllowedDept> GetBDExpenseDept(string company, string deptid)
        {
            return await (await GetDbSetAsync()).Where(w => w.company == company && w.deptid == deptid).FirstOrDefaultAsync();
        }

        public async Task<List<BDAllowedDept>> GetBDExpenseDeptByIds(List<Guid?> Ids)
        {
            return await (await GetDbSetAsync()).Where(w => Ids.Contains(w.Id)).ToListAsync();
        }

        public async Task<List<BDAllowedDept>> GetBDExpenseDeptList(string company)
        {
            return await (await GetDbSetAsync()).Where(w => w.company == company).ToListAsync();
        }
    }
}