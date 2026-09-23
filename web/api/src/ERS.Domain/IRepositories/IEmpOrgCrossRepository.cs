using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IEmpOrgCrossRepository : IRepository<EmpOrgCross, Guid>
    {
        Task<List<EmpOrgCross>> GeEmpOrgCrossListByDeptidAndRelationshipOn(string deptid,List<string> relationshipList);
    }
}
