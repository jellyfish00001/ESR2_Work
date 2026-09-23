using ERS.DTO;
using ERS.DTO.Approval;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.FinApprover;
using ERS.DTO.Report;
using ERS.IDomainServices;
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
    public class ApprovalFlowController : BaseController
    {
        private IApprovalFlowService _ApprovalFlowService;
        private IFinApproverDomainService _finApproverDomainService;
        private IApprovalFlowDomainService _approvalFlowDomainService;

        public ApprovalFlowController(IApprovalFlowService iApprovalFlowService, IFinApproverDomainService finApproverDomainService,IApprovalFlowDomainService approvalFlowDomainService)
        {
            _ApprovalFlowService = iApprovalFlowService;
            _finApproverDomainService = finApproverDomainService;
            _approvalFlowDomainService = approvalFlowDomainService;
        }
        //產生簽核流程預覽
        [HttpPost("apply/Preview")]
        public async Task<Result<List<ApprovalFlowDto>>> ApplyApprovalFlowPreview(IFormCollection formCollection)
        {
            return await _ApprovalFlowService.ApplyApprovalFlowPreview(formCollection,this.userId);
        }

        //同意
        [HttpPost("approve")]
        public async Task<Result<string>> Approve([FromBody] ProcessFlowDto request)
        {
            request.approverEmplid = this.userId;
            return await _ApprovalFlowService.Approve(request);
        }

        //驳回
        [HttpPost("reject")]
        public async Task<Result<string>> Reject([FromBody] ProcessFlowDto request)
        {
            request.approverEmplid = this.userId;
            request.token = this.token;
            return await _ApprovalFlowService.Reject(request);
        }

        //財務驳回
        [HttpPost("OperableType/reject")]
        public async Task<Result<string>> OperableTypeReject([FromBody] ProcessFlowDto request)
        {
            request.approverEmplid = this.userId;
            request.token = this.token;
            return await _ApprovalFlowService.OperableTypeReject(request);
        }

        //返回
        [HttpPost("return")]
        public async Task<Result<string>> Return([FromBody] ProcessFlowDto request)
        {
            request.approverEmplid = this.userId;
            return await _ApprovalFlowService.Return(request);
        }

        //Uber 返回
        [HttpPost("Uber/return")]
        public async Task<Result<string>> UberReturn([FromBody] ProcessFlowDto request)
        {
            request.approverEmplid = this.userId;
            return await _ApprovalFlowService.UberReturn(request);
        }

        //財務返回
        [HttpPost("OperableType/return")]
        public async Task<Result<string>> OperableTypeReturn([FromBody] ProcessFlowDto request)
        {
            request.approverEmplid = this.userId;
            return await _ApprovalFlowService.OperableTypeReturn(request);
        }

        //財務主管重簽
        [HttpPost("OperableType/review")]
        public async Task<Result<string>> OperableTypeReview([FromBody] ProcessFlowDto request)
        {
            request.approverEmplid = this.userId;
            return await _ApprovalFlowService.OperableTypeReview(request);
        }

        //取消
        [HttpPost("cancel")]
        public async Task<Result<string>> Cancel([FromBody] ProcessFlowDto request)
        {
            request.approverEmplid = this.userId;
            request.token = this.token;
            return await _ApprovalFlowService.Cancel(request);
        }

        //取得當前簽核流程
        [HttpGet("getCurrentFlow")]
        public async Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlow(string rno)
        {
            return await _ApprovalFlowService.GetCurrentApprovalFlow(rno);
        }

        //取得最新簽核流程
        [HttpGet("getCurrentFlowList")]
        public async Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlowList(string rno)
        {
            return await _ApprovalFlowService.GetCurrentApprovalFlowList(rno);
        }

        //取得歷史簽核记录
        [HttpGet("getHistoryFlow")]
        public async Task<Result<List<ApprovalFlowDto>>> GetHistoryApprovalFlow(string rno)
        {
            return await _ApprovalFlowService.GetHistoryApprovalFlow(rno);
        }

        //薪资way2勾选附件不入账需增加签核人
        [HttpGet("AddPostReviewWay2")]
        public async Task<Result<string>> WaytwoAddPostReview(string rno)
        {
            return await _ApprovalFlowService.WaytwoAddPostReview(rno);
        }

        /// <summary>
        /// 取得签核人
        /// </summary>
        [HttpGet("GetFinApprover")]
        public async Task<Result<List<FinApproverDto>>> GetFinApprover(string company, string category, string dept, string type)
        {
            return await _finApproverDomainService.GetFinApprover(company, category, dept, type);
        }
        /// <summary>
        /// 获取待签核列表
        /// </summary>
        [HttpPost("getSelfPendingList")]
        public async Task<Result<List<ToBeSignedDto>>> GetUnSignedList([FromBody] Request<ToBeSignedDto> request)
        {
            return await _ApprovalFlowService.QuerySignedFormByUserId(request, this.userId, this.timeZone);
        }
        [HttpGet("isaccountant1")]
        public async Task<bool> IsAccountant1Sign(string rno) => await _ApprovalFlowService.IsAccountant1Sign(rno, this.userId);

        [HttpGet("isGeneralAffair")]
        public async Task<bool> GetIsGeneralAffairsSign(string rno) => await _ApprovalFlowService.IsGeneralAffairsSign(rno, this.userId);

        //判断是否为单据当前签核人员
        [HttpGet("checkIsSignMember")]
        public async Task<bool> CheckIsSignMember(string rno)
        {
            return await _ApprovalFlowService.CheckIsSignMember(rno, this.userId);
        }

        //判断是否为单据当前纸本签核人员
        [HttpGet("checkIsPaperSignMember")]
        public async Task<bool> CheckIsPaperSignMember(string rno)
        {
            return await _ApprovalFlowService.CheckIsPaperSignMember(rno, this.userId);
        }
        /// <summary>
        /// 判断当前单据区域是否是台湾且费用发生日期是节假日
        /// </summary>
        [HttpGet("checkAreaAndHoliday")]
        public async Task<Result<string>> checkAreaAndHoliday(string rno)
        { 
            return await _ApprovalFlowService.checkAreaAndHoliday(rno);
        }

        [HttpGet("getDummyOrganizationHeadList")]
        public async Task<List<OrganizationHead>> getDummyOrganizationHeadList(string deptid, int? levelFrom, int? levelTo, bool? coHeadRequired)
        {
            return  await _ApprovalFlowService.getDummyOrganizationHeadList(deptid, levelFrom, levelTo, coHeadRequired);
        }

        [HttpGet("returnFinance1")]
        public async Task<Result<string>> returnFinance1([FromQuery] string rno, string reason)
        {
            return await _ApprovalFlowService.ReturnFinance1(rno,reason, this.userId);
        }

        [HttpPost("AllReverseReject")]
        public async Task<Result<string>> AllReverseReject([FromBody] ProcessFlowDto request)
        {
            return await _ApprovalFlowService.AllReverseReject(request.rno, request.comment, this.userId,this.token);
        }

        [HttpPost("PartReverseReturn")]
        public async Task<Result<string>> PartReverseReturn([FromBody] ProcessFlowDto request)
        {
            return await _ApprovalFlowService.PartReverseReturn(request.rno, request.comment, this.userId);
        }

        [HttpGet("CanOperableType")]
        public async Task<Result<string>> CanOperableType(string rno)
        {
            return await _ApprovalFlowService.CanOperableType(rno ,this.userId);
        }
        [HttpGet("testurgeJob")]
        public async Task testurgeJob() =>  await _approvalFlowDomainService.GetOverThreeDays();

        [HttpGet("getPendingCompany")]
        public async Task<Result<List<string>>> GetPendingApprovalCompany(string userId,string type)
        {
            return await _ApprovalFlowService.GetPendingApprovalCompany(this.userId, type);
        }
        [HttpGet("getSignedCompany")]
        public async Task<Result<List<string>>> GetSignedApprovalCompany(string userId)
        {
            return await _ApprovalFlowService.GetSignedApprovalCompany(this.userId);
        }

        [HttpGet("GetOrganizationHeadList")]
        public async Task<List<OrganizationHead>> GetOrganizationHeadList(string deptid, int levelFrom=100, int levelTo=-99, bool coHeadRequired=true)
        {
            return await _ApprovalFlowService.GetOrganizationHeadList(deptid, levelFrom, levelTo, coHeadRequired);
        }
        [HttpPost("RemindPaper")]
        public async Task<Result<string>> RemindPaper([FromBody] List<string> rnoList)
        {
            return (await _ApprovalFlowService.RemindPaper(rnoList, this.userId));
        }

        [HttpPost("downloadSelfPendingList")]
        public async Task<FileResult> DownloadSelfPendingList([FromBody] Request<ToBeSignedDto> request)
        {
            XSSFWorkbook workbook = await _ApprovalFlowService.DownloadSelfPendingList(request, this.userId, this.timeZone);
            string sFileName = $"ReportDetails_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return ExcelFile(workbook, sFileName + ".xlsx");
        }

    }
}
