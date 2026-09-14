using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IBDContactWindowRepository : IRepository<BDContactWindow, Guid>
    {
        Task<List<BDContactWindow>> QueryByEmplidOrEngName(string keyword);
        Task<List<string>> QueryEmailByCompany(string company);
    }
}
