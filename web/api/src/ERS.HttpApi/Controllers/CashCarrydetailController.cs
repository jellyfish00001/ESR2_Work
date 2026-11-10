
using ERS.DTO;
using ERS.Entities;
using ERS.IRepositories;
using ERS.DTO.CashCarryDetail;
using ERS.IDomainServices;
using ERS.DTO.CashFile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class CashCarrydetailController : BaseController
    {
        private ICashCarryDetailDomainService _CashCarrydetailDomainService;
        private ICashCarryHeadDetailDomainService _CashCarryHeadDetailDomainService;
        private IOutSapMessageDomainService _OutSapMessageDomainService;
        private IOutArSapMessageDomainService _OutArSapMessageDomainService;
        private IInsapErsSaPostDomainService _InsapErsSaPostDomainService;
        private IArPaymentApprovalDomainService _arPaymentApprovalDomainService;
        private IArPaymentHeadRepository _ArPaymentHeadRepository;

        public CashCarrydetailController(
            ICashCarryDetailDomainService CashCarrydetailDomainService,
            ICashCarryHeadDetailDomainService CashCarryHeadAndDetailDomainService,
            IOutSapMessageDomainService OutSapMessageDomainService,
            IOutArSapMessageDomainService OutArSapMessageDomainService,
            IInsapErsSaPostDomainService InsapErsSaPostDomainService,
            IArPaymentApprovalDomainService arPaymentApprovalDomainService,
            IArPaymentHeadRepository ArPaymentHeadRepository
            )
        {
            _CashCarrydetailDomainService = CashCarrydetailDomainService;
            _CashCarryHeadDetailDomainService = CashCarryHeadAndDetailDomainService;
            _OutSapMessageDomainService = OutSapMessageDomainService;
            _OutArSapMessageDomainService = OutArSapMessageDomainService;
            _InsapErsSaPostDomainService = InsapErsSaPostDomainService;
            _arPaymentApprovalDomainService = arPaymentApprovalDomainService;
            _ArPaymentHeadRepository = ArPaymentHeadRepository;
        }

        [HttpPost("UpdateCashCarrydetailData")]
        public async Task<Result<string>> UpdateCashCarrydetailData([FromBody] RequestCashCarryDetailDto requestDetailDto) => await _CashCarrydetailDomainService.UpdateCashCarrydetail(requestDetailDto, this.userId);

        [HttpGet("GetCashCarryDetailData")]
        public async Task<Result<List<CashCarryDetailDto>>> GetCarryDetailByRno(string rno) => await _CashCarrydetailDomainService.GetCarryDetailByRno(rno);
        /// <summary>
        /// 重構 SaveCashCarryDetail 方法使用
        /// </summary>
        [HttpPost("SaveCashCarryHeadAndDetail")]
        public async Task<Result<string>> SaveCashCarryHeadAndDetail(string rno) => await _CashCarryHeadDetailDomainService.SaveCashCarryHeadAndDetail(rno, this.userId);

        [HttpPost("CheckIsPostFailandFinance2")]
        public async Task<bool> CheckIsPostFailandFinance2(string rno, string type, string company, string alluserid)
        {
            var allowedUserIds = _CashCarrydetailDomainService.ToAllowedUserIds(alluserid, this.userId);
            return await _CashCarrydetailDomainService.CheckIsPostFailandFinance2(rno, allowedUserIds, type, company);
        }

        [HttpPost("CheckIsFinance1or2")]
        public async Task<bool> CheckIsFinance1or2(string rno, string type, string company, string alluserid)
        {
            var allowedUserIds = _CashCarrydetailDomainService.ToAllowedUserIds(alluserid, this.userId);
            return await _CashCarrydetailDomainService.CheckIsFinance1or2(rno, allowedUserIds, company);
        }

        [HttpPost("CheckAllReversedStatus")]
        public async Task<bool> CheckAllReversedStatus(string rno) => await _CashCarrydetailDomainService.CheckAllReversedStatus(rno);

        [HttpPost("CheckStatusCanReject")]
        public async Task<bool> CheckStatusCanReject(string rno) => await _CashCarrydetailDomainService.CheckStatusCanReject(rno);

        [HttpPost("RePostToSAP")]
        public async Task<Result<string>> RePostToSAP(string rno) => await _CashCarrydetailDomainService.RePostToSAP(rno, this.userId);
        /// <summary>
        /// 只拋送一筆單據(簽核完畢 Unposted)
        /// </summary>
        [HttpPost("ProcessSingleRnoAsync")]
        public async Task ProcessSingleRnoAsync(string rno) => await _CashCarrydetailDomainService.ProcessSingleRnoAsync(rno);

        /// <summary>
        /// Job測試用
        /// </summary>
        [HttpPost("HandleSapData")]
        public async Task HandleSapData() => await _OutArSapMessageDomainService.HandleArSapDataJob_DR();

        [HttpPost("HandleSapData2")]
        public async Task HandleSapData2()
        {
            ArPaymentHead arHead = await _ArPaymentHeadRepository.GetByRnoAsync("202610050000185");

            var result = await _arPaymentApprovalDomainService.AddARPostReviewer(arHead, "post", ERSConsts.FinanceSignType.PostReview.ToValue());
        }

        [HttpPost("HandleSapData_SA")]
        public async Task HandleSapData_SA() => await _InsapErsSaPostDomainService.HandleArSapDataJob_SA();
       
        /// <summary>
        /// Job測試用
        /// </summary>
        [HttpPost("SendToSap")]
        public async Task SendToSap() => await _CashCarrydetailDomainService.SendToSap();

        /// <summary>
        /// 入账明细报表页面--回转更新传票号docno
        /// </summary>
        [HttpPost("UpdateReverseDocno")]
        public async Task<Result<string>> UpdateReverseDocno([FromBody] Request<CashCarryStatusDto> request)
        {
            return (await _CashCarrydetailDomainService.UpdateReverseDocno(request, this.userId));

        }

        /// <summary>
        /// 依據附件產出入帳明細
        /// </summary>
        [HttpPost("CashCarryHeadAndDetailByFile")]
        public async Task<Result<string>> CashCarryByFile([FromBody] Request<UpdateFileRequestDto> request)
        {
            return (await _CashCarrydetailDomainService.CashCarryByFile(request, this.userId));
        }
    }
}
