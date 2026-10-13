
using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IBDCompanyCategoryRepository : IRepository<BDCompanyCategory, Guid>
    {
        Task<string> QueryAreaByCompany(string company);

        Task<string> QueryStwitCompany(string company);

        Task<List<BDCompanyCategory>> QueryTimeZoneByCompany(string company);
        Task<List<string>> QueryCompanyByArea(string area);
        Task<List<string>> getCompaniesByArea(string area);
    }
}