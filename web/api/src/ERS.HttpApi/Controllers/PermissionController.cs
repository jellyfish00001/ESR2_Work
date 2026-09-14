using ERS.DTO;
using ERS.DTO.Permission;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.Controllers
{
    [Route("api/[controller]")]
    public class PermissionController : BaseController
    {
        private IPermissionService _PermissionService;
        public PermissionController(IPermissionService PermissionService)
        {
            _PermissionService = PermissionService;
        }
        /// <summary>
        /// 获取角色
        /// </summary>
        [HttpGet("roles")]
        public Result<IEnumerable<category>> Roles() => _PermissionService.Roles();
        /// <summary>
        /// 新增权限
        /// </summary>
        [HttpPost]
        public async Task<Result<bool>> Add([FromBody] SelectParams param) => await _PermissionService.Add(param, this.token);
        /// <summary>
        /// 查询权限
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<IEnumerable<RoleResult>>> Query([FromBody] SelectParams param) => await _PermissionService.Query(param, this.token);
        /// <summary>
        /// 删除权限
        /// </summary>
        [HttpDelete]
        public async Task<Result<bool>> Delete([FromBody] RoleResult param) => await _PermissionService.Delete(param, this.token);
        /// <summary>
        /// 获取个人权限
        /// </summary>
        [HttpPost("self")]
        public async Task<Result<IEnumerable<UserAcl>>> Permissions() => await _PermissionService.Permissions(this.token);
    }
}

