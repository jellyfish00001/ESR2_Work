using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class InvoiceTypeMappingRepository : EfCoreRepository<ERSDbContext, InvoiceTypeMapping, Guid>, IInvoiceTypeMappingRepository
    {
        public InvoiceTypeMappingRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<InvoiceTypeMapping>> GetAllMappings()
        {
            return await (await GetDbSetAsync())
                .Where(x => !x.isdeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<InvoiceTypeMapping>> GetMappingsBySystemId(string systemId)
        {
            return await (await GetDbSetAsync())
                .Where(x => x.ExternalSystemId == systemId && !x.isdeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<InvoiceTypeMapping> GetMapping(string invoiceTypeCode, string externalSystemId)
        {
            return await (await GetDbSetAsync())
                .Where(x => x.InvoiceTypeCode == invoiceTypeCode && 
                       x.ExternalSystemId == externalSystemId && 
                       !x.isdeleted)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<string> GetExternalInvoiceTypeCode(string invoiceTypeCode, string externalSystemId)
        {
            var mapping = await (await GetDbSetAsync())
                .Where(x => x.InvoiceTypeCode == invoiceTypeCode && 
                       x.ExternalSystemId == externalSystemId && 
                       !x.isdeleted)
                .AsNoTracking()
                .FirstOrDefaultAsync();
                
            return mapping?.ExternalInvoiceTypeCode;
        }

        public async Task<InvoiceTypeMapping> GetInternalInvoiceTypeCode(string externalSystemId, string externalInvoiceTypeCode)
        {
            var mapping = await (await GetDbSetAsync())
                .Where(x => x.ExternalInvoiceTypeCode == externalInvoiceTypeCode && 
                       x.ExternalSystemId == externalSystemId && 
                       !x.isdeleted)
                .AsNoTracking()
                .FirstOrDefaultAsync();
                
            return mapping;
        }

        public async Task<bool> IsMappingExists(string invoiceTypeCode, string externalSystemId)
        {
            return await (await GetDbSetAsync())
                .AnyAsync(x => x.InvoiceTypeCode == invoiceTypeCode && 
                          x.ExternalSystemId == externalSystemId && 
                          !x.isdeleted);
        }
    }
}
