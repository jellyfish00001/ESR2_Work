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
    public class SDCustomerRepository : EfCoreRepository<ERSDbContext, ArSysSdCustomer, Guid>, ISDCustomerRepository
    {
        public SDCustomerRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task SyncSDCustomerMaster()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_sd_customer_to_ar_sys_sd_customer()"
             );
        }

    }
}