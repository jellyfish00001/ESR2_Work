using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IAuthUserCompanyRepository : IRepository<AuthUserCompany, Guid>
    {
        Task<List<string>> GetUserCompanys(string userId, string module);

        Task<List<string>> GetAllCompanys();

        Task<AuthUserCompany> GetUserCompanyById(string userId , Guid id);
        Task<List<AuthUserCompany>> GetUserCompanyListById(string userId);
    }
}
