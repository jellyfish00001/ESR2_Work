using ERS.Application.Contracts.DTO.Communication;
using ERS.Application.Contracts.DTO.Employee;
using ERS.Application.Contracts.DTO.EmployeeInfo;
using ERS.Application.Contracts.DTO.Emporg;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Application.Services
{
    public class EmployeeInfoService : ApplicationService, IEmployeeInfoService
    {
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private ICompanyDomainService _CompanyDomainService;
        private IEmporgService _emporgService;
        private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        private IBankinfoRepository _baninfoRepository;
        private IProxyDomainService _ProxyDomainService;

        public EmployeeInfoService(
            IEmployeeInfoRepository EmployeeInfoRepository,
            ICompanyDomainService CompanyDomainService,
            IEmporgService emporgService,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IBankinfoRepository bankinfoRepository,
            IProxyDomainService ProxyDomainService
            )
        {
            _EmployeeInfoRepository = EmployeeInfoRepository;
            _CompanyDomainService = CompanyDomainService;
            _emporgService = emporgService;
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _baninfoRepository = bankinfoRepository;
            _ProxyDomainService = ProxyDomainService;
        }

        public async Task<EmployeeDto> GetEmployeeAsync(string user)
        {
            EmployeeDto employeeDto = await QueryEmployeeAsync(user);
            var proxyEmplids = await _ProxyDomainService.GetProxyEmplids(user);
            employeeDto.proxylist = proxyEmplids ?? new List<string>();
            employeeDto.alluserid = new List<string>();
            if (!string.IsNullOrEmpty(employeeDto.emplid))
            {
                employeeDto.alluserid.Add(employeeDto.emplid);
            }
            if (employeeDto.proxylist != null && employeeDto.proxylist.Count > 0)
            {
                employeeDto.alluserid.AddRange(employeeDto.proxylist);
            }
            return employeeDto;
        }


        public async Task<EmployeeDto> QueryEmployeeAsync(string user)
        {
            EmployeeDto employeeDto = new EmployeeDto();
            //查询返回员工信息
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(user);
            if (employeeInfo == null) return employeeDto;

            //查询PJccode是否存在
            employeeDto.emplid = employeeInfo.emplid;
            employeeDto.deptid = employeeInfo.deptid;
            employeeDto.cname = employeeInfo.name;
            employeeDto.ename = employeeInfo.name_a;
            employeeDto.email = employeeInfo.email_address_a;
            employeeDto.phone = employeeInfo.phone_a;
            employeeDto.isaccount = await _baninfoRepository.GetBankByEmpId(user) != null;
            employeeDto.company = employeeInfo.company;

            return employeeDto;
        }
        public async Task<List<EmployeeInfoDto>> GetEmployeeInfos(string keyword)
        {
            Console.WriteLine("keyword: " + keyword);
            Console.WriteLine("get data: " + await _EmployeeInfoRepository.QueryByEmplidOrEngName(keyword));

            return (await _EmployeeInfoRepository.QueryByEmplidOrEngName(keyword)).Select(s => new EmployeeInfoDto
            {
                emplid = s.emplid,
                name = s.name,
                nameA = s.name_a,
                deptid = s.deptid,
                company = s.company,
            }).ToList();
        }
    }
}
