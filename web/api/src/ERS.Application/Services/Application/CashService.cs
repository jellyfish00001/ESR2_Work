using Volo.Abp.ObjectMapping;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Approval;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Newtonsoft.Json;
using System.Linq;
using System;

namespace ERS.Services.Application
{
    public class CashService : ApplicationService, ICashService
    {
        private IApprovalDomainService _ApprovalDomainService;
        private IApplicationDomainService _ApplicationDomainService;
        private ICashDetailRepository _cashDetailRepository;
        private IObjectMapper _ObjectMapper;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;
        private IInvoiceRepository _invoiceRepository;
        private ICashHeadRepository _cashHeadRepository;
        public CashService(
            IApprovalDomainService ApprovalDomainService,
            IApplicationDomainService ApplicationDomainService,
            ICashDetailRepository cashDetailRepository,
            IObjectMapper objectMapper,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository,
            IInvoiceRepository invoiceRepository,
            ICashHeadRepository cashHeadRepository)
        {
            _ApprovalDomainService = ApprovalDomainService;
            _ApplicationDomainService = ApplicationDomainService;
            _cashDetailRepository = cashDetailRepository;
            _ObjectMapper = objectMapper;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
            _invoiceRepository = invoiceRepository;
            _cashHeadRepository = cashHeadRepository;
        }
        public async Task<Result<string>> Approval(SignDto data, string cuser, string token) => await _ApprovalDomainService.Approval(data, cuser, token, "web");
        public async Task<Result<string>> CashXApproval(IFormCollection formCollection, string cuser, string token) => await _ApprovalDomainService.CashXApproval(formCollection, cuser, token, "web");
        public async Task<Result<string>> Reject(SignDto data, string cuser, string token) => await _ApprovalDomainService.Reject(data, cuser, token, "web");
        public async Task<Result<List<SignlogDto>>> GetHistoricalSignRecords(string rno) => await _ApprovalDomainService.QueryHistoricalSignRecords(rno);
        public async Task<Result<SignProcessAndLogDto>> GetSignLogs(string rno, string token) => await _ApprovalDomainService.GetSignLogs(rno, token);
        public async Task<Result<List<AlistDto>>> GetSignedData(string rno) => await _ApprovalDomainService.QuerySignedData(rno);
        public async Task<Result<List<ToBeSignedDto>>> QuerySignedFormByUserId(Request<string> parameters, string userId) => await _ApprovalDomainService.QuerySignedFormByUserId(parameters, userId);
        public async Task<Result<string>> Cancel(string rno, string cuser, string token) => await _ApprovalDomainService.Cancel(rno, cuser, token);
        public async Task<Result<string>> Transform(SignDto data, string cuser, string token) => await _ApprovalDomainService.Transform(data, cuser, token);
        public async Task<bool> IsAccountant1Sign(string rno, string cuser) => await _ApprovalDomainService.GetIsAccountant1Sign(rno, cuser);
        public async Task<bool> SendMail(string msg, string subject) => await _ApprovalDomainService.SendMail(msg, subject);
        /// <summary>
        /// 是否有類似單據申請過
        /// </summary>
        public async Task<Result<List<CashDetailDto>>> CheckIsDuplicateFormInfo(IFormCollection formCollection)
        {
            Result<List<CashDetailDto>> result = new Result<List<CashDetailDto>>();
            string detailDtos = formCollection["cashDetailDto"];
            IList<CashDetailDto> dData = JsonConvert.DeserializeObject<IList<CashDetailDto>>(detailDtos);
            List<CashDetail> details = new List<CashDetail>();

            foreach (var d in dData)
            {
                if (d.formcode == ERSConsts.FormCode.CASH_2.ToString() || d.formcode == ERSConsts.FormCode.CASH_2A.ToString())
                {
                    BDExpenseSenario senario = new BDExpenseSenario();
                    if (d.formcode == ERSConsts.FormCode.CASH_2.ToString())
                    {
                        senario = (await _bDExpenseSenarioRepository.WithDetailsAsync()).Where(s => s.company == d.company && s.category == ERSConsts.SenarioCategoryEnum.DefaultEntertainment1.ToValue()).FirstOrDefault();

                    }
                    else if (d.formcode == ERSConsts.FormCode.CASH_2A.ToString())
                    {
                        senario = (await _bDExpenseSenarioRepository.WithDetailsAsync()).Where(s => s.company == d.company && s.category == ERSConsts.SenarioCategoryEnum.DefaultEntertainment2.ToValue()).FirstOrDefault();

                    }
                    if (senario == null)
                    {
                        result.message = L["ExpenseSenarioNotExist"];
                        result.status = 2;
                        return result;
                    }
                    else
                    {
                        d.expcode = senario.expensecode;
                    }
                }
                // 找有相同類似的單據
                List<CashDetail> duplicateData = await _cashDetailRepository.CheckIsDuplicateFormInfo(d.costdeptid, d.rdate, d.expcode, d.amount1);

                var dupRnoList = duplicateData.Where(s => !s.rno.Equals(d.rno)).Select(x => x.rno).ToList();
                var dupHeads = (await _cashHeadRepository.GetCashHead(dupRnoList))
                    .Where(w => w.payeeId.Equals(d.payeeid)).Select(x => x.rno)
                    .ToList();
                //检查卖方统编
                List<CashDetail> duplicateData2 = new List<CashDetail>();
                duplicateData2 = duplicateData.Where(x => dupHeads.Contains(x.rno)).ToList();

                var rnolist = duplicateData2.Select(c => c.rno).Distinct().ToList();

                // 獲取符合條件的 CashHead 數據
                var validCashHeads = (await _cashHeadRepository.GetCashHead(rnolist))
                    .Where(w => w.status != ERSConsts.FormStatus.Rejected.ToValue() && w.status != ERSConsts.FormStatus.Canceled.ToValue())
                    .ToList();

                // 提取有效的 rno 列表
                var validRnoList = validCashHeads.Select(h => h.rno).Distinct().ToList();

                // 過濾 duplicateData，只保留有效的 rno，並排除自己的 rno
                duplicateData2 = duplicateData2
                    .Where(c => c.rno != d.rno && validRnoList.Contains(c.rno)) // 確保其 rno 在 validRnoList 中
                    .ToList();

                details.AddRange(duplicateData2);
            }
            List<CashDetailDto> cashDetailDtos = _ObjectMapper.Map<List<CashDetail>, List<CashDetailDto>>(details);

            result.data = cashDetailDtos;
            result.status = 1;

            return result;

        }

        public async Task<Result<List<InvoiceDto>>> CheckInvoice(IFormCollection formCollection)
        {
            Result<List<InvoiceDto>> result = new Result<List<InvoiceDto>>();
            string invDtos = formCollection["invs"];
            IList<InvoiceDto> iData = JsonConvert.DeserializeObject<IList<InvoiceDto>>(invDtos);
            List<InvoiceDto> invioces = new List<InvoiceDto>();

            foreach (var d in iData)
            {
                var preInvno = "";
                var nextInvno = "";
                if (!string.IsNullOrEmpty(d.invno))
                {
                    if (char.IsDigit(d.invno[1]))
                    {
                        preInvno = d.invno[0] + (int.Parse(d.invno.Substring(1)) - 1).ToString("D9");
                        nextInvno = d.invno[0] + (int.Parse(d.invno.Substring(1)) + 1).ToString("D9");
                    }
                    else
                    {
                        preInvno = d.invno.Substring(0, 2) + (int.Parse(d.invno.Substring(2)) - 1).ToString("D8");
                        nextInvno = d.invno.Substring(0, 2) + (int.Parse(d.invno.Substring(2)) + 1).ToString("D8");
                    }
                }

                List<Invoice> invs = (await _invoiceRepository.WithDetailsAsync())
                    .Where(x => x.invno.Equals(preInvno) || x.invno.Equals(nextInvno)).ToList();
                CashDetail cashDetail = (await _cashDetailRepository.WithDetailsAsync()).WhereIf(invs.Count > 0, c => c.rno.Equals(invs[0].rno)).FirstOrDefault();
                CashHead cashHead = (await _cashHeadRepository.WithDetailsAsync()).WhereIf(invs.Count > 0, c => c.rno.Equals(invs[0].rno)).FirstOrDefault();
                if (cashDetail != null && cashHead != null && invs.Count > 0)
                {
                    //相同的费用归属部门以及projectcode
                    if (cashDetail.deptid.Contains(d.costDept) && cashHead.projectcode.Equals(d.projectCode))
                    {
                        List<InvoiceDto> iDtos = _ObjectMapper.Map<List<Invoice>, List<InvoiceDto>>(invs);
                        foreach (var i in iDtos)
                        {
                            i.originalInvno = d.invno;
                        }
                        invioces.AddRange(iDtos);
                    }
                }
            }
            result.data = invioces;
            result.status = 1;
            return result;

        }

        public async Task<Result<List<CashDetailDto>>>GetReimbursementDescription(List<string> rnolist)
        {
            Result<List<CashDetailDto>> result = new Result<List<CashDetailDto>>();
            if (rnolist == null || rnolist.Count == 0){
              result.message = "Reimbursement list is empty or null.";
              result.status = 2;
              return result;
            }

            bool allStartWithF = rnolist.All(rno => 
                !string.IsNullOrWhiteSpace(rno) && 
                rno.Trim().StartsWith("F", StringComparison.OrdinalIgnoreCase)
            );

            if (!allStartWithF){
                result.message = "包含非廠商與總務報銷表單，請重新選擇";
                result.status = 2;  // 或你定義的錯誤碼
                return result;
            }

            var query = await _cashDetailRepository.WithDetailsAsync();
            List<CashDetail> cDetails = query.AsEnumerable()
                                        .Where(d=>rnolist.Contains(d.rno))
                                        .ToList();
            if (cDetails == null || cDetails.Count == 0){
              result.message = "No Reimburstment Description!"; 
              result.status = 2;
              return result;
            }

            result.data = _ObjectMapper.Map<List<CashDetail>, List<CashDetailDto>>(cDetails);
            result.status = 1;
            return result;
        }
    }
}

