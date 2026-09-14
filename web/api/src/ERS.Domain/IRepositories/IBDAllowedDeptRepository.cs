using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IBDAllowedDeptRepository : IRepository<BDAllowedDept, Guid>
    {
        Task<BDAllowedDept> GetBDExpenseDept(string company, string deptid);
        Task<List<BDAllowedDept>> GetBDExpenseDeptByIds(List<Guid?> Ids);
        Task<List<BDAllowedDept>> GetBDAllowedDeptByCompany(string company);
        Task<List<BDAllowedDept>> GetBDAllowedDeptByCompanyAndDeptid(string company, string deptid);
        Task<List<BDAllowedDept>> GetBDExpenseDeptList(string company);
    }
}