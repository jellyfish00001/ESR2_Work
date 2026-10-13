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
    public class PubAirflowBarcodeRepository : EfCoreRepository<ERSDbContext, PubAirflowBarcode, Guid>, IPubAirflowBarcodeRepository
    {
        public PubAirflowBarcodeRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task SyncMobileBarcode()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_ar_sys_barcode_to_pub_airflow_barcode()"
             );
        }
        
    }
}