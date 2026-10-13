using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using ERS.Entities;

namespace ERS.IRepositories
{
    public interface IEmployeeInfoRepository : IRepository<EmployeeInfo, Guid>
    {
        //模糊查询員工；根據工號或者英文名
        Task<List<EmployeeInfo>> QueryByEmplidOrEngName(string keyword);
        Task<bool> EmpIsExist(string emplid);

        Task<EmployeeInfo> QueryByEmail(string email);

        Task<EmployeeInfo> QueryByEmplid(string emplid);

        // 查询离职员工信息 (未離職)
        Task<EmployeeInfo> QueryByEmplidTermination(string emplid);

        Task<EmployeeInfo> QueryByCname(string cname);

        Task<string> GetNameByEmplid(string emplid);
        Task<List<string>> GetPlantByCompany(string company);
        Task<string> GetEmplidByEmailAndName(string mail,string name);

        Task<string> GetCompanyCodeByUser(string emplid);

        Task<List<EmployeeInfo>> QueryByEmplids(List<string> emplids);

        Task<string> GetMangerIdByEmplid(string emplid);
        Task<List<string>> GetEmailByUser(IList<string> emplids);

        Task<bool> IsApproverResigned(string emplid);

        // 根據CompantSap獲取上個月入職人員
        Task<List<EmployeeInfo>> GetLastMonthNewEmpByCompanySap(string companySap);

        Task SyncEmployee();
        Task SyncEmpOrg();
        Task SyncCostCenter();
        Task SyncCohead();
        Task SyncCross();
        Task SyncTreelevel();
        Task SyncPjcode();
        Task SyncExrate();
        Task SyncCompany();
        Task SyncHoliday();
        Task SyncVCFCode();
        Task SyncBusLine();

        Task<List<EmployeeInfo>> QueryByEmplidLs(List<string> emplidLs);

    }
}

