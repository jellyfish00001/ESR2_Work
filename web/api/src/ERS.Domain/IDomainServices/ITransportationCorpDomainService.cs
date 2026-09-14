using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Services;
using ERS.DTO;
using ERS.DTO.TransportationCorp;

namespace ERS.IDomainServices
{
    public interface ITransportationCorpDomainService : IDomainService
    {
        Task<Result<List<TransportationCorpDto>>> Search(string unifiedNo, string name, int pageIndex, int pageSize);

        Task<Result<List<TransportationCorpDto>>> GetAllData(string invType);
    }
    
}
