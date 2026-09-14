using ERS.DTO;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.DTO.TransportationCorp;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class TransportationCorpDomainService : CommonDomainService, ITransportationCorpDomainService
    {
        private IObjectMapper _iObjectMapper;
        private readonly ITransportationCorpRepository _transportationCorpRepository;

        public TransportationCorpDomainService(ITransportationCorpRepository transportationCorpRepository, IObjectMapper iObjectMapper)
        {
            _transportationCorpRepository = transportationCorpRepository;
            _iObjectMapper = iObjectMapper;
        }

        public async Task<Result<List<TransportationCorpDto>>> Search(string unifiedNo, string name, int pageIndex, int pageSize)
        {
            var query = (await _transportationCorpRepository.WithDetailsAsync())
                .WhereIf(!string.IsNullOrEmpty(unifiedNo), x => x.unifiedNo.Contains(unifiedNo))
                .WhereIf(!string.IsNullOrEmpty(name), x => x.name.Contains(name))
                .ToList();

            List<TransportationCorpDto> res = _iObjectMapper.Map<IList<TransportationCorp>, IList<TransportationCorpDto>>(query).ToList();

            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            int count = res.Count;
            Result<List<TransportationCorpDto>> result = new Result<List<TransportationCorpDto>>()
            {
                data = new List<TransportationCorpDto>()
            };
            result.data = res.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = count;
            return result;
        }

        public async Task<Result<List<TransportationCorpDto>>> GetAllData(string invType)
        {
            var query = (await _transportationCorpRepository.WithDetailsAsync()).
                                 WhereIf(!string.IsNullOrEmpty(invType),x => invType.Contains(x.invType))
                                 .OrderBy(x => x.name == "其他" ? 1 : 0)   // "其他"放到最後面
                                 .ThenBy(x => x.name)                      // 同一鍵內再依 name 排序
                                 .ToList();
            List<TransportationCorpDto> res = _iObjectMapper.Map<IList<TransportationCorp>, IList<TransportationCorpDto>>(query).ToList();
            Result<List<TransportationCorpDto>> result = new Result<List<TransportationCorpDto>>()
            {
                data = res,
                total = res.Count
            };

            return result;
        }
    }
}
