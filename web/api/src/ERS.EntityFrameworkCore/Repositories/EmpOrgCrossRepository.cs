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
    public class EmpOrgCrossRepository : EfCoreRepository<ERSDbContext, EmpOrgCross, Guid>, IEmpOrgCrossRepository
    {
        public EmpOrgCrossRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<EmpOrgCross>> GeEmpOrgCrossListByDeptidAndRelationshipOn(string deptid, List<string> relationshipList)
        {
            return await(await GetDbSetAsync())
                 .Where(w => deptid.Contains(w.deptid) && relationshipList.Contains(w.relationship))
                 .AsNoTracking()
                 .ToListAsync();
        }
    }
}
