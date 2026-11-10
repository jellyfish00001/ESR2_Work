using ERS.Application.Contracts.DTO.PapreSign;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.PapreSign;
using ERS.DTO.UberFare;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IUberDomainService : IDomainService
    {
        // JOB
        Task<Result<List<string>>> TransactionToSign();
        Task TransactionToReject();
        Task RejectMail();
        Task MonthlyData();

        // API
        Task<XSSFWorkbook> DownloadUberTransactional(Request<QueryUberTransactionalDto> request);
        Task<Result<List<UberTransactionalDayDto>>> GetUberTransactional(Request<QueryUberTransactionalDto> request, bool isPage);

        // 依 rno 查詢單筆 Uber 日結資料 (用於金額異常提醒)
        Task<Result<UberTransactionalDayDto>> GetUberdayQueryByRno(string rno);
        Task<Result<List<PaperDto>>> GetUnsignUber(Request<PaperQueryDto> request);

        Task<Result<string>> Submit(CashUberHeadDto cashUberHeadDto, string userid, bool isMCP);

        Task<Result<List<ApplicationDto>>> GetUberMonthAgo(Request<CashHeadDto> data, bool checkoneMonthAgo);

        //判断宴客時間是否为假日（By公司别）
        Task<Result<bool>> isWeekday(string banquetDate, string Company);
        Task<Result<string>> ExcelTransformation(IFormFile excelFile, string userid, string selectedMonth, string selectedCompany);
        Task<Result<string>> CheckTravelDay(string rno);

        // 月結
        Task<Result<List<UberMonthlyStatusDto>>> GetUberMonthQuery(Request<UberMonthlyDto> request, string userid);
        Task<Result<List<UberMonthlyStatusDetailDto>>> GetUberMonthQueryDetil(Request<UberMonthlyDto> request, string userid, bool isdownload);

        Task<FileResult> UberMonthTransformation(string fileRno, string userid, string selectedUberId);

        Task<Result<string>> DeleteUberMonth(string fileRno, string userid);
        Task<Result<string>> ReloadUberMonth(string fileRno, string userid);

        Task<FileResult> UberDetailDownload(Request<UberMonthlyDto> data, string userid);

        Task<Result<string>> RenewStatus(string fileRno, string userid);

        Task<Result<List<string>>> GetGroupCompany(string userid);

        Task<Result<List<string>>> GetApplicationCompany(string userid);

        Task<Result<string>> newApprovalFlow(string rno);
        Task<Result<List<string>>> GetProgramList();

        Task<Result<string>> UberUpdateProgram(UberWitravelDto requestData);
    }
}