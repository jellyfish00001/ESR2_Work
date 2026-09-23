﻿using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Application;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.BDCar;
using ERS.DTO.Employee;
using ERS.DTO.Invoice;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class Cash1DomainService : CommonDomainService, ICash1DomainService
    {
        private IObjectMapper _ObjectMapper;
        private IAutoNoRepository _AutoNoRepository;
        private ICashHeadRepository _CashHeadRepository;
        private ICashDetailRepository _CashDetailRepository;
        private ICashFileRepository _CashFileRepository;
        private IInvoiceRepository _InvoiceRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IMinioDomainService _MinioDomainService;
        private IEmpOrgRepository _emporgRepository;
        private IBDCarRepository _bdcarRepository;
        private IConfiguration _Configuration;
        private IApprovalPaperDomainService _EFormPaperDomainService;
        private IInvoiceDomainService _InvoiceDomainService;
        private IBDMealAreaRepository _BDMealAreaRepository;
        private ICompanyRepository _CompanyRepository;
        private ICurrencyDomainService _CurrencyDomainService;
        private IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private IApprovalPaperRepository _EFormPaperRepository;
        private IApprovalFlowDomainService _iApprovalFlowDomainService;
        private IMinioDomainService _minioDomainService;
        private IBDInvoiceTypeRepository _bDInvoiceTypeRepository;
        private IBDExpenseSenarioDomainService _bDExpenseSenarioDomainService;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;
        private IAppConfigRepository _appConfigRepository;
        private IBDInvoiceFolderDomainService _bDInvoiceFolderDomainService;
        private IBankinfoRepository _bankinfoRepository;
        private IEmployeeDomainService _employeeDomainService;
        public Cash1DomainService(
            IAutoNoRepository AutoNoRepository,
            IObjectMapper ObjectMapper,
            ICashHeadRepository CashHeadRepository,
            ICashDetailRepository CashDetailRepository,
            ICashFileRepository CashFileRepository,
            IInvoiceRepository InvoiceRepository,
            ICashAmountRepository CashAmountRepository,
            IMinioDomainService MinioDomainService,
            IEmpOrgRepository emporgRepository,
            IBDCarRepository bdcarRepository,
            IConfiguration Configuration,
            IApprovalPaperDomainService EFormPaperDomainService,
            IInvoiceDomainService InvoiceDomainService,
            IBDMealAreaRepository BDMealAreaRepository,
            ICompanyRepository CompanyRepository,
            ICurrencyDomainService CurrencyDomainService,
            IApprovalPaperRepository EFormPaperRepository,
            IBDInvoiceFolderRepository BDInvoiceFolderRepository,
            IApprovalFlowDomainService approvalFlowDomainService,
            IMinioDomainService minioDomainService,
            IBDInvoiceTypeRepository bDInvoiceTypeRepository,
            IBDExpenseSenarioDomainService bDExpenseSenarioDomainService,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository,
            IAppConfigRepository appConfigRepository,
            IBDInvoiceFolderDomainService bDInvoiceFolderDomainService,
            IBankinfoRepository bankinfoRepository,
            IEmployeeDomainService employeeDomainService
)
        {
            _ObjectMapper = ObjectMapper;
            _AutoNoRepository = AutoNoRepository;
            _CashHeadRepository = CashHeadRepository;
            _CashDetailRepository = CashDetailRepository;
            _CashFileRepository = CashFileRepository;
            _InvoiceRepository = InvoiceRepository;
            _CashAmountRepository = CashAmountRepository;
            _MinioDomainService = MinioDomainService;
            _emporgRepository = emporgRepository;
            _bdcarRepository = bdcarRepository;
            _Configuration = Configuration;
            _EFormPaperDomainService = EFormPaperDomainService;
            _InvoiceDomainService = InvoiceDomainService;
            LocalizationResource = typeof(ERSResource);
            _BDMealAreaRepository = BDMealAreaRepository;
            _CompanyRepository = CompanyRepository;
            _CurrencyDomainService = CurrencyDomainService;
            _BDInvoiceFolderRepository = BDInvoiceFolderRepository;
            _EFormPaperRepository = EFormPaperRepository;
            _iApprovalFlowDomainService = approvalFlowDomainService;
            _minioDomainService = minioDomainService;
            _bDInvoiceTypeRepository = bDInvoiceTypeRepository;
            _bDExpenseSenarioDomainService = bDExpenseSenarioDomainService;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
            _appConfigRepository = appConfigRepository;
            _bDInvoiceFolderDomainService = bDInvoiceFolderDomainService;
            _bankinfoRepository = bankinfoRepository;
            _employeeDomainService = employeeDomainService;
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
            // 送出且不是app才检查
            if (status.Equals("P") && list.Client != "app" && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                var (isAbnormal, abnormalDetails) = await _bDInvoiceFolderDomainService.CheckAllInvoiceIsAbnormal(Iids, user, list.rno != null ? list.rno : "", invoiceContextById);
                if (isAbnormal)
                {
                    var messages = abnormalDetails;
                    result.message = string.Join(";<br>", messages);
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
            //check
            string noNeedCheckBankCompanyInfo = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == ERSConsts.AppconfigKeyEnum.no_needBankInfo.ToString()).FirstOrDefault().value;
            if (!noNeedCheckBankCompanyInfo.Contains(list.company))
            {
                BankInfoDto data = await _employeeDomainService.GetBankByEmpIdAndCompany(list.payeeId, list.company);
                list.SetPayeeBank(data);
            }

            if (status == "T")
                list.SetKeepStatus("RQ101");
            if (!list.CheckIsExistRno())
            {
                string rno = await _AutoNoRepository.CreateCash1RNo();//CreateCash1No();
                list.SetRno(rno);
            }
            else
            {
                await DeleteData(list);
                list.SetRno(list.rno);
            }

            // APP 發票存入票夾
            if (list.Client == "app")
            {
                // 批量處理 BDInvoiceFolder
                var bdInvoicesToUpdate = new List<BDInvoiceFolder>();

                // 檢查發票號碼是否重複
                List<string> errormessages = new List<string>();
                foreach (var item in list.InvoiceList)
                {
                    // 確認發票號碼是否存在於票夾中

                    var invoiceFolder = (await _BDInvoiceFolderRepository.WithDetailsAsync())
                          .Where(w => item.invoiceid == w.Id && (string.IsNullOrEmpty(item.invcode) || item.invcode == w.invcode))
                          .FirstOrDefault();

                    if (invoiceFolder != null)
                    {
                        if (!string.IsNullOrEmpty(invoiceFolder.rno) && !list.rno.Equals(invoiceFolder.rno))
                            errormessages.Add(String.Format(L["InvoiceAlreadyUsed"], invoiceFolder.invno + invoiceFolder.invtypename + invoiceFolder.amount));
                        if (invoiceFolder.cuser != user)
                        {
                            string owner = "";
                            EmployeeInfo empInfo = await _employeeDomainService.QueryEmployeeAsync(invoiceFolder.cuser);
                            if (empInfo != null)
                            {
                                owner = empInfo.emplid + "/" + empInfo.name_a;
                            }
                            else
                            {
                                owner = invoiceFolder.emplid;
                            }
                            errormessages.Add(String.Format(L["InvoiceUserMismatch"], invoiceFolder.invno + invoiceFolder.invtypename + item.amount, owner));
                        }
                        Iids.Add(invoiceFolder.Id);
                        item.invoiceid = invoiceFolder.Id;
                    }
                }
                if (errormessages.Count > 0)
                {
                    result.status = 2;
                    result.message = string.Join(";", errormessages);
                    return result;
                }
                // 全部儲存到票夾 (會少 rno，狀態會是預設為請款)
                var uploadInovice = await _InvoiceDomainService.UploadInvoices(formCollection, user);

                // 針對票夾資料，修正狀態
                foreach (var item in list.InvoiceList)
                {
                    var bdInvoic = await _BDInvoiceFolderRepository.GetInvInfoById(item.invoiceid);

                    // 如果資料存在，進行狀態處理
                    if (bdInvoic != null)
                    {
                        bdInvoic.rno = list.rno;
                        bdInvoic.paytype = status.Equals("P")
                            ? ERSConsts.InvoicePayTypeEnum.Requested.ToValue()
                            : bdInvoic.paytype;
                        bdInvoic.muser = user;
                        bdInvoic.mdate = DateTime.Now;
                        //防止前端选中发票时栏位mapping缺失
                        item.invTypeCode = bdInvoic.invtypecode;
                        item.source = bdInvoic.source;
                        item.sellerTaxId = bdInvoic.sellertaxid;

                        bdInvoicesToUpdate.Add(bdInvoic);
                    }
                }

                // 更新
                if (bdInvoicesToUpdate.Any())
                {
                    await _BDInvoiceFolderRepository.UpdateManyAsync(bdInvoicesToUpdate);
                }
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
            await _BDInvoiceFolderRepository.InsertRno(Iids, list.rno, status);
            List<string> codes = list.CashDetailList.Select(i => i.expcode).Distinct().ToList();
            List<string> acctcodes = list.CashDetailList.Select(w => w.acctcode).Distinct().ToList();
            List<Guid?> senarioIds = list.CashDetailList.Select(w => w.senarioid).Distinct().ToList();
            string type = await _bDExpenseSenarioDomainService.GetSignDType(list.company, senarioIds);
            list.Setdtype(type);
            // file
            await SaveFile(formCollection, list, Iids);
            cash.Stat = false;
            list.needPaper = "N";

            //如果报销情景需要纸本签核，且发票不是电子发票，需要发送邮件给申请人交纸本
            string area = await _CompanyRepository.GetArea(list.company);
            if ("MY".Equals(area))
            {
                list.needPaper = "Y";
            }
            if (new string[] {"VN", "CN", "TW" }.Contains(area))
            {
                List<string> bDInvoiceTypes = await _bDInvoiceTypeRepository.GetInvoiceTypesBytype();
                Console.WriteLine("bDInvoiceTypes: " + string.Join(", ", bDInvoiceTypes));
                foreach (CashDetail detailItem in list.CashDetailList)
                {
                    var senariIds = detailItem.senarioid;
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
        public async Task<Result<TravelDto>> GetMealExpense(TravelDto data)
        {
            Result<TravelDto> result = new();
            result.data = await _BDMealAreaRepository.GetExpense(data);
            return result;
        }
        public async Task<Result<List<SelfDriveCostDto>>> GetSelfDriveCostListFromExcel(IFormFile excelFile, string company)
        {
            Result<List<SelfDriveCostDto>> results = new Result<List<SelfDriveCostDto>>()
            {
                data = new List<SelfDriveCostDto>()
            };
            DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile);
            List<string> expnamepquery = (await _bDExpenseSenarioRepository.WithDetailsAsync()).Where(y => y.company == company).Select(x => x.senarioname).ToList();
            List<string> cartypequery = (await _bdcarRepository.WithDetailsAsync()).Select(x => x.name).Distinct().ToList();
            var carvaluequery = (await _bdcarRepository.WithDetailsAsync()).ToList();
            var list = dt.Rows.Cast<DataRow>().Select((s, i) => new
            {
                deptid = s[0].ToString().Trim(),
                departureplace = s[1].ToString().Trim(),
                cdate = s[2].ToString().Trim(),
                vehicletype = s[3].ToString().Trim(),
                kilometers = s[4].ToString().Trim(),
                summary = s[5].ToString().Trim()
            }).ToList();
            var emporgquery = (await _emporgRepository.WithDetailsAsync()).Where(w => list.Select(s => s.deptid).Contains(w.deptid)).Select(x => new { x.deptid, x.tree_level }).ToList();
            foreach (var item in list)
            {
                SelfDriveCostDto result = new SelfDriveCostDto();
                if (emporgquery.Select(s => s.deptid).Contains(item.deptid))
                {
                    if (!String.IsNullOrEmpty(item.deptid) && emporgquery.Where(s => s.deptid == item.deptid).FirstOrDefault().tree_level > 9)
                    {
                        results.message = String.Format(L["ExpDeptidNotMinisterial"], item.deptid);
                        results.data = null;
                        results.status = 2;
                        return results;
                    }
                    result.deptid = item.deptid;
                }
                else
                {
                    results.message = String.Format(L["NoExpDeptid"], item.deptid);
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                result.departureplace = item.departureplace;
                result.summary = item.summary;
                DateTime dtDate;
                if (DateTime.TryParse(item.cdate, out dtDate))
                {
                    result.cdate = dtDate;
                }
                else
                {
                    results.message = String.Format(L["IncorrectDate"], item.cdate);
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                if (cartypequery.Contains(item.vehicletype))
                {
                    result.vehicletype = item.vehicletype;
                    result.vehiclevalue = carvaluequery.Where(x => x.name == item.vehicletype).Select(x => x.type).FirstOrDefault();
                }
                else
                {
                    results.message = L["NoVehicleType"];
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                decimal k;
                if (Decimal.TryParse(item.kilometers, out k))
                {
                    if (k <= 0)
                    {
                        results.message = L["IncorrectKilometers"];
                        results.data = null;
                        results.status = 2;
                        return results;
                    }
                    result.kilometers = k;
                }
                else
                {
                    results.message = L["IncorrectKilometers"];
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                result.total = carvaluequery.Where(x => x.name == item.vehicletype).Distinct().Select(x => x.amount).FirstOrDefault() * result.kilometers;
                result.rate = 1;
                results.data.Add(result);
            }
            return results;
        }
        public async Task<Result<List<OvertimeMealDto>>> GetOvertimeMealCostListFromExcel(IFormFile excelFile, string company)
        {
            Result<List<OvertimeMealDto>> results = new Result<List<OvertimeMealDto>>()
            {
                data = new List<OvertimeMealDto>()
            };
            DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile);
            var bdexpquery = (await _bDExpenseSenarioRepository.WithDetailsAsync()).Where(y => y.company == company).Select(x => new { x.expensecode, x.senarioname }).ToList();
            List<string> expnamelist = bdexpquery.Select(x => x.senarioname).ToList();
            string basecurr = (await _CompanyRepository.WithDetailsAsync()).Where(x => x.company == company).Select(x => x.BaseCurrency).FirstOrDefault();
            var list = dt.Rows.Cast<DataRow>().Select((s, i) => new
            {
                deptid = s[0].ToString().Trim(),
                businesscity = s[1].ToString().Trim(),
                cdate = s[2],
                departuretime = s[3],
                backtime = s[4],
                summary = s[5].ToString().Trim()
            }).ToList();
            var emporgquery = (await _emporgRepository.WithDetailsAsync()).Where(w => list.Select(s => s.deptid).Contains(w.deptid)).Select(x => new { x.deptid, x.tree_level }).ToList();
            List<string> citylist = list.Select(x => x.businesscity).ToList();
            var data = (await _BDMealAreaRepository.WithDetailsAsync()).Where(x => citylist.Contains(x.city)).ToList();
            foreach (var item in list)
            {
                OvertimeMealDto result = new OvertimeMealDto();
                //费用归属部门校验
                if (emporgquery.Select(w => w.deptid).Contains(item.deptid))
                {
                    if (!String.IsNullOrEmpty(item.deptid) && emporgquery.Where(s => s.deptid == item.deptid).FirstOrDefault().tree_level > 9)
                    {
                        results.message = String.Format(L["ExpDeptidNotMinisterial"], item.deptid);
                        results.data = null;
                        results.status = 2;
                        return results;
                    }
                    result.deptid = item.deptid;
                }
                else
                {
                    results.message = String.Format(L["NoExpDeptid"], item.deptid);
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                //费用发生日期校验
                DateTime dtDate;
                if (DateTime.TryParse(item.cdate.ToString(), out dtDate))
                {
                    result.cdate = dtDate;
                }
                else
                {
                    results.message = String.Format(L["IncorrectDate"], item.cdate);
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                //出发时点
                DateTime startTime;
                if (DateTime.TryParse(item.departuretime.ToString(), out startTime))
                {
                    result.departuretime = startTime;
                }
                else
                {
                    results.message = String.Format(L["IncorrectDate"], item.departuretime);
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                //回到时点
                DateTime endTime;
                if (DateTime.TryParse(item.backtime.ToString(), out endTime))
                {
                    result.backtime = endTime;
                }
                else
                {
                    results.message = String.Format(L["IncorrectDate"], item.backtime);
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                //摘要
                result.summary = item.summary;
                //公出城市
                result.businesscity = item.businesscity;
                List<BDMealArea> bDMealAreas = data.Where(x => x.city == item.businesscity).ToList();
                if (bDMealAreas.Count == 0)
                {
                    results.message = L["NoCity"] + "：" + item.businesscity;
                    results.data = null;
                    results.status = 2;
                    return results;
                }
                TravelDto travelDto = new TravelDto()
                {
                    city = item.businesscity,
                    gotime = Convert.ToDateTime(result.cdate.ToString("yyyy/MM/dd") + " " + result.departuretime.ToString("HH:mm")),
                    backtime = Convert.ToDateTime(result.cdate.ToString("yyyy/MM/dd") + " " + result.backtime.ToString("HH:mm")),
                    company = company
                };
                TravelDto calresult = _BDMealAreaRepository.TravelCount(bDMealAreas, travelDto);
                if (calresult == null && calresult.amount == 0)
                {
                    result.currency = basecurr;
                }
                else
                {
                    result.amount = calresult.amount;
                    result.currency = calresult.currency;
                }
                if (calresult.currency == basecurr)
                {
                    result.rate = 1;
                    result.baseamt = result.amount;
                }
                else if (calresult.currency != null)
                {
                    result.rate = await _CurrencyDomainService.queryRate2(result.currency, basecurr);
                    result.baseamt = result.amount * result.rate;
                }
                results.data.Add(result);
            }
            return results;
        }
        //根据公司别获取城市
        public async Task<Result<IList<string>>> GetCityByCompany(string company)
        {
            Result<IList<string>> result = new();
            IList<string> query = await _BDMealAreaRepository.GetCity(company);
            result.data = query;
            result.total = query.Count;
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

            list.SetCash1(list, user);
            list.AddCash1Detail(detailData);
            list.AddFile(fileData);
            list.AddInvoice(invData);
            list.AddCashAmount(amountData);
            list.AddApprocalFlow(approvalFlow);
            list.clientType = clientType;
            return list;
        }

        private async Task<List<Guid>> ExtractGuidsAsync(IFormCollection formCollection)
        {
            // 解析 JSON 字串為 JsonArray
            string inv = formCollection["inv"];
            JsonArray jsonArray = JsonNode.Parse(inv).AsArray();
            List<Guid> processedIds = new List<Guid>(); // 用來保存轉換後的 GUID

            // 遍歷 JSON 資料並嘗試提取 "invoiceid" 和 "id" 屬性
            foreach (var invoice in jsonArray)
            {
                // 嘗試提取並處理 "invoiceid"
                if (Guid.TryParse(invoice["invoiceid"]?.ToString(), out Guid invoiceId))
                {
                    processedIds.Add(invoiceId);
                }
            }

            // 返回所有處理過的 GUID 列表 (使用 Task.FromResult 确保异步返回)
            return await Task.FromResult(processedIds);
        }
    }
}

