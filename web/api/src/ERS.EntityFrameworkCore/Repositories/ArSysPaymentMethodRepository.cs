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
    public class ArSysPaymentMethodRepository : EfCoreRepository<ERSDbContext, ArSysPaymentMethod, Guid>, IArSysPaymentMethodRepository
    {
        public ArSysPaymentMethodRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<ArSysPaymentMethod>> GetActiveByCompanyAsync(string company)
        {
            return await (await GetDbSetAsync())
            .Where(method => !method.isdeleted && method.company == company)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
