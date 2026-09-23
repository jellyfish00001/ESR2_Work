using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArSysPaymentTypeRepository : IRepository<ArSysPaymentType, Guid>
    {
        Task<List<ArSysPaymentType>> GetActiveByCodesAsync(List<string> paymentTypeCodes);
    }
}
