using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Services;
using ERS.DTO;
namespace ERS.IDomainServices
{
    public interface ICashHeadDomainService : IDomainService
    {
        Task<Result<List<CashHead>>> GetCashHeadsByUser(Request<string> parameters, string userId);
    }
}