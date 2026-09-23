using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IBDVirtualDeptRepository : IRepository<BDVirtualDept, Guid>
    {
        Task<BDVirtualDept> GetBDExpenseDept(string company, string deptid);
        Task<List<BDVirtualDept>> GetBDExpenseDeptByIds(List<Guid?> Ids);
        Task<List<BDVirtualDept>> GetAllVirtualDepts(string company, string deptid);

        Task<List<BDVirtualDept>> GetVirtualDeptsByCompanyAndDeptids(string company, List<string>  deptids);
    }
}