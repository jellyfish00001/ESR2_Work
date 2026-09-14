using ERS.DTO;
using ERS.DTO.BDAccount;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    public interface IBDBuslineDomainService
    {
        Task<Result<List<BDBuslineDto>>> QueryAllList();
    }
}
