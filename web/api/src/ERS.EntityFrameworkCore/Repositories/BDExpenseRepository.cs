using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class BDExpenseRepository : EfCoreRepository<ERSDbContext, BDExpense, Guid>, IBDExpenseRepository
    {
        public BDExpenseRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
        public async Task<List<BDExpense>> GetExpenseCodes()
        {
            return (await GetDbSetAsync())
                .OrderBy(b => b.ExpenseName)
                .ToList();
        }

        public async Task<BDExpense> GetExpenseByCode(string expenseCode)
        {
            return await (await GetDbSetAsync())
                .Where(b => b.ExpenseCode == expenseCode)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<string> GetExpenseNameByCodeAndArea(string expenseCode, string area)
        {
            if (string.IsNullOrWhiteSpace(expenseCode))
            {
                return string.Empty;
            }

            string normalizedArea = (area ?? string.Empty).Trim().ToUpperInvariant();

            var query = (await GetDbSetAsync())
                .AsNoTracking()
                .Where(b => b.ExpenseCode == expenseCode);

            // CN/TW/VN 有對應欄位；其餘地區先使用預設 ExpenseName
            return normalizedArea switch
            {
                "CN" => await query.Select(b => (b.ExpenseNameZhcn ?? b.ExpenseName)).FirstOrDefaultAsync(),
                "TW" => await query.Select(b => (b.ExpenseNameZhtw ?? b.ExpenseName)).FirstOrDefaultAsync(),
                "VN" => await query.Select(b => (b.ExpenseNameVn ?? b.ExpenseName)).FirstOrDefaultAsync(),
                "MX" or "MY" or "PH" or "SG" or "US" => await query.Select(b => b.ExpenseName).FirstOrDefaultAsync(),
                _ => await query.Select(b => b.ExpenseName).FirstOrDefaultAsync(),
            };
        }
    }
}
