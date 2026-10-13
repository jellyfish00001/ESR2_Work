using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IAuthUserRoleRepository : IRepository<AuthUserRole, Guid>
    {
        Task<List<string>> GetUserRole(string userId);
        Task<List<AuthUserRole>> GetUserRoleAdmin(string userId);

        Task<List<string>> GetUserRoleCompanys(string userId,List<string> roles);
        Task<List<string>> GetUserRoles();
        Task<List<AuthUserRole>> GetByCompanyAndRole(string company, string role);
    }
}
