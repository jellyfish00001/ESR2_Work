using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IEmpOrgchartRepository : IRepository<EmpOrgchart, Guid>
    {
        Task<List<EmpOrgchart>> GetDeptid(string deptid);
    }
}
