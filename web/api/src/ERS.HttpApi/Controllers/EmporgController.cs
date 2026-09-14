using ERS.Application.Contracts.DTO.Emporg;
using ERS.Controllers;
using ERS.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.HttpApi.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    public class EmporgController : BaseController
    {
        private IEmporgService _emporgService;
        public EmporgController(IEmporgService emporgService)
        {
            _emporgService = emporgService;
        }
        /// <summary>
        /// 费用归属部门查询
        /// </summary>
        [HttpGet("org/query")]
        public async Task<List<EmporgDto>> QueryVagues(string deptid,string company) => await _emporgService.QueryVagues(deptid, company);
        /// <summary>
        /// 薪資請款申請-费用归属部门查询
        /// </summary>
        [HttpGet("org/QueryVaguesByDeptid")]
        public async Task<List<EmporgDto>> QueryVaguesByDeptid(string deptid) => await _emporgService.QueryVaguesByDeptid(deptid);
        /// <summary>
        /// 获取部分费用归属部门
        /// </summary>
        [HttpGet("orgs")]
        public async Task<IList<EmporgDto>> GetPartDeptidList() => await _emporgService.GetPartDeptidList();

        [HttpGet("costDeptid")]
        public async Task<Result<string>> GetCostDeptid(string deptid, string company) => await _emporgService.GetCodtDeptid(deptid, company);

    }
}
