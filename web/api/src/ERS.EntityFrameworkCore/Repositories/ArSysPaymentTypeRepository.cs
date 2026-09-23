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
    public class ArSysPaymentTypeRepository : EfCoreRepository<ERSDbContext, ArSysPaymentType, Guid>, IArSysPaymentTypeRepository
    {
        public ArSysPaymentTypeRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<ArSysPaymentType>> GetActiveByCodesAsync(List<string> paymentTypeCodes)
        {
            return await (await GetDbSetAsync())
                .Where(type => !type.isdeleted && paymentTypeCodes.Contains(type.payment_type_code))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
