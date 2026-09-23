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
    public class FinreviewRepository : EfCoreRepository<ERSDbContext, FinancialApprover, Guid>, IFinreviewRepository
    {
        public FinreviewRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<IList<FinancialApprover>> GetFinanceByPlant(string company, string plant)
        {
            return await (await GetDbSetAsync()).Where(i => (i.plant == plant || i.plant == "OTHERS") && i.company == company && i.category == "0").AsNoTracking().ToListAsync();
        }

        public async Task<IList<FinancialApprover>> ReadOnlyByCompany(string companys,List<string> stepnames) => await (await GetDbSetAsync()).Where(i => companys==i.company && stepnames.Contains(i.step_name)).AsNoTracking().ToListAsync();

        public async Task<bool> IsAccountantOrNot(string userId)
        {
            bool result = false;
            var query = (await GetDbSetAsync()).Where(w => w.approver_emplid.Contains(userId)).ToList();
            if (query.Count > 0)
            {
                result = true;
            }
            return result;
        }

        public async Task<FinancialApprover> GetFinreviewById(Guid? Id)
        {
            return await (await GetDbSetAsync()).Where(w => w.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<List<FinancialApprover>> GetFinreviewsByIds(List<Guid?> Ids)
        {
            return await (await GetDbSetAsync()).Where(w => Ids.Contains(w.Id)).ToListAsync();
        }

        public async Task<IList<FinancialApprover>> GetCashXFinanceByCompany(string companycode)
        {
            return await (await GetDbSetAsync()).Where(w => w.company == companycode && w.category == "1").AsNoTracking().ToListAsync();
        }

        public async Task<IList<FinancialApprover>> GetFinanceApprover(string company, string plant, string category, string stepName)
        {
            return await (await GetDbSetAsync()).
               Where(w => w.company == company && w.category == category
                  && w.plant.Trim().ToLower() == plant.ToLower()
                   && w.step_name == stepName)
                .AsNoTracking().ToListAsync();
        }
    }
}

