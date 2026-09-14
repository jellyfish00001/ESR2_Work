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
    public class BDVirtualDeptRepository : EfCoreRepository<ERSDbContext, BDVirtualDept, Guid>, IBDVirtualDeptRepository
    {
        public BDVirtualDeptRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<BDVirtualDept> GetBDExpenseDept(string company, string deptid)
        {
            return await (await GetDbSetAsync()).Where(w => w.company == company && w.deptid == deptid).FirstOrDefaultAsync();
        }

        public async Task<List<BDVirtualDept>> GetBDExpenseDeptByIds(List<Guid?> Ids)
        {
            return await (await GetDbSetAsync()).Where(w => Ids.Contains(w.Id)).ToListAsync();
        }

        public async Task<List<BDVirtualDept>> GetAllVirtualDepts(string company, string deptid)
        {
            return await (await GetDbSetAsync()).Where(w => w.company == company && EF.Functions.Like(w.deptid, $"%{deptid}%") && !w.isdeleted).ToListAsync();
        }

        public async Task<List<BDVirtualDept>> GetVirtualDeptsByCompanyAndDeptids(string company, List<string> deptids)
        {
            return await (await GetDbSetAsync()).Where(w => w.company == company && deptids.Contains(w.deptid)).ToListAsync();
        }
    }
}