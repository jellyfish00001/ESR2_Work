using ERS.DTO;
using ERS.DTO.Auditor;
using ERS.DTO.Report;
using Microsoft.AspNetCore.Mvc;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.Application.Contracts.DTO.Report
{
    public interface IReportService
    {
        Task<Result<QueryPageReportResultDto>> GetQueryPageReport(Request<ReportQueryDto> request, string timeZone,string userId, bool isToDoRequest = false);
        Task<Result<List<ReportDto>>> GetQueryPageReportDetail(Request<ReportQueryDto> request, string timeZone, string userId);
        Task<XSSFWorkbook> DownloadReport(Request<ReportQueryDto> request, string timeZone, string userId);
        Task<XSSFWorkbook> DownloadAppliedDetailReport(Request<ReportQueryDto> request, string timeZone, string userId);
        Task<XSSFWorkbook> DownloadSignedReport(Request<QuerySignedReportDto> request , string timeZone, string userId);
        Task<XSSFWorkbook> DownloadSignedDetailReport(Request<QuerySignedReportDto> request, string timeZone, string userId);
        Task<Result<List<ReportDto>>> GetPaperReport(Request<ReportQueryDto> request);
        Task<XSSFWorkbook> DownloadPaper(Request<ReportQueryDto> request);
        Task<Result<List<AdvOffsetDto>>> GetAdvOffsetReport(Request<AdvOffsetQueryDto> request);
        Task<Result<ExcelDto<EntertainOverspendDetailDto>>> QueryOverspendDetail(GetOverSpendExcelDto input);
        Task<Result<List<ReportDto>>> QuerySignedReport(Request<QuerySignedReportDto> request, string timeZone, string userId);
        Task<Result<List<ReportDto>>> QuerySignedReportDetail(Request<QuerySignedReportDto> request, string timeZone, string userId);
        Task<Result<List<BDFormDto>>> QueryFormType();

        Task<Result<List<PayeeListDto>>> QueryPayeeList(string userId);

        Task<Result<List<ApproverResignedDto>>> QueryIsApproverResigned(Request<ApproverResignedRequestDto> request, bool noPage);

        Task<Result<List<ApproverResignedDto>>> ChangeAassigned(Request<ChangeAassignedRequestDto> request, string userid);

        Task<Result<List<AnnouncementDto>>> GetAnnouncementByCompany(string company);
    }
}