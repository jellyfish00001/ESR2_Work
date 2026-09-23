using ERS.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IDFcostcenterRepository : IRepository<DFcostcenter>
    {
        Task<bool> checkCostcenterStatus(string costcenter);
        //模糊查询costcenter
        Task<IEnumerable<DFcostcenter>> QueryVagues(string kostl);

    }
}
