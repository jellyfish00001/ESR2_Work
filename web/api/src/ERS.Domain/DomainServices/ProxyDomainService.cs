using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ApprovalProxy;
using ERS.DTO.Proxy;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class ProxyDomainService : CommonDomainService, IProxyDomainService
    {
        private IProxyRepository _ProxyRepository;
        private IObjectMapper _ObjectMapper;
        private ICompanyRepository _CompanyRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        public ProxyDomainService(
            IProxyRepository ProxyRepository,
            IObjectMapper ObjectMapper,
            ICompanyRepository CompanyRepository,
            IEmployeeInfoRepository EmployeeInfoRepository
        )
        {
            _ProxyRepository = ProxyRepository;
            _ObjectMapper = ObjectMapper;
            _EmployeeInfoRepository = EmployeeInfoRepository;
            _CompanyRepository = CompanyRepository;
        }

        //查詢代理人設定清單
        public async Task<Result<List<ProxyDto>>> GetProxyList(string userId)
        {
            // 初始化返回結果
            Result<List<ProxyDto>> result = new Result<List<ProxyDto>>();

            // 是否有工號
            if (string.IsNullOrEmpty(userId))
            {
                result.status = 2;
                result.message = L["ProxyList-EmptyEmplid"];
                return result;
            }

            // 透過工號去查找代理資料
            List<ApprovalProxy> proxylist = await _ProxyRepository.GetProxyListById(userId);
            if (proxylist == null || !proxylist.Any())
            {
                // 如果查詢結果為空，返回空結果
                result.status = 1;
                result.message = L["ProxyList-Empty"];
                result.data = new List<ProxyDto>();
                return result;
            }

            // AutoMapper 映射
            List<ProxyDto> proxyDtos = _ObjectMapper.Map<List<ApprovalProxy>, List<ProxyDto>>(proxylist);

            // 返回結果
            result.status = 1;
            result.message = L["ProxyList-Success"];
            result.data = proxyDtos;
            return result;
        }

        // 刪除代理人
        public async Task<Result<string>> DeleteProxy(List<Guid?> ids, string userId)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            if (string.IsNullOrEmpty(userId))
            {
                result.message = L["ProxyList-EmptyEmplid"];
                return result;
            }

            var requestedIds = ids?.Where(id => id.HasValue).Distinct().ToList() ?? new List<Guid?>();
            if (requestedIds.Count == 0)
            {
                result.message = L["DeleteFail"] + ": " + L["Proxy-DataNotExist"];
                return result;
            }

            var query = await _ProxyRepository.GetProxyListByIds(requestedIds, userId);
            if (query.Count == requestedIds.Count)
            {
                await _ProxyRepository.DeleteManyAsync(query);
                result.status = 1;
                result.message = L["DeleteSuccess"];
                return result;
            }
            result.message = L["DeleteFail"] + ": " + L["Proxy-DataNotExist"];
            result.total = query.Count;
            return result;
        }

        // 新增代理人
        public async Task<Result<string>> AddProxy(AddProxyDto request, string userId)
        {
            Result<string> result = new Result<string>();
            if (String.IsNullOrEmpty(request.proxyid))
            {
                result.status = 2;
                result.message = L["Proxy-EmptyEmplid"];
                return result;
            }

            if (request.proxyid == userId)
            {
                result.status = 2;
                result.message = L["Proxy-SomeEmplid"];
                return result;
            }

            var empCompany = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => w.emplid == userId).Select(s => s.company).AsNoTracking().FirstOrDefault();
            EmployeeInfo employeeInfoReques = await _EmployeeInfoRepository.QueryByEmplid(userId);
            EmployeeInfo employeeInfoProxy = await _EmployeeInfoRepository.QueryByEmplid(request.proxyid);
            ApprovalProxy proxyCash = new ApprovalProxy()
            {
                system = request.system,
                requesid = userId,
                RequesName = employeeInfoReques?.name ?? string.Empty,
                proxyid = request.proxyid,
                ProxyName = employeeInfoProxy?.name ?? string.Empty,
                sdate = AdjustToStartOfDay(request.sdate),
                edate = AdjustToEndOfDay(request.edate),
                cdate = System.DateTime.Now,
                cuser = userId,
                isproxy = true,
                company = empCompany
            };
            await _ProxyRepository.InsertAsync(proxyCash);
            result.message = L["AddSuccess"];
            return result;
        }

        //查詢可代理人員清單
        public async Task<Result<List<ProxyPeopleDto>>> GetProxyPeopleList(string information)
        {
            // 初始化返回結果
            Result<List<ProxyPeopleDto>> result = new Result<List<ProxyPeopleDto>>();

            // 模糊查詢員工
            List<EmployeeInfo> proxypeople = await _EmployeeInfoRepository.QueryByEmplidOrEngName(information);
            if (proxypeople == null || !proxypeople.Any())
            {
                result.status = 1;
                result.message = L["ProxyPeopleList-Empty"];
                result.data = new List<ProxyPeopleDto>();
                return result;
            }

            // AutoMapper 映射
            List<ProxyPeopleDto> proxypeopleDtos = new List<ProxyPeopleDto>();
            foreach (var proxy in proxypeople)
            {
                ProxyPeopleDto dto = _ObjectMapper.Map<EmployeeInfo, ProxyPeopleDto>(proxy);
                proxypeopleDtos.Add(dto);
            }

            // 返回結果
            result.status = 1;
            result.message = L["ProxyPeopleList-Success"];
            result.data = proxypeopleDtos;
            return result;
        }

        // 更改代理人狀態
        public async Task<Result<string>> EditIsProxy(EditIsProxyDto request, string userId)
        {
            Result<string> result = new Result<string>();

            // 查詢是否有代理資訊
            ApprovalProxy proxyData = await _ProxyRepository.GetProxyById(request.Id);
            if (proxyData == null)
            {
                result.status = 2;
                result.message = L["ProxyList-EmptyEmplid"];
                return result;
            }

            proxyData.isproxy = request.isproxy;
            proxyData.mdate = System.DateTime.Now;
            proxyData.muser = userId;
            await _ProxyRepository.UpdateAsync(proxyData);
            result.message = L["SaveSuccessMsg"];
            return result;
        }

        /// <summary>
        /// 取得當前使用者所代理的工號清單
        /// </summary>
        public async Task<List<string>> GetProxyEmplids(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return new List<string>();
            return await _ProxyRepository.GetProxy(userId);
        }

        // 调整 sdate 为当天 "00:00:00.000"
        public DateTime AdjustToStartOfDay(string dateString)
        {
            DateTime parsedDate;
            if (DateTime.TryParse(dateString, out parsedDate))
            {
                return parsedDate.Date;
            }
            throw new Exception("Invalid sdate format");
        }

        // 辅助方法：调整 edate 为当天 "23:59:59.999"
        public DateTime AdjustToEndOfDay(string dateString)
        {
            DateTime parsedDate;
            if (DateTime.TryParse(dateString, out parsedDate))
            {
                return parsedDate.Date.AddDays(1).AddMilliseconds(-1);
            }
            throw new Exception("Invalid edate format");
        }
    }
}