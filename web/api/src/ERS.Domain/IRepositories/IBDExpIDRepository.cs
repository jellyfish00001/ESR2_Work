using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IBDExpIDRepository : IRepository<BDExpID, Guid>
    {
        Task<List<BDExpID>> GetBDExpIDList(string company);
    }
}