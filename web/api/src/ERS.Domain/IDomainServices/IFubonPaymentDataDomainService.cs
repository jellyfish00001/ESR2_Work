using ERS.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IFubonPaymentDataDomainService : IDomainService
    {
        Task FubonPaymentDataSync();

    }
}