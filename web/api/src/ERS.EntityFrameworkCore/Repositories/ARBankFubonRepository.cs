
using ERS.Entities.Bank;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class ARBankFubonRepository : EfCoreRepository<ERSDbContext, ArBankFubon, Guid>, IARBankFubonRepository
    {
        public ARBankFubonRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<string>> GetTodayLineContents()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            return (await GetDbSetAsync()).AsNoTracking().Where(x => x.cdate >= today && x.cdate < tomorrow).Select(x => x.line_content).Distinct().ToList();
        }

        public async Task<List<string>> GetByAccountList(List<string> accountList)
        {
            return await (await GetDbSetAsync())
                .AsNoTracking()
                .Where(x => accountList.Contains(x.bank_account))
                .Select(x => x.amount.ToString())
                .ToListAsync();
        }

        public async Task<ArBankFubon> GetByBankAccount(string bankAccount)
        {
            return (await GetDbSetAsync()).AsNoTracking().Where(x => bankAccount.Equals(x.bank_account)).FirstOrDefault();
        }
        
    }
}

