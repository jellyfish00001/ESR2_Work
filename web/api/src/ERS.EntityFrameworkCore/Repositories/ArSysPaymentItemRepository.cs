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
    public class ArSysPaymentItemRepository : EfCoreRepository<ERSDbContext, ArSysPaymentItem, Guid>, IArSysPaymentItemRepository
    {
        public ArSysPaymentItemRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<ArSysPaymentItem>> GetEnabledByCompaniesAsync(List<string> companies)
        {
            return await (await GetDbSetAsync())
                .Where(item => item.isenable == "Y" && companies.Contains(item.company))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ArSysPaymentItem> GetModuleByCompanyAndSubjectAsync(string company, string subject)
        {
            return await (await GetDbSetAsync())
                .Where(item => item.isenable == "Y" && item.company == company && item.payment_subject == subject)
                .FirstOrDefaultAsync();
        }
    }
}
