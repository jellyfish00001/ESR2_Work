using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Services;
using ERS.DTO;
using ERS.Entities;

namespace ERS.IDomainServices
{
    public interface ICorporateRegistrationDomainService : IDomainService
    {
        Task<Result<List<CorporateRegistration>>> Search(string unifyNo, string name, int pageIdx, int pageSize);
        Task<Result<bool>> CheckUseInvoice(string sellerTaxNo);
    }
}