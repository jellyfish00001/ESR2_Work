using ERS.DTO;
using ERS.DTO.BDAccount;
using ERS.IDomainServices;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Services.BDMealArea
{
    public class BDBuslineService : ApplicationService, IBDBuslineService
    {
        private IBDBuslineDomainService _BDBuslineDomainService;
        public BDBuslineService(IBDBuslineDomainService BDBuslineDomainService)
        {
            _BDBuslineDomainService = BDBuslineDomainService;
        }

        public async Task<Result<List<BDBuslineDto>>> QueryAllList()
        {
            return await _BDBuslineDomainService.QueryAllList();
        }
    }
}