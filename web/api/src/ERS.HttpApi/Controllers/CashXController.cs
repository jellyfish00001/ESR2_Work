using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.Account;
using ERS.DTO.Application;
using ERS.DTO.Application.CashX;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ERS.Application.Contracts.DTO.Application;
namespace ERS.Controllers
{
    /// <summary>
    /// 薪资请款
    /// </summary>
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class CashXController : BaseController
    {
        private IAccountService _AccountService;
        private ICashXService _CashXService;
        private ICashService _CashService;
        public CashXController(
            IAccountService AccountService,
            ICashXService CashXService,
            ICashService CashService)
        {
            _AccountService = AccountService;
            _CashXService = CashXService;
            _CashService = CashService;
        }
        /// <summary>
        /// 根据Site获取银行别
        /// </summary>
        [HttpGet("Banks")]
        public async Task<Result<List<string>>> GetBanksBySite(string company)
        {
            return await _AccountService.GetBanksBySite(company);
        }
        /// <summary>
        /// 根據公司取得銀行清單（含 code、name），供 MY 地區以 VCF account_number 對應銀行名稱
        /// </summary>
        [HttpGet("BanksWithCode")]
        public async Task<Result<List<BankCodeNameDto>>> GetBanksWithCode(string company)
        {
            return await _AccountService.GetBanksWithCode(company);
        }
        /// <summary>
        /// 根据单据信息生成摘要text
        /// </summary>
        [HttpPost("Summary")]
        public Task<Result<string>> GenerateSummary([FromBody] SummaryInfoDto summaryInfo)
        {
            return _CashXService.GenerateSummary(summaryInfo);
        }
        /// <summary>
        /// 判断当前登录人是否为申请人簽核 1表示当前登录人是申请人
        /// </summary>
        [HttpGet("IsApplicant")]
        public async Task<Result<int>> IsApplicant(string rno) => await _CashXService.IsApplicant(rno, this.userId, this.token);
        /// <summary>
        /// 大量上传获取请款信息
        /// </summary>
        [HttpPost("ApplyInfo")]
        public async Task<Result<List<ApplyInfoDto>>> GetApplyInfoFromExcel(IFormFile excelFile, [FromForm] List<XZCompanyDto> companyList)
        {
            return await _CashXService.GetApplyInfoFromExcel(excelFile, companyList);
        }
        /// <summary>
        /// 提交
        /// </summary>
        [HttpPost("Submit")]
        public async Task<Result<CashResult>> Submit(IFormCollection formCollection) => await _CashXService.Submit(formCollection, this.userId, this.token);
        /// <summary>
        /// 暂存
        /// </summary>
        [HttpPost("Keep")]
        public async Task<Result<CashResult>> Keep(IFormCollection formCollection) => await _CashXService.Keep(formCollection, this.userId, this.token);
        /// <summary>
        /// 薪資請款簽核
        /// </summary>
        [HttpPost("Approval")]
        public async Task<Result<string>> Approval(IFormCollection formCollection) => await _CashService.CashXApproval(formCollection, this.userId, this.token);
        /// <summary>
        /// 複製多筆歷史單據為一筆單據
        /// </summary>
        [HttpPost("CashApplyCopy")]
        public async Task<Result<string>> CashApplyCopy([FromBody] List<string> rnoList) => await _CashXService.CashApplyCopy(rnoList, this.userId, this.token);
        /// <summary>
        /// 更新明細金額（CN地區申請人簽核時，刪除原始數據後重新新增）
        /// </summary>
        [HttpPost("UpdateDetailAmounts")]
        public async Task<Result<string>> UpdateDetailAmounts(IFormCollection formCollection) => await _CashXService.UpdateDetailAmounts(formCollection, this.userId);
        /// <summary>
        /// 僅更新表頭附件（CN 地區申請人簽核時保存附件用）
        /// </summary>
        [HttpPost("UpdateHeadFile")]
        public async Task<Result<string>> UpdateHeadFile(IFormCollection formCollection) => await _CashXService.UpdateHeadFile(formCollection, this.userId);

        /// <summary>
        /// 取得登入者建立的薪資請款模板清單
        /// </summary>
        [HttpGet("CashXTemplateList")]
        public async Task<Result<List<CashXTemplateListItemDto>>> GetCashXTemplateList() => await _CashXService.GetCashXTemplateList(this.userId);

        /// <summary>
        /// 刪除登入者建立的薪資請款暫存模板（表頭、明細及關聯附檔／金額彙總）
        /// </summary>
        [HttpPost("CashXTemplateDelete")]
        public async Task<Result<string>> DeleteCashXTemplate([FromBody] CashXTemplateDeleteRequestDto body) =>
            await _CashXService.DeleteCashXTemplate(body?.rno, this.userId);

    }
}
