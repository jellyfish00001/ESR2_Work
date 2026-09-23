using ERS.DTO;
using ERS.DTO.BDAccount;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class BDBuslineDomainService : CommonDomainService, IBDBuslineDomainService
    {
        private IObjectMapper _objectMapper;
        private IBDBuslineRepository _bDBuslineRepository;

        public BDBuslineDomainService(
            IObjectMapper ObjectMapper,
            IBDBuslineRepository bDBuslineRepository)
        {
            _objectMapper = ObjectMapper;
            _bDBuslineRepository = bDBuslineRepository;
        }

        public async Task<Result<List<BDBuslineDto>>> QueryAllList()
        {
            Result<List<BDBuslineDto>> result = new();
            var datalist = (await _bDBuslineRepository.WithDetailsAsync()).Where(w => w.type == "N").ToList();
            List<BDBuslineDto> fileData = _objectMapper.Map<List<BDBusLine>, List<BDBuslineDto>>(datalist);

            return ResultHelper.Success(fileData);
        }
    }
}
