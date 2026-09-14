using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class CompanyRepository : EfCoreRepository<ERSDbContext, BDCompanyCategory, Guid>, ICompanyRepository
    {
        public CompanyRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<string> demo()
        {
            return await (await GetDbSetAsync()).Select(i => i.company).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<string> GetStarwith(string company)
        {
            return await (await GetDbSetAsync()).Where(w => w.CompanyCategory == company).Select(w => w.Stwit).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<string> GetArea(string company)
        {
            return await (await GetDbSetAsync()).Where(w => w.CompanyCategory == company).Select(w => w.Area).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<string> GetCurrency(string company)
        {
            return (await GetDbSetAsync()).Where(w => w.CompanyCategory == company).Select(w => w.BaseCurrency).FirstOrDefault();
        }

        public async Task<List<BDCompanyCategory>> GetComInfoByCompany(string company)
        {
            return (await GetDbSetAsync()).Where(w => w.CompanyCategory == company).ToList();
        }

        public async Task<BDCompanyCategory> GetCompanyByCode(string company)
        {
            return (await GetDbSetAsync()).Where(w => w.CompanyCategory == company).FirstOrDefault();
        }

        public async Task<BDCompanyCategory> GetCompanyById(Guid? Id)
        {
            return (await GetDbSetAsync()).Where(w => w.Id == Id).FirstOrDefault();
        }

        public async Task<string> GetCompanySapByCompanyCategory(string companyCategory)
        {
            return (await GetDbSetAsync()).Where(w => w.CompanyCategory == companyCategory).FirstOrDefault()?.CompanySap;
        }
    }
}
