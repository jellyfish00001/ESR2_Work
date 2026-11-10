using ERS.Application.Contracts.DTO.PapreSign;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.PapreSign;
using ERS.DTO.UberFare;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class UberController : BaseController
    {
        public IUberTransactionalService _uberTransactionalService;

        public UberController(IUberTransactionalService iuberTransactionalService)
        {
            _uberTransactionalService = iuberTransactionalService;
        }
        [HttpPost("submit")]
        public async Task<Result<string>> Submit([FromBody] CashUberHeadDto cashUberHeadDto) => await _uberTransactionalService.Submit(cashUberHeadDto,this.userId);

        [HttpPost("GetUberTransactional")]
        public async Task<Result<List<UberTransactionalDayDto>>> GetUberTransactional([FromBody] Request<QueryUberTransactionalDto> request)
        {
            return (await _uberTransactionalService.GetUberTransactional(request));
        }

        [HttpPost("uberTransactional/download")]
        public async Task<FileResult> DownloadUberTransactional([FromBody] Request<QueryUberTransactionalDto> request)
        {
            XSSFWorkbook workbook = await _uberTransactionalService.DownloadUberTransactional(request);
            string sFileName = $"UberTransactional_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return ExcelFile(workbook, sFileName + ".xlsx");
        }

        [HttpPost("request")]
        public async Task<Result<List<PaperDto>>> GetUnsignUber([FromBody] Request<PaperQueryDto> request)
        {
            return await _uberTransactionalService.GetUnsignUber(request);
        }

        /// <summary>
        /// Uber 車資單據過去一個月
        /// </summary>
        [HttpPost("queryMonthAgo")]
        public async Task<Result<List<ApplicationDto>>> GetUberMonthAgo([FromBody] Request<CashHeadDto> data, [FromQuery] bool checkoneMonthAgo) => await _uberTransactionalService.GetUberMonthAgo(data, checkoneMonthAgo);

        /// <summary>
        /// 月結Excel上傳
        /// </summary>
        [HttpPost("month/uploadExcel")]
        public async Task<Result<string>> ExcelTransformation(IFormFile excelFile, [FromForm] string selectedMonth, [FromForm] string selectedCompany)
        {
            return await _uberTransactionalService.ExcelTransformation(excelFile, this.userId , selectedMonth, selectedCompany);
        }

        /// <summary>
        /// 依據單據搭乘日期顯示員工打卡紀錄
        /// </summary>
        [HttpGet("checkTravelDay")]
        public async Task<Result<string>> CheckTravelDay(string rno)
        {
            return await _uberTransactionalService.CheckTravelDay(rno);
        }

        /// <summary>
        /// 日結資料查詢 Adjustment
        /// </summary>
        [HttpGet("day/uberTransactional/query")]
        public async Task<Result<UberTransactionalDayDto>> GetUberdayQueryByRno(string rno)
        {
            return await _uberTransactionalService.GetUberdayQueryByRno(rno);
        }

        /// <summary>
        /// 月結資料查詢
        /// </summary>
        [HttpPost("month/query")]
        public async Task<Result<List<UberMonthlyStatusDto>>> GetUberMonthQuery([FromBody] Request<UberMonthlyDto> data)
        {
            return await _uberTransactionalService.GetUberMonthQuery(data, this.userId);
        }

        /// <summary>
        /// 月結資料查詢 (比對結果)
        /// </summary>
        [HttpPost("month/query/detail")]
        public async Task<Result<List<UberMonthlyStatusDetailDto>>> GetUberMonthQueryDetil([FromBody] Request<UberMonthlyDto> data)
        {
            return await _uberTransactionalService.GetUberMonthQueryDetil(data, this.userId);
        }

        /// <summary>
        /// 月結資料轉廠商報銷
        /// </summary>
        [HttpPost("month/Transformation")]
        public async Task<FileResult> UberMonthTransformation([FromForm] string fileRno, [FromForm] string selectedUberId)
        {
            return await _uberTransactionalService.UberMonthTransformation(fileRno, this.userId, selectedUberId);
        }

        /// <summary>
        /// 月結資料刪除
        /// </summary>
        [HttpPost("month/deleteFile")]
        public async Task<Result<string>> DeleteUberMonth([FromForm] string fileRno)
        {
            return await _uberTransactionalService.DeleteUberMonth(fileRno, this.userId);
        }

        /// <summary>
        /// 月結資料重整
        /// </summary>
        [HttpPost("month/reload")]
        public async Task<Result<string>> ReloadUberMonth([FromForm] string fileRno)
        {
            return await _uberTransactionalService.ReloadUberMonth(fileRno, this.userId);
        }

        /// <summary>
        /// 月結明細下載
        /// </summary>
        [HttpPost("month/detail/download")]
        public async Task<FileResult> UberDetailDownload([FromBody] Request<UberMonthlyDto> data)
        {
            return await _uberTransactionalService.UberDetailDownload(data, this.userId);
        }

        /// <summary>
        /// Uber group company 查詢
        /// </summary>
        [HttpGet("group/company")]
        public async Task<Result<List<string>>> GetGroupCompany()
        {
            return await _uberTransactionalService.GetGroupCompany(this.userId);
        }

        /// <summary>
        /// 月結資料狀態變更以確認
        /// </summary>
        [HttpPost("month/updata/status")]
        public async Task<Result<string>> RenewStatus([FromForm] string fileRno)
        {
            return await _uberTransactionalService.RenewStatus(fileRno,this.userId);
        }

        /// <summary>
        /// application company 查詢
        /// </summary>
        [HttpGet("application/company")]
        public async Task<Result<List<string>>> GetApplicationCompany()
        {
            return await _uberTransactionalService.GetApplicationCompany(this.userId);
        }

        /// <summary>
        /// WIH 分攤部門重新生成簽核流程
        /// MCP 當前沒有分攤部門，暫時開API修正
        /// </summary>
        [HttpPost("approvalflow/new/wih")]
        public async Task<Result<string>> newApprovalFlow([FromForm] string rno)
        {
            return await _uberTransactionalService.newApprovalFlow(rno);
        }

        [HttpGet("getProgramList")]
        public async Task<Result<List<string>>> GetProgramList()
        {
            return await _uberTransactionalService.GetProgramList();
        }

        /// <summary>
        /// Witravel 更新 Uber 日結行程方案
        /// </summary>
        /// <remarks>
        /// 依 TripId 查詢 Uber 日結行程資料，並將其方案更新為指定值，
        /// 同時以申請人工號記錄修改人與修改時間。
        ///
        /// 驗證規則：
        /// - Program 必須為系統定義的 Uber 方案名稱之一（可由 GET /api/Uber/getProgramList 取得清單），
        ///   例如：一般車資、國內出差、夜間加班、交通車無法搭乘、國外出差、台灣機場接送機…等。
        /// - TripId 必須存在對應的 Uber 日結行程資料。
        ///
        /// 範例請求：
        ///
        ///     POST /api/Uber/witravel/updateProgram
        ///     {
        ///        "tripId": "a1b2c3d4-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
        ///        "program": "夜間加班",
        ///        "userid": "10800000"
        ///     }
        ///
        /// </remarks>
        /// <param name="requestData">更新方案請求資料（TripId、方案名稱、申請人工號，皆為必填）</param>
        /// <returns>
        /// 標準 Result 包裝回應：
        /// - 成功：code = 0
        /// - 方案名稱不存在：回傳錯誤訊息（NullProgram）
        /// - 查無對應 TripId：回傳錯誤訊息（NullUberDayTripId）
        /// </returns>
        [HttpPost("witravel/updateProgram")]
        public async Task<Result<string>> UberUpdateProgram([FromBody] UberWitravelDto requestData)
        {
            return await _uberTransactionalService.UberUpdateProgram(requestData);
        }
    }
}
