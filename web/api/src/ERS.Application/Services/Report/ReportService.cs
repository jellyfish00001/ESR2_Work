using ERS.Application.Contracts.DTO.Report;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.AppConfig;
using ERS.DTO.Auditor;
using ERS.DTO.Report;
using ERS.Entities;
using ERS.Localization;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Application.Services.Report
{
    public class ReportService : ApplicationService, IReportService
    {
        private IReportDomainService _reportDomainService;
        private IAppConfigService _AppConfigService;
        public ReportService(IReportDomainService reportDomainService, IAppConfigService AppConfigService)
        {
            _reportDomainService = reportDomainService;
            LocalizationResource = typeof(ERSResource);
            _AppConfigService = AppConfigService;
        }
        public async Task<Result<QueryPageReportResultDto>> GetQueryPageReport(Request<ReportQueryDto> request, string timeZone,string userId, bool isToDoRequest=false)
        {
            return await _reportDomainService.queryPageReport(request,timeZone, userId, isToDoRequest);
        }
        public async Task<Result<List<ReportDto>>> GetQueryPageReportDetail(Request<ReportQueryDto> request, string timeZone, string userId)
        {
            return await _reportDomainService.queryPageReportDetail(request, timeZone, userId);
        }
        public async Task<XSSFWorkbook> DownloadReport(Request<ReportQueryDto> request, string timeZone, string userId)
        {
            var resultworkbook = await _reportDomainService.DownloadReport(request,timeZone, userId);
            ISheet sheet = resultworkbook.GetSheet("sheet");
            IRow rowHeader = sheet.CreateRow(0);
            rowHeader.CreateCell(0).SetCellValue(L["company"]);
            rowHeader.CreateCell(1).SetCellValue(L["rno"]);
            rowHeader.CreateCell(2).SetCellValue(L["formname"]);
            rowHeader.CreateCell(3).SetCellValue(L["deptid"]);
            rowHeader.CreateCell(4).SetCellValue(L["cemplid"]);
            rowHeader.CreateCell(5).SetCellValue(L["cname"]);
            rowHeader.CreateCell(6).SetCellValue(L["cdate"]);
            rowHeader.CreateCell(7).SetCellValue(L["ReimbursementScene"]);
            rowHeader.CreateCell(8).SetCellValue(L["expdeptid"]);
            rowHeader.CreateCell(9).SetCellValue(L["currency"]);
            rowHeader.CreateCell(10).SetCellValue(L["actamt"]);
            rowHeader.CreateCell(11).SetCellValue(L["Download-stepname"]);
            rowHeader.CreateCell(12).SetCellValue(L["Download-payment"]);    
            rowHeader.CreateCell(13).SetCellValue(L["Invoice"]);
            rowHeader.CreateCell(14).SetCellValue(L["Attachment"]);
            rowHeader.CreateCell(15).SetCellValue(L["IsAbnormal"]);
            return resultworkbook;
        }
        public async Task<XSSFWorkbook> DownloadAppliedDetailReport(Request<ReportQueryDto> request, string timeZone, string userId)
        {
            var resultworkbook = await _reportDomainService.DownloadAppliedDetailReport(request, timeZone, userId);
            ISheet sheet = resultworkbook.GetSheet("sheet");
            IRow rowHeader = sheet.CreateRow(0);
            rowHeader.CreateCell(0).SetCellValue(L["company"]);
            rowHeader.CreateCell(1).SetCellValue(L["rno"]);
            rowHeader.CreateCell(2).SetCellValue(L["formname"]);
            rowHeader.CreateCell(3).SetCellValue(L["deptid"]);
            rowHeader.CreateCell(4).SetCellValue(L["cemplid"]);
            rowHeader.CreateCell(5).SetCellValue(L["cname"]);
            rowHeader.CreateCell(6).SetCellValue(L["digest"]);
            rowHeader.CreateCell(7).SetCellValue(L["ReimbursementScene"]);
            rowHeader.CreateCell(8).SetCellValue(L["rdate"]);
            rowHeader.CreateCell(9).SetCellValue(L["invoice-no"]);
            rowHeader.CreateCell(10).SetCellValue(L["expdeptid"]);
            rowHeader.CreateCell(11).SetCellValue(L["currency"]);
            rowHeader.CreateCell(12).SetCellValue(L["DownloadActamt"]);
            rowHeader.CreateCell(13).SetCellValue(L["Download-amount-before-tax"]);
            rowHeader.CreateCell(14).SetCellValue(L["Download-Business-Tax"]);
            rowHeader.CreateCell(15).SetCellValue(L["vendor-tax-id"]);
            rowHeader.CreateCell(16).SetCellValue(L["invoice-code"]);
            rowHeader.CreateCell(17).SetCellValue(L["cdate"]);
            rowHeader.CreateCell(18).SetCellValue(L["formname"]);
            rowHeader.CreateCell(19).SetCellValue(L["projectcode"]);
            rowHeader.CreateCell(20).SetCellValue(L["payeeid"]);
            rowHeader.CreateCell(21).SetCellValue(L["Download-payeename"]);
            rowHeader.CreateCell(22).SetCellValue(L["Download-stepname"]);
            rowHeader.CreateCell(23).SetCellValue(L["apid"]);
            rowHeader.CreateCell(24).SetCellValue(L["Download-payment"]);
            return resultworkbook;
        }

        public async Task<XSSFWorkbook> DownloadSignedReport(Request<QuerySignedReportDto> request, string timeZone, string userId)
        {
            var resultworkbook = await _reportDomainService.DownloadSignedReport(request, timeZone, userId);
            ISheet sheet = resultworkbook.GetSheet("sheet");
            IRow rowHeader = sheet.CreateRow(0);
            rowHeader.CreateCell(0).SetCellValue(L["company"]);
            rowHeader.CreateCell(1).SetCellValue(L["rno"]);
            rowHeader.CreateCell(2).SetCellValue(L["formname"]);
            rowHeader.CreateCell(3).SetCellValue(L["deptid"]);
            rowHeader.CreateCell(4).SetCellValue(L["cemplid"]);
            rowHeader.CreateCell(5).SetCellValue(L["cname"]);
            rowHeader.CreateCell(6).SetCellValue(L["cdate"]);
            rowHeader.CreateCell(7).SetCellValue(L["ReimbursementScene"]);
            rowHeader.CreateCell(8).SetCellValue(L["expdeptid"]);
            rowHeader.CreateCell(9).SetCellValue(L["currency"]);
            rowHeader.CreateCell(10).SetCellValue(L["actamt"]);
            rowHeader.CreateCell(11).SetCellValue(L["Download-stepname"]);
            rowHeader.CreateCell(12).SetCellValue(L["Download-payment"]);
            rowHeader.CreateCell(13).SetCellValue(L["Invoice"]);
            rowHeader.CreateCell(14).SetCellValue(L["Attachment"]);
            rowHeader.CreateCell(15).SetCellValue(L["IsAbnormal"]);
            return resultworkbook;
        }
        public async Task<XSSFWorkbook> DownloadSignedDetailReport(Request<QuerySignedReportDto> request, string timeZone, string userId)
        {
            var resultworkbook = await _reportDomainService.DownloadSignedDetailReport(request, timeZone, userId);
            ISheet sheet = resultworkbook.GetSheet("sheet");
            IRow rowHeader = sheet.CreateRow(0);
            rowHeader.CreateCell(0).SetCellValue(L["company"]);
            rowHeader.CreateCell(1).SetCellValue(L["rno"]);
            rowHeader.CreateCell(2).SetCellValue(L["Download-formcode"]);
            rowHeader.CreateCell(3).SetCellValue(L["deptid"]);
            rowHeader.CreateCell(4).SetCellValue(L["cemplid"]);
            rowHeader.CreateCell(5).SetCellValue(L["cname"]);
            rowHeader.CreateCell(6).SetCellValue(L["digest"]);
            rowHeader.CreateCell(7).SetCellValue(L["ReimbursementScene"]);
            rowHeader.CreateCell(8).SetCellValue(L["rdate"]);
            rowHeader.CreateCell(9).SetCellValue(L["DownloadInvList-InvNo"]);
            rowHeader.CreateCell(10).SetCellValue(L["expdeptid"]);
            rowHeader.CreateCell(11).SetCellValue(L["currency"]);
            rowHeader.CreateCell(12).SetCellValue(L["actamt"]);
            rowHeader.CreateCell(13).SetCellValue(L["Invoice-Amount-BeforeTax"]);
            rowHeader.CreateCell(14).SetCellValue(L["tax-amount"]);
            rowHeader.CreateCell(15).SetCellValue(L["vendorCode"]);
            rowHeader.CreateCell(16).SetCellValue(L["invoice-code"]);
            rowHeader.CreateCell(17).SetCellValue(L["cdate"]);
            rowHeader.CreateCell(18).SetCellValue(L["formname"]);
            rowHeader.CreateCell(19).SetCellValue(L["projectcode"]);
            rowHeader.CreateCell(20).SetCellValue(L["payeeid"]);
            rowHeader.CreateCell(21).SetCellValue(L["payeename"]);
            rowHeader.CreateCell(22).SetCellValue(L["Download-stepname"]);
            rowHeader.CreateCell(23).SetCellValue(L["apid"]);
            rowHeader.CreateCell(24).SetCellValue(L["Download-payment"]);
            rowHeader.CreateCell(25).SetCellValue($"Finance 1: {L["signopinion"] ?? "comment"}");
            rowHeader.CreateCell(26).SetCellValue($"Finance 2: {L["signopinion"] ?? "comment"}");
            return resultworkbook;
        }

        public async Task<Result<List<ReportDto>>> QuerySignedReport(Request<QuerySignedReportDto> request, string timeZone, string userId)
        {
            return await _reportDomainService.QuerySignedReport(request, timeZone, userId);
        }
        public async Task<Result<List<ReportDto>>> QuerySignedReportDetail(Request<QuerySignedReportDto> request, string timeZone, string userId)
        {
            return await _reportDomainService.QuerySignedReportDetail(request, timeZone, userId);

        }

        public async Task<Result<List<ReportDto>>> GetPaperReport(Request<ReportQueryDto> request)
        {
            return await _reportDomainService.QueryPaperReport(request);
        }
        public async Task<XSSFWorkbook> DownloadPaper(Request<ReportQueryDto> request)
        {
            var resultworkbook = await _reportDomainService.DownloadPaper(request);
            ISheet sheet = resultworkbook.GetSheet("sheet");
            IRow rowHeader = sheet.CreateRow(0);
            rowHeader.CreateCell(0).SetCellValue(L["company"]);
            rowHeader.CreateCell(1).SetCellValue(L["rno"]);
            rowHeader.CreateCell(2).SetCellValue(L["formname"]);
            rowHeader.CreateCell(3).SetCellValue(L["deptid"]);
            rowHeader.CreateCell(4).SetCellValue(L["cemplid"]);
            rowHeader.CreateCell(5).SetCellValue(L["cname"]);
            rowHeader.CreateCell(6).SetCellValue(L["cdate"]);
            rowHeader.CreateCell(7).SetCellValue(L["ReimbursementScene"]);
            rowHeader.CreateCell(8).SetCellValue(L["expdeptid"]);
            rowHeader.CreateCell(9).SetCellValue(L["currency"]);
            rowHeader.CreateCell(10).SetCellValue(L["actamt"]);
            rowHeader.CreateCell(11).SetCellValue(L["Download-stepname"]);
            return resultworkbook;
        }
        public async Task<Result<List<AdvOffsetDto>>> GetAdvOffsetReport(Request<AdvOffsetQueryDto> request)
        {
            return await _reportDomainService.QueryAdvOffsetReport(request);
        }

        /// 交際費扣減部門年度績效獎金預算報表數據查詢
        public async Task<Result<ExcelDto<EntertainOverspendDetailDto>>> QueryOverspendDetail(GetOverSpendExcelDto input)
        {
            return await _reportDomainService.QueryOverspendDetail(input);
        }

        public async Task<Result<List<BDFormDto>>> QueryFormType()
        {
            return await _reportDomainService.QueryFormType();
        }

        public async Task<Result<List<PayeeListDto>>> QueryPayeeList(string userId)
        {
            return await _reportDomainService.QueryPayeeList(userId);
        }

        public async Task<Result<List<ApproverResignedDto>>> QueryIsApproverResigned(Request<ApproverResignedRequestDto> request, bool noPage)
        {
            return await _reportDomainService.QueryIsApproverResigned(request, noPage);
        }

        public async Task<Result<List<ApproverResignedDto>>> ChangeAassigned(Request<ChangeAassignedRequestDto> request, string userid)
        {
            return await _reportDomainService.ChangeAassigned(request, userid);
        }

        public async Task<Result<List<AnnouncementDto>>> GetAnnouncementByCompany(string company)
        {
            return await _reportDomainService.GetAnnouncementByCompany(company);
        }
    }
}

