using ERS.Application.Contracts.DTO.PapreSign;
using ERS.DTO.Application;
using ERS.DTO.PapreSign;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.UberFare
{
    public interface IUberTransactionalService
    {
        Task<Result<List<UberTransactionalDayDto>>> GetUberTransactional(Request<QueryUberTransactionalDto> request);

        // 依 rno 查詢單筆 Uber 日結資料 (用於金額異常提醒)
        Task<Result<UberTransactionalDayDto>> GetUberdayQueryByRno(string rno);

        Task<XSSFWorkbook> DownloadUberTransactional(Request<QueryUberTransactionalDto> request);

        Task<Result<string>> Submit(CashUberHeadDto cashUberHeadDto,string userid);

        // Uber 車資單據簽核查詢
        Task<Result<List<PaperDto>>> GetUnsignUber(Request<PaperQueryDto> request);

        // Uber 車資單據過去一個月
        Task<Result<List<ApplicationDto>>> GetUberMonthAgo(Request<CashHeadDto> data, bool checkoneMonthAgo);
        // Uber 月結帳單上傳
        Task<Result<string>> ExcelTransformation(IFormFile excelFile, string userid, string selectedMonth, string selectedCompany);

        // 搭乘日期是否為假日
        Task<Result<string>> CheckTravelDay(string rno);

        // Uber 月結資料查詢 (所有)
        Task<Result<List<UberMonthlyStatusDto>>> GetUberMonthQuery(Request<UberMonthlyDto> request, string userid);

        // Uber 月結資料查詢 (比對結果)
        Task<Result<List<UberMonthlyStatusDetailDto>>> GetUberMonthQueryDetil(Request<UberMonthlyDto> request, string userid);

        // Uber 月結轉報銷
        Task<FileResult> UberMonthTransformation(string fileRno, string userid, string selectedUberId);

        // Uber 刪除月結資料
        Task<Result<string>> DeleteUberMonth(string fileRno, string userid);

        // Uber 重整月結資料
        Task<Result<string>> ReloadUberMonth(string fileRno, string userid);

        // Uber 月結明細下載
        Task<FileResult> UberDetailDownload(Request<UberMonthlyDto> data, string userid);

        // Uber group company 查詢
        Task<Result<List<string>>> GetGroupCompany(string userid);

        // 狀態變更 (已確認)
        Task<Result<string>> RenewStatus(string fileRno,string userid);

        Task<Result<List<string>>> GetApplicationCompany(string userid);

        Task<Result<string>> newApprovalFlow(string rno);
        Task<Result<List<string>>> GetProgramList();
        Task<Result<string>> UberUpdateProgram(UberWitravelDto requestData);
    }
}
