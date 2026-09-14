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
    public class AuthRoleRepository : EfCoreRepository<ERSDbContext, AuthRole, Guid>, IAuthRoleRepository
    {
        public AuthRoleRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        /// <summary>
        /// 取得 auth_role 全部 rolekey
        /// </summary>
        public async Task<List<string>> GetRoles()
        {
            return (await GetDbSetAsync())
                .Select(q => q.rolekey)
                .Distinct()
                .OrderBy(r => r)
                .ToList();
        }

        /// <summary>
        /// 依 module 篩選 rolekey（去重）
        /// </summary>
        public async Task<List<string>> GetRolesByModules(IList<string> modules)
        {
            if (modules == null || modules.Count == 0)
            {
                return new List<string>();
            }

            return (await GetDbSetAsync())
                .Where(q => modules.Contains(q.module))
                .Select(q => q.rolekey)
                .Distinct()
                .OrderBy(r => r)
                .ToList();
        }

        /// <summary>
        /// 依 rolekey 取得對應的 module（去重）
        /// </summary>
        public async Task<List<string>> GetModulesByRoleKeys(IList<string> roleKeys)
        {
            if (roleKeys == null || roleKeys.Count == 0)
            {
                return new List<string>();
            }

            return (await GetDbSetAsync())
                .Where(q => roleKeys.Contains(q.rolekey) && !string.IsNullOrEmpty(q.module))
                .Select(q => q.module)
                .Distinct()
                .ToList();
        }
    }
}
