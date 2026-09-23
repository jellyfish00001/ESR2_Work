using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    public interface ISDCustomerDomainService : IDomainService
    {
        Task SDCustomerSync();
    }
}