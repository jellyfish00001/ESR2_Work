using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IInvoiceTypeMappingRepository : IRepository<InvoiceTypeMapping, Guid>
    {
        Task<List<InvoiceTypeMapping>> GetAllMappings();
        Task<List<InvoiceTypeMapping>> GetMappingsBySystemId(string systemId);
        Task<InvoiceTypeMapping> GetMapping(string invoiceTypeCode, string externalSystemId);
        Task<string> GetExternalInvoiceTypeCode(string invoiceTypeCode, string externalSystemId);
        Task<InvoiceTypeMapping> GetInternalInvoiceTypeCode(string externalSystemId, string externalInvoiceTypeCode);
        Task<bool> IsMappingExists(string invoiceTypeCode, string externalSystemId);
    }
}
