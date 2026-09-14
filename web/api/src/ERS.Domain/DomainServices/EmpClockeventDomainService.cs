using ERS.DTO;
using ERS.DTO.EmpClockevent;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
using System.Collections.Generic;

namespace ERS.DomainServices
{
    public class EmpClockeventDomainService : CommonDomainService, IEmpClockeventDomainService
    {
        private IEmpClockeventRepository _EmpClockeventRepository;
        private IObjectMapper _ObjectMapper;
        public EmpClockeventDomainService(
            IEmpClockeventRepository EmpClockeventRepository,
            IObjectMapper ObjectMapper)
        {
            _EmpClockeventRepository = EmpClockeventRepository;
            _ObjectMapper = ObjectMapper;
        }
        public async Task<Result<EmpClockeventDto>> GetEmplidClock(string userId, string baselineDate)
        {
            Result<EmpClockeventDto> result = new();

            // 確認使用者存在
            if (userId == null)
            {
                return ResultHelper.Error(result, L["NoDataFound"]);
            }

            // 查詢使用者
            var data = await _EmpClockeventRepository.GetEmplidClock(userId, baselineDate);
            if (data == null)
            {
                return ResultHelper.Error(result, L["NoDataFound"]);
            }

            // AutoMap
            EmpClockeventDto dataDto = _ObjectMapper.Map<EmpClockevent, EmpClockeventDto>(data);
            return ResultHelper.Success(result.data = dataDto);
        }

        public async Task<Result<List<EmpClockeventDto>>> GetEmplidClockList(string userId, string baselineDate, string previousDate)
        {
            Result<List<EmpClockeventDto>> result = new();

            // 確認使用者存在
            if (userId == null)
            {
                return ResultHelper.Error(result, L["NoDataFound"]);
            }
            

            // 查詢使用者當日跟昨日資料
            var todayData = await _EmpClockeventRepository.GetEmplidClock(userId, baselineDate);
            var yesterdayData = await _EmpClockeventRepository.GetEmplidClock(userId, previousDate);

            List<EmpClockeventDto> list = new();
            if (todayData != null)
            {
                list.Add(_ObjectMapper.Map<EmpClockevent, EmpClockeventDto>(todayData));
            }
            if (yesterdayData != null)
            {
                list.Add(_ObjectMapper.Map<EmpClockevent, EmpClockeventDto>(yesterdayData));
            }

            return ResultHelper.Success(list);
        }
    }
}
