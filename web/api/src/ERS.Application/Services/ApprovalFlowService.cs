using ERS.DomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Approval;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.Report;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Localization;
using Microsoft.AspNetCore.Http;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.ObjectMapping;

namespace ERS.Services
{
    public class ApprovalFlowService : ApplicationService, IApprovalFlowService
    {
        private IApprovalFlowDomainService _ApprovalFlowDomainService;
        private IObjectMapper _ObjectMapper;
        private ICash1DomainService _cash1DomainService;
        private ICash2DomainService _cash2DomainService;
        private ICash2ADomainService _cash2ADomainService;
        private ICash3DomainService _cash3DomainService;
        private ICash4DomainService _cash4DomainService;
        private ICash5DomainService _cash5DomainService;
        private ICash6DomainService _cash6DomainService;
        private ICashXDomainService _cashXDomainService;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;
        private IBDExpenseRepository _bdExpenseRepository;
        private ICompanyRepository _companyRepository;
        public ApprovalFlowService(
            IApprovalFlowDomainService iApprovalFlowDomainService,
            ICash1DomainService cash1DomainService,
            IObjectMapper iObjectMapper,
            ICash2DomainService cash2DomainService,
            ICash2ADomainService cash2ADomainService,
            ICash3DomainService cash3DomainService,
            ICash4DomainService cash4DomainService,
            ICash5DomainService cash5DomainService,
            ICash6DomainService cash6DomainService,
            ICashXDomainService cashXDomainService,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository,
            IBDExpenseRepository bdExpenseRepository,
            ICompanyRepository companyRepository)
        {
            _ApprovalFlowDomainService = iApprovalFlowDomainService;
            _cash1DomainService = cash1DomainService;
            _ObjectMapper = iObjectMapper;
            _cash2DomainService = cash2DomainService;
            _cash2ADomainService = cash2ADomainService;
            _cash3DomainService = cash3DomainService;
            _cash4DomainService = cash4DomainService;
            _cash5DomainService = cash5DomainService;
            _cash6DomainService = cash6DomainService;
            _cashXDomainService = cashXDomainService;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
            _bdExpenseRepository = bdExpenseRepository;
            _companyRepository = companyRepository;
            LocalizationResource = typeof(ERSResource);
        }
        public async Task<Result<List<ApprovalFlowDto>>> ApplyApprovalFlowPreview(IFormCollection formCollection, string userId)
        {
            string formCode = formCollection["formCode"];
            CashHead cashHead =new CashHead();
            List<CashHead> cashHeadList= new List<CashHead>();
            switch (formCode)
            {
                case "CASH_1":
                    cashHead = _cash1DomainService.TransformAndSetData(formCollection, userId);
                    break;
                case "CASH_2":
                    cashHead = _cash2DomainService.TransformAndSetData(formCollection, userId);
                    //一般交际填单默认带报销情境里面该公司别下的交际费一项，后面起单时需要用到报销情境的ID
                    BDExpenseSenario senario = (await _bDExpenseSenarioRepository.WithDetailsAsync()).Where(s => s.company == cashHead.company && s.category == ERSConsts.SenarioCategoryEnum.DefaultEntertainment1.ToValue()).FirstOrDefault();
                    if (senario != null)
                    {
                        string area = await _companyRepository.GetArea(cashHead.company);
                        await CashDetailExpenseFieldValidator.ApplyEntertainmentDefaultSenarioAsync(
                            cashHead.CashDetailList, senario, area, _bdExpenseRepository);
                    }
                    break;
                case "CASH_2A":
                    cashHead = _cash2ADomainService.TransformAndSetData(formCollection, userId);
                    //一般交际填单默认带报销情境里面该公司别下的交际费一项，后面起单时需要用到报销情境的ID
                    BDExpenseSenario senario2 = (await _bDExpenseSenarioRepository.WithDetailsAsync()).Where(s => s.company == cashHead.company && s.category == ERSConsts.SenarioCategoryEnum.DefaultEntertainment2.ToValue()).FirstOrDefault();
                    if (senario2 != null)
                    {
                        string area2 = await _companyRepository.GetArea(cashHead.company);
                        await CashDetailExpenseFieldValidator.ApplyEntertainmentDefaultSenarioAsync(
                            cashHead.CashDetailList, senario2, area2, _bdExpenseRepository);
                    }
                    break;
                case "CASH_3":
                    cashHead =await _cash3DomainService.TransformAndSetData(formCollection, userId);
                    break;
                case "CASH_4":
                    cashHead = _cash4DomainService.TransformAndSetData(formCollection, userId);
                    break;
                case "CASH_5":
                    cashHead =await _cash5DomainService.TransformAndSetData(formCollection, userId);
                    break;
                case "CASH_6":
                    cashHead = _cash6DomainService.TransformAndSetData(formCollection, userId);
                    break;
                case "CASH_X":
                    cashHeadList =await _cashXDomainService.TransformAndSetData(formCollection, userId,"P");
                    break;
                default:
                    throw new Exception("Unsupported form code");
            }
            //薪資拆單，取第一筆資料進行簽核預覽
            if (formCode == "CASH_X")
            {
                cashHead = cashHeadList.FirstOrDefault();
            }
            return await _ApprovalFlowDomainService.ApplyApprovalFlow(cashHead, cashHead.CashDetailList.ToList(), cashHead.CashAmount,true);
        }

        public async Task<Result<ApprovalFlowDto>> GetApprovalFlowById(Guid? id)
        {
            return await _ApprovalFlowDomainService.GetApprovalFlowById(id);
        }

        public async Task<Result<List<ApprovalFlowDto>>> GetApprovalFlowByRno(string rno)
        {
            return await _ApprovalFlowDomainService.GetApprovalFlowByRno(rno);
        }

        public async Task<Result<List<ApprovalFlowDto>>> ApplyApprovalFlow(CashHeadDto cashHead, List<CashDetailDto> cashDetails,CashAmountDto cashAmountDto)
        {
            CashHead cashHeadEntity = _ObjectMapper.Map<CashHeadDto, CashHead>(cashHead);
            CashAmount cashAmount = _ObjectMapper.Map<CashAmountDto, CashAmount>(cashAmountDto);
            List<CashDetail> cashDetailEntities = _ObjectMapper.Map<List<CashDetailDto>, List<CashDetail>>(cashDetails);
            return await _ApprovalFlowDomainService.ApplyApprovalFlow(cashHeadEntity, cashDetailEntities,cashAmount);
        }

        public async Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlow(string rno)
        {
            return await _ApprovalFlowDomainService.GetCurrentApprovalFlow(rno);
        }

        public async Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlowList(string rno)
        {
            return await _ApprovalFlowDomainService.GetCurrentApprovalFlowList(rno, false);
        }

        public async Task<Result<string>> Approve(ProcessFlowDto request)
        {
            return await _ApprovalFlowDomainService.Approve(request);
        }
        public async Task<Result<string>> Reject(ProcessFlowDto request)
        {
            return await _ApprovalFlowDomainService.Reject(request);
        }
        public async Task<Result<string>> OperableTypeReject(ProcessFlowDto request)
        {
            return await _ApprovalFlowDomainService.OperableTypeReject(request);
        }
        public async Task<Result<string>> Cancel(ProcessFlowDto request)
        {
            return await _ApprovalFlowDomainService.Cancel(request);
        }
        public async Task<Result<List<ApprovalFlowDto>>> GetHistoryApprovalFlow(string rno)
        {
            return await _ApprovalFlowDomainService.GetHistoryApprovalFlow(rno);
        }
        public async Task<Result<string>> WaytwoAddPostReview(string rno)
        {
            return await _ApprovalFlowDomainService.WaytwoAddPostReview(rno);
        }
        public async Task<Result<string>> AddPostReviewer(CashHeadDto cashHead, bool iswaytwo, bool bypassSite,string type,string step)
        {
            CashHead cashHeadEntity = _ObjectMapper.Map<CashHeadDto, CashHead>(cashHead);

            return await _ApprovalFlowDomainService.AddPostReviewer(cashHeadEntity, iswaytwo, bypassSite,type,step);
        }

        public async Task<Result<List<ApprovalFlowDto>>> GetOverThreeDays()
        {
            return await _ApprovalFlowDomainService.GetOverThreeDays();
        }
        public async Task<Result<List<ApprovalFlowDto>>> UrgeSignature()
        {
            return await _ApprovalFlowDomainService.UrgeSignature();
        }
        public async Task<Result<List<ToBeSignedDto>>> QuerySignedFormByUserId(Request<ToBeSignedDto> request, string userId, string timeZone) =>
            await _ApprovalFlowDomainService.QuerySignedFormByUserId(request, userId,  timeZone);
        public async Task<bool> IsAccountant1Sign(string rno, string cuser) => await _ApprovalFlowDomainService.GetIsAccountant1Sign(rno, cuser);

        public async Task<bool> IsGeneralAffairsSign(string rno, string cuser) => await _ApprovalFlowDomainService.IsGeneralAffairsSign(rno, cuser);

        public async Task<bool> CheckIsSignMember(string rno, string userId) => await _ApprovalFlowDomainService.CheckIsSignMember(rno, userId);

        public async Task<bool> CheckIsPaperSignMember(string rno, string userId) => await _ApprovalFlowDomainService.CheckIsPaperSignMember(rno, userId);

        public async Task<Result<string>> checkAreaAndHoliday( string rno) =>
            await _ApprovalFlowDomainService.checkAreaAndHoliday(rno);

        public async Task<Result<string>> Return(ProcessFlowDto request)
        {
            return await _ApprovalFlowDomainService.Return(request);
        }

        public async Task<Result<string>> UberReturn(ProcessFlowDto request)
        {
            return await _ApprovalFlowDomainService.UberReturn(request);
        }

        public async Task<Result<string>> OperableTypeReturn(ProcessFlowDto request)
        {
            return await _ApprovalFlowDomainService.OperableTypeReturn(request);
        }

        public async Task<Result<string>> OperableTypeReview(ProcessFlowDto request)
        {
            return await _ApprovalFlowDomainService.OperableTypeReview(request);
        }

        public async  Task<Result<string>> ApplicantSupplementApprove(string rno, string userId, CashHeadDto cashHeadDto)
        {
            CashHead cashHead= _ObjectMapper.Map<CashHeadDto, CashHead>(cashHeadDto);
            return await _ApprovalFlowDomainService.ApplicantSupplementApprove(rno, userId,cashHead);
        }

        public async Task<List<OrganizationHead>> getDummyOrganizationHeadList(string deptid, int? levelFrom, int? levelTo, bool? coHeadRequired)
        {
            return await _ApprovalFlowDomainService.GetDummyOrganizationHeadList(
               deptid,
               null,
               levelFrom ?? 99,
               levelTo ?? -99,
               coHeadRequired ?? true
           );
        } 

        public async Task<Result<string>> ReturnFinance1(string rno, string reason, string userId)
        {
            return await _ApprovalFlowDomainService.ReturnFinance1(rno, reason, userId);
        }
        public async Task<Result<string>> AllReverseReject(string rno, string comment, string userId, string token)
        {
            return await _ApprovalFlowDomainService.AllReverseReject(rno,comment, userId, token);
        }
        public async Task<Result<string>> PartReverseReturn(string rno, string comment, string userId)
        {
            return await _ApprovalFlowDomainService.PartReverseReturn(rno,comment, userId);
        }

        public async Task<Result<string>> CanOperableType(string rno, string userId)
        {
            return await _ApprovalFlowDomainService.CanOperableType(rno, userId);
        }
        public async Task<Result<List<string>>> GetPendingApprovalCompany(string userId, string type) {

            return await _ApprovalFlowDomainService.GetPendingApprovalCompany(userId,type);
        }
        public async Task<Result<List<string>>> GetSignedApprovalCompany(string userId)
        {

            return await _ApprovalFlowDomainService.GetSignedApprovalCompany(userId);
        }

        public async Task<List<OrganizationHead>> GetOrganizationHeadList(string deptid, int levelFrom, int levelTo, bool coHeadRequired)
        {
            return await _ApprovalFlowDomainService.GetOrganizationHeadList(deptid, levelFrom, levelTo, coHeadRequired);
        }
        public async Task<Result<string>> RemindPaper(List<string> rnoList, string userId)
        {
            return await _ApprovalFlowDomainService.RemindPaper(rnoList, userId);
        }

        public async Task<XSSFWorkbook> DownloadSelfPendingList(Request<ToBeSignedDto> request, string userId, string timeZone)
        {
            var resultworkbook = await _ApprovalFlowDomainService.DownloadSelfPendingList(request, userId, timeZone);
            ISheet sheet = resultworkbook.GetSheet("sheet");
            IRow rowHeader = sheet.CreateRow(0);
            rowHeader.CreateCell(0).SetCellValue(L["company"]);
            rowHeader.CreateCell(1).SetCellValue(L["rno"]);
            rowHeader.CreateCell(2).SetCellValue(L["formname"]);
            rowHeader.CreateCell(3).SetCellValue(L["ReimbursementScene"]);
            rowHeader.CreateCell(4).SetCellValue(L["selfsignform.requirespaperattachment"]);
            rowHeader.CreateCell(5).SetCellValue(L["currency"]);
            rowHeader.CreateCell(6).SetCellValue(L["actamt"]);
            rowHeader.CreateCell(7).SetCellValue(L["selfsignform.cuser"]);
            rowHeader.CreateCell(8).SetCellValue(L["cname"]);
            rowHeader.CreateCell(9).SetCellValue(L["applicant-dept"]);
            rowHeader.CreateCell(10).SetCellValue(L["cdate"]);
            rowHeader.CreateCell(11).SetCellValue(L["stepname"]);
            rowHeader.CreateCell(12).SetCellValue(L["selfsignform.pendingDays"]);
            rowHeader.CreateCell(13).SetCellValue(L["selfsignform.vendor"]);
            return resultworkbook;
        }
    }
}
