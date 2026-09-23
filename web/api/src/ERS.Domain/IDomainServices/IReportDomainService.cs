using ERS.Application.Contracts.DTO.Report;
using ERS.DTO;
using ERS.DTO.Auditor;
using ERS.DTO.Report;
using ERS.Entities;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.Domain.IDomainServices
{
    public interface IReportDomainService : IDomainService
    {
        Task<Result<QueryPageReportResultDto>> queryPageReport(Request<ReportQueryDto> request, string timeZone,string userId, bool isToDoRequest = false);
        Task<Result<List<ReportDto>>> queryPageReportDetail(Request<ReportQueryDto> request, string timeZone, string userId);
        Task<XSSFWorkbook> DownloadReport(Request<ReportQueryDto> request, string timeZone, string userId);
        Task<XSSFWorkbook> DownloadAppliedDetailReport(Request<ReportQueryDto> request, string timeZone, string userId);
        Task<XSSFWorkbook> DownloadSignedReport(Request<QuerySignedReportDto> request, string timeZone, string userId);
        Task<XSSFWorkbook> DownloadSignedDetailReport(Request<QuerySignedReportDto> request, string timeZone, string userId);
        Task<Result<List<ReportDto>>> QueryPaperReport(Request<ReportQueryDto> request);
        Task<XSSFWorkbook> DownloadPaper(Request<ReportQueryDto> request);
        Task<Result<List<AdvOffsetDto>>> QueryAdvOffsetReport(Request<AdvOffsetQueryDto> request);
        Task<Result<ExcelDto<EntertainOverspendDetailDto>>> QueryOverspendDetail(GetOverSpendExcelDto input);
        Task<Result<List<ReportDto>>> QuerySignedReport(Request<QuerySignedReportDto> request, string timeZone, string userId);
        Task<Result<List<ReportDto>>> QuerySignedReportDetail(Request<QuerySignedReportDto> request, string timeZone, string userId, bool isDownload = false);
        Task<Result<List<BDFormDto>>> QueryFormType();
        Task<Result<List<PayeeListDto>>> QueryPayeeList(string userId);
        Task<Result<List<ApproverResignedDto>>> QueryIsApproverResigned(Request<ApproverResignedRequestDto> request, bool noPage);
        Task<Result<List<ApproverResignedDto>>> ChangeAassigned(Request<ChangeAassignedRequestDto> request, string userid);
        Task IsApproverResigned();

        Task<Result<List<AnnouncementDto>>> GetAnnouncementByCompany(string company);
    }
}