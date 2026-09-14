using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class BDTaxCategoryRepository : EfCoreRepository<ERSDbContext, BDTaxCategory, Guid>, IBDTaxCategoryRepository
    {
        public BDTaxCategoryRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<BDTaxCategory>> GetByCompanySapAsync(string companySap)
        {
            return await (await GetDbSetAsync())
                .Where(x => x.company_sap == companySap && string.IsNullOrEmpty(x.tax_category))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
