using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class AuthUserRoleRepository : EfCoreRepository<ERSDbContext, AuthUserRole, Guid>, IAuthUserRoleRepository
    {
        public AuthUserRoleRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<string>> GetUserRole(string userId)
        {
            return (await GetDbSetAsync())
           .Where(q => q.userkey == userId)
           .Select(q => q.rolekey).Distinct() // 提取 menukey 字段
           .ToList();
        }

        public async Task<List<AuthUserRole>> GetUserRoleAdmin(string userId)
        {
            return (await GetDbSetAsync()).Where(q => q.userkey == userId && q.rolekey == ERSConsts.UserRole.Admin.ToString()).ToList();
        }

        public async Task<List<string>> GetUserRoleCompanys(string userId, List<string> roles)
        {
            return (await GetDbSetAsync())
                .Where(q => q.userkey == userId && roles.Contains(q.rolekey))
                .Select(q => q.company)
                .Distinct()
                .OrderBy(c => c) // 对结果集按 company 排序
                .ToList();
        }

        public async Task<List<string>> GetUserRoles()
        {
            return (await GetDbSetAsync())
           .Select(q => q.rolekey).Distinct().OrderBy(r => r) // 提取 role 字段
           .ToList();
        }

        public async Task<List<AuthUserRole>> GetByCompanyAndRole(string company, string role)
        {
            return (await GetDbSetAsync())
                .Where(x => x.company.Equals(company) && x.rolekey.Equals(role))
                .ToList();
        }
    }
}
