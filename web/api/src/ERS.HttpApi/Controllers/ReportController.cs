using ERS.Application.Contracts.DTO.Report;
using ERS.DTO;
using ERS.DTO.Auditor;
using ERS.DTO.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class ReportController : BaseController
    {
        private IReportService _reportService;
        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }
        /// <summary>
        /// 已申请表單查詢
        /// </summary>
        [HttpPost("request")]
        public async Task<Result<QueryPageReportResultDto>> GetQueryPageReport([FromBody] Request<ReportQueryDto> request)
        {
            return await _reportService.GetQueryPageReport(request, this.timeZone, this.userId);
        }

        /// <summary>
        /// 已申请表單查詢
        /// </summary>
        [HttpPost("request4HomePage")]
        public async Task<Result<QueryPageReportResultDto>> GetQueryPageReport4HomePage([FromBody] Request<ReportQueryDto> request)
        {
            return await _reportService.GetQueryPageReport(request, this.timeZone, this.userId, true);
        }
        /// <summary>
        /// 已申请表單明细查詢
        /// </summary>
        [HttpPost("request/detail")]
        public async Task<Result<List<ReportDto>>> GetQueryPageReportDetail([FromBody] Request<ReportQueryDto> request)
        {
            return await _reportService.GetQueryPageReportDetail(request, this.timeZone, this.userId);
        }
        [HttpPost("paper/request")]
        public async Task<Result<List<ReportDto>>> GetPaperReport([FromBody] Request<ReportQueryDto> request)
        {
            return await _reportService.GetPaperReport(request);
        }
        [HttpPost("request/download")]
        public async Task<FileResult> DownloadReport([FromBody] Request<ReportQueryDto> request)
        {
            XSSFWorkbook workbook = await _reportService.DownloadReport(request, this.timeZone, this.userId);
            string sFileName = $"ReportDetails_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return ExcelFile(workbook, sFileName + ".xlsx");
        }
        [HttpPost("request/detail/download")]
        public async Task<FileResult> DownloadAppliedDetailReport([FromBody] Request<ReportQueryDto> request)
        {
            XSSFWorkbook workbook = await _reportService.DownloadAppliedDetailReport(request, this.timeZone, this.userId);
            string sFileName = $"ApliedReportDetails_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return ExcelFile(workbook, sFileName + ".xlsx");
        }
        [HttpPost("request/signed/download")]
        public async Task<FileResult> DownloadSignedReport([FromBody] Request<QuerySignedReportDto> request)
        {
            XSSFWorkbook workbook = await _reportService.DownloadSignedReport(request, this.timeZone, this.userId);
            string sFileName = $"SignedReportDetails_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return ExcelFile(workbook, sFileName + ".xlsx");
        }
        [HttpPost("request/signeddetail/download")]
        public async Task<FileResult> DownloadSignedDetailReport([FromBody] Request<QuerySignedReportDto> request)
        {
            XSSFWorkbook workbook = await _reportService.DownloadSignedDetailReport(request, this.timeZone, this.userId);
            string sFileName = $"SignedReportDetails_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return ExcelFile(workbook, sFileName + ".xlsx");
        }

        [HttpPost("paper/request/download")]
        public async Task<FileResult> DownloadPaperReport([FromBody] Request<ReportQueryDto> request)
        {
            XSSFWorkbook workbook = await _reportService.DownloadPaper(request);
            string sFileName = $"PaperReportDetails_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return ExcelFile(workbook, sFileName + ".xlsx");
        }
        [HttpPost("advoffsetreport/request")]
        public async Task<Result<List<AdvOffsetDto>>> GetAdvOffsetReport([FromBody] Request<AdvOffsetQueryDto> request)
        {
            return await _reportService.GetAdvOffsetReport(request);
        }
        /// <summary>
        /// 交際費扣減部門年度績效獎金預算報表數據查詢
        /// </summary>
        [HttpPost("overspend")]
        public async Task<Result<ExcelDto<EntertainOverspendDetailDto>>> QueryOverspendDetail([FromBody] GetOverSpendExcelDto input)
        {
            return await _reportService.QueryOverspendDetail(input);
        }
        /// <summary>
        /// 已簽核表單查詢
        /// </summary>
        [HttpPost("signed/query")]
        public async Task<Result<List<ReportDto>>> QuerySignedReport([FromBody] Request<QuerySignedReportDto> request)
        {
            return await _reportService.QuerySignedReport(request, this.timeZone, this.userId);
        }
        [HttpPost("signed/query/detail")]
        public async Task<Result<List<ReportDto>>> QuerySignedReportDetail([FromBody] Request<QuerySignedReportDto> request)
        {
            return await _reportService.QuerySignedReportDetail(request, this.timeZone, this.userId);
        }
        [HttpGet("formtype")]
        public Task<Result<List<BDFormDto>>> QueryFormType()
        {
            return _reportService.QueryFormType();
        }
        [HttpGet("payeeList")]
        public Task<Result<List<PayeeListDto>>> QueryPayeeList()
        {
            return _reportService.QueryPayeeList(this.userId);
        }

        [HttpPost("transferOrder")]
        public Task<Result<List<ApproverResignedDto>>> QueryIsApproverResigned([FromBody] Request<ApproverResignedRequestDto> request)
        {
            return _reportService.QueryIsApproverResigned(request, false);
        }

        [HttpPost("transferOrder/change/aassigned")]
        public Task<Result<List<ApproverResignedDto>>> ChangeAassigned([FromBody] Request<ChangeAassignedRequestDto> request)
        {
            return _reportService.ChangeAassigned(request, this.userId);
        }

        [HttpGet("GetAnnouncementByCompany")]
        public Task<Result<List<AnnouncementDto>>> GetAnnouncementByCompany(string company)
        {
            return _reportService.GetAnnouncementByCompany(company);
        }
    }
}
