﻿using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using Microsoft.EntityFrameworkCore;

namespace ERS.DomainServices
{
    public class ApplicationDomainService : CommonDomainService, IApplicationDomainService
    {
        private IBDInvoiceFolderRepository _bDInvoiceFolderRepository;
        private ICashHeadRepository _cashheadRepository;
        private ICashDetailRepository _cashdetailRepository;
        private ICashAmountRepository _cashamountRepository;
        private ICashFileRepository _cashfileRepository;
        private IInvoiceRepository _invoiceRepository;
        private IMinioRepository _MinioRepository;
        private IEmpOrgRepository _EmpOrgRepository;
        private ICompanyRepository _companyRepository;
        private IRepository<SAPExchRate, Guid> _SAPExchRateRepository;
        private IObjectMapper _objectMapper;
        private IMinioDomainService _minioDomainService;
        private IBDInvoiceFolderRepository _iBDInvoiceFolderRepository;
        private IConfiguration _Configuration;
        private ICorporateRegistrationRepository _corporateRegistrationRepository;
        private IApprovalFlowRepository _approvalFlowRepository;
        private IApprovalFlowDomainService _approvalFlowDomainService;
        private IPmcsPjcodeRepository _PmcsPjcodeRepository;
        private IAutoNoRepository _AutoNoRepository;
        private IDataDictionaryRepository _DataDictionaryRepository;
        private IOcrResultRepository _OcrResultRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;

        public ApplicationDomainService(
            IBDInvoiceFolderRepository bDInvoiceFolderRepository,
            ICashHeadRepository cashheadRepository,
            ICashDetailRepository cashdetailRepository,
            ICashAmountRepository cashamountRepository,
            ICashFileRepository cashfileRepository,
            IInvoiceRepository invoiceRepository,
            ICompanyRepository companyRepository,
            IRepository<SAPExchRate, Guid> SAPExchRateRepository,
            IObjectMapper ObjectMapper,
            IEmpOrgRepository EmpOrgRepository,
            IMinioDomainService minioDomainService,
            IMinioRepository MinioRepository,
            IBDInvoiceFolderRepository iBDInvoiceFolderRepository,
            IConfiguration iConfiguration,
            ICorporateRegistrationRepository corporateRegistrationRepository,
            IApprovalFlowRepository approvalFlowRepository,
            IApprovalFlowDomainService approvalFlowDomainService,
            IPmcsPjcodeRepository pmcsPjcodeRepository,
            IAutoNoRepository AutoNoRepository,
            IDataDictionaryRepository DataDictionaryRepository,
            IOcrResultRepository OcrResultRepository,
            IEmployeeInfoRepository employeeInfoRepository
        //IDataDictionaryDomainService dataDictionaryDomainService
        )
        {
            _objectMapper = ObjectMapper;
            _bDInvoiceFolderRepository = bDInvoiceFolderRepository;
            _cashheadRepository = cashheadRepository;
            _cashdetailRepository = cashdetailRepository;
            _cashamountRepository = cashamountRepository;
            _cashfileRepository = cashfileRepository;
            _invoiceRepository = invoiceRepository;
            _companyRepository = companyRepository;
            _SAPExchRateRepository = SAPExchRateRepository;
            _MinioRepository = MinioRepository;
            _EmpOrgRepository = EmpOrgRepository;
            _minioDomainService = minioDomainService;
            _iBDInvoiceFolderRepository = iBDInvoiceFolderRepository;
            _Configuration = iConfiguration;
            _corporateRegistrationRepository = corporateRegistrationRepository;
            _approvalFlowRepository = approvalFlowRepository;
            _approvalFlowDomainService = approvalFlowDomainService;
            _PmcsPjcodeRepository = pmcsPjcodeRepository;
            _AutoNoRepository = AutoNoRepository;
            _DataDictionaryRepository = DataDictionaryRepository;
            _OcrResultRepository = OcrResultRepository;
            _EmployeeInfoRepository = employeeInfoRepository;
        }
        /// <summary>
        /// 表單資料(除了Uber)
        /// 包含單據明細...
        /// </summary>
        public async Task<Result<ApplicationDto>> QueryApplications(string rno)
        {
            Result<ApplicationDto> results = new();
            ApplicationDto result = new ApplicationDto();
            CashHead headquery = await _cashheadRepository.GetByNo(rno);
            if (headquery == null)
            {
                return results;
            }
            List<CashDetail> detailquery = (await _cashdetailRepository.GetByNo(rno)).OrderBy(i => i.seq).ToList();
            List<CashFile> filequery = (await _cashfileRepository.GetByNo(rno)).ToList();
            List<Invoice> invoicequery = (await _invoiceRepository.GetByNo(rno)).ToList();
            CashAmount amountquery = (await _cashamountRepository.GetByNo(rno));
            List<CashFile> nfilequery = filequery.Where(f => f.ishead != "Y").ToList();
            List<CashFile> yfilequery = filequery.Where(f => f.ishead == "Y").ToList();
            DateTime current = DateTime.Now.AddDays(-Convert.ToInt32(DateTime.Now.Date.Day));
            BDCompanyCategory companyInfo = (await _companyRepository.WithDetailsAsync()).Where(w => w.company == headquery.company).FirstOrDefault();
            var basecurr = companyInfo?.BaseCurrency;
            CashHeadDto headData = _objectMapper.Map<CashHead, CashHeadDto>(headquery);
            headData.area = companyInfo?.Area;
            headData.strCdate = headData.cdate?.ToString("yyyy/MM/dd");
            List<CashDetailDto> detailsData = _objectMapper.Map<List<CashDetail>, List<CashDetailDto>>(detailquery);
            List<CashFileDto> nfilesData = _objectMapper.Map<List<CashFile>, List<CashFileDto>>(nfilequery);// details file
            List<CashFileDto> yfilesData = _objectMapper.Map<List<CashFile>, List<CashFileDto>>(yfilequery);// head file
            List<InvoiceDto> invoicesData = _objectMapper.Map<List<Invoice>, List<InvoiceDto>>(invoicequery);
            CashAmountDto amountData = _objectMapper.Map<CashAmount, CashAmountDto>(amountquery);
            headData.costdeptid = await _EmpOrgRepository.GetCostDeptid(headData.deptid, headData.company);
            string area = await _minioDomainService.GetMinioArea(headData.cuser, headData.company);
            ApprovalFlow approvalFlow = (await _approvalFlowRepository.WithDetailsAsync()).Where(w => w.rno == rno && w.approvedate == null).FirstOrDefault();
            // 取設定檔資料
            List<DataDictionary> dictionaryList = (await _DataDictionaryRepository.WithDetailsAsync())
                                 .Where(d => d.Category == "payment_way")
                                 .ToList();
            if (approvalFlow != null)
            {
                headData.stepname = approvalFlow.stepname;
            }
            // TODO 優化多語言
            // 設定付款方式
            headData.paymentname = dictionaryList.FirstOrDefault(w => w.Value == headData.paymentway)?.NameZhtw;
            // 費用情景 如果明細senarioid都相同放第一筆
            headData.scene = detailsData.Select(x => x.senarioid).Distinct().Count() == 1 ? detailsData.First().senarioid : null;
            // project Code 查詢
            foreach (var detail in detailsData)
            {
                var pjcode = detailquery
                    .Where(w => w.Id == detail.Id)
                    .Select(w => w.projectcode)
                    .FirstOrDefault();

                if (!string.IsNullOrEmpty(pjcode))
                {
                    detail.pjcodeDto = await _PmcsPjcodeRepository.QueryPjcodeForDto(pjcode);
                }
            }

            foreach (var item in invoicesData)
            {
                var dto = nfilesData.FirstOrDefault(w => w.seq == item.seq && w.item == item.item && w.status != "F");
                if (headquery.formcode == "CASH_4")
                {
                    dto = yfilesData.FirstOrDefault(w => w.seq == item.seq && w.item == item.item && w.status != "F");
                }
                item.invtypename = dto?.category;
                item.fileurl = !string.IsNullOrEmpty(dto?.path) ? await _MinioRepository.PresignedGetObjectAsync(dto?.path, area) : "";
                item.collectionNo = item.sellerTaxId;
                item.filename = dto?.filename;
            }
            foreach (var detail in detailsData)
            {
                detail.fileList = nfilesData.Where(i => i.seq == detail.seq).OrderBy(i => i.item).ToList();
                if (detail.formcode == "CASH_4")
                {
                    detail.fileList = yfilesData.Where(i => i.seq == detail.seq).OrderBy(i => i.item).ToList();
                }
                detail.invList = invoicesData.Where(i => i.seq == detail.seq).OrderBy(i => i.item).ToList();
                foreach (var item1 in detail.invList)
                {
                    var dto = detail.fileList.Where(w => w.item == item1.item && w.status != "F").FirstOrDefault();
                    item1.invtypename = dto?.category;
                    var ocrIds = (await _bDInvoiceFolderRepository.WithDetailsAsync())
                            .Where(o => o.Id.ToString() == (item1.invoiceid.ToString())).AsNoTracking().ToList();
                    if (ocrIds != null && ocrIds.Count > 0)
                    {
                        item1.existpool = ocrIds[0].existpool;
                        item1.ocrid = ocrIds[0].ocrid;
                        OCRResults ocrDetail = (await _OcrResultRepository.WithDetailsAsync()).Where(o => o.Id.ToString() == item1.ocrid).AsNoTracking().FirstOrDefault();
                        if (ocrDetail != null)
                        {
                            item1.ocrDetail = new OcrDeatilDto
                            {
                                ocrid = ocrDetail.Id.ToString(),
                                invoiceNo = ocrDetail.InvoiceNo,
                                amount = ocrDetail.UnTaxAmount,
                                taxamount = ocrDetail.TaxAmount,
                                oamount = ocrDetail.Amount,
                                collectionNo = ocrDetail.SellerTaxId
                            };
                        }
                    }
                    item1.baseamt = item1.oamount;
                    if (basecurr != item1.curr && !String.IsNullOrEmpty(basecurr))
                    {
                        decimal? rate = (await _SAPExchRateRepository.WithDetailsAsync()).Where(w => w.ccurfrom == item1.curr && w.ccurto == basecurr && w.ccurdate > current).OrderBy(s => s.ccurdate).FirstOrDefault()?.ccurrate;
                        if (rate.HasValue)
                        {
                            item1.baseamt = item1.baseamt * rate;
                        }
                    }
                }

                //解析多部門
                if (!string.IsNullOrWhiteSpace(detail.deptid) && detail.deptid.TrimStart().StartsWith("["))
                {
                    detail.deptList = JsonConvert.DeserializeObject<List<departCost>>(detail.deptid) ?? new List<departCost>();
                }
                else
                {
                    detail.deptList = new List<departCost>();
                }
                // 附件及发票文件
                foreach (var file in detail.fileList)
                {
                    file.url = !String.IsNullOrEmpty(file.path) ? await _MinioRepository.PresignedGetObjectAsync(file.path, area) : "";
                    var invInfo = detail.invList.Where(w => w.seq == file.seq && w.item == file.item && file.status != "F").FirstOrDefault();
                    file.invoiceid = invInfo?.invoiceid;
                    file.invoiceno = invInfo?.invno;
                }
                detail.cdate = await _cashdetailRepository.GetDateByAdvrno(detail.advancerno);
            }
            foreach (var item in yfilesData)
            {
                item.url = !String.IsNullOrEmpty(item.path) ? await _MinioRepository.PresignedGetObjectAsync(item.path, area) : "";
                if (item.status == "I")
                {
                    var invInfo = invoicesData.FirstOrDefault(w => w.seq == item.seq && w.item == item.item);
                    item.invoiceno = invInfo?.invno;
                    item.invoiceid = invInfo?.invoiceid;
                }
            }
            if (headquery.formcode == "CASH_3")
            {
                amountData.actamt = amountData.amount;
            }
            result.head = headData;
            result.detail = detailsData;
            result.amount = amountData;
            result.file = yfilesData.OrderBy(i => i.item).ToList();
            result.invList = invoicesData;
            results.data = result;
            return results;
        }

        //给rq104使用，只更新部分栏位
        public async Task<Result<string>> UpdateCashDetailRemark(CashDetailDto cashDetailDto)
        {

            var result = new Result<string>();
            CashDetail cashDetail = (await _cashdetailRepository.WithDetailsAsync()).Where(x => x.Id == cashDetailDto.Id).FirstOrDefault();
            if (cashDetail != null)
            {
                cashDetail.remarks = cashDetailDto.remarks;
                await _cashdetailRepository.UpdateAsync(cashDetail);
                result.status = 1;
            }
            else
            {
                result.status = 0;
                result.data = "";
            }
            return result;
        }

        public async Task<Result<string>> UpdateCashDetailRequestAmount(IFormCollection formCollection)
        {
            var data = formCollection["data"];
            IList<CashDetailDto> cashDetailDtos = JsonConvert.DeserializeObject<IList<CashDetailDto>>(data);
            var result = new Result<string>();
            List<CashDetail> toUpdate = new List<CashDetail>();
            foreach (var cashDetailDto in cashDetailDtos)
            {
                CashDetail cashDetail = (await _cashdetailRepository.WithDetailsAsync()).Where(x => x.Id == cashDetailDto.Id).FirstOrDefault();
                List<Invoice> invoices = (await _invoiceRepository.WithDetailsAsync()).Where(i => i.rno == cashDetail.rno).ToList();
                decimal? totalAmount = 0;
                foreach (var invoice in invoices)
                {
                    totalAmount += invoice.oamount;
                }
                if (cashDetail != null)
                {
                    //修改不能比原来的值大
                    if (cashDetail.amount1 < cashDetailDto.amount1)
                    {
                        result.message += "The reimbursement amount can only be reduced, not increased.";
                    }
                    //报销金额不得大于发票金额
                    if (totalAmount < cashDetailDto.amount1)
                    {
                        result.message += "The reimbursement amount must be less than or equal to the invoice amount.";
                    }

                    if (!string.IsNullOrEmpty(result.message))
                    {
                        continue;
                    }

                    cashDetail.amount1 = cashDetailDto.amount1;
                    toUpdate.Add(cashDetail);
                }

            }
            if (!string.IsNullOrEmpty(result.message))
            {
                result.status = 0;
                return result;
            }
            else
            {
                if (toUpdate.Count > 0)
                {
                    await _cashdetailRepository.UpdateManyAsync(toUpdate);
                    result.status = 1;
                }
            }

            return result;
        }

        public async Task<bool> CheckInvNoDuplicate(string invNo, string id)
        {
            bool duplicated = (await _iBDInvoiceFolderRepository.CheckInvNoDuplicate(invNo, id));
            return duplicated;
        }

        public async Task<Result<string>> UpdateInvoice(IFormCollection formCollection)
        {
            var data = formCollection["data"];
            IList<InvoiceDto> invoiceDtos = JsonConvert.DeserializeObject<IList<InvoiceDto>>(data);
            var result = new Result<string>();
            List<Invoice> updateList = new List<Invoice>();
            foreach (var invoiceDto in invoiceDtos)
            {
                Invoice inv_old = (await _invoiceRepository.WithDetailsAsync()).Where(x => x.Id == invoiceDto.Id).FirstOrDefault();
                if (inv_old != null)
                {
                    if (inv_old.oamount < invoiceDto.oamount)
                    {
                        result.message += "The oamount can only be reduced, not increased.";
                    }
                    //重新计算不含税金额
                    if (!inv_old.taxamount.Equals(invoiceDto.taxamount) || !inv_old.oamount.Equals(invoiceDto.oamount))
                    {
                        invoiceDto.amount = invoiceDto.oamount - invoiceDto.taxamount;
                    }
                }
                //检查税号是否合法
                if (invoiceDto.invtypename == ERSConsts.InvoiceTypeEnum.INV020.ToString() && !string.IsNullOrEmpty(invoiceDto.sellerTaxId))
                {
                    CorporateRegistration corporateRegistration = (await _corporateRegistrationRepository.WithDetailsAsync()).Where(x => x.unifiedNo == invoiceDto.sellerTaxId && x.usesInvoice == "F").FirstOrDefault();
                    if (corporateRegistration == null)
                    {
                        result.message += "The seller's tax number does not exist.";
                    }
                }
                //检查发票号码
                if (!string.IsNullOrEmpty(invoiceDto.invno))
                {
                    bool duplicate = await CheckInvNoDuplicate(invoiceDto.invno, invoiceDto.Id.ToString());
                    if (duplicate)
                    {
                        result.message += "The invoice number already existed.";
                    }
                }
                if (!string.IsNullOrEmpty(result.message))
                {
                    result.status = 0;
                    return result;
                }
                Invoice oldData = (await _invoiceRepository.WithDetailsAsync()).Where(x => x.Id == invoiceDto.Id).FirstOrDefault();
                if (oldData != null)
                {
                    oldData.amount = invoiceDto.amount;
                    oldData.taxamount = invoiceDto.taxamount;
                    oldData.invno = invoiceDto.invno;
                    oldData.oamount = invoiceDto.oamount;
                    oldData.sellerTaxId = invoiceDto.sellerTaxId;
                    updateList.Add(oldData);
                }
                //检查无误后更新DB
                if (updateList.Count > 0)
                {
                    await _invoiceRepository.UpdateManyAsync(updateList);
                }
            }

            return result;
        }
        /// <summary>
        /// 更新单据实际金额
        /// </summary>
        public async Task<Result<string>> UpdateCashAmount(CashAmountDto cashAmountDto, string userId)
        {
            var result = new Result<string>();
            CashAmount cashAmount = (await _cashamountRepository.WithDetailsAsync()).Where(x => x.rno == cashAmountDto.rno).FirstOrDefault();
            if (cashAmount != null)
            {
                //修改不能比原来的值大
                if (cashAmountDto.amount < cashAmountDto.actamt)
                {
                    result.message += L["ActualAmountCannotIncrease"];
                    result.status = 0;
                    return result;
                }

                // 先刪除再新增留下紀錄
                await _cashamountRepository.DeleteAsync(cashAmount);

                // 部分欄位參數直接透過上一筆資訊直接帶入
                var newnewCashAmount = _objectMapper.Map<CashAmountDto, CashAmount>(cashAmountDto);
                newnewCashAmount.amount = cashAmount.amount;//这里要记录回原本初始Amount
                newnewCashAmount.company = cashAmount.company;
                newnewCashAmount.formcode = cashAmount.formcode;
                newnewCashAmount.currency = cashAmount.currency;
                newnewCashAmount.actpay = cashAmount.actpay;
                newnewCashAmount.forex = cashAmount.forex;
                newnewCashAmount.forexamount = cashAmount.forexamount;
                newnewCashAmount.forexactamt = cashAmount.forexactamt;
                newnewCashAmount.cdate = DateTime.Now;

                await _cashamountRepository.InsertAsync(newnewCashAmount);
                result.status = 1;
            }
            else
            {
                result.status = 0;
                result.data = "";
            }
            // 實際金額與原紀錄不同：加簽申請人；改回原金額：移除先前加簽並還原 step/order
            if (cashAmount != null)
            {
                if (cashAmountDto.actamt != cashAmount?.actamt)
                {
                    result = await _approvalFlowDomainService.AddApplicantCheckStep(cashAmountDto.rno, L["Finance1ActualAmountEdited"]);
                }
                if (cashAmountDto.actamt == cashAmount?.amount)
                {
                    result = await _approvalFlowDomainService.DeleteApplicantCheckStep(cashAmountDto.rno);
                }
            }
            return result;
        }

        /// <summary>
        /// 複製歷史單據合併為新單據
        /// </summary>
        public async Task<Result<string>> CashApplyCopy(List<string> rnoList, string user, string token)
        {
            var result = new Result<string> { status = 2 };
            // 確認有傳入
            if (rnoList == null || rnoList.Count == 0)
            {
                result.message = L["InvalidRequest"];
                return result;
            }
            // 讀取來源單據
            var sourceHeads = new List<CashHead>();
            var sourceDetails = new Dictionary<string, List<CashDetail>>();
            var sourceAmounts = new Dictionary<string, CashAmount>();
            // 取歷史單據資料
            foreach (var rno in rnoList.Distinct())
            {
                var head = (await _cashheadRepository.WithDetailsAsync())
                    .Where(w => w.rno == rno)
                    .AsNoTracking()
                    .FirstOrDefault();
                if (head == null)
                {
                    result.message = $"{rno} {L["RnoHaveNoData"]}";
                    return result;
                }
                sourceHeads.Add(head);

                sourceDetails[rno] = (await _cashdetailRepository.WithDetailsAsync())
                    .Where(d => d.rno == rno)
                    .AsNoTracking()
                    .OrderBy(d => d.seq)
                    .ToList();

                sourceAmounts[rno] = (await _cashamountRepository.WithDetailsAsync())
                    .Where(a => a.rno == rno)
                    .AsNoTracking()
                    .FirstOrDefault();
            }
            // 取與申請人一致的單據第一筆作複製基準
            var first = sourceHeads.First();
            // 產生新單號
            var newRno = await _AutoNoRepository.CreateCashXNo();
            // 新收款人姓名
            var payeeDisplayName = await _EmployeeInfoRepository.GetNameByEmplid(user);
            // 新 Head
            var newHead = _objectMapper.Map<CashHead, CashHead>(first);
            newHead.SetId(Guid.NewGuid());
            newHead.payeeId = user;
            newHead.payeename = payeeDisplayName;
            newHead.istemp = "Y";
            newHead.status = ERSConsts.FormStatus.Temporary.ToValue();
            newHead.cdate = DateTime.Now;
            newHead.cname = payeeDisplayName;
            newHead.cuser = user;
            newHead.mdate = null;
            newHead.muser = null;
            // 準備累加的明細/金額（不複製附件）
            var allNewDetails = new List<CashDetail>();
            var nextSeq = 1;
            // 匯率/幣別以第一張為主，金額累加
            decimal totalAmount = 0m;
            string baseCurrency = first.currency;
            // 明細複製並重排新 seq
            foreach (var head in sourceHeads)
            {
                var rno = head.rno;
                var details = sourceDetails[rno];

                foreach (var d in details)
                {
                    var newDetail = _objectMapper.Map<CashDetail, CashDetail>(d);
                    newDetail.SetId(Guid.NewGuid());
                    newDetail.rno = newRno;
                    newDetail.seq = nextSeq;
                    newDetail.DocNo = null;
                    newDetail.invoice = null;
                    newDetail.mdate = null;
                    newDetail.muser = null;
                    newDetail.cuser = user;
                    newDetail.cdate = DateTime.Now;
                    // 如果報銷情景是"月結薪"將"需款日期"改為下一個月4號
                    if (newDetail.senarioname == "月結薪")
                    {
                        var nextMonth = DateTime.Now.AddMonths(1);
                        newDetail.rdate = new DateTime(nextMonth.Year, nextMonth.Month, 4);
                    }
                    else
                    {
                        newDetail.rdate = DateTime.Now;
                    }
                    // 複製新單不帶入原明細摘要與金額，由使用者重新填寫
                    newDetail.summary = null;
                    newDetail.amount1 = null;
                    newDetail.amount = null;
                    newDetail.baseamt = null;
                    // 總金額
                    totalAmount += (newDetail.amount ?? 0m);

                    allNewDetails.Add(newDetail);
                    nextSeq++;
                }
            }

            // 合計新金額
            var newAmount = new CashAmount
            {
                currency = baseCurrency,
                amount = totalAmount,
                actamt = totalAmount,
                company = newHead.company,
                rno = newRno,
                formcode = newHead.formcode,
                cuser = user,
                cdate = DateTime.Now
            };

            // 在寫入前最後設定 newHead 的新 rno
            newHead.rno = newRno;

            // 寫入
            await _cashheadRepository.InsertAsync(newHead);
            if (allNewDetails.Count > 0) await _cashdetailRepository.InsertManyAsync(allNewDetails);
            await _cashamountRepository.InsertAsync(newAmount);

            result.status = 1;
            result.data = newRno;
            result.message = L["SaveSuccessMsg"];
            return result;
        }

    }
}

