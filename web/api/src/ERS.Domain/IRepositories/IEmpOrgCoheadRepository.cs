using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IEmpOrgCoheadRepository : IRepository<EmpOrgCohead, Guid>
    {
        Task<List<EmpOrgCohead>> GeEmpOrgCoheadList(string deptid);
    }
}
