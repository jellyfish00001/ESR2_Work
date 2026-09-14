using ERS.DTO;
using ERS.DTO.BDContactWindow;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class BDContactWindowDomainService : CommonDomainService, IBDContactWindowDomainService
    {
        private IBDContactWindowRepository _BDContactWindowRepository;
        private IObjectMapper _ObjectMapper;
        public BDContactWindowDomainService(
            IBDContactWindowRepository BDContactWindowRepository,
            IObjectMapper ObjectMapper
        )
        {
            _BDContactWindowRepository = BDContactWindowRepository;
            _ObjectMapper = ObjectMapper;
        }

        //查詢代理人設定清單
        public async Task<Result<List<ContactWindowDto>>> GetContactWindowPeopleList(Request<ContactWindowDto> request)
        {
            // 判斷分頁參數的合法性，如果非法則使用預設值
            int pageIndex = Math.Max(request.pageIndex, 1);
            int pageSize = Math.Max(request.pageSize, 10);

            // 預設抓取所有列表並進行篩選 (若條件不符合則跳過篩選)
            var query = (await _BDContactWindowRepository.WithDetailsAsync())
                .WhereIf(request.data?.companyList?.Any() == true, w => request.data.companyList.Contains(w.company))
                .WhereIf(!string.IsNullOrWhiteSpace(request.data?.emplid), w => request.data.emplid.Contains(w.emplid))
                .ToList();

            // 分頁
            int total = query.Count;  // 總資料筆數
            var pagedData = query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            // 使用 AutoMapper 映射分頁後的數據
            var peopleListDtos = _ObjectMapper.Map<List<BDContactWindow>, List<ContactWindowDto>>(pagedData);

            // 包裝返回結果
            return new Result<List<ContactWindowDto>>()
            {
                data = peopleListDtos,
                total = total
            };
        }
    }
}