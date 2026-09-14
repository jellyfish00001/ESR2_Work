using ERS.DTO;
using ERS.DTO.Employee;
using ERS.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IEmployeeDomainService : IDomainService
    {
        Task<string> GetCompanyCodeAsync(string user);
        //查询返回员工信息
        Task<EmployeeInfo> QueryEmployeeAsync(string user);
        //查询银行卡账号
        Task<Bankinfo> QueryAccount(string userId);
        //模糊查询公司最高主管
        Task<List<EmployeeInfo>> QueryCompany(string user);
        //離職員工模糊查詢
        Task<List<EmployeeInfo>> QueryCompanyResignation(string user);
        //查询组织层次信息
        Task<EmpOrgLv> QueryEmporgLv(string level);
        //组织分类
        Task<SuperCategory> QuerySuperCategory(int categoryid, string category, string company);
        //根據員工ID和公司別查詢銀行資訊
        Task<BankInfoDto> GetBankByEmpIdAndCompany(string userId, string company = null);

        Task SyncDsp();
    }
}
