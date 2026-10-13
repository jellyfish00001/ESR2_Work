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
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Uow;
namespace ERS.DomainServices
{
    public class Cash2DomainService : CommonDomainService, ICash2DomainService
    {
        private IObjectMapper _ObjectMapper;
        private IAutoNoRepository _AutoNoRepository;
        private IUnitOfWorkManager _UnitOfWorkManager;
        private ICashHeadRepository _CashHeadRepository;
        private ICashDetailRepository _CashDetailRepository;
        private ICashFileRepository _CashFileRepository;
        private IInvoiceRepository _InvoiceRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IMinioDomainService _MinioDomainService;
        private IConfiguration _Configuration;
        private IInvoiceDomainService _InvoiceDomainService;
        private IApprovalPaperDomainService _EFormPaperDomainService;
        private IApprovalDomainService _ApprovalDomainService;
        private IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private IApprovalPaperRepository _EFormPaperRepository;
        private IConfiguration _configuration;
        private IMinioDomainService _minioDomainService;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;
        private IApprovalFlowDomainService _iApprovalFlowDomainService;
        private IBDInvoiceTypeRepository _bDInvoiceTypeRepository;
        private IBDExpenseSenarioDomainService _bDExpenseSenarioDomainService;
        private IAppConfigRepository _appConfigRepository;
        private IBDInvoiceFolderDomainService _bDInvoiceFolderDomainService;
        private ISubBankinfoRepository _SubBankInfoRepository;
        private IBankinfoRepository _bankinfoRepository;
        private ICompanyRepository _CompanyRepository;
        private IEmployeeDomainService _employeeDomainService;
        private IBDExpenseRepository _bdExpenseRepository;

        public Cash2DomainService(
            IUnitOfWorkManager UnitOfWorkManager,
            IAutoNoRepository AutoNoRepository,
            IObjectMapper ObjectMapper,
            ICashHeadRepository CashHeadRepository,
            ICashDetailRepository CashDetailRepository,
            ICashFileRepository CashFileRepository,
            IInvoiceRepository InvoiceRepository,
            ICashAmountRepository CashAmountRepository,
            IMinioDomainService MinioDomainService,
            IConfiguration Configuration,
            IInvoiceDomainService InvoiceDomainService,
            IApprovalPaperDomainService EFormPaperDomainService,
            IApprovalDomainService ApprovalDomainService,
            IBDInvoiceFolderRepository BDInvoiceFolderRepository,
            IConfiguration configuration,
            IMinioDomainService minioDomainService,
            IApprovalPaperRepository EFormPaperRepository,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository,
            IApprovalFlowDomainService iApprovalFlowDomainService,
            IBDInvoiceTypeRepository bDInvoiceTypeRepository,
            IBDExpenseSenarioDomainService bDExpenseSenarioDomainService,
            IAppConfigRepository appConfigRepository,
            IBDInvoiceFolderDomainService bDInvoiceFolderDomainService,
            ISubBankinfoRepository SubBankInfoRepository,
            IBankinfoRepository bankinfoRepository,
            ICompanyRepository companyRepository,
            IEmployeeDomainService employeeDomainService,
            IBDExpenseRepository bdExpenseRepository
            )
        {
            _ObjectMapper = ObjectMapper;
            _AutoNoRepository = AutoNoRepository;
            _UnitOfWorkManager = UnitOfWorkManager;
            _CashHeadRepository = CashHeadRepository;
            _CashDetailRepository = CashDetailRepository;
            _CashFileRepository = CashFileRepository;
            _InvoiceRepository = InvoiceRepository;
            _CashAmountRepository = CashAmountRepository;
            _MinioDomainService = MinioDomainService;
            _Configuration = Configuration;
            _InvoiceDomainService = InvoiceDomainService;
            _EFormPaperDomainService = EFormPaperDomainService;
            _ApprovalDomainService = ApprovalDomainService;
            _BDInvoiceFolderRepository = BDInvoiceFolderRepository;
            _configuration = configuration;
            _EFormPaperRepository = EFormPaperRepository;
            _minioDomainService = minioDomainService;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
            _iApprovalFlowDomainService = iApprovalFlowDomainService;
            _bDInvoiceTypeRepository = bDInvoiceTypeRepository;
            _bDExpenseSenarioDomainService = bDExpenseSenarioDomainService;
            _appConfigRepository = appConfigRepository;
            _bDInvoiceFolderDomainService = bDInvoiceFolderDomainService;
            _SubBankInfoRepository = SubBankInfoRepository;
            _bankinfoRepository = bankinfoRepository;
            _CompanyRepository = companyRepository;
            _employeeDomainService = employeeDomainService;
            _bdExpenseRepository = bdExpenseRepository;
        }
        public async Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status = "P")
        {
            Result<CashResult> result = new();
            CashResult cash = new();
            result.status = 2;
            CashHead list = TransformAndSetData(formCollection, user);
            string Applicationstatus = list.status;
            string area = "";
            //一般交际填单默认带报销情境里面该公司别下的交际费一项，后面起单时需要用到报销情境的ID
            BDExpenseSenario senario = (await _bDExpenseSenarioRepository.WithDetailsAsync()).Where(s => s.company == list.company && s.category == ERSConsts.SenarioCategoryEnum.DefaultEntertainment1.ToValue()).FirstOrDefault();
            if (senario != null)
            {
                area = await _CompanyRepository.GetArea(list.company);
                await CashDetailExpenseFieldValidator.ApplyEntertainmentDefaultSenarioAsync(
                    list.CashDetailList, senario, area, _bdExpenseRepository);
            }
            else
            {
                result.message = L["ExpenseSenarioNotExist"];
                return result;
            }

            if (!string.IsNullOrEmpty(list.rno))
            {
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
            // 如送出且不是app才检查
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
            ExpAcctDto expacct = await _bDExpenseSenarioDomainService.GetExpAcct(list.CashDetailList[0].expcode, list.company, "default-entertainment-A1");
            list.SetDetailExp(expacct);
            //check
            string noNeedCheckBankCompanyInfo = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == ERSConsts.AppconfigKeyEnum.no_needBankInfo.ToString()).FirstOrDefault().value;
            if (!noNeedCheckBankCompanyInfo.Contains(list.company))
            {
                BankInfoDto data = await _employeeDomainService.GetBankByEmpIdAndCompany(list.payeeId, list.company);
                list.SetPayeeBank(data);
            }
            if (status == "T")
                list.SetKeepStatus("RQ201");
            if (!list.CheckIsExistRno())
            {
                string rno = await _AutoNoRepository.CreateCash2No();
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
                var bdInvoic = await _BDInvoiceFolderRepository.GetInvInfoById(inv.invoiceid);
                if (bdInvoic != null)
                {
                    //防止前端选中发票时栏位mapping缺失
                    inv.invTypeCode = bdInvoic.invtypecode;
                    inv.source = bdInvoic.source;
                    inv.sellerTaxId = bdInvoic.sellertaxid;
                }

                BDInvoiceType invType = (await _bDInvoiceTypeRepository.WithDetailsAsync()).Where(x => x.InvTypeCode == inv.invTypeCode).FirstOrDefault();
                if (invType != null)
                {
                    inv.TaxCode = invType.TaxCode;
                }
            }

            await SaveInvoiceFolder(list, Iids);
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

            await _BDInvoiceFolderRepository.InsertRno(Iids, list.rno, status);
            // file
            await SaveFile(formCollection, list, Iids);
            cash.Stat = false;
            list.needPaper = "N";

            //如果报销情景需要纸本签核，且发票不是电子发票，需要发送邮件给申请人交纸本
            area = await _CompanyRepository.GetArea(list.company);
            if ("MY".Equals(area))
            {
                list.needPaper = "Y";
            }
            if (new string[] { "VN", "CN", "TW" }.Contains(area))
            {
                foreach (CashDetail detailItem in list.CashDetailList)
                {
                    var senariIds = detailItem.senarioid;
                    List<string> bDInvoiceTypes = await _bDInvoiceTypeRepository.GetInvoiceTypesBytype();
                    Console.WriteLine("bDInvoiceTypes: " + string.Join(", ", bDInvoiceTypes));
                    BDExpenseSenario bdExpenseSenario = await _bDExpenseSenarioRepository.GetBDExpById(senariIds);
                    if (bdExpenseSenario != null && bdExpenseSenario.requirespaperattachment)
                    {
                        foreach (Invoice inv in list.InvoiceList.Where(i => i.seq == detailItem.seq))
                        {
                            Console.WriteLine("inv.invTypeCode: " + inv.invTypeCode);
                            Console.WriteLine("TypeCode needPaper: " + (!bDInvoiceTypes.Contains(inv.invTypeCode)));
                            if (inv.abnormal != "Y")
                            {
                                if (!bDInvoiceTypes.Contains(inv.invTypeCode))
                                {
                                    list.needPaper = "Y";
                                    break;
                                }
                            }
                        }
                        if (list.needPaper == "Y") break;
                    }
                }
            }
            Console.WriteLine("needPaper: " + list.needPaper);
            // 冲账
            if (status.Equals("P") && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                Result<string> temp = await _CashAmountRepository.Reversal(list);
                if (temp.status == 2)
                {
                    result.status = 2;
                    result.message = String.Format(L["reversalError"], temp.data);
                    return result;
                }
            }
            //set status column
            if (status.Equals("P"))
            {
                list.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            }
            else
            {
                list.status = ERSConsts.FormStatus.Temporary.ToValue();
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
                        Result<string> signFlowResult = await _iApprovalFlowDomainService.ApplicantSupplementApprove(list.rno, user, list);
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }
                    }
                    else
                    {
                        Result<List<ApprovalFlowDto>> signFlowResult = new Result<List<ApprovalFlowDto>>();
                        if (list.ApprovalFlowList.ToList().Any())
                        {
                            signFlowResult = await _iApprovalFlowDomainService.SaveApprovalFlow(list, list.ApprovalFlowList.ToList());
                        }
                        else
                        {
                            signFlowResult = await _iApprovalFlowDomainService.ApplyApprovalFlow(list, list.CashDetailList.ToList(), list.CashAmount);
                        }
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }
                        //更新发票状态为已请款
                        if (list.InvoiceList.Count > 0)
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
                }
            }
            cash.rno = list.rno;
            result.data = cash;
            result.status = 1;
            return result;
        }
        async Task SaveInvoiceFolder(CashHead list, List<Guid?> ids)
        {
            List<BDInvoiceFolder> invoices = await _BDInvoiceFolderRepository.GetInvInfoListById(ids);
            List<CashFile> fileList = new();
            string area = await _minioDomainService.GetMinioArea(list.cuser);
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
            List<BDInvoiceFolder> invoices = await _BDInvoiceFolderRepository.GetInvInfoListById(ids);
            string area = await _minioDomainService.GetMinioArea(list.cuser);
            foreach (var invoice in invoices)
                if (!string.IsNullOrEmpty(invoice.filepath)) await _MinioDomainService.CopyInvoiceAsync(list.rno, invoice.filepath, invoice.invcode, area, list.company);
            Dictionary<string, int> fileCount = new Dictionary<string, int>();
            List<string> fileNames = formCollection.Files.Select(w => w.FileName).ToList();
            foreach (var file in formCollection.Files)
            {
                string path = "";
                string type = "";
                if (!string.IsNullOrEmpty(_Configuration.GetSection("UnitTest")?.Value))
                    type = "image/jpeg";
                else
                    type = file.ContentType;
                string fileName = file.FileName;
                using (var steam = file.OpenReadStream())
                {
                    if (fileCount.ContainsKey(fileName))
                    {
                        int count = fileCount[fileName];
                        fileCount[fileName] = count + 1;
                        fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)} ({count}){Path.GetExtension(file.FileName)}";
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
        public CashHead TransformAndSetData(IFormCollection formCollection, string user)
        {
            string clientType = formCollection["clientType"];
            string head = formCollection["head"];
            string detail = formCollection["detail"];
            string file = formCollection["file"];
            string inv = formCollection["inv"];
            string amount = formCollection["amount"];
            string sign = formCollection["sign"];
            IList<ApprovalFlow> approvalFlow = new List<ApprovalFlow>();
            if (!string.IsNullOrEmpty(sign))
            {
                IList<ApprovalFlowDto> approvalFolwData = JsonConvert.DeserializeObject<IList<ApprovalFlowDto>>(sign);
                approvalFlow = _ObjectMapper.Map<IList<ApprovalFlowDto>, IList<ApprovalFlow>>(approvalFolwData);
            }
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
            list.SetCash2(list, user);
            list.AddCash2Detail(detailData);
            list.AddFile(fileData);
            list.AddInvoice(invData);
            list.AddCashAmount(amountData);
            list.AddApprocalFlow(approvalFlow);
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

