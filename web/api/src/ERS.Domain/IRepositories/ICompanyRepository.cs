using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface ICompanyRepository : IRepository<BDCompanyCategory, Guid>
    {
        Task<string> demo();
        Task<string> GetStarwith(string company);
        Task<string> GetCurrency(string company);
        Task<List<BDCompanyCategory>> GetComInfoByCompany(string company);
        Task<BDCompanyCategory> GetCompanyByCode(string company);
        Task<BDCompanyCategory> GetCompanyById(Guid? Id);
        Task<string> GetCompanySapByCompanyCategory(string companyCategory);
        Task<string> GetArea(string company);
    }
}
