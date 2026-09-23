﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Domain.DomainServices;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.BDInvoiceFolder;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class BDInvoiceFolderDomainService : CommonDomainService, IBDInvoiceFolderDomainService
    {
        private readonly IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private readonly IBDInvoiceTypeRepository _BDInvoiceTypeRepository;
        private readonly IMinioRepository _MinioRepository;
        private readonly IObjectMapper _ObjectMapper;
        private readonly IInvoiceRepository _InvoiceRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IRepository<SAPExchRate, Guid> _SAPExchRateRepository;
        private readonly IMinioDomainService _minioDomainService;
        private readonly IBDCompanyCategoryRepository _IBDCompanyCategoryRepository;
        private readonly IBDVenderRepository _IBDVenderRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IApprovalFlowDomainService _approvalFlowDomainService;
        private readonly IInvoiceDomainService _invoiceDomainService;
        private readonly ICashDetailRepository _cashDetailRepository;

        public BDInvoiceFolderDomainService(
            IBDInvoiceFolderRepository iBDInvoiceFolderRepository,
            IMinioRepository iMinioRepository,
            IObjectMapper iObjectMapper,
            IInvoiceRepository iInvoiceRepository,
            ICompanyRepository iCompanyRepository,
            IRepository<SAPExchRate, Guid> iSAPExchRateRepository,
            IBDInvoiceTypeRepository iBDInvoiceTypeRepository,
            IMinioDomainService minioDomainService,
            IOcrResultRepository iOcrResultRepository,
            IBDCompanyCategoryRepository iBDCompanyCategoryRepository,
            IBDVenderRepository iBDVenderRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IApprovalFlowDomainService approvalFlowDomainService,
            IInvoiceDomainService invoiceDomainService,
            ICashDetailRepository cashDetailRepository
        )
        {
            _BDInvoiceFolderRepository = iBDInvoiceFolderRepository;
            _MinioRepository = iMinioRepository;
            _ObjectMapper = iObjectMapper;
            _InvoiceRepository = iInvoiceRepository;
            _companyRepository = iCompanyRepository;
            _SAPExchRateRepository = iSAPExchRateRepository;
            _BDInvoiceTypeRepository = iBDInvoiceTypeRepository;
            _minioDomainService = minioDomainService;
            _IBDCompanyCategoryRepository = iBDCompanyCategoryRepository;
            _IBDVenderRepository = iBDVenderRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _approvalFlowDomainService = approvalFlowDomainService;
            _invoiceDomainService = invoiceDomainService;
            _cashDetailRepository = cashDetailRepository;
        }
        public async Task<Result<List<BDInvoiceFolderDto>>> GetPageInvInfo(Request<QueryBDInvoiceFolderDto> request, string userId)
        {
            Result<List<BDInvoiceFolderDto>> result = new Result<List<BDInvoiceFolderDto>>()
            {
                data = new List<BDInvoiceFolderDto>()
            };

            List<BDInvoiceFolder> invFolderList = (await _BDInvoiceFolderRepository.WithDetailsAsync())
                                  .Where(w => w.emplid == userId)
                                  .WhereIf(request.data.startdate.HasValue, q => q.cdate.Value.Date >= Convert.ToDateTime(request.data.startdate).ToLocalTime().Date)
                                  .WhereIf(request.data.enddate.HasValue, q => q.cdate.Value.Date <= Convert.ToDateTime(request.data.enddate).ToLocalTime().Date)
                                  .WhereIf(!String.IsNullOrEmpty(request.data.paytype), q => q.paytype == request.data.paytype)
                                  .OrderBy(w => string.IsNullOrWhiteSpace(w.rno) ? 0 : 1)   // rno 為空的群組會排在最前面
                                  .ThenBy(w => w.invdate ?? DateTime.MinValue)            // 以 invdate 排序（null 才用最早）
                                  .ToList();



            // Get all related invoice types
            var invoiceTypes = await _BDInvoiceTypeRepository.GetBDInvoiceTypeList();

            //发票查询需要带上发票类型确定哪些栏位可供查看或编辑
            List<BDInvoiceFolderDto> bDInvoiceFolderDtos = _ObjectMapper.Map<List<BDInvoiceFolder>, List<BDInvoiceFolderDto>>(invFolderList);

            foreach (var item in bDInvoiceFolderDtos)
            {
                // Get matching invoice type based on invtype
                var matchingInvoiceType = invoiceTypes.FirstOrDefault(o => o.InvTypeCode == item.invtypecode);
                // Assign category if found
                if (matchingInvoiceType != null)
                {
                    item.invoicecategory = matchingInvoiceType.Category;
                    item.invtypename = matchingInvoiceType.InvType;
                }

                var originalFolder = invFolderList.FirstOrDefault(f => f.Id == item.Id);
                if (originalFolder != null)
                {
                    item.salestaxno = originalFolder.sellertaxid;
                    item.buyertaxno = originalFolder.buyertaxid;
                    item.buyername = originalFolder.buyername;
                    item.salesname = originalFolder.sellername;
                    item.oamount = originalFolder.amount;
                    item.amount = originalFolder.untaxamount;
                    item.taxamount = originalFolder.taxamount;
                }

            }

            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            if (request.data.isphone)
            {
                result.data = bDInvoiceFolderDtos;
            }
            else
            {
                result.data = bDInvoiceFolderDtos.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            }
            result.total = bDInvoiceFolderDtos.Count;
            return result;
        }
        public async Task<Result<List<string>>> GetInvPayTypes()
        {
            Result<List<string>> result = new();
            result.data = await _BDInvoiceFolderRepository.GetPayTypeList();
            return result;
        }
        public async Task<Result<string>> DeleteInvInfo(Guid id, string userId)
        {
            Result<string> result = new Result<string>();
            string area = await _minioDomainService.GetMinioArea(userId);
            var query = await _BDInvoiceFolderRepository.GetInvInfoById(id);
            if (query == null)
            {
                result.status = 2;
                result.message = L["DeleteFail"] + "：" + L["BDInvoiceFolder-NotFound"];
                return result;
            }
            if (query.paytype == ERSConsts.InvoicePayTypeEnum.Requested.ToValue())
            {
                result.status = 2;
                result.message = L["DeleteFail"] + "：" + L["BDInvoiceFolder-Delete"];
                return result;
            }
            await _BDInvoiceFolderRepository.DeleteAsync(query);

            if (!String.IsNullOrEmpty(query.filepath))
            {
                await _MinioRepository.RemoveObjectAsync(query.filepath, area);
            }
            result.message = L["DeleteSuccess"];
            return result;
        }
        /// <summary>
        /// 更改個人發票數據
        /// </summary>
        public async Task<Result<string>> EditInvInfo(InvoiceDto request, string userId, string timeZone, string token)
        {
            Result<string> result = new Result<string>();
            BDInvoiceFolder bDInvoiceFolder = await _BDInvoiceFolderRepository.GetInvInfoById(request.Id);
            var repeatInvList = (await _BDInvoiceFolderRepository.WithDetailsAsync()).Where(w => w.Id != request.Id).ToList();
            //信息為空
            if (bDInvoiceFolder == null)
            {
                result.message = L["SaveFailMsg"] + L["BDInvoiceFolder-NotFound"];
                result.status = 2;
                return result;
            }

            // 校验发票信息
            var validateResult = await _invoiceDomainService.ValidateInvoice(request, token, userId);
            if (validateResult.status == 2)
            {
                // 校验失败，直接返回错误信息
                return validateResult;
            }

            var companyCategorys = (await _IBDCompanyCategoryRepository.WithDetailsAsync()).
                                    OrderBy(e => e.CompanyDesc)
                                   .ToList();

            var suppliers = (await _IBDVenderRepository.WithDetailsAsync()).
                             OrderBy(e => e.UnifyCode)
                            .ToList();

            bDInvoiceFolder.invcode = request.invcode;
            if (request.region == "TW")
              bDInvoiceFolder.invno = !string.IsNullOrEmpty(request.invno) ? request.invno.ToUpper() : request.invno;
            else
              bDInvoiceFolder.invno = request.invno;
            //前端nz-date-picker传进来的是UTC+0时间，所以要转换为本地时间储存
            bDInvoiceFolder.invdate = InvoiceDomainService.ConvertToLocalTime(request.invdate, timeZone);

            bDInvoiceFolder.invtypecode = request.invtypecode;
            BDInvoiceType bdInvoiceType = (await _BDInvoiceTypeRepository.WithDetailsAsync()).FirstOrDefault(w => w.InvTypeCode == request.invtypecode);
            if (bdInvoiceType != null)
            {
                bDInvoiceFolder.invtypename = bdInvoiceType.InvType;
            }

            bDInvoiceFolder.currency = request.curr;
            bDInvoiceFolder.amount = request.oamount;
            bDInvoiceFolder.untaxamount = request.amount == null ? 0 : request.amount;
            bDInvoiceFolder.taxamount = request.taxamount == null ? 0 : request.taxamount;
            bDInvoiceFolder.taxrate = request.taxrate == null ? 0 : request.taxrate;
            bDInvoiceFolder.startstation = request.startstation;
            bDInvoiceFolder.endstation = request.endstation;
            bDInvoiceFolder.buyertaxid = request.buyertaxno;
            bDInvoiceFolder.sellertaxid = request.salestaxno;
            bDInvoiceFolder.invoicetitle = request.invoicetitle;
            bDInvoiceFolder.taxbase = request.taxbase != null ? (decimal?)request.taxbase : null;
            bDInvoiceFolder.importtaxamount = request.importtaxamount != null ? (decimal?)request.importtaxamount : null;
            bDInvoiceFolder.servicefee = request.servicefee != null ? (decimal?)request.servicefee : null;
            bDInvoiceFolder.shippingfee = request.shippingfee != null ? (decimal?)request.shippingfee : null;
            bDInvoiceFolder.transactionfee = request.transactionfee != null ? (decimal?)request.transactionfee : null;
            bDInvoiceFolder.quantity = request.quantity != null ? (decimal?)request.quantity : null;
            bDInvoiceFolder.productinfo = request.productinfo;
            bDInvoiceFolder.remarks = request.remarks;
            bDInvoiceFolder.abnormalreason = request.abnormalreason;
            bDInvoiceFolder.responsibleparty = request.responsibleparty;
            bDInvoiceFolder.taxtype = request.taxtype;
            bDInvoiceFolder.region = request.region;

            var matchCompany = companyCategorys.FirstOrDefault(o => o.IdentificationNo == bDInvoiceFolder.buyertaxid);
            if (matchCompany != null)
            {
                bDInvoiceFolder.buyername = matchCompany.CompanyDesc;
            }
            var matchSupplier = suppliers.FirstOrDefault(s => s.UnifyCode == bDInvoiceFolder.sellertaxid);
            if (matchSupplier != null)
            {
                bDInvoiceFolder.sellername = matchSupplier.VenderName;
            }

            bDInvoiceFolder.muser = userId;
            bDInvoiceFolder.mdate = System.DateTime.Now;
            result.message = L["SaveSuccessMsg"];

            await _BDInvoiceFolderRepository.UpdateAsync(bDInvoiceFolder);
            return result;
        }
        /// <summary>
        /// 更新發票信息
        /// </summary>
        public async Task<Result<string>> UpdateInvInfo(List<InvoiceDto> invoices, string userId, string timeZone)
        {
            Result<string> result = new Result<string>();
            // 取rno
            string Rno = invoices.FirstOrDefault()?.rno;
            // 取發票清單ID
            var ids = invoices.Select(i => i.invoiceid).ToList();
            //取對應ID發票數據
            List<BDInvoiceFolder> invFolderList = (await _BDInvoiceFolderRepository.WithDetailsAsync())
                                .Where(w => ids.Contains(w.Id))
                                .ToList();
            // 取對應invoice表發票資料
            List<Invoice> invList = (await _InvoiceRepository.WithDetailsAsync())
                                .Where(w => ids.Contains(w.invoiceid.Value))
                                .AsNoTracking()
                                .ToList();

            // 逐步更改發票數據內容
            foreach (var item in invoices)
            {
                // 更改發票夾數據
                BDInvoiceFolder bDInvoiceFolder = invFolderList.FirstOrDefault(f => f.Id == item.invoiceid);
                if (bDInvoiceFolder != null)
                {
                    // 更新發票號碼、賣方稅號/統編、發票日期
                    bDInvoiceFolder.invno = item.invno;
                    bDInvoiceFolder.sellertaxid = item.sellerTaxId;
                    bDInvoiceFolder.invdate = item.invdate;

                    bDInvoiceFolder.muser = userId;
                    bDInvoiceFolder.mdate = DateTime.Now;

                    await _BDInvoiceFolderRepository.UpdateAsync(bDInvoiceFolder);
                }
                // 刪除再新增 invoice 表對應資料，更改發票號碼、賣方稅號/統編、發票日期
                // 優先用 Invoice 主鍵 Id 對應；若前端未帶到 Id，退回用 invoiceid + seq + item 對應既有列
                Invoice inv = invList.FirstOrDefault(f => f.Id == item.Id);
                if (inv == null && item.invoiceid.HasValue)
                {
                    inv = invList.FirstOrDefault(f =>
                        f.invoiceid == item.invoiceid &&
                        f.seq == item.seq &&
                        f.item == item.item);
                }
                if (inv != null)
                {
                    // 先刪除
                    await _InvoiceRepository.DeleteAsync(x => x.Id == inv.Id);
                    // 再新增
                    Invoice newInv = _ObjectMapper.Map<Invoice, Invoice>(inv);
                    Guid newId = Guid.NewGuid();
                    newInv.invno = item.invno;
                    newInv.sellerTaxId = item.sellerTaxId;
                    newInv.invdate = item.invdate;
                    newInv.SetId(newId);
                    await _InvoiceRepository.InsertAsync(newInv);
                }

                // 同步報銷明細 cash_detail.rdate（費用日期）與發票日期一致
                string rnoForDetail = item.rno ?? Rno;
                if (!string.IsNullOrEmpty(rnoForDetail) && item.invdate.HasValue)
                {
                    var cashDetailsToUpdate = await (await _cashDetailRepository.WithDetailsAsync())
                        .Where(cd => cd.rno == rnoForDetail && cd.seq == item.seq)
                        .ToListAsync();
                    foreach (var cd in cashDetailsToUpdate)
                    {
                        cd.rdate = item.invdate;
                        await _cashDetailRepository.UpdateAsync(cd);
                    }
                }
            }
            // 增加簽核步驟,如果修改数值跟原来的一样时不需要加签核步骤
            result = await _approvalFlowDomainService.AddApplicantCheckStep(Rno, L["Finance1InvoiceEdited"]);

            return result;

        }

        //獲取個人未請款發票信息
        public async Task<Result<List<UnpaidInvInfoDto>>> GetUnpaidInvInfo(string userId, string company)
        {
            Result<List<UnpaidInvInfoDto>> results = new();
            string area = await _minioDomainService.GetMinioArea(userId);
            var query = (await _BDInvoiceFolderRepository.WithDetailsAsync())
                .Where(w => w.emplid == userId
                         && w.paytype == ERSConsts.InvoicePayTypeEnum.Unrequested.ToValue())
                .AsNoTracking()
                .OrderByDescending(w => string.IsNullOrEmpty(w.rno))   // 空或 null 會是 true → 排在前面
                .ThenBy(w => w.rno)                          // 再依 rno 本身排序
                .ToList();
            //原本由买方公司名称与申请者公司别的公司名称比较，现改成发票上买方税号与公司别里设定的识别号比较
            string buyerTaxid = await (await _IBDCompanyCategoryRepository.WithDetailsAsync()).Where(i => i.CompanyCategory == company).Select(i => i.IdentificationNo).FirstOrDefaultAsync();

            var result = _ObjectMapper.Map<List<BDInvoiceFolder>, List<UnpaidInvInfoDto>>(query);
            string basecurr = (await _IBDCompanyCategoryRepository.WithDetailsAsync()).Where(w => w.CompanyCategory == company).FirstOrDefault()?.BaseCurrency;
            DateTime current = DateTime.Now.AddDays(-Convert.ToInt32(DateTime.Now.Date.Day));
            var exRateList = (await _SAPExchRateRepository.WithDetailsAsync()).Where(w => result.Select(s => s.curr).Contains(w.ccurfrom) && w.ccurdate > current).ToList();
            //过滤出买方税号为空或与公司别买方税号相同的发票
            result = result.Where(x => string.IsNullOrEmpty(x.paymentNo) || (!string.IsNullOrEmpty(x.paymentNo) && x.paymentNo == buyerTaxid)).ToList();
            foreach (var item in result)
            {
                if (!String.IsNullOrEmpty(item.expdesc))
                {
                    //单据申请添加发票时，不需要计算税损，因为税损是要根据公司别计算的，要放到单据申请时计算
                    item.expcode = (L["001"] + item.invno + L["002"] + item.expdesc + L["003"]);
                }
                if (!String.IsNullOrEmpty(item.filepath))
                {
                    item.fileurl = await _MinioRepository.PresignedGetObjectAsync(item.filepath, area);
                }
                item.baseamt = item.oamount;
                if (basecurr != item.curr && !String.IsNullOrEmpty(basecurr))
                {
                    decimal? rate = exRateList.Where(w => w.ccurfrom == item.curr && w.ccurto == basecurr).OrderByDescending(s => s.date_fm).FirstOrDefault()?.ccurrate;
                    if (rate.HasValue)
                    {
                        item.baseamt = item.oamount * rate;
                    }
                }
            }
            results.data = result;
            results.total = result.Count;
            return results;
        }

        public async Task<Result<string>> GetPreviewURL(string userId, string filePath)
        {
            Result<string> results = new();
            //filePath含有转义符，需前端加密，后端解密后再使用
            string decodePath = System.Net.WebUtility.UrlDecode(filePath);
            string area = await _minioDomainService.GetMinioArea(userId);
            string url = await _MinioRepository.PresignedGetObjectAsync(decodePath, area);
            results.data = url;
            results.status = 1;
            return results;
        }

        public async Task<(bool, List<string> AbnormalMsgs)> CheckAllInvoiceIsAbnormal(
            List<Guid?> ids,
            string cuser,
            string rno = "",
            Dictionary<Guid, (int RowNo, string InvoiceNo)> invoiceContextById = null)
        {
            if (ids.Count == 0) return (false, new List<string>());
            List<BDInvoiceFolder> data = await (await _BDInvoiceFolderRepository.WithDetailsAsync()).Where(i => ids.Contains(i.Id)).AsNoTracking().ToListAsync();
            var abnormalMsgs = new List<string>();
            var foundIds = data.Select(d => d.Id).ToHashSet();
            var missingIds = ids.Where(id => id.HasValue && !foundIds.Contains(id.Value)).ToList();
            foreach (var missingId in missingIds)
            {
                if (invoiceContextById != null && invoiceContextById.TryGetValue(missingId.Value, out var context))
                {
                    var invoiceNo = string.IsNullOrWhiteSpace(context.InvoiceNo) ? missingId.Value.ToString() : context.InvoiceNo;
                    abnormalMsgs.Add(L["InvoiceNotFoundWithRow", context.RowNo, invoiceNo]);
                }
                else
                {
                    abnormalMsgs.Add(L["InvoiceNotFound", missingId.Value]);
                }

            }

            // 檢查其他異常情況
            foreach (var item in data)
            {
                if (!item.paytype.Equals(ERSConsts.InvoicePayTypeEnum.Unrequested.ToValue()))
                {
                    abnormalMsgs.Add(String.Format(L["InvoiceAlreadyUsed"], item.invno + item.invtypename + item.amount));
                }
                if (item.emplid != cuser)
                {
                    string owner = "";
                    EmployeeInfo empInfo = (await _employeeInfoRepository.WithDetailsAsync()).Where(e => e.emplid == item.emplid).FirstOrDefault();
                    if (empInfo != null)
                    {
                        owner = empInfo.emplid + "\\" + empInfo.name_a;
                    }
                    else
                    {
                        owner = item.emplid;
                    }
                    string errMsg = String.Format(L["InvoiceUserMismatch"], item.invno + item.invtypename + item.amount, owner);
                    abnormalMsgs.Add(errMsg);
                }
            }

            return (abnormalMsgs.Any(), abnormalMsgs);
        }

        public async Task<Result<string>> updateAffordParty(Guid? invId, string? affordParty, string? userId)
        {
            var result = new Result<string>();
            BDInvoiceFolder inv = (await _BDInvoiceFolderRepository.WithDetailsAsync()).Where(x => x.Id == invId).FirstOrDefault();
            if (inv != null)
            {
                inv.responsibleparty = affordParty;
                inv.mdate = DateTime.Now;
                inv.muser = userId;
                await _BDInvoiceFolderRepository.UpdateAsync(inv);
            }
            return result;
        }
    }
}
