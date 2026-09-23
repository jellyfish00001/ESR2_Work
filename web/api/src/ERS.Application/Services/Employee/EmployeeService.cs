﻿using ERS.Application.Contracts.DTO.Communication;
using ERS.Application.Contracts.DTO.Employee;
using ERS.Application.Contracts.DTO.Emporg;
using ERS.DTO;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Application.Services
{
    public class EmployeeService : ApplicationService, IEmployeeService
    {
        private IEmployeeDomainService _EmployeeDomainService;
        private ICompanyDomainService _CompanyDomainService;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IEmporgService _emporgService;
        private IProxyDomainService _ProxyDomainService;

        public EmployeeService(IEmployeeDomainService EmployeeDomainService,
        ICompanyDomainService CompanyDomainService, IEmporgService emporgService, IEmployeeInfoRepository employeeInfoRepository,
        IProxyDomainService ProxyDomainService)
        {
            _EmployeeDomainService = EmployeeDomainService;
            _CompanyDomainService = CompanyDomainService;
            _emporgService = emporgService;
            _EmployeeInfoRepository = employeeInfoRepository;
            _ProxyDomainService = ProxyDomainService;
        }
                public async Task<List<EmployeeCompany>> QueryEmployeeCompany(string user)
        {
            List<EmployeeCompany> list = new List<EmployeeCompany>();
            if (user == null)
            {
                return list;
            }
            List<EmployeeInfo> employees = await _EmployeeDomainService.QueryCompany(user);
            employees.ForEach(b => list.Add(new EmployeeCompany { emplid = b.emplid, name = b.name, ename = b.name_a }));
            return list;
        }

        public async Task<List<EmployeeCompany>> QueryEmployeeResignation(string user)
        {
            List<EmployeeCompany> list = new List<EmployeeCompany>();
            if (user == null)
            {
                return list;
            }

            List<EmployeeInfo> employees = await _EmployeeDomainService.QueryCompanyResignation(user);
            employees.ForEach(b => list.Add(new EmployeeCompany { emplid = b.emplid, name = b.name, ename = b.name_a }));
            return list;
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
            EmployeeInfo employee = await _EmployeeDomainService.QueryEmployeeAsync(user);
            if (employee == null) return employeeDto;
            //查询PJccode是否存在
            employeeDto.emplid = employee.emplid;
            employeeDto.deptid = employee.deptid;
            employeeDto.cname = employee.name;
            employeeDto.ename = employee.name_a;
            employeeDto.email = employee.email_address_a;
            employeeDto.phone = employee.phone_a;
            employeeDto.isaccount = await _EmployeeDomainService.QueryAccount(user) != null; ;
            BDCompanyCategory company = await _CompanyDomainService.GetCompany(employee.company);
            if (company == null) return employeeDto;
            return employeeDto;
        }
        //查询返回主管所属类别
        public async Task<Result<Categoryname>> QuerySuperCategory(string userId, string category, string company)
        {
            Result<Categoryname> result = new Result<Categoryname>();
            EmployeeInfo employee = await _EmployeeDomainService.QueryEmployeeAsync(userId);
            EmpOrgLv empOrgLv = await _EmployeeDomainService.QueryEmporgLv(employee.supv_lvl_id.ToString());
            if (empOrgLv == null)
            {
                result.data = null;
                result.status = 2;
                result.message = "The category of company top supervisor ID --" + userId + "-- is null,need use Company code --" + employee.company + "-- check SUPERCATEGORY table.";
                return result;
            }
            Categoryname categoryname = new Categoryname();
            SuperCategory superCategory = await _EmployeeDomainService.QuerySuperCategory(empOrgLv.seq, category, company);
            categoryname.budget = superCategory == null ? 0 : superCategory.budget;
            categoryname.categoryid = superCategory == null ? 0 : superCategory.categoryid;
            categoryname.categoryname = superCategory?.categoryname;
            result.data = categoryname;
            return result;
        }
        //依据人数判断总预算
        //txtcustnum客户参加 & txtwistnum公司参加
        public BudgetAmountDto Countbudget(int txtcustnum, int txtwistnum, decimal budget)
        {
            BudgetAmountDto budgetAmount = new BudgetAmountDto();
            decimal Amount = 0;
            if (txtcustnum == 1)
            {
                if (txtwistnum <= 2)
                {
                    Amount = (txtcustnum + txtwistnum) * budget;
                }
                else
                {
                    Amount = (2 + txtcustnum) * budget;
                }
            }
            else
            {
                if (txtwistnum <= txtcustnum)
                {
                    Amount = (txtcustnum + txtwistnum) * budget;
                }
                else
                {
                    Amount = (2 * txtcustnum) * budget;
                }
            }
            budgetAmount.Budget = Amount;
            if (txtcustnum == 1)
            {
                if (txtwistnum <= 2)
                {
                    budgetAmount.Stat = true;
                }
                else
                {
                    budgetAmount.Stat = false;
                }
            }
            else if (txtcustnum > 1)
            {
                if (txtwistnum <= txtcustnum)
                {
                    budgetAmount.Stat = true;
                }
                else
                {
                    budgetAmount.Stat = false;
                }
            }
            return budgetAmount;
        }
        public async Task<Result<List<string>>> GetPlantListByCompany(string company)
        {
            Result<List<string>> result = new();
            if (string.IsNullOrEmpty(company))
                {
                    result.message = "公司代码不能为空";
                    result.data = new List<string>();
                    return result;
                }

                var plants = await _EmployeeInfoRepository.GetPlantByCompany(company);
                result.data = plants ?? new List<string>();
                result.message = "查询成功";
            
            return result;

        }
    }
}
