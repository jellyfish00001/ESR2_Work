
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

        Task<string> QueryBaseCurrencyCompany(string company);

        Task<BDCompanyCategory> QueryCompany(string company);

        /// <summary>
        /// 依公司別（bd_company_category.company）取 company_sap
        /// </summary>
        Task<string> QueryCompanySap(string company);

        Task<List<BDCompanyCategory>> QueryTimeZoneByCompany(string company);
        Task<List<BDCompanyCategory>> QueryTimeZoneByCompanyList(List<string> companys);

        Task<List<string>> QueryCompanyByArea(string area);
        Task<List<string>> getCompaniesByArea(string area);
    }
}