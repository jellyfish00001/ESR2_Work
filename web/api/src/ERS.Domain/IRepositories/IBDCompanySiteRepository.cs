
using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IBDCompanySiteRepository : IRepository<BDCompanySite, Guid>
    {
        Task<List<BDCompanySite>> GetBDCompanySiteByCompanyCategory(string companyCategory);
    }
}