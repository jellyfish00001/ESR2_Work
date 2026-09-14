using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.DTO.BDAccount
{
    public interface IBDBuslineService
    {
        Task<Result<List<BDBuslineDto>>> QueryAllList();
    }
}
