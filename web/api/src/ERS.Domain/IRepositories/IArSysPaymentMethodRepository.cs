using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArSysPaymentMethodRepository : IRepository<ArSysPaymentMethod, Guid>
    {
        Task<List<ArSysPaymentMethod>> GetActiveByCompanyAsync(string company);
    }
}
