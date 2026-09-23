﻿using ERS.Attribute;
using ERS.DTO;
using ERS.DTO.Account;
using ERS.DTO.CashCarryDetail;
using ERS.DTO.Payment;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class AccountController : BaseController
    {
        private IAccountService _AccountService;
        private IAccountDomainService _accountDomainService;
        public AccountController(IAccountService AccountService, IAccountDomainService accountDomainService)
        {
            _AccountService = AccountService;
            _accountDomainService = accountDomainService;
        }

        /// <summary>
        /// 根据company获取全部银行api
        /// </summary>
        [HttpGet("banks")]
        public async Task<Result<List<string>>> QueryBanksByCompany(string company)
        {
            return (await _AccountService.GetQueryBanks(company));
        }

        /// <summary>
        /// 入账清单单据信息查询
        /// </summary>
        [HttpPost("accountreceipts")]
        [Permission("ers.Account.View")]
        public async Task<Result<List<QueryPostingDto>>> QueryAccountReceipts([FromBody] Request<QueryFormParamDto> parameters)
        {
            return (await _AccountService.GetPageAccountReceipts(parameters));
        }

        /// <summary>
        /// (舊版) 入账清单生成
        /// </summary>
        [HttpPost("accountlist/generate")]
        [Permission("ers.Account.Add")]
        public async Task<Result<string>> GenerateAccountList([FromBody] QueryFormDto queryFormDtos)
        {
            return (await _AccountService.GenerateAccountList(queryFormDtos, this.userId));
        }

        /// <summary>
        /// (新版) 修改入賬清單
        /// </summary>
        [HttpPost("accountlist/update")]
        [Permission("ers.Account.Add")]
        public async Task<Result<string>> UpdateAccountList([FromBody] QueryFormDto queryFormDtos)
        {
            return (await _AccountService.UpdateAccountList(queryFormDtos, this.userId));
        }

        /// <summary>
        /// 入账清单维护（查询）
        /// </summary>
        [HttpPost("accountlist/query")]
        [Permission("ers.Account.View")]
        public async Task<Result<List<GenerateFormDto>>> QueryPageAccountList([FromBody] Request<GenerateFormParamDto> parameters)
        {
            return (await _AccountService.GetPageAccountList(parameters));
        }

        /// <summary>
        /// 批量删除入账清单
        /// </summary>
        [HttpDelete("accountlist")]
        [Permission("ers.Account.Delete")]
        public async Task<Result<string>> BatchDeleteAccountlist([FromBody] List<string> carryno)
        {
            return (await _AccountService.BatchDeleteAccountlist(carryno));
        }

        /// <summary>
        /// 下載入賬明細 excel
        /// </summary>
        [HttpPost("accountlist/download")]
        [Permission("ers.Account.Download")]
        public async Task<FileResult> DownloadAccountList([FromBody] Request<QueryPaymentDto> request,string allPage)
        {
            byte[] data = await _AccountService.DownloadAccountList(request, this.userId, allPage);
            string sFileName = $"AccountReport_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", sFileName + ".xlsx");
        }

        /// <summary>
        /// 导出生成Excel所需数据
        /// </summary>
        [HttpPost("accountlist/exportdata")]
        [Permission("ers.Account.Download")]
        public async Task<Result<ExcelDto<CarryDetailDto>>> GetCarryDetailExcelData(string carryno)
        {
            return await _AccountService.GetCarryDetailExcelData(carryno);
        }

        /// <summary>
        /// 补入账清单 cash_detail_pst
        /// </summary>
        [HttpPost("SaveAccountInfo")]
        public async Task<Result<string>> SaveAccountInfo(string rno, string userId)
        {
            return await _accountDomainService.SaveAccountInfo(rno, userId);
        }

        /// <summary>
        /// 入账清单签核报表-Head
        /// </summary>
        [HttpPost("reporthead/query")]
        public async Task<Result<AccountHeadReportDataDto>> HeadReport([FromBody] Request<QueryPaymentDto> request)
        {
            return (await _AccountService.HeadReport(request, this.userId, this.timeZone));
        }

        /// <summary>
        /// 入账清单签核报表-Detail
        /// </summary>
        [HttpPost("reportdetail/query")]
        public async Task<Result<List<AccountDetailDto>>> DetailReport([FromBody] AccountQueryDto request)
        {
            return (await _AccountService.DetailReport(request));
        }

        /// <summary>
        /// 下載入帳明細 Excel
        /// </summary>
        [HttpPost("reportdetail/download")]
        public async Task<FileResult> DownloadDetailReport([FromBody] AccountQueryDto request)
        {
            byte[] data = await _AccountService.ExportDetailReport(request);
            string fileName = $"AccountDetailReport_{DateTime.Now:yyyyMMdd}.xlsx";
            return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        /// <summary>
        /// 同意
        /// </summary>
        [HttpPost("approve")]
        public async Task<Result<string>> Approve([FromBody] EntrySignParamDto parm)
        {
            parm.userId = this.userId;
            return (await _AccountService.Approve(parm));
        }

        /// <summary>
        /// 驳回
        /// </summary>
        [HttpPost("reject")]
        public async Task<Result<string>> Reject([FromBody] EntrySignParamDto parm)
        {
            parm.userId = this.userId;
            return (await _AccountService.Reject(parm));
        }

        /// <summary>
        /// 入張清單報表-Head
        /// </summary>
        [HttpPost("reportheadAll/query")]
        public async Task<Result<List<CashCarryDto>>> HeadReportAll([FromBody] Request<QueryPaymentDto> request)
        {
            return (await _AccountService.HeadReportAll(request, this.userId));
        }

        /// <summary>
        /// 更改狀態
        /// </summary>
        [HttpPost("updateStatus")]
        public async Task<Result<string>> UpdateCashCarryStatus([FromBody] Request<CashCarryStatusDto> request)
        {
            return (await _AccountService.UpdateCashCarryStatus(request,this.userId));
        }
    }
}
