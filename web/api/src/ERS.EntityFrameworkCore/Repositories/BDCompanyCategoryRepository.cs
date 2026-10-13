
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

    public class BDCompanyCategoryRepository : EfCoreRepository<ERSDbContext, BDCompanyCategory, Guid>, IBDCompanyCategoryRepository
    {
        public BDCompanyCategoryRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<string> QueryAreaByCompany(string company)
        {
            return await (await GetDbSetAsync()).Where(i => i.company == company).AsNoTracking().Select(i => i.Area).FirstOrDefaultAsync();
        }
        public async Task<string> QueryStwitCompany(string company)
        {
            return await (await GetDbSetAsync()).Where(i => i.company == company).AsNoTracking().Select(i => i.Stwit).FirstOrDefaultAsync();
        }

        public async Task<List<BDCompanyCategory>> QueryTimeZoneByCompany(string company)
        {
            return  (await GetDbSetAsync()).Where(i => i.company == company).ToList();
        }
        public async Task<List<string>> QueryCompanyByArea(string area)
        {
            return  (await GetDbSetAsync()).Where(i => i.Area == area).Select(i => i.company).Distinct().ToList();
        }

        public async Task<List<string>> getCompaniesByArea(string area)
        {
            return (await GetDbSetAsync()).Where(x => x.Area == area).Select(c => c.CompanyCategory).ToList();
        }
    }
}
