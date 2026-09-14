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
    public class BDCompanySiteRepository : EfCoreRepository<ERSDbContext, BDCompanySite, Guid>, IBDCompanySiteRepository
    {
        public BDCompanySiteRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<BDCompanySite>> GetBDCompanySiteByCompanyCategory(string companyCategory)
        {
            return (await GetDbSetAsync()).Where(b => b.CompanyCategory == companyCategory).AsNoTracking().ToList();
        }
    }
}