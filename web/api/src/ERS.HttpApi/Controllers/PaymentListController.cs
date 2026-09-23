using ERS.Attribute;
using ERS.DTO;
using ERS.DTO.Payment;
using ERS.DTO.Print;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class PaymentListController : BaseController
    {
        private IPaymentService _PaymentService;
        private readonly IPrintService _printService;
        public PaymentListController(IPaymentService PaymentService, IPrintService printService)
        {
            _PaymentService = PaymentService;
            _printService = printService;
        }
        /// <summary>
        /// 付款清單生成
        /// </summary>
        [HttpPost("generate")]
        [Permission("ers.PaymentList.Add")]
        public async Task<Result<string>> GeneratePaymentList(IFormCollection formCollection)
        {
            return (await _PaymentService.GeneratePaylist(formCollection, this.userId, this.token));
        }
        /// <summary>
        /// 暂存付款清单查询
        /// </summary>
        /// <param name="request">筛选参数</param>
        [HttpPost("temporary/query")]
        [Permission("ers.PaymentList.View")]
        public async Task<Result<List<CashPaymentHeadDto>>> GetPageTemporaryList([FromBody] Request<string> request)
        {
            return (await _PaymentService.GetPageTemporaryList(request, this.userId));
        }
        /// <summary>
        /// 保存付款清單
        /// </summary>
        [HttpPost("submit")]
        [Permission("ers.PaymentList.Add")]
        public async Task<Result<string>> SubmitPaymentList([FromBody] List<string> sysno)
        {
            return (await _PaymentService.SubmitPaylist(sysno, this.userId));
        }

        /// <summary>
        /// 刪除付款清單
        /// </summary>
        [HttpDelete("delete")]
        [Permission("ers.PaymentList.Delete")]
        public async Task<Result<string>> DeletePaymentList([FromBody] List<string> sysno)
        {
            return (await _PaymentService.DeletePaylist(sysno, this.token));
        }
        /// <summary>
        /// 获取当前登录人待签核的付款清单列表
        /// </summary>
        [HttpPost("currentApprover/query")]
        public async Task<Result<List<CashPaymentHeadDto>>> GetPageCurrentApproverPaymentList([FromBody] Request<string> request)
        {
            return (await _PaymentService.GetPageCurrentApproverPaymentList(request, this.userId));
        }

        /// <summary>
        /// 已付款清单查询
        /// </summary>
        /// <param name="request">筛选参数</param>
        [HttpPost("paylist/paid/query")]
        [Permission("ers.Payment.View")]
        public async Task<Result<List<PaymentListDto>>> GetPagePayList([FromBody] Request<PayParamsDto> request)
        {
            return (await _PaymentService.GetPagePayList(request));
        }
        /// <summary>
        /// 未付款清单查询
        /// </summary>
        /// <param name="request">筛选参数</param>
        [HttpPost("paylist/unpaid/query")]
        [Permission("ers.Payment.View")]
        public async Task<Result<List<PaymentListDto>>> GetPageUnpaidList([FromBody] Request<string> request)
        {
            return (await _PaymentService.GetPageUnpaidList(request, this.userId));
        }

        /// <summary>
        /// 付款清单签核报表查询-Head
        /// </summary>
        /// <param name="request">筛选参数</param>
        [HttpPost("head/query")]
        //[Permission("ers.Payment.View")]
        public async Task<Result<List<PaymentReportDto>>> HeadList([FromBody] Request<QueryPaymentDto> request, string userId)
        {
            return (await _PaymentService.HeadList(request, this.userId));
        }
        /// <summary>
        /// 付款清单签核报表查询-Detail
        /// </summary>
        /// <param name="headSysno">筛选参数</param>
        [HttpGet("detail/query")]
        //[Permission("ers.Payment.View")]
        public async Task<Result<List<PaymentReportDto>>> DetailList(string headSysno)
        {
            return (await _PaymentService.DetailList(headSysno));
        }
        /// <summary>
        /// 按流水单号、银行别查询付款清单
        /// </summary>
        [HttpPost("paylist/details/query")]
        [Permission("ers.Payment.View")]
        public async Task<List<PaymentDetailDto>> GetPaylistBySysNo(string sysno, string bank)
        {
            return (await _PaymentService.GetPaylistDetails(sysno, bank));
        }

        /// <summary>
        /// 点击download按钮下载付款明细
        /// </summary>
        [HttpPost("remittance/download")]
        [Permission("ers.Payment.Download")]
        public async Task<FileResult> DownloadRemittanceExcel([FromBody] RemittanceDto parameters)
        {
            byte[] data = await _PaymentService.GetRemittanceExcel(parameters);
            return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", parameters.sysno + ".xlsx");
        }
        /// <summary>
        /// 点击sysno按钮根据sysno与bank下载零用金付款清单api
        /// </summary>
        [HttpPost("pettylist/download")]
        [Permission("ers.Payment.Download")]
        public async Task<FileResult> DownloadPettyListExcel([FromBody] UpdatePaymentDto request)
        {
            byte[] data = await _PaymentService.GetPettyListExcel(request);
            string fileName = request.bank + "零用金付款清單";
            return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName + ".xlsx");
        }

        /// <summary>
        /// 列印：開新視窗顯示列印 HTML（前端呼叫後直接 window.print）
        /// </summary>
        [HttpPost("pettylist/printhtml")]
        [Permission("ers.Payment.Download")]
        public async Task<Result<string>> PrintPettyListHtml([FromBody] UpdatePaymentDto request)
        {
            return await _printService.GetPettyListPrintHtml(request);
        }
        /// <summary>
        /// 变更付款状态（点击OK）
        /// </summary>
        [HttpPost("paylist/update")]
        [Permission("ers.Payment.Edit")]
        public async Task<Result<string>> UpdatePaymentStatus([FromBody] List<UpdatePaymentDto> parameters)
        {
            return await _PaymentService.UpdatePaymentStatus(parameters);
        }

        /// <summary>
        // 同意
        /// </summary>
        /// <param name="request">筛选参数</param>
        [HttpPost("approve")]
        public async Task<Result<string>> Approve([FromBody] SignParamsDto signParamsDto)
        {
            signParamsDto.userId = this.userId;
            return (await _PaymentService.Approve(signParamsDto));
        }

        /// <summary>
        // 驳回
        /// </summary>
        /// <param name="request">筛选参数</param>
        [HttpPost("reject")]
        public async Task<Result<string>> Reject([FromBody] SignParamsDto signParamsDto)
        {
            signParamsDto.userId = this.userId;
            return (await _PaymentService.Reject(signParamsDto));
        }

        /// <summary>
        // canReverse
        [HttpGet("canReverse")]
        public async Task<bool> canReverse(string rno)
        {
            return (await _PaymentService.canReverse(rno));
        }
    }
    }
