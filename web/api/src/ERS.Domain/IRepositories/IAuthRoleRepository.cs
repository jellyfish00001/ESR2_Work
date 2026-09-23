using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IAuthRoleRepository : IRepository<AuthRole, Guid>
    {
        /// <summary>
        /// 取得 auth_role 全部 rolekey
        /// </summary>
        Task<List<string>> GetRoles();

        /// <summary>
        /// 依 module 篩選 rolekey（去重）
        /// </summary>
        Task<List<string>> GetRolesByModules(IList<string> modules);

        /// <summary>
        /// 依 rolekey 取得對應的 module（去重）
        /// </summary>
        Task<List<string>> GetModulesByRoleKeys(IList<string> roleKeys);
    }
}
