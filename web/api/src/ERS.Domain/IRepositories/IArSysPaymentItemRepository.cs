using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArSysPaymentItemRepository : IRepository<ArSysPaymentItem, Guid>
    {
        Task<List<ArSysPaymentItem>> GetEnabledByCompaniesAsync(List<string> companies);

        Task<ArSysPaymentItem> GetModuleByCompanyAndSubjectAsync(string company , string subject);
    }
}
