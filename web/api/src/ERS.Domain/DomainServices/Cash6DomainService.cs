﻿using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Application;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.Employee;
using ERS.DTO.Invoice;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class Cash6DomainService : CommonDomainService, ICash6DomainService
    {
        private IObjectMapper _ObjectMapper;
        private IAutoNoRepository _AutoNoRepository;
        private ICashHeadRepository _CashHeadRepository;
        private ICashDetailRepository _CashDetailRepository;
        private ICashFileRepository _CashFileRepository;
        private IInvoiceRepository _InvoiceRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IInvoiceDomainService _InvoiceDomainService;
        private IApprovalPaperDomainService _EFormPaperDomainService;
        private IMinioDomainService _MinioDomainService;
        private IConfiguration _Configuration;
        private IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private IConfiguration _configuration;
        private IApprovalPaperRepository _EFormPaperRepository;
        private IMinioDomainService _minioDomainService;
        private IApprovalFlowDomainService _approvalFlowDomainService;
        private IAppConfigRepository _appConfigRepository;
        private ISubBankinfoRepository _SubBankInfoRepository;
        private IBankinfoRepository _bankinfoRepository;
        private ICompanyRepository _CompanyRepository;
        private IBDExpenseSenarioDomainService _bDExpenseSenarioDomainService;
        private IEmployeeDomainService _employeeDomainService;
        private IBDInvoiceFolderDomainService _bDInvoiceFolderDomainService;
        private IBDInvoiceTypeRepository _bDInvoiceTypeRepository;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;

        public Cash6DomainService(
            IObjectMapper ObjectMapper,
            IAutoNoRepository AutoNoRepository,
            ICashHeadRepository CashHeadRepository,
            ICashDetailRepository CashDetailRepository,
            ICashFileRepository CashFileRepository,
            IInvoiceRepository InvoiceRepository,
            ICashAmountRepository CashAmountRepository,
            IInvoiceDomainService InvoiceDomainService,
            IApprovalPaperDomainService EFormPaperDomainService,
            IMinioDomainService MinioDomainService,
            IApprovalPaperRepository EFormPaperRepository,
            IApprovalFlowDomainService approvalFlowDomainService,
            IConfiguration Configuration,
            IBDInvoiceFolderRepository BDInvoiceFolderRepository,
            IConfiguration configuration,
            IMinioDomainService minioDomainService,
            IAppConfigRepository appConfigRepository,
            ISubBankinfoRepository SubBankInfoRepository,
            IBankinfoRepository bankinfoRepository,
            ICompanyRepository companyRepository,
            IBDExpenseSenarioDomainService bDExpenseSenarioDomainService,
            IEmployeeDomainService employeeDomainService,
            IBDInvoiceFolderDomainService bDInvoiceFolderDomainService,
            IBDInvoiceTypeRepository bDInvoiceTypeRepository,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository
        )
        {
            _ObjectMapper = ObjectMapper;
            _AutoNoRepository = AutoNoRepository;
            _CashHeadRepository = CashHeadRepository;
            _CashDetailRepository = CashDetailRepository;
            _CashFileRepository = CashFileRepository;
            _InvoiceRepository = InvoiceRepository;
            _CashAmountRepository = CashAmountRepository;
            _InvoiceDomainService = InvoiceDomainService;
            _EFormPaperDomainService = EFormPaperDomainService;
            _MinioDomainService = MinioDomainService;
            _Configuration = Configuration;
            _BDInvoiceFolderRepository = BDInvoiceFolderRepository;
            _EFormPaperRepository = EFormPaperRepository;
            _configuration = configuration;
            _minioDomainService = minioDomainService;
            _approvalFlowDomainService = approvalFlowDomainService;
            _appConfigRepository = appConfigRepository;
            _SubBankInfoRepository = SubBankInfoRepository;
            _bankinfoRepository = bankinfoRepository;
            _CompanyRepository = companyRepository;
            _bDExpenseSenarioDomainService = bDExpenseSenarioDomainService;
            _employeeDomainService = employeeDomainService;
            _bDInvoiceFolderDomainService = bDInvoiceFolderDomainService;
            _bDInvoiceTypeRepository = bDInvoiceTypeRepository;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
        }
        public async Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status = "P")
        {
            Result<CashResult> result = new();
            CashResult cash = new();
            result.status = 2;
            CashHead list = TransformAndSetData(formCollection, user);
            string Applicationstatus = list.status;
            if (!string.IsNullOrEmpty(list.rno))
            {
                //判断单据是否在签核中
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(list.rno);
                if (cashHead != null)
                {
                    if (!new string[] { ERSConsts.FormStatus.Temporary.ToValue(), ERSConsts.FormStatus.Rejected.ToValue(), ERSConsts.FormStatus.Returned.ToValue(), ERSConsts.FormStatus.Canceled.ToValue() }.Contains(cashHead.status))
                    {
                        result.message = string.Format(L["008"], L[cashHead.status]);
                        return result;
                    }
                }
                if (await _CashHeadRepository.IsSelfCreate(list.rno, user))
                {
                    result.message = L["009"];
                    return result;
                }
            }
            // 检查选择发票是否有异常
            List<Guid?> Iids = list.InvoiceList.Where(i => i.invoiceid != null).Select(i => i.invoiceid).Distinct().ToList();
            var invoiceContextById = list.InvoiceList
                .Select(invoice => new { invoice, RowNo = invoice.seq })
                .Where(x => x.invoice.invoiceid.HasValue)
                .GroupBy(x => x.invoice.invoiceid.Value)
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var first = g.First();
                        return (first.RowNo, first.invoice.invno ?? string.Empty);
                    });
            // 如果是送出且不是app才检查
            if (status.Equals("P") && list.clientType != "app" && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                var (isAbnormal, abnormalDetails) = await _bDInvoiceFolderDomainService.CheckAllInvoiceIsAbnormal(Iids, user, list.rno != null ? list.rno : "", invoiceContextById);
                if (isAbnormal)
                {
                    var messages = abnormalDetails;
                    result.message = string.Join(";<br>", messages);
                    return result;
                }
            }
            //check
            string noNeedCheckBankCompanyInfo = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == ERSConsts.AppconfigKeyEnum.no_needBankInfo.ToString()).FirstOrDefault().value;
            if (!noNeedCheckBankCompanyInfo.Contains(list.company))
            {
                BankInfoDto data = await _employeeDomainService.GetBankByEmpIdAndCompany(list.payeeId, list.company);
                list.SetPayeeBank(data);
            }
            if (status.Equals("P"))
            {
                list.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            }
            else
            {
                list.status = ERSConsts.FormStatus.Temporary.ToValue();
            }
            if (status == "T")
                list.SetKeepStatus("RQ601");
            if (!list.CheckIsExistRno())
            {
                string rno = await _AutoNoRepository.CreateCash6No();
                list.SetRno(rno);
            }
            else
            {
                await DeleteData(list);
                list.SetRno(list.rno);
            }
            //set inv type code
            foreach (Invoice inv in list.InvoiceList)
            {
                BDInvoiceType invType = (await _bDInvoiceTypeRepository.WithDetailsAsync()).Where(x => x.InvTypeCode == inv.invTypeCode).FirstOrDefault();
                if (invType != null)
                {
                    inv.TaxCode = invType.TaxCode;
                }
            }
            await SaveInvoiceFolder(list, Iids);

            if (status.Equals("P") && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                if (list.InvoiceList.Count > 0 && _configuration.GetSection("isDev").Value != "true")
                {
                    List<UpdatePayStatDto> invs = _ObjectMapper.Map<List<Invoice>, List<UpdatePayStatDto>>(list.InvoiceList.ToList());
                    ERSApplyDto eRSApplyDto = new()
                    {
                        Invoices = _ObjectMapper.Map<List<UpdatePayStatDto>, List<ERSInvDto>>(invs),
                        ERSRno = list.rno,
                        ERSUser = list.cuser,
                        ERSComCode = list.company
                    };
                    await _InvoiceDomainService.UpdateInvStatToRequested(eRSApplyDto, token);
                }
            }
            await _BDInvoiceFolderRepository.InsertRno(Iids, list.rno, status);
            List<string> codes = list.CashDetailList.Select(w => w.expcode).Distinct().ToList();
            List<string> acctcodes = list.CashDetailList.Select(w => w.acctcode).Distinct().ToList();
            List<Guid?> senarioIds = list.CashDetailList.Select(w => w.senarioid).Distinct().ToList();
            string type = await _bDExpenseSenarioDomainService.GetSignDType(list.company, senarioIds);
            list.Setdtype(type);
            // file
            await SaveFile(formCollection, list, Iids);
            cash.Stat = false;
            list.needPaper = "N";
            if (status.Equals("P") && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                cash.Stat = true;
            }

            //如果报销情景需要纸本签核，且发票不是电子发票，需要发送邮件给申请人交纸本
            string area = await _CompanyRepository.GetArea(list.company);
            if ("MY".Equals(area))
            {
                list.needPaper = "Y";
            }
            if (new string[] {"VN", "CN", "TW" }.Contains(area))
            {
                foreach (CashDetail detailItem in list.CashDetailList)
                {
                    var senariIds = detailItem.senarioid;

                    BDExpenseSenario bdExpenseSenario = await _bDExpenseSenarioRepository.GetBDExpById(senariIds);
                    if (bdExpenseSenario != null && bdExpenseSenario.requirespaperattachment)
                    {
                        list.needPaper = "Y";
                    }
                }
            }

            if (status.Equals("P") && !CashDetailExpenseFieldValidator.TryValidate(list.CashDetailList, result, L))
            {
                return result;
            }

            bool saveFlag = await InsertData(list);
            if (saveFlag)
            {
                if (status.Equals("P"))
                {
                    if (Applicationstatus == ERSConsts.FormStatus.Returned.ToValue())
                    {
                        Result<List<ApprovalFlowDto>> signFlowResult = await _approvalFlowDomainService.ApplyApprovalFlow(list, list.CashDetailList.ToList(), list.CashAmount);
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }
                    }
                    else
                    {
                        Result<List<ApprovalFlowDto>> signFlowResult = await _approvalFlowDomainService.ApplyApprovalFlow(list, list.CashDetailList.ToList(), list.CashAmount);
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            return result;
                        }
                    }
                }
            }
            // 无论是否有发票都要提示送纸本单（只提示）
            cash.Stat = true;
            cash.rno = list.rno;
            result.data = cash;
            result.status = 1;
            return result;
        }
        public CashHead TransformAndSetData(IFormCollection formCollection, string user)
        {
            string clientType = formCollection["clientType"];
            string head = formCollection["head"];
            string detail = formCollection["detail"];
            string file = formCollection["file"];
            string inv = formCollection["inv"];
            string amount = formCollection["amount"];
            CashHeadDto hData = JsonConvert.DeserializeObject<CashHeadDto>(head);
            IList<CashDetailDto> dData = JsonConvert.DeserializeObject<IList<CashDetailDto>>(detail);
            IList<CashFileDto> fData = JsonConvert.DeserializeObject<IList<CashFileDto>>(file);
            IList<InvoiceDto> iData = JsonConvert.DeserializeObject<IList<InvoiceDto>>(inv);
            CashAmountDto aData = JsonConvert.DeserializeObject<CashAmountDto>(amount);
            CashHead list = _ObjectMapper.Map<CashHeadDto, CashHead>(hData);
            IList<CashDetail> detailData = _ObjectMapper.Map<IList<CashDetailDto>, IList<CashDetail>>(dData);
            IList<CashFile> fileData = _ObjectMapper.Map<IList<CashFileDto>, IList<CashFile>>(fData);
            IList<Invoice> invData = _ObjectMapper.Map<IList<InvoiceDto>, IList<Invoice>>(iData);
            CashAmount amountData = _ObjectMapper.Map<CashAmountDto, CashAmount>(aData);
            list.SetCash6(list, user);
            list.AddCash6Detail(detailData);
            list.AddFile(fileData);
            list.AddInvoice(invData);
            list.AddCashAmount(amountData);
            list.clientType = clientType;
            return list;
        }
        async Task DeleteData(CashHead list)
        {
            await _CashHeadRepository.DeleteAsync(await _CashHeadRepository.GetByNo(list.rno));
            await _CashDetailRepository.DeleteManyAsync(await _CashDetailRepository.GetByNo(list.rno));
            await _InvoiceRepository.DeleteManyAsync(await _InvoiceRepository.GetByNo(list.rno));
            await _CashFileRepository.DeleteManyAsync(await _CashFileRepository.GetByNo(list.rno));
            await _CashAmountRepository.DeleteAsync(await _CashAmountRepository.GetByNo(list.rno));
            List<ApprovalPaper> eFormPapers = (await _EFormPaperRepository.GetByNo(list.rno)).ToList();
            if (eFormPapers.Count > 0)
            {
                await _EFormPaperRepository.DeleteManyAsync(eFormPapers);
            }
        }
        async Task SaveInvoiceFolder(CashHead list, List<Guid?> ids)
        {
            string area = await _minioDomainService.GetMinioArea(list.cuser);
            List<BDInvoiceFolder> invoices = await _BDInvoiceFolderRepository.GetInvInfoListById(ids);
            List<CashFile> fileList = new();
            foreach (var invoice in invoices)
            {
                var temp = list.InvoiceList.Where(i => i.invoiceid == invoice.Id).First();
                string path = "";
                if (!string.IsNullOrEmpty(invoice.filepath))
                    path = await _MinioDomainService.CopyInvoiceAsync(list.rno, invoice.filepath, invoice.invno, area, list.company);
                CashFile cashFile = new CashFile()
                {
                    rno = list.rno,
                    seq = temp.seq,
                    item = temp.item,
                    category = invoice.invtypename,
                    filetype = !string.IsNullOrEmpty(invoice.filepath) ? invoice.category : "",
                    path = path,
                    filename = !string.IsNullOrEmpty(invoice.filepath) ? invoice.invtypename + invoice.amount.ToString() + Path.GetExtension(invoice.filepath) : "",
                    formcode = list.formcode,
                    tofn = !string.IsNullOrEmpty(invoice.filepath) ? Path.GetFileName(invoice.filepath) : "",
                    ishead = "N",
                    company = list.company,
                    cdate = DateTime.Now,
                    cuser = list.cuser
                };
                list.AddCashFile(cashFile);
            }
        }
        async Task SaveFile(IFormCollection formCollection, CashHead list, List<Guid?> ids)
        {
            string area = await _minioDomainService.GetMinioArea(list.cuser);
            Dictionary<string, int> fileCount = new Dictionary<string, int>();
            foreach (var file in formCollection.Files)
            {
                string path = "";
                string type = "";
                if (!string.IsNullOrEmpty(_Configuration.GetSection("UnitTest")?.Value))
                {
                    type = "image/jpeg";
                }
                else
                {
                    type = file.ContentType;

                    // 確保 FileName 能正確獲取，若透過 IFormFile 無法獲取，則從 list.CashFile 中尋找
                    // 防止 FileName 為空的情況發生導致資料存取 tofn & path 錯誤
                    string fileName = file.FileName;
                    if (string.IsNullOrWhiteSpace(fileName))
                    {
                        fileName = list.CashFileList.FirstOrDefault(c => c.key == file.Name)?.filename;
                        if (string.IsNullOrWhiteSpace(fileName))
                        {
                            throw new Exception("Failed to identify the file name from IFormFile or CashFile.");
                        }
                    }

                    using (var steam = file.OpenReadStream())
                    {
                        if (fileCount.ContainsKey(fileName))
                        {
                            int count = fileCount[fileName];
                            fileCount[fileName] = count + 1;
                            fileName = $"{Path.GetFileNameWithoutExtension(fileName)} ({count}){Path.GetExtension(fileName)}";
                        }
                        else
                        {
                            fileCount.Add(fileName, 1);
                        }
                        path = await _MinioDomainService.PutObjectAsync(list.rno, fileName, steam, type, area, list.company);
                    }
                    list.SetOriginalFileNameAndSavePath(file.Name, path, fileName, type);
                }
            }
        }

        async Task<bool> InsertData(CashHead list)
        {
            try
            {
                await _CashHeadRepository.InsertAsync(list);
                await _CashDetailRepository.InsertManyAsync(list.CashDetailList);
                await _InvoiceRepository.InsertManyAsync(list.InvoiceList);
                await _CashFileRepository.InsertManyAsync(list.CashFileList);
                await _CashAmountRepository.InsertAsync(list.CashAmount);
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}

