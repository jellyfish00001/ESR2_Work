using ERS.DTO;
using ERS.DTO.UberFare;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]

#endif
    [Authorize(AuthenticationSchemes = "DSP")]
    [ApiExplorerSettings(GroupName = "DSP")]
    [Route("api/dsp")]
    public class DspController : BaseController
    {
        public IUberTransactionalService _uberTransactionalService;

        public DspController(IUberTransactionalService iuberTransactionalService)
        {
            _uberTransactionalService = iuberTransactionalService;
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
