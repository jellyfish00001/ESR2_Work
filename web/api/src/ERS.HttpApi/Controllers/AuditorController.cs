using ERS.Attribute;
using ERS.DTO;
using ERS.DTO.Auditor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class AuditorController : BaseController
    {
        private IAuditorService _AuditorService;
        public AuditorController(IAuditorService AuditorService)
        {
            _AuditorService = AuditorService;
        }
        /// <summary>
        /// 簽核主管Auditor維護（BD04）查询
        /// 查询参数：只传单据类型代码、工号、公司别
        /// </summary>
        [HttpPost("query")]
        [Permission("ers.Auditor.View")]
        public async Task<Result<List<AuditorDto>>> GetPageAuditors([FromBody] Request<AuditorParamsDto> request)
        {
            return await _AuditorService.GetPageAuditors(request);
        }
        /// <summary>
        /// 簽核主管Auditor維護（BD04）添加
        /// 无需传递Id
        /// </summary>
        [HttpPost()]
        [Permission("ers.Auditor.Add")]
        public async Task<Result<string>> AddAuditor([FromBody] AuditorParamsDto request)
        {
            return await _AuditorService.AddAuditor(request, this.userId);
        }
        /// <summary>
        /// 簽核主管Auditor維護（BD04）修改
        /// Id必传
        /// </summary>
        [HttpPost("edit")]
        [Permission("ers.Auditor.Edit")]
        public async Task<Result<string>> EditAuditor([FromBody] AuditorParamsDto request)
        {
            return await _AuditorService.EditAuditor(request, this.userId);
        }
        /// <summary>
        /// 簽核主管Auditor維護（BD04）删除
        /// Id必传
        /// </summary>
        [HttpDelete()]
        [Permission("ers.Auditor.Delete")]
        public async Task<Result<string>> DeleteAuditor([FromBody] List<Guid?> Ids)
        {
            return await _AuditorService.DeleteAuditors(Ids);
        }
        /// <summary>
        /// 簽核主管Auditor維護（BD04）
        /// 获取所有单据类型代码与名称
        /// </summary>
        [HttpGet("formcodename")]
        public async Task<Result<List<BDFormDto>>> GetEFormCodeName()
        {
            return await _AuditorService.GetEFormCodeName();
        }

        /// <summary>
        /// 根據標頭語系給予對應單據類型名稱
        /// </summary>
        [HttpGet("Language")]
        public async Task<Result<List<BDFormDto>>> GetCashDataLanguage()
        {
            var acceptLanguage = HttpContext.Request.Headers["Accept-Language"].ToString();
            var primaryLanguage = acceptLanguage.Split(',').FirstOrDefault();
            return await _AuditorService.GetEFormCodeNameByArea(primaryLanguage);
        }
        [HttpGet("GetFormTypeByUser")]
        public async Task<Result<List<BDFormDto>>> GetFormTypeByUser(bool isSignReport)
        {
            var acceptLanguage = HttpContext.Request.Headers["Accept-Language"].ToString();
            var primaryLanguage = acceptLanguage.Split(',').FirstOrDefault();
            return await _AuditorService.GetFormTypeByUser(primaryLanguage,this.userId,isSignReport);
        }
    }
}
