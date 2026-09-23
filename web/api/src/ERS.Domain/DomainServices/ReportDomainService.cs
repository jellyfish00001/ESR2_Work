﻿using Abp.Extensions;
using ERS.Application.Contracts.DTO.PapreSign;
using ERS.Application.Contracts.DTO.Report;
using ERS.Domain.IDomainServices;
using ERS.DomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Auditor;
using ERS.DTO.Report;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using ERS.Model;
using Microsoft.EntityFrameworkCore;
using Minio.DataModel;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Uow;
using ZXing;

namespace ERS.Domain.DomainServices
{
    public class ReportDomainService : CommonDomainService, IReportDomainService
    {
        private IRepository<CashHead, Guid> _cashheadRepository;
        private IRepository<ApprovalFlow, Guid> _approvalflowRepository;
        private IRepository<CashDetail, Guid> _cashdetailRepository;
        private IRepository<CashAmount, Guid> _cashamountRepository;
        private IRepository<BDForm, Guid> _bdformRepository;
        private IRepository<ChargeAgainst, Guid> _chargeagainstRepository;
        private ICashPaymentDetailRepository _CashPaylistRepository;
        private ICashFileRepository _cashfileRepository;
        private IObjectMapper _objectMapper;
        private IMinioRepository _MinioRepository;
        private IRepository<BDCashReturn, Guid> _bdcashreturnRepository;
        private IInvoiceRepository _invoiceRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private IApprovalPaperRepository _ApprovalPaperRepository;
        private IBDFormRepository _BDFormRepository;
        private ICashCarrydetailRepository _CashCarrydetailRepository;
        private ICashCarryheadRepository _CashCarryheadRepository;
        private IBDCompanyCategoryRepository _BDCompanyCategoryRepository;
        private IEmployeeInfoRepository _employeeInfoRepository;
        private IMailDomainService _mailDomainService;
        private ICashHeadRepository _CashHeadRepository;
        private IAuthDomainService _authDomainService;
        private IAnnouncementRepository _announcementRepository;

        public ReportDomainService
        (
            IApprovalFlowRepository iApprovalFlowRepository,
            IRepository<CashHead, Guid> cashheadRepository,
            IRepository<ApprovalFlow, Guid> approvalflowRepository,
            IRepository<CashDetail, Guid> cashdetailRepository,
            IRepository<CashAmount, Guid> cashamountRepository,
            IRepository<BDForm, Guid> bdformRepository,
            IRepository<BDCashReturn, Guid> bdcashreturnRepository,
            IRepository<ChargeAgainst, Guid> chargeagainstRepository,
            ICashFileRepository cashfileRepository,
            ICashPaymentDetailRepository CashPaylistRepository,
            IObjectMapper objectMapper,
            IMinioRepository MinioRepository,
            IInvoiceRepository InvoiceRepository,
            IApprovalPaperRepository ApprovalPaperRepository,
            IBDFormRepository BDFormRepository,
            ICashCarrydetailRepository cashCarrydetailRepository,
            ICashCarryheadRepository cashCarryheadRepository,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IMailDomainService mailDomainService,
            ICashHeadRepository CashHeadRepository,
            IAuthDomainService authDomainService,
            IAnnouncementRepository announcementRepository
        )
        {
            _ApprovalFlowRepository = iApprovalFlowRepository;
            _cashheadRepository = cashheadRepository;
            _approvalflowRepository = approvalflowRepository;
            _cashdetailRepository = cashdetailRepository;
            _cashamountRepository = cashamountRepository;
            _bdformRepository = bdformRepository;
            _cashfileRepository = cashfileRepository;
            _objectMapper = objectMapper;
            _MinioRepository = MinioRepository;
            _bdcashreturnRepository = bdcashreturnRepository;
            _chargeagainstRepository = chargeagainstRepository;
            _CashPaylistRepository = CashPaylistRepository;
            _invoiceRepository = InvoiceRepository;
            _ApprovalPaperRepository = ApprovalPaperRepository;
            _BDFormRepository = BDFormRepository;
            _CashCarrydetailRepository = cashCarrydetailRepository;
            _CashCarryheadRepository = cashCarryheadRepository;
            _BDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _mailDomainService = mailDomainService;
            _CashHeadRepository = CashHeadRepository;
            _authDomainService = authDomainService;
            _announcementRepository = announcementRepository;
        }

        //查询已申请表单
        public async Task<Result<QueryPageReportResultDto>> queryPageReport(Request<ReportQueryDto> request, string timeZone, string userId, bool isToDoRequest=false)
        {
            Result<QueryPageReportResultDto> result = new Result<QueryPageReportResultDto>()
            {
                data = new QueryPageReportResultDto()
            };
            //首页查询时不需要拼closed
            if (!isToDoRequest)
            {
                request.data.status = await NormalizeStatusesByRoleAsync(request.data.status, userId);
            }

            // 校验分页参数
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }

            var normalizedRno = request.data.rno?.Trim().ToUpper();

            // 使用表连接查询数据
            var query = from cashHead in (await _cashheadRepository.WithDetailsAsync())
                        join bdForm in (await _bdformRepository.WithDetailsAsync())
                            on cashHead.formcode equals bdForm.FormCode into bdFormGroup
                        from bdForm in bdFormGroup.DefaultIfEmpty()
                        join cashAmount in (await _cashamountRepository.WithDetailsAsync())
                            on cashHead.rno equals cashAmount.rno into cashAmountGroup
                        from cashAmount in cashAmountGroup.DefaultIfEmpty()
                        where (
                            ((!request.data.startdate.HasValue || !request.data.enddate.HasValue) ||
                              (cashHead.cdate != null &&
                               cashHead.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date >= request.data.startdate.Value.Date &&
                               cashHead.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date <= request.data.enddate.Value.Date))
                            && (string.IsNullOrEmpty(normalizedRno) || cashHead.rno.Contains(normalizedRno))
                            && (string.IsNullOrEmpty(request.data.cemplid) || (!string.IsNullOrEmpty(cashHead.cuser) && cashHead.cuser.ToUpper() == request.data.cemplid.ToUpper()))
                            && (string.IsNullOrEmpty(request.data.payeeid) || (!string.IsNullOrEmpty(cashHead.payeeId) && cashHead.payeeId.ToUpper() == request.data.payeeid.ToUpper()))
                            && (request.data.formcode == null || request.data.formcode.Count == 0 || request.data.formcode.Contains(cashHead.formcode))
                            && (request.data.company == null || request.data.company.Count == 0 || request.data.company.Contains(cashHead.company))
                            && (request.data.status == null || request.data.status.Count == 0 || request.data.status.Contains(cashHead.status))
                            && (request.data.paper == null || request.data.paper.Count == 0 || request.data.paper.Contains(cashHead.needPaper))
                            && (request.data.isbypass == null || request.data.isbypass.Count == 0 || request.data.isbypass.Contains(cashHead.isbypass))
                            && (cashHead.istemplate != "Y")
                        )
                        select new
                        {
                            cashHead.rno,
                            cashHead.formcode,
                            cashHead.cuser,
                            cashHead.cdate,
                            cashHead.cname,
                            cashHead.deptid,
                            cashHead.status,
                            cashHead.company,
                            cashHead.payment,
                            cashHead.paymentdate,
                            cashHead.payeeId,
                            cashHead.payeename,
                            acurrency =
                                cashHead.formcode == ERSConsts.FormCode.CASH_5.ToString() ||
                                cashHead.formcode == ERSConsts.FormCode.CASH_X.ToString()
                                    ? (cashAmount != null && cashAmount.forex != null ? cashAmount.forex : cashHead.currency)
                                    : (cashAmount != null ? cashAmount.currency : cashHead.currency),
                            aactamt =
                                    cashHead.formcode == ERSConsts.FormCode.CASH_3.ToString()
                                        ? (cashAmount != null ? cashAmount.amount : cashHead.requestamount)
                                        : (cashHead.formcode == ERSConsts.FormCode.CASH_5.ToString() ||
                                           cashHead.formcode == ERSConsts.FormCode.CASH_X.ToString()
                                            ? (cashAmount != null && cashAmount.forexamount != 0 ? cashAmount.forexamount : cashHead.requestamount)
                                            : (cashAmount != null ? cashAmount.actamt : cashHead.requestamount)),
                            bdForm.ApplicationMenuKey,
                            bdForm.SignMenuKey,
                            bdForm.FormName,
                            bdForm.FormNameES,
                            bdForm.FormNameVN,
                            bdForm.FormNameEN
                        };

            result.total = await query.CountAsync();

            if (result.total == 0)
            {
                return result;
            }

            var HeadrnoList = await query.Select(q => q.rno).Distinct().ToListAsync();

            var scenarioKeywords = string.IsNullOrEmpty(request.data.senarioname)
                           ? new string[0]
                           : request.data.senarioname.Split(',')
                               .Select(k => k.Trim())
                               .Where(k => !string.IsNullOrWhiteSpace(k))
                               .ToArray();

            var reimbursementSceneFilters = string.IsNullOrEmpty(request.data.scenarioTypeName)
                           ? new string[0]
                           : request.data.scenarioTypeName.Split(',')
                               .Select(k => k.Trim())
                               .Where(k => !string.IsNullOrWhiteSpace(k))
                               .ToArray();

            var cashDetailBaseData = (await _cashdetailRepository.WithDetailsAsync())
                .AsQueryable()
                .Where(w => HeadrnoList.Contains(w.rno))
                .Select(w => new { w.rno, w.deptid, w.expname, w.senarioname, w.rdate, w.vendorCode, w.vendorCodeName })
                .ToList();

            // 報銷情景清單
            var scenarioTypeOptions = cashDetailBaseData
                .SelectMany(d => (d.senarioname ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(name => name.Trim()))
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct()
                .OrderBy(name => name)
                .ToList();
            result.data.scenarioTypeOptions = scenarioTypeOptions;

            var cashDetailDeptData = cashDetailBaseData
                .Where(q =>
                    (!scenarioKeywords.Any() || scenarioKeywords.Any(keyword => (q.senarioname ?? string.Empty).Contains(keyword)))
                    && (!reimbursementSceneFilters.Any() || reimbursementSceneFilters.Any(keyword =>
                        (q.senarioname ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(name => name.Trim())
                            .Contains(keyword))))
                .Select(w => new { w.rno, w.deptid, w.expname, w.senarioname, w.rdate, w.vendorCode, w.vendorCodeName })
                .ToList();

            var filteredRnoList = cashDetailDeptData.Select(d => d.rno).Distinct().ToList();
            var filteredQuery = query.AsQueryable().Where(q => filteredRnoList.Contains(q.rno));

            // 分页查询
            result.total = await filteredQuery.CountAsync();
            if (result.total == 0)
            {
                return result;
            }

            // 分页查询
            var pagedQuery = await filteredQuery
                .OrderByDescending(x => x.cdate)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 获取 cashdetail 中的 deptid 数据
            var rnoList = pagedQuery.Select(q => q.rno).Distinct().ToList();

            // 建立 rno 到逗号分隔的 deptid 字典
            var expDeptDict = cashDetailDeptData
                .Select(w => new
                {
                    rno = w.rno,
                    deptid = (w.deptid != null && w.deptid.StartsWith("[") && w.deptid.EndsWith("]"))
                        ? string.Join(",", JsonConvert.DeserializeObject<List<departCost>>(w.deptid)
                            .Select(x => x.deptId)
                            .Distinct())
                        : w.deptid,
                })
                .GroupBy(s => s.rno)
                .Select(g => new
                {
                    rno = g.Key,
                    expdeptid = ProcessExpDept(
                        g.Select(i => i.deptid)
                        .Distinct()
                        .ToList()
                    )
                })
                .ToList();
            string ProcessExpDept(List<string> deptids)
            {
                if (deptids.Count > 3)
                {
                    return string.Join(",", deptids.Take(3)) + "...";
                }
                return string.Join(",", deptids);
            }

            // 获取待签核步骤的 stepname
            var approvalflowData = (await _approvalflowRepository.WithDetailsAsync())
                .AsQueryable()
                .Where(w => rnoList.Contains(w.rno) && w.status == ERSConsts.FormStatus.PendingApproval.ToValue()) // 筛选待签核状态
                .Select(w => new { w.rno, w.step, w.stepname })
                .ToList();

            // 创建 rno -> 去重后的 stepname 字典
            var approvalFlowDict = approvalflowData
                .GroupBy(w => w.rno)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(",", g.Select(x => x.stepname).Distinct()) // 去重并用逗号拼接
                );
            string languageField = System.Globalization.CultureInfo.CurrentCulture.Name switch
            {
                "zh-TW" => "FormName",   // 繁體中文
                "zh-CN" => "FormNameCN", // 簡體中文
                "en-US" => "FormNameEN", // 英文
                "vi" => "FormNameVN", // 越南語
                "es_ES" => "FormNameES", // 西班牙語
                "cs" => "FormNameCS", // 捷克語
                _ => "FormNameEN",
            };

            var temporary = ERSConsts.FormStatus.Temporary.ToValue();
            var canceled = ERSConsts.FormStatus.Canceled.ToValue();
            var rejected = ERSConsts.FormStatus.Rejected.ToValue();

            // 映射到 ReportDto
            result.data.records = pagedQuery.Select(q =>
            {
                var expdeptid = expDeptDict.FirstOrDefault(x => x.rno == q.rno)?.expdeptid;
                var stepname = approvalFlowDict.GetValueOrDefault(q.rno);

                var targetRno = q.rno;
                var approvalFlowData = cashDetailDeptData
                    .Where(w => w.rno == targetRno)
                    .GroupBy(w => w.rno)
                    .Select(g => new
                    {
                        // 報銷情景彙總
                        senarioname = g.Select(x => x.senarioname).Distinct().Count() > 1
                            ? string.Join(",", g.Select(x => x.senarioname).Distinct())
                            : g.Select(x => x.senarioname).FirstOrDefault(),
                        rdate = g.Select(x => x.rdate).Distinct().Count() == 1
                            ? g.Select(x => x.rdate).FirstOrDefault()
                            : null,
                        vendorCode = g.Select(x => x.vendorCode).Distinct().Count() > 1
                            ? string.Join(",", g.Select(x => x.vendorCode).Distinct())
                            : g.Select(x => x.vendorCode).FirstOrDefault(),
                        vendorCodeName = g.Select(x => x.vendorCodeName).Distinct().Count() > 1
                            ? string.Join(",", g.Select(x => x.vendorCodeName).Distinct())
                            : g.Select(x => x.vendorCodeName).FirstOrDefault()
                    })
                    .FirstOrDefault();

                // 根据 languageField 动态获取对应语言的 formname
                string switchformname = languageField switch
                {
                    "FormName" => q.FormName,
                    "FormNameCN" => q.GetType().GetProperty("FormNameCN") != null ? (string)q.GetType().GetProperty("FormNameCN").GetValue(q) : q.FormName,
                    "FormNameEN" => q.FormNameEN,
                    "FormNameVN" => q.FormNameVN,
                    "FormNameES" => q.FormNameES,
                    "FormNameCS" => q.GetType().GetProperty("FormNameCS") != null ? (string)q.GetType().GetProperty("FormNameCS").GetValue(q) : q.FormNameEN,
                    _ => q.FormNameEN,
                };
                return new ReportDto
                {
                    rno = q.rno,
                    formcode = q.formcode,
                    formname = switchformname,
                    deptid = q.deptid,
                    company = q.company,
                    status = q.status,
                    cdate = q.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8),
                    strCdate = q.cdate?.AddHours(Convert.ToInt32(timeZone) - 8).ToString("yyyy/MM/dd"),
                    cemplid = q.cuser,
                    cname = q.cname,
                    expdeptid = expdeptid,
                    stepname = (q.status == ERSConsts.FormStatus.PendingApproval.ToValue() || q.status == ERSConsts.FormStatus.Returned.ToValue()) ? stepname : q.status,
                    payment = q.payment != null ? q.payment : null,
                    // 報銷情景彙總
                    scenarioTypeName = approvalFlowData?.senarioname,
                    currency = q.acurrency,
                    actamt = q.aactamt,
                    apid = (q.status == temporary || q.status == canceled)
                              ? q.ApplicationMenuKey
                              : (q.status == rejected
                              ? q.SignMenuKey
                              : q.SignMenuKey),
                    payeeId = q.formcode == ERSConsts.FormCode.CASH_X.ToString() ? "" : q.payeeId, // 薪資請款沒有收款人 預設放空
                    payeename = q.formcode == ERSConsts.FormCode.CASH_X.ToString() ? "" : q.payeename, // 薪資請款沒有收款人 預設放空
                    rdate = approvalFlowData?.rdate,
                    vendorCode = approvalFlowData?.vendorCode,
                    vendorCodeName = approvalFlowData?.vendorCodeName,
                };
            }).ToList();
            return result;
        }

        public async Task<Result<List<ReportDto>>> queryPageReportDetail(Request<ReportQueryDto> request, string timeZone, string userId)
        {
            Result<List<ReportDto>> result = new Result<List<ReportDto>>()
            {
                data = new List<ReportDto>()
            };

            request.data.status = await NormalizeStatusesByRoleAsync(request.data.status, userId);

            // 校验分页参数
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }

            var normalizedRno = request.data.rno?.Trim().ToUpper();

            // 使用表连接查询数据
            var query = (from detail in (await _cashdetailRepository.WithDetailsAsync()).AsNoTracking()
                         join head in (await _cashheadRepository.WithDetailsAsync()).AsNoTracking()
                             on detail.rno equals head.rno into headGroup
                         from head in headGroup.DefaultIfEmpty()
                         join form in (await _bdformRepository.WithDetailsAsync()).AsNoTracking()
                             on head.formcode equals form.FormCode into formGroup
                         from form in formGroup.DefaultIfEmpty()
                         where (
                             (!request.data.startdate.HasValue ||
                                 (detail.cdate != null && detail.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date >= request.data.startdate.Value.Date))
                             && (!request.data.enddate.HasValue ||
                                 (detail.cdate != null && detail.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date <= request.data.enddate.Value.Date))
                             && (string.IsNullOrEmpty(normalizedRno) || detail.rno.Contains(normalizedRno))
                             && (string.IsNullOrEmpty(request.data.cemplid) || (!string.IsNullOrEmpty(detail.cuser) && detail.cuser.ToUpper() == request.data.cemplid.ToUpper()))
                             && (string.IsNullOrEmpty(request.data.payeeid) || (!string.IsNullOrEmpty(detail.payeeid) && detail.payeeid.ToUpper() == request.data.payeeid.ToUpper()))
                             && (request.data.formcode == null || request.data.formcode.Count == 0 || request.data.formcode.Contains(detail.formcode))
                             && (request.data.company == null || request.data.company.Count == 0 || request.data.company.Contains(detail.company))
                             && (request.data.status == null || request.data.status.Count == 0 || request.data.status.Contains(head.status))
                             && (head.istemplate != "Y")
                             )

                         select new
                         {
                             detail.rno,
                             detail.formcode,
                             detail.cuser,
                             cdate = detail != null ? detail.cdate : head.cdate,
                             detail.company,
                             detail.rdate,//付款日期
                             detail.deptid,
                             detail.expname,
                             detail.senarioname,
                             detail.summary,
                             detail.seq,
                             detail.taxexpensebaseamount,
                             basecurr = detail.formcode == ERSConsts.FormCode.CASH_5.ToString()
                            ? detail.currency : detail.basecurr,
                             baseamt = detail.formcode == ERSConsts.FormCode.CASH_5.ToString()
                            ? detail.amount1 : detail.baseamt,
                             detail.projectcode,
                             head.status,
                             head.payment,
                             head.paymentdate,
                             detail.payeeid,
                             head.cname,
                             applyDept = head.deptid,
                             detail.payeename,
                             head.expensetype,
                             ApplicationMenuKey = form != null ? form.ApplicationMenuKey : null,
                             SignMenuKey = form != null ? form.SignMenuKey : null,
                             form.FormName,
                             form.FormNameES,
                             form.FormNameVN,
                             form.FormNameEN,
                             detail.invoice,//發票號碼
                             detail.pretaxamount,//税前金额
                             detail.taxexpense,//发票税金
                             detail.exclusiveTaxAmt,//不含税金额
                             detail.amount,//uber存放金额栏位
                             detail.unifycode,
                         }
            );
            result.total = await query.CountAsync();

            if (result.total == 0)
            {
                return result;
            }

            // 分页查询（pageOpen=true 時不做 Skip/Take，直接取全部）
            // 指定单号时按 seq 升序；其余场景维持原有日期倒序
            var orderedQuery = !string.IsNullOrWhiteSpace(normalizedRno)
                ? query.OrderBy(x => x.rno).ThenBy(x => x.seq)
                : query.OrderByDescending(x => x.cdate);
            var pagedQuery = await (request.pageOpen
                ? orderedQuery
                : orderedQuery.Skip((pageIndex - 1) * pageSize).Take(pageSize))
                .ToListAsync();

            var rnoList = pagedQuery.Select(q => q.rno).Distinct().ToList();
            // 获取待签核步骤的 stepname
            var approvalflowData = (await _approvalflowRepository.WithDetailsAsync())
                .AsQueryable()
                .AsNoTracking()
                .Where(w => rnoList.Contains(w.rno) && w.status == ERSConsts.FormStatus.PendingApproval.ToValue()) // 筛选待签核状态
                .Select(w => new { w.rno, w.step, w.stepname })
                .ToList();

            // 创建 rno -> 去重后的 stepname 字典
            var approvalFlowDict = approvalflowData
                .GroupBy(w => w.rno)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(",", g.Select(x => x.stepname).Distinct()) // 去重并用逗号拼接
                );

            // company -> area（僅 TW 需要顯示多筆逗號分隔）
            var companyList = pagedQuery.Select(q => q.company).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().ToList();
            var companyAreaDict = (await _BDCompanyCategoryRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(c => companyList.Contains(c.CompanyCategory))
                .Select(c => new { c.CompanyCategory, c.Area })
                .ToDictionary(x => x.CompanyCategory, x => x.Area);

            static string FormatInvoiceField(IEnumerable<string> parts, bool isTwArea)
            {
                var filtered = parts
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim())
                    .ToList();

                if (filtered.Count == 0) return string.Empty;
                if (isTwArea) return string.Join(", ", filtered);
                return filtered.Count > 1 ? $"{filtered[0]}..." : filtered[0];
            }

            // 获取 Invoice 数据：代碼／號碼／統編，TW 逐筆列出；其餘地區顯示第一筆並加上 ...
            var invoiceRows = await (await _invoiceRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(w => rnoList.Contains(w.rno))
                .Select(w => new { w.rno, w.seq, w.item, w.Id, w.invcode, w.invno, w.taxamount, w.oamount, w.sellerTaxId })
                .ToListAsync();
            var invoiceData = invoiceRows
                .GroupBy(w => new { w.rno, w.seq })
                .ToDictionary(
                    g => new { g.Key.rno, g.Key.seq },
                    g =>
                    {
                        var ordered = g.OrderBy(x => x.item).ThenBy(x => x.Id).ToList();
                        return new
                        {
                            rno = g.Key.rno,
                            seq = g.Key.seq,
                            invcodeParts = ordered.Select(x => x.invcode).ToList(),
                            invnoParts = ordered.Select(x => x.invno).ToList(),
                            taxamount = ordered.Sum(x => x.taxamount ?? 0m).ToString(),
                            oamount = ordered.Sum(x => x.oamount ?? 0m).ToString(),
                            sellerTaxIdParts = ordered.Select(x => x.sellerTaxId).ToList()
                        };
                    });

            string languageField = System.Globalization.CultureInfo.CurrentCulture.Name switch
            {
                "zh-TW" => "FormName",   // 繁體中文
                "zh-CN" => "FormNameCN", // 簡體中文
                "en-US" => "FormNameEN", // 英文
                "vi" => "FormNameVN", // 越南語
                "es_ES" => "FormNameES", // 西班牙語
                "cs" => "FormNameCS", // 捷克語
                _ => "FormNameEN",
            };

            var temporary = ERSConsts.FormStatus.Temporary.ToValue();
            var canceled = ERSConsts.FormStatus.Canceled.ToValue();
            var rejected = ERSConsts.FormStatus.Rejected.ToValue();
            result.data = pagedQuery.Select(x =>
            {
                var invoicedetail = invoiceData.GetValueOrDefault(new { rno = x.rno, seq = x.seq });
                // 避免無資料錯誤
                var stepname = string.IsNullOrWhiteSpace(x.rno) ? null : approvalFlowDict.GetValueOrDefault(x.rno);
                string expdeptid = ProcessDeptId(x.deptid);
                var companyArea = string.IsNullOrWhiteSpace(x.company) ? null : companyAreaDict.GetValueOrDefault(x.company);
                bool isTwArea = string.Equals(companyArea, "TW", StringComparison.OrdinalIgnoreCase);
                string sellerTaxId = "";
                // 如果都空放空
                if (invoicedetail == null & string.IsNullOrWhiteSpace(x.unifycode)) {
                    sellerTaxId = "";
                } else
                {
                    // 廠商的統編如果和發票一樣當作收據所以不顯示
                    if (x.formcode == ERSConsts.FormCode.CASH_5.ToString())
                    {
                        sellerTaxId = x.unifycode == x.invoice ? "" : x.unifycode;
                    }
                    else { 
                        // 取發票統編
                        sellerTaxId = FormatInvoiceField(invoicedetail.sellerTaxIdParts, isTwArea);
                    }
                }
                // 根据 languageField 动态获取对应语言的 formname
                string switchformname = languageField switch
                {
                    "FormName" => x.FormName,
                    "FormNameCN" => x.GetType().GetProperty("FormNameCN") != null ? (string)x.GetType().GetProperty("FormNameCN").GetValue(x) : x.FormName,
                    "FormNameEN" => x.FormNameEN,
                    "FormNameVN" => x.FormNameVN,
                    "FormNameES" => x.FormNameES,
                    "FormNameCS" => x.GetType().GetProperty("FormNameCS") != null ? (string)x.GetType().GetProperty("FormNameCS").GetValue(x) : x.FormNameEN,
                    _ => x.FormNameEN,
                };
                return new ReportDto
                {
                    rno = x.rno,
                    formcode = x.formcode,
                    formname = switchformname,
                    cname = x.cname,
                    deptid = x.applyDept,
                    company = x.company,
                    status = x.status,
                    cdate = x.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8),
                    strCdate = x.cdate?.AddHours(Convert.ToInt32(timeZone) - 8).ToString("yyyy/MM/dd"),
                    cemplid = x.cuser,
                    stepname = (x.status == ERSConsts.FormStatus.PendingApproval.ToValue() || x.status == ERSConsts.FormStatus.Returned.ToValue()) ? stepname : x.status,
                    payment = x.payment,
                    expdeptid = expdeptid,
                    expname = x.expname,
                    scenarioTypeName = x.senarioname,
                    currency = x.basecurr,
                    actamt = x.formcode != ERSConsts.FormCode.CASH_UBER.ToString() ? x.baseamt : x.amount,
                    rdate = x.rdate,
                    expensetype = x.expensetype ?? "",
                    projectcode = x.projectcode ?? "",
                    invcode = invoicedetail == null ? "" : FormatInvoiceField(invoicedetail.invcodeParts, isTwArea),
                    invno = invoicedetail == null
                        ? x.invoice
                        : (string.IsNullOrWhiteSpace(FormatInvoiceField(invoicedetail.invnoParts, isTwArea))
                            ? x.invoice
                            : FormatInvoiceField(invoicedetail.invnoParts, isTwArea)),
                    //税额
                    taxamountDisplay = (x.taxexpense == 0 ? string.Empty : x.taxexpense.ToString()),
                    //不含税金额
                    untaxamountDisplay = (x.formcode == ERSConsts.FormCode.CASH_5.ToString() ? x.pretaxamount : x.exclusiveTaxAmt).ToString(),

                    apid = (x.status == temporary || x.status == canceled)
                        ? x.ApplicationMenuKey
                        : (x.status == rejected
                        ? x.SignMenuKey
                        : x.SignMenuKey),
                    payeeId = (x.formcode == ERSConsts.FormCode.CASH_X.ToString() || x.formcode == ERSConsts.FormCode.CASH_UBER.ToString()) ? string.Empty : x.payeeid,
                    payeename = (x.formcode == ERSConsts.FormCode.CASH_X.ToString() || x.formcode == ERSConsts.FormCode.CASH_UBER.ToString()) ? string.Empty : x.payeename,
                    summary = x.summary,
                    sellerTaxId = sellerTaxId
                };
            }).ToList();

            return result;
        }

        // 下载已申请表单
        public async Task<XSSFWorkbook> DownloadReport(Request<ReportQueryDto> request, string timeZone, string userId)
        {
            var cashHeadCount = (await _cashheadRepository.WithDetailsAsync()).AsNoTracking().Count();
            request.pageIndex = 1;
            request.pageSize = cashHeadCount;
            Result<QueryPageReportResultDto> result = await queryPageReport(request, timeZone, userId);
            var invoices = (await _cashfileRepository.WithDetailsAsync()).Where(w => w.status != "F").ToList();
            var attachments = (await _cashfileRepository.WithDetailsAsync()).Where(w => w.status == "F").ToList();
            var abnormalQuery = (await _invoiceRepository.WithDetailsAsync()).Where(s => result.data.records.Select(w => w.rno).Contains(s.rno)).AsNoTracking().ToList();
            foreach (var item in result.data.records)
            {
                item.invoices = invoices.Where(w => w.rno == item.rno).Select(s => s.filename).ToList();
                item.attachments = attachments.Where(w => w.rno == item.rno).Select(s => s.filename).ToList();
                item.isAbnormal = abnormalQuery.Any(w => w.abnormal == "Y" && w.rno == item.rno) ? "Y" : "N";
                item.abnormalReson = abnormalQuery.Where(s => s.rno == item.rno).Select(w => w.abnormalmsg).ToList();
            }
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet");
            if (result != null && result.data.records.Count() > 0)
            {
                for (int i = 0; i < result.data.records.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 1);
                    dataRow.CreateCell(0).SetCellValue(result.data.records[i].company);
                    dataRow.CreateCell(1).SetCellValue(result.data.records[i].rno);
                    dataRow.CreateCell(2).SetCellValue(result.data.records[i].formname);
                    dataRow.CreateCell(3).SetCellValue(result.data.records[i].deptid);
                    dataRow.CreateCell(4).SetCellValue(result.data.records[i].cemplid);
                    dataRow.CreateCell(5).SetCellValue(result.data.records[i].cname);
                    dataRow.CreateCell(6).SetCellValue(result.data.records[i].strCdate);
                    dataRow.CreateCell(7).SetCellValue(result.data.records[i].scenarioTypeName);
                    dataRow.CreateCell(8).SetCellValue(result.data.records[i].expdeptid);
                    dataRow.CreateCell(9).SetCellValue(result.data.records[i].currency);
                    dataRow.CreateCell(10).SetCellValue(Convert.ToDouble(result.data.records[i].actamt ?? 0m));
                    dataRow.CreateCell(11).SetCellValue(result.data.records[i].stepname ?? result.data.records[i].status);
                    dataRow.CreateCell(12).SetCellValue(result.data.records[i].payment?.ToString("yyyy-MM-dd") ?? "N/A");
                    string tInvoices = string.Join(";", result.data.records[i].invoices);
                    dataRow.CreateCell(13).SetCellValue(tInvoices);
                    string tAttachments = string.Join(";", result.data.records[i].attachments);
                    dataRow.CreateCell(14).SetCellValue(tAttachments);
                    dataRow.CreateCell(15).SetCellValue(result.data.records[i].isAbnormal);
                    string abnormalResons = string.Join(";", result.data.records[i].abnormalReson.Where(x => x != null));
                    dataRow.CreateCell(16).SetCellValue(result.data.records[i].isAbnormal == "Y" ? abnormalResons : string.Empty);
                }
            }
            else
            {
                IRow dataRow = sheet.CreateRow(0);
            }
            return workbook;
        }
        //下载已申请明细表单
        public async Task<XSSFWorkbook> DownloadAppliedDetailReport(Request<ReportQueryDto> request, string timeZone, string userId)
        {
            var cashHeadCount = (await _cashheadRepository.WithDetailsAsync()).AsNoTracking().Count();

            request.pageOpen = true;
            Result<List<ReportDto>> result = await queryPageReportDetail(request, timeZone, userId);

            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet");
            if (result != null && result.data.Count() > 0)
            {
                for (int i = 0; i < result.data.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 1);
                    dataRow.CreateCell(0).SetCellValue(result.data[i].company);
                    dataRow.CreateCell(1).SetCellValue(result.data[i].rno);
                    dataRow.CreateCell(2).SetCellValue(result.data[i].formname);
                    dataRow.CreateCell(3).SetCellValue(result.data[i].deptid);
                    dataRow.CreateCell(4).SetCellValue(result.data[i].cemplid);
                    dataRow.CreateCell(5).SetCellValue(result.data[i].cname);
                    dataRow.CreateCell(6).SetCellValue(result.data[i].summary);
                    dataRow.CreateCell(7).SetCellValue(result.data[i].scenarioTypeName);
                    dataRow.CreateCell(8).SetCellValue(Convert.ToDateTime(result.data[i].rdate).ToString("yyyy/MM/dd"));
                    dataRow.CreateCell(9).SetCellValue(result.data[i].invno);
                    dataRow.CreateCell(10).SetCellValue(result.data[i].expdeptid);
                    dataRow.CreateCell(11).SetCellValue(result.data[i].currency);
                    dataRow.CreateCell(12).SetCellValue(Convert.ToDouble(result.data[i].actamt ?? 0m));
                    {
                        var v = result.data[i].untaxamountDisplay?.ToString();
                        if (double.TryParse(v, out var d))
                            dataRow.CreateCell(13).SetCellValue(d);
                        else
                            dataRow.CreateCell(13).SetCellValue(v ?? string.Empty);
                    }
                    {
                        var v = result.data[i].taxamountDisplay?.ToString();
                        if (double.TryParse(v, out var d))
                            dataRow.CreateCell(14).SetCellValue(d);
                        else
                            dataRow.CreateCell(14).SetCellValue(v ?? string.Empty);
                    }
                    dataRow.CreateCell(15).SetCellValue(result.data[i].sellerTaxId);
                    dataRow.CreateCell(16).SetCellValue(result.data[i].invcode);
                    dataRow.CreateCell(17).SetCellValue(result.data[i].strCdate);
                    dataRow.CreateCell(18).SetCellValue(result.data[i].formname);
                    dataRow.CreateCell(19).SetCellValue(result.data[i].projectcode);
                    dataRow.CreateCell(20).SetCellValue(result.data[i].payeeId);
                    dataRow.CreateCell(21).SetCellValue(result.data[i].payeename);
                    dataRow.CreateCell(22).SetCellValue(result.data[i].stepname ?? result.data[i].status);
                    dataRow.CreateCell(23).SetCellValue(result.data[i].apid);
                    dataRow.CreateCell(24).SetCellValue(result.data[i].payment?.ToString("yyyy-MM-dd") ?? "N/A");
                }
            }
            else
            {
                IRow dataRow = sheet.CreateRow(0);
            }
            return workbook;
        }

        //已簽核表單查詢
        public async Task<Result<List<ReportDto>>> QuerySignedReport(Request<QuerySignedReportDto> request, string timeZone, string userId)
        {
            Result<List<ReportDto>> result = new Result<List<ReportDto>>()
            {
                data = new List<ReportDto>()
            };

            request.data.status = await NormalizeStatusesByRoleAsync(request.data.status, userId);

            if (request.pageIndex < 1 || request.pageSize < 0)
            {
                request.pageIndex = 1;
                request.pageSize = 10;
            }
            var normalizedRno = request.data.rno?.Trim().ToUpper();

            List<string> approvedList = new List<string> { ERSConsts.FormStatus.FutureApproval.ToValue(), ERSConsts.FormStatus.PendingApproval.ToValue() };
            // 获取审批流程数据
            var approvalFlowdata = (await _ApprovalFlowRepository.WithDetailsAsync())
            .Where(w => !approvedList.Contains(w.status)).Select(w => new
            {
                rno = w.rno,
                aemplid = w.approveremplid,
                adate = w.cdate,
                status = w.status,
                step = w.step,
                stepname = w.stepname,
                approvedate = w.approvedate,
                cdate = w.cdate
            })
                .AsNoTracking()
                .ToList()
                .WhereIf(request.data.sdate.HasValue, w => w.approvedate != null && Convert.ToDateTime(w.approvedate).AddHours(Convert.ToInt32(timeZone) - 8).Date >= request.data.sdate.Value.Date)
                .WhereIf(request.data.edate.HasValue, w => w.approvedate != null && Convert.ToDateTime(w.approvedate).AddHours(Convert.ToInt32(timeZone) - 8).Date <= request.data.edate.Value.Date)
                .WhereIf(!string.IsNullOrEmpty(request.data.aemplid), w => w.aemplid == request.data.aemplid)
                .GroupBy(w => w.rno) // 按 rno 分组
                .Select(g => g.OrderByDescending(x => x.cdate).FirstOrDefault())
                .ToList();

            if (approvalFlowdata.Count == 0)
            {
                return result;
            }

            // 获取 CashHead 数据
            var cashHeadDataQuery = from cashHead in (await _cashheadRepository.WithDetailsAsync())
                                    join cashAmount in (await _cashamountRepository.WithDetailsAsync())
                                     on cashHead.rno equals cashAmount.rno into cashAmountGroup
                                    from cashAmount in cashAmountGroup.DefaultIfEmpty()
                                    where approvalFlowdata.Select(g => g.rno).Contains(cashHead.rno)
                                   && (string.IsNullOrEmpty(request.data.cuser) || cashHead.cuser == request.data.cuser)
                                   && (request.data.status == null || request.data.status.Count == 0 || request.data.status.Contains(cashHead.status))
                                   && (request.data.company == null || request.data.company.Count == 0 || request.data.company.Contains(cashHead.company))
                                   && (request.data.formcode == null || request.data.formcode.Count == 0 || request.data.formcode.Contains(cashHead.formcode))
                                   && (string.IsNullOrEmpty(normalizedRno) || cashHead.rno.Contains(normalizedRno))
                                   && (cashHead.istemplate != "Y")
                                    select new
                                    {
                                        cashHead.formcode,
                                        cashHead.rno,
                                        cashHead.cuser,
                                        cashHead.cname,
                                        cashHead.company,
                                        cashHead.cdate,
                                        cashHead.status,
                                        cashHead.deptid,
                                        cashHead.payment,
                                        currency = cashHead.formcode == ERSConsts.FormCode.CASH_5.ToString()
                                                ? (cashAmount != null ? cashAmount.forex : cashHead.currency)
                                                : (cashAmount != null ? cashAmount.currency : cashHead.currency),
                                        actamt = cashHead.formcode == ERSConsts.FormCode.CASH_5.ToString()
                                                ? (cashAmount != null ? cashAmount.forexamount : cashHead.requestamount)
                                                : (cashHead.formcode == ERSConsts.FormCode.CASH_3.ToString()
                                                    ? (cashAmount != null ? cashAmount.amount : cashHead.requestamount)
                                                    : (cashAmount != null ? cashAmount.actamt : cashHead.requestamount)),
                                        //cashHead.paymentdate,
                                        cashHead.payeeId,
                                        cashHead.payeename

                                    };

            result.total = await cashHeadDataQuery.CountAsync();
            var cashHeadData = await cashHeadDataQuery
                .OrderByDescending(x => x.cdate)
                .Skip((request.pageIndex - 1) * request.pageSize)
                .Take(request.pageSize)
                .ToListAsync();
            // 获取 CashDetail 数据
            var cashDetails = (await _cashdetailRepository.WithDetailsAsync())
                .Where(w => cashHeadData.Select(x => x.rno).Contains(w.rno))
                .Select(w => new
                {
                    rno = w.rno,
                    deptid = w.deptid,
                    scenarioTypeName = w.senarioname,

                })
                .Distinct()
                .AsNoTracking()
                .ToList();

            // 获取 BDForm 数据
            var bdFormQuery = (await _bdformRepository.WithDetailsAsync())
                .Where(w => cashHeadData.Select(x => x.formcode).Contains(w.FormCode))
                .Select(w => new
                {
                    w.FormCode,
                    w.FormName,
                    w.FormNameVN,
                    w.FormNameES,
                    w.FormNameEN,
                    w.ApplicationMenuKey,
                    w.SignMenuKey
                })
                .Distinct()
                .AsNoTracking()
                .ToList();

            // 处理费用归属部门和费用类型
            var expDetidQuery = cashDetails.Select(w => new
            {
                expdeptid = (w.deptid != null && w.deptid.StartsWith("[") && w.deptid.EndsWith("]"))
                    ? string.Join(",", (JsonConvert.DeserializeObject<List<departCost>>(w.deptid)).Select(x => x.deptId).Distinct())
                    : w.deptid,
                rno = w.rno
            })
            .GroupBy(s => s.rno)
            .Select(g => new
            {
                rno = g.Key,
                expdeptid = string.Join(",", g.Select(i => i.expdeptid).Distinct())
            })
            .ToList();

            var expNameQuery = cashDetails.Select(w => new
            {
                scenarioTypeName = w.scenarioTypeName,
                rno = w.rno
            })
            .GroupBy(s => s.rno)
            .Select(g => new
            {
                rno = g.Key,
                scenarioTypeName = string.Join(",", g.Select(i => i.scenarioTypeName).Distinct())
            })
            .ToList();

            var FQuery = (from b in expDetidQuery
                          join c in expNameQuery
                          on b.rno equals c.rno
                          select new
                          {
                              rno = b.rno,
                              expdeptid = b.expdeptid,
                              scenarioTypeName = c.scenarioTypeName
                          }).ToList();
            var temporary = ERSConsts.FormStatus.Temporary.ToValue();
            var canceled = ERSConsts.FormStatus.Canceled.ToValue();
            var rejected = ERSConsts.FormStatus.Rejected.ToValue();
            // 合并数据
            var resultQuery = (from cashHead in cashHeadData
                               join approvalFlow in approvalFlowdata
                               on cashHead.rno equals approvalFlow.rno into approvalGroup
                               from approval in approvalGroup.DefaultIfEmpty()
                               join F in FQuery
                               on cashHead.rno equals F.rno into FGroup
                               from FData in FGroup.DefaultIfEmpty()
                               join bdForm in bdFormQuery
                               on cashHead.formcode equals bdForm.FormCode into bdFormGroup
                               from bdFormData in bdFormGroup.DefaultIfEmpty()

                               select new ReportDto
                               {
                                   rno = cashHead.rno,
                                   formcode = cashHead.formcode,
                                   formname = bdFormData?.FormName,
                                   deptid = cashHead.deptid,
                                   cemplid = cashHead.cuser,
                                   cname = cashHead.cname,
                                   company = cashHead.company,
                                   cdate = cashHead.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8),
                                   strCdate = cashHead.cdate?.AddHours(Convert.ToInt32(timeZone) - 8).ToString("yyyy/MM/dd"),
                                   status = cashHead.status,
                                   payeeId = cashHead.payeeId,
                                   payeename = cashHead.payeename,
                                   expdeptid = FData?.expdeptid,
                                   scenarioTypeName = FData?.scenarioTypeName,
                                   step = approval?.step,
                                   stepname = approval?.stepname,
                                   payment = cashHead.payment,
                                   currency = cashHead.currency,
                                   actamt = cashHead.actamt,
                                   apid = (cashHead.status == temporary || cashHead.status == canceled)
                                       ? bdFormData?.ApplicationMenuKey
                                       : (cashHead.status == rejected
                                       ? bdFormData?.SignMenuKey
                                       : bdFormData?.SignMenuKey)
                               }).ToList();

            // 若单据当前状态是待签核，stepname 需显示该单据当前待签核流程的 stepname。
            var pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
            var pendingRnos = resultQuery
                .Where(x => x.status == pendingStatus)
                .Select(x => x.rno)
                .Distinct()
                .ToList();

            var pendingStepnameByRno = new Dictionary<string, string>();
            if (pendingRnos.Any())
            {
                var pendingFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                    .Where(x => pendingRnos.Contains(x.rno) && x.status == pendingStatus)
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.rno,
                        x.stepname,
                        x.order,
                        x.step,
                        x.cdate
                    })
                    .ToList();

                pendingStepnameByRno = pendingFlows
                    .OrderBy(x => x.order)
                    .ThenBy(x => x.step)
                    .ThenBy(x => x.cdate)
                    .GroupBy(x => x.rno)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(v => v.stepname).FirstOrDefault()
                    );
            }

            foreach (var item in resultQuery)
            {
                if (item.status == pendingStatus &&
                    pendingStepnameByRno.TryGetValue(item.rno, out var pendingStepname) &&
                    !string.IsNullOrWhiteSpace(pendingStepname))
                {
                    item.stepname = pendingStepname;
                }

                List<string> depts = item.expdeptid.Split(',').ToList();
                List<string> scenarioTypeNames = (item.scenarioTypeName ?? string.Empty).Split(',').ToList();
                depts = depts.Distinct().ToList();
                scenarioTypeNames = scenarioTypeNames.Distinct().ToList();
                if (depts.Count > 3)
                {
                    depts = depts.Take(3).ToList();
                    item.expdeptid = String.Join(",", depts) + "...";
                }
                if (scenarioTypeNames.Count > 3)
                {
                    scenarioTypeNames = scenarioTypeNames.Take(3).ToList();
                    item.scenarioTypeName = String.Join(",", scenarioTypeNames) + "...";
                }
                BDForm bdfrom = await _BDFormRepository.GetEnNameByFormcode(item.formcode);
                if (bdfrom != null)
                {
                    item.formname = System.Globalization.CultureInfo.CurrentCulture.Name switch
                    {
                        "zh-TW" => bdfrom.FormName,
                        "zh-CN" => bdfrom.FormNameCN,
                        "en-US" => bdfrom.FormNameEN,
                        "vi" => bdfrom.FormNameVN,
                        "es_ES" => bdfrom.FormNameES,
                        "cs" => bdfrom.FormNameCS,
                        _ => bdfrom.FormNameEN
                    };
                }
                var carryDetail = (await (_CashCarrydetailRepository.WithDetailsAsync())).Where(x => x.rno == item.rno).FirstOrDefault();
                if (carryDetail != null)
                {
                    item.documentNo = carryDetail.docno;
                }
                var carryHead = (await (_CashCarryheadRepository.WithDetailsAsync())).Where(x => x.Rno == item.rno).FirstOrDefault();
                if (carryHead != null)
                {
                    item.postStatus = carryHead.PostStatus;
                }

            }
            result.data = resultQuery;
            return result;
        }
        //已签核表单明细查询
        public async Task<Result<List<ReportDto>>> QuerySignedReportDetail(Request<QuerySignedReportDto> request, string timeZone, string userId, bool isDownload = false)
        {
            Result<List<ReportDto>> result = new Result<List<ReportDto>>()
            {
                data = new List<ReportDto>()
            };

            request.data.status = await NormalizeStatusesByRoleAsync(request.data.status, userId);

            // 校验分页参数
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            var normalizedRno = request.data.rno?.Trim().ToUpper();

            List<string> approvedList = new List<string> { ERSConsts.FormStatus.FutureApproval.ToValue(), ERSConsts.FormStatus.PendingApproval.ToValue() };
            var approvalFlowdata = (await _ApprovalFlowRepository.GetQueryableAsync())
            .Where(w => !approvedList.Contains(w.status)).Select(w => new
            {
                rno = w.rno,
                aemplid = w.approveremplid,
                adate = w.cdate,
                status = w.status,
                step = w.step,
                stepname = w.stepname,
                approvedate = w.approvedate,
                cdate = w.cdate

            })
                .AsNoTracking()
                .WhereIf(request.data.sdate.HasValue,
                    w => w.approvedate != null && w.approvedate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date >= request.data.sdate.Value.Date)
                .WhereIf(request.data.edate.HasValue,
                    w => w.approvedate != null && w.approvedate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date <= request.data.edate.Value.Date)
                 .WhereIf(!string.IsNullOrEmpty(request.data.aemplid), w => w.aemplid == request.data.aemplid)
                 .WhereIf(!string.IsNullOrEmpty(normalizedRno), w => w.rno.Contains(normalizedRno))
                 .GroupBy(w => w.rno) // 按 rno 分组
                 .Select(g => g.OrderByDescending(x => x.cdate).FirstOrDefault())
                 .ToList();

            if (approvalFlowdata.Count == 0)
            {
                return result;
            }

            var approvalFlowRnoList = approvalFlowdata.Select(x => x.rno).ToHashSet();

            // 使用表连接查询数据
            var query = from detail in (await _cashdetailRepository.WithDetailsAsync())
                        join head in (await _cashheadRepository.WithDetailsAsync())
                            on detail.rno equals head.rno into headGroup
                        from head in headGroup.DefaultIfEmpty()
                        join form in (await _bdformRepository.WithDetailsAsync())
                            on detail.formcode equals form.FormCode into formGroup
                        from form in formGroup.DefaultIfEmpty()
                        where ((string.IsNullOrEmpty(normalizedRno) || detail.rno.Contains(normalizedRno))
                            && (string.IsNullOrEmpty(request.data.cuser) || (!string.IsNullOrEmpty(detail.cuser) && detail.cuser.ToUpper() == request.data.cuser.ToUpper()))
                            && (request.data.formcode == null || request.data.formcode.Count == 0 || request.data.formcode.Contains(detail.formcode))
                            && (request.data.company == null || request.data.company.Count == 0 || request.data.company.Contains(detail.company))
                            && (request.data.status == null || request.data.status.Count == 0 || request.data.status.Contains(head.status))
                            && approvalFlowRnoList.Contains(detail.rno)
                            && (head.istemplate != "Y")
                            )

                        select new
                        {
                            detail.rno,
                            detail.formcode,
                            detail.cuser,
                            cdate = detail != null ? detail.cdate : null,
                            detail.company,
                            detail.currency,
                            detail.amount1,
                            detail.rdate,
                            detail.deptid,
                            detail.expname,
                            detail.senarioname,
                            detail.summary,
                            detail.seq,
                            detail.invoice,
                            detail.pretaxamount,
                            detail.exclusiveTaxAmt,//不含税金额
                            detail.taxbasebaseamount,//本位币税额
                            detail.taxexpense,
                            head.status,
                            head.payment,
                            head.paymentdate,
                            head.projectcode,
                            detail.payeeid,
                            head.cname,
                            head.vendor,
                            applyDept = head.deptid,
                            detail.payeename,
                            head.expensetype,
                            ApplicationMenuKey = form != null ? form.ApplicationMenuKey : null,
                            SignMenuKey = form != null ? form.SignMenuKey : null,
                            form.FormName,
                            form.FormNameES,
                            form.FormNameVN,
                            form.FormNameEN,
                            detail.amount,//uber金额栏位
                            detail.unifycode,

                        };

            result.total = await query.CountAsync();

            if (result.total == 0)
            {
                return result;
            }

            // 分页查询：指定单号时按 seq 升序；其余场景维持原有日期倒序
            var orderedQuery = !string.IsNullOrWhiteSpace(normalizedRno)
                ? query.OrderBy(x => x.rno).ThenBy(x => x.seq)
                : query.OrderByDescending(x => x.cdate);
            var pagedQuery = await orderedQuery
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var rnoList = pagedQuery.Select(q => q.rno).Distinct().ToList();
            var approvalflowData = (await _approvalflowRepository.WithDetailsAsync())
                .AsQueryable()
                .Where(w => rnoList.Contains(w.rno))
                .Select(w => new { w.rno, w.step, w.stepname, w.comment, w.status })
                .ToList();

            var pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
            var pendingStepnameByRno = approvalflowData
                .Where(w => w.status == pendingStatus)
                .OrderBy(w => w.step)
                .GroupBy(w => w.rno)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.stepname).FirstOrDefault()
                );

            // 创建 rno -> step 和 stepname 的字典
            var approvalFlowDict = approvalflowData
                .GroupBy(w => w.rno)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToList()
                );

            var seqList = pagedQuery.Select(q => q.seq).Distinct().ToList();

            // company -> area（僅 TW 需要顯示多筆逗號分隔）
            var companyList = pagedQuery.Select(q => q.company).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().ToList();
            var companyAreaDict = (await _BDCompanyCategoryRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(c => companyList.Contains(c.CompanyCategory))
                .Select(c => new { c.CompanyCategory, c.Area })
                .ToDictionary(x => x.CompanyCategory, x => x.Area);

            static string FormatInvoiceField(IEnumerable<string> parts, bool isTwArea)
            {
                var filtered = parts
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim())
                    .ToList();

                if (filtered.Count == 0) return string.Empty;
                if (isTwArea) return string.Join(", ", filtered);
                return filtered.Count > 1 ? $"{filtered[0]}..." : filtered[0];
            }

            // 获取 Invoice 数据
            var invoiceData = (await _invoiceRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno))
                .AsNoTracking()
                .ToList()
                .GroupBy(w => new { w.rno, w.seq })
                .Select(g =>
                {
                    var ordered = g.OrderBy(x => x.item).ThenBy(x => x.Id).ToList();
                    var first = ordered.First();
                    return new
                    {
                        rno = g.Key.rno,
                        seq = g.Key.seq,
                        invcode = ordered.Count > 1 ? $"{first.invcode},..." : first.invcode,
                        invno = ordered.Count > 1 ? $"{first.invno},..." : first.invno,
                        taxamount = ordered.Count > 1 ? $"{first.taxamount},..." : first.taxamount.ToString(),
                        oamount = ordered.Count > 1 ? $"{first.oamount},..." : first.oamount.ToString(),
                        sellerTaxIdParts = ordered.Select(x => x.sellerTaxId).ToList()
                    };
                })
                .ToDictionary(w => new { w.rno, w.seq });

            string languageField = System.Globalization.CultureInfo.CurrentCulture.Name switch
            {
                "zh-TW" => "FormName",   // 繁體中文
                "zh-CN" => "FormNameCN", // 簡體中文
                "en-US" => "FormNameEN", // 英文
                "vi" => "FormNameVN", // 越南語
                "es_ES" => "FormNameES", // 西班牙語
                "cs" => "FormNameCS", // 捷克語
                _ => "FormNameEN",
            };

            var temporary = ERSConsts.FormStatus.Temporary.ToValue();
            var canceled = ERSConsts.FormStatus.Canceled.ToValue();
            var rejected = ERSConsts.FormStatus.Rejected.ToValue();
            result.data = pagedQuery.Select(x =>
            {
                var invoicedetail = invoiceData?.GetValueOrDefault(new { rno = x.rno, seq = x.seq });

                var approvalFlowList = string.IsNullOrWhiteSpace(x.rno) ? null : approvalFlowDict.GetValueOrDefault(x.rno);
                var approvalFlow = approvalFlowList.FirstOrDefault();
                var stepname = approvalFlow?.stepname;
                if (x.status == pendingStatus && !string.IsNullOrWhiteSpace(x.rno)
                    && pendingStepnameByRno.TryGetValue(x.rno, out var pendingStepname)
                    && !string.IsNullOrWhiteSpace(pendingStepname))
                {
                    stepname = pendingStepname;
                }

                // 會計以簽核
                var finance1comment = string.Join("\n", approvalFlowList
                    .Where(a => a.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() &&
                                a.status == ERSConsts.FormStatus.Approved.ToValue() &&
                                !string.IsNullOrEmpty(a.comment))
                    .Select(a => a.comment));

                var finance2comment = approvalFlowList.Where(a =>
                    a.stepname == ERSConsts.FinanceSignType.Finance2.ToValue() &&
                    a.status == ERSConsts.FormStatus.Approved.ToValue()).FirstOrDefault()?.comment;

                string expdeptid = ProcessDeptId(x.deptid);
                var companyArea = string.IsNullOrWhiteSpace(x.company) ? null : companyAreaDict.GetValueOrDefault(x.company);
                bool isTwArea = string.Equals(companyArea, "TW", StringComparison.OrdinalIgnoreCase);
                string sellerTaxId = "";
                // 如果都空放空
                if (invoicedetail == null & string.IsNullOrWhiteSpace(x.unifycode))
                {
                    sellerTaxId = "";
                }
                else
                {
                    // 廠商的統編如果和發票一樣當作收據所以不顯示
                    if (x.formcode == ERSConsts.FormCode.CASH_5.ToString())
                    {
                        sellerTaxId = x.unifycode == x.invoice ? "" : x.unifycode;
                    }
                    else
                    {
                        // 取發票統編
                        sellerTaxId = FormatInvoiceField(invoicedetail.sellerTaxIdParts, isTwArea);
                    }
                }
                // 根据 languageField 动态获取对应语言的 formname
                string switchformname = languageField switch
                {
                    "FormName" => x.FormName,
                    "FormNameCN" => x.GetType().GetProperty("FormNameCN") != null ? (string)x.GetType().GetProperty("FormNameCN").GetValue(x) : x.FormName,
                    "FormNameEN" => x.FormNameEN,
                    "FormNameVN" => x.FormNameVN,
                    "FormNameES" => x.FormNameES,
                    "FormNameCS" => x.GetType().GetProperty("FormNameCS") != null ? (string)x.GetType().GetProperty("FormNameCS").GetValue(x) : x.FormNameEN,
                    _ => x.FormNameEN,
                };
                return new ReportDto
                {
                    item = x.seq,
                    rno = x.rno,
                    formcode = x.formcode,
                    formname = switchformname,
                    cname = x.cname,
                    deptid = x.applyDept,
                    company = x.company,
                    status = x.status,
                    cdate = x.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8),
                    strCdate = x.cdate?.AddHours(Convert.ToInt32(timeZone) - 8).ToString("yyyy/MM/dd"),
                    cemplid = x.cuser,
                    step = approvalFlow?.step ?? 0, // 添加空值检查
                    stepname = stepname,
                    payment = x.payment ?? x.paymentdate,
                    expdeptid = expdeptid,
                    expname = x.expname,
                    scenarioTypeName = x.senarioname,
                    currency = x.currency,
                    actamt = x.formcode != ERSConsts.FormCode.CASH_UBER.ToString() ? x.amount1 : x.amount,
                    rdate = x.rdate,
                    expensetype = x.expensetype,
                    projectcode = x.projectcode,
                    invcode = invoicedetail?.invcode ?? "",
                    invno = x.formcode == ERSConsts.FormCode.CASH_5.ToString()
                        ? (x.invoice != null ? x.invoice : invoicedetail?.invno ?? "")
                        : (invoicedetail?.invno ?? ""),
                    taxamountDisplay = (x.taxexpense == 0 ? string.Empty : x.taxexpense.ToString()),
                    //不含税金额
                    untaxamountDisplay = (x.formcode == ERSConsts.FormCode.CASH_5.ToString() ? x.pretaxamount : x.exclusiveTaxAmt).ToString(),

                    apid = (x.status == temporary || x.status == canceled)
                        ? x.ApplicationMenuKey
                        : (x.status == rejected
                        ? x.SignMenuKey
                        : x.SignMenuKey),
                    payeeId = (x.formcode == ERSConsts.FormCode.CASH_X.ToString() || x.formcode == ERSConsts.FormCode.CASH_UBER.ToString()) ? string.Empty : x.payeeid,
                    payeename = (x.formcode == ERSConsts.FormCode.CASH_X.ToString() || x.formcode == ERSConsts.FormCode.CASH_UBER.ToString()) ? string.Empty : x.payeename,
                    summary = x.summary,
                    vendorCode = sellerTaxId,
                    Finance1_comment = finance1comment ?? "",
                    Finance2_comment = finance2comment ?? "",
                    sellerTaxId = sellerTaxId
                };
            }).ToList();
            //下载时没用到的栏位，不需要查询
            if (!isDownload)
            {
                var rnoLs = result.data.Select(x => x.rno).ToList().Distinct();
                var carryDetails = (await (_CashCarrydetailRepository.WithDetailsAsync())).Where(x => rnoLs.Contains(x.rno)).ToList();
                var carryHeads = (await (_CashCarryheadRepository.WithDetailsAsync())).Where(x => rnoLs.Contains(x.Rno)).ToList();
                foreach (var item in result.data)
                {
                    var carryDetail = carryDetails.Where(x => x.rno == item.rno && x.CarryItem == item.item).FirstOrDefault();
                    if (carryDetail != null)
                    {
                        item.documentNo = carryDetail.docno;
                    }
                    var carryHead = carryHeads.Where(x => x.Rno == item.rno).FirstOrDefault();
                    if (carryHead != null)
                    {
                        item.postStatus = carryHead.PostStatus;
                    }
                }
            }
            

            return result;
        }
        //下载已签核表单
        public async Task<XSSFWorkbook> DownloadSignedReport(Request<QuerySignedReportDto> request, string timeZone, string userId)
        {
            var cashHeadCount = (await _cashheadRepository.WithDetailsAsync()).AsNoTracking().Count();
            request.pageIndex = 1;
            request.pageSize = cashHeadCount;
            Result<List<ReportDto>> result = await QuerySignedReport(request, timeZone, userId);
            var invoices = (await _cashfileRepository.WithDetailsAsync()).Where(w => w.status != "F").ToList();
            var attachments = (await _cashfileRepository.WithDetailsAsync()).Where(w => w.status == "F").ToList();
            var abnormalQuery = (await _invoiceRepository.WithDetailsAsync()).Where(s => result.data.Select(w => w.rno).Contains(s.rno)).AsNoTracking().ToList();
            foreach (var item in result.data)
            {
                item.invoices = invoices.Where(w => w.rno == item.rno).Select(s => s.filename).ToList();
                item.attachments = attachments.Where(w => w.rno == item.rno).Select(s => s.filename).ToList();
                item.isAbnormal = abnormalQuery.Any(w => w.abnormal == "Y" && w.rno == item.rno) ? "Y" : "N";
                item.abnormalReson = abnormalQuery.Where(s => s.rno == item.rno).Select(w => w.abnormalmsg).ToList();
            }
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet");
            if (result != null && result.data.Count() > 0)
            {
                var pendingApproval = ERSConsts.FormStatus.PendingApproval.ToValue();
                var returned = ERSConsts.FormStatus.Returned.ToValue();

                for (int i = 0; i < result.data.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 1);
                    dataRow.CreateCell(0).SetCellValue(result.data[i].company);
                    dataRow.CreateCell(1).SetCellValue(result.data[i].rno);
                    dataRow.CreateCell(2).SetCellValue(result.data[i].formname);
                    dataRow.CreateCell(3).SetCellValue(result.data[i].deptid);
                    dataRow.CreateCell(4).SetCellValue(result.data[i].cemplid);
                    dataRow.CreateCell(5).SetCellValue(result.data[i].cname);
                    dataRow.CreateCell(6).SetCellValue((result.data[i].strCdate));
                    dataRow.CreateCell(7).SetCellValue(result.data[i].scenarioTypeName);
                    dataRow.CreateCell(8).SetCellValue(result.data[i].expdeptid);
                    dataRow.CreateCell(9).SetCellValue(result.data[i].currency);
                    dataRow.CreateCell(10).SetCellValue(Convert.ToDouble(result.data[i].actamt ?? 0m));

                    string statusLabel = L[result.data[i].status]?.Value ?? result.data[i].status;
                    string stepValue;
                    if (result.data[i].status == pendingApproval || result.data[i].status == returned)
                    {
                        stepValue = !string.IsNullOrEmpty(result.data[i].stepname)
                            ? $"{result.data[i].stepname}:{statusLabel}"
                            : statusLabel;
                    }
                    else
                    {
                        stepValue = statusLabel;
                    }
                    dataRow.CreateCell(11).SetCellValue(stepValue);

                    dataRow.CreateCell(12).SetCellValue(result.data[i].payment?.ToString("yyyy-MM-dd") ?? "N/A");
                    string tInvoices = string.Join(";", result.data[i].invoices);
                    dataRow.CreateCell(13).SetCellValue(tInvoices);
                    string tAttachments = string.Join(";", result.data[i].attachments);
                    dataRow.CreateCell(14).SetCellValue(tAttachments);
                    dataRow.CreateCell(15).SetCellValue(result.data[i].isAbnormal);
                    string abnormalResons = string.Join(";", result.data[i].abnormalReson.Where(x => x != null));
                    dataRow.CreateCell(16).SetCellValue(result.data[i].isAbnormal == "Y" ? abnormalResons : string.Empty);
                }
            }
            else
            {
                IRow dataRow = sheet.CreateRow(0);
            }
            return workbook;
        }
        //下载已签核明细表单
        public async Task<XSSFWorkbook> DownloadSignedDetailReport(Request<QuerySignedReportDto> request, string timeZone, string userId)
        {
            var cashHeadCount = (await _cashheadRepository.WithDetailsAsync()).AsNoTracking().Count();

            request.pageIndex = 1;
            request.pageSize = cashHeadCount;
            Result<List<ReportDto>> result = await QuerySignedReportDetail(request, timeZone, userId, true);

            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet");

            // 換行
            ICellStyle wrapTextStyle = workbook.CreateCellStyle();
            wrapTextStyle.WrapText = true;

            if (result != null && result.data.Count() > 0)
            {
                var pendingApproval = ERSConsts.FormStatus.PendingApproval.ToValue();
                var returned = ERSConsts.FormStatus.Returned.ToValue();

                for (int i = 0; i < result.data.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 1);
                    dataRow.Height = 400;
                    dataRow.CreateCell(0).SetCellValue(result.data[i].company);
                    dataRow.CreateCell(1).SetCellValue(result.data[i].rno);
                    dataRow.CreateCell(2).SetCellValue(result.data[i].formname);
                    dataRow.CreateCell(3).SetCellValue(result.data[i].deptid);
                    dataRow.CreateCell(4).SetCellValue(result.data[i].cemplid);
                    dataRow.CreateCell(5).SetCellValue(result.data[i].cname);
                    dataRow.CreateCell(6).SetCellValue(result.data[i].summary);
                    dataRow.CreateCell(7).SetCellValue(result.data[i].scenarioTypeName);
                    dataRow.CreateCell(8).SetCellValue(Convert.ToDateTime(result.data[i].rdate).ToString("yyyy/MM/dd"));
                    dataRow.CreateCell(9).SetCellValue(result.data[i].invno);
                    dataRow.CreateCell(10).SetCellValue(result.data[i].expdeptid);
                    dataRow.CreateCell(11).SetCellValue(result.data[i].currency);
                    dataRow.CreateCell(12).SetCellValue(Convert.ToDouble(result.data[i].actamt ?? 0m));
                    {
                        var v = result.data[i].untaxamountDisplay;
                        if (double.TryParse(v, out var d))
                            dataRow.CreateCell(13).SetCellValue(d);
                        else
                            dataRow.CreateCell(13).SetCellValue(v ?? string.Empty);
                    }
                    {
                        var v = result.data[i].taxamountDisplay;
                        if (double.TryParse(v, out var d))
                            dataRow.CreateCell(14).SetCellValue(d);
                        else
                            dataRow.CreateCell(14).SetCellValue(v ?? string.Empty);
                    }
                    dataRow.CreateCell(15).SetCellValue(result.data[i].vendorCode);
                    dataRow.CreateCell(16).SetCellValue((result.data[i].invcode));
                    dataRow.CreateCell(17).SetCellValue(result.data[i].strCdate);
                    dataRow.CreateCell(18).SetCellValue(result.data[i].formname);
                    dataRow.CreateCell(19).SetCellValue(result.data[i].projectcode);
                    dataRow.CreateCell(20).SetCellValue(result.data[i].payeeId);
                    dataRow.CreateCell(21).SetCellValue(result.data[i].payeename);

                    string statusLabel = L[result.data[i].status]?.Value ?? result.data[i].status;
                    string stepValue;
                    if (result.data[i].status == pendingApproval || result.data[i].status == returned)
                    {
                        stepValue = !string.IsNullOrEmpty(result.data[i].stepname)
                            ? $"{result.data[i].stepname}:{statusLabel}"
                            : statusLabel;
                    }
                    else
                    {
                        stepValue = statusLabel;
                    }
                    dataRow.CreateCell(22).SetCellValue(stepValue);

                    dataRow.CreateCell(23).SetCellValue(result.data[i].apid);
                    dataRow.CreateCell(24).SetCellValue(result.data[i].payment?.ToString("yyyy-MM-dd") ?? "N/A");
                    dataRow.CreateCell(25).CellStyle = wrapTextStyle;
                    dataRow.CreateCell(25).SetCellValue(result.data[i].Finance1_comment);
                    dataRow.CreateCell(26).CellStyle = wrapTextStyle;
                    dataRow.CreateCell(26).SetCellValue(result.data[i].Finance2_comment);
                }
            }
            else
            {
                IRow dataRow = sheet.CreateRow(0);
            }
            return workbook;
        }


        // 条件查询纸本单据（分页）
        public async Task<Result<List<ReportDto>>> QueryPaperReport(Request<ReportQueryDto> request)
        {
            Result<List<ReportDto>> result = new Result<List<ReportDto>>()
            {
                data = new List<ReportDto>()
            };
            var approvalpaperList = (await _ApprovalPaperRepository.WithDetailsAsync())
            .Select(w => new
            {
                rno = w.rno,
                status = w.status,
                formcode = w.formcode,
                company = w.company,
                cdate = w.cdate,
                cuser = w.cuser,
                emplid = w.emplid//纸本单签核人
            })
            .WhereIf(!string.IsNullOrEmpty(request.data.rno), q => q.rno == request.data.rno)
            .WhereIf(!request.data.status.IsNullOrEmpty(), q => request.data.status.Contains(q.status))
            .WhereIf(!request.data.category.IsNullOrEmpty() && request.data.category.Count > 1, q => request.data.category.Contains(request.data.rno.Substring(0, 1)))
            .WhereIf(!request.data.formcode.IsNullOrEmpty(), q => request.data.formcode.Contains(q.formcode))
            .WhereIf(!request.data.company.IsNullOrEmpty(), q => request.data.company.Contains(q.company))
            .WhereIf(request.data.startdate.HasValue, q => q.cdate.Value.Date >= Convert.ToDateTime(request.data.startdate).ToLocalTime().Date)
            .WhereIf(request.data.enddate.HasValue, q => q.cdate.Value.Date <= Convert.ToDateTime(request.data.enddate).ToLocalTime().Date)
            .WhereIf(!string.IsNullOrEmpty(request.data.cemplid), q => q.cuser.ToUpper() == request.data.cemplid.ToUpper())
            .AsNoTracking()
            .ToList();
            if (approvalpaperList.Count == 0)
            {
                return result;
            }
            result.total = approvalpaperList.Count;
            if (request.pageIndex <= 0 || request.pageSize <= 0)
            {
                request.pageIndex = 1;
                request.pageSize = 10;
            }
            approvalpaperList = approvalpaperList.Skip((request.pageIndex - 1) * request.pageSize).Take(request.pageSize).ToList();
            var cheadList = (await _cashheadRepository.WithDetailsAsync())
            .Where(g => approvalpaperList.Select(w => w.rno).Contains(g.rno))
            .Select(w => new
            {
                rno = w.rno,
                cname = w.cname,
                cdate = w.cdate,
                company = w.company
            })
            .AsNoTracking()
            .OrderByDescending(i => i.cdate)
            .ToList();
            //費用歸屬部門可能會出現問題，測試單號：C23021700002 qas
            var cashDetailQuery = (await _cashdetailRepository.WithDetailsAsync())
            .Where(w => approvalpaperList.Select(g => g.rno).Contains(w.rno))
            .Select(s => new
            {
                rno = s.rno,
                deptid = s.deptid,
                scenarioTypeName = s.senarioname
            }).Distinct().AsNoTracking().ToList();
            var expDepts = cashDetailQuery.Select(w => new
            {
                rno = w.rno,
                deptid = (w.deptid != null && w.deptid.StartsWith("[") && w.deptid.EndsWith("]")) ? string.Join(",", (JsonConvert.DeserializeObject<List<departCost>>(w.deptid)).Select(x => x.deptId).Distinct()) : w.deptid
            }).GroupBy(s => s.rno)
            .Select(g => new
            {
                rno = g.Key,
                expdeptid = string.Join(",", g.Select(i => i.deptid).Distinct())
            }).ToList();
            var expNameQuery = cashDetailQuery.Select(w => new
            {
                scenarioTypeName = w.scenarioTypeName,
                rno = w.rno
            })
            .GroupBy(s => s.rno)
            .Select(g => new
            {
                rno = g.Key,
                scenarioTypeName = string.Join(",", g.Select(i => i.scenarioTypeName).Distinct())
            }).ToList();
            var FQuery = (from b in expDepts
                          join c in expNameQuery
                          on b.rno equals c.rno
                          select new
                          {
                              rno = b.rno,
                              expdeptid = b.expdeptid,
                              scenarioTypeName = c.scenarioTypeName
                          }).ToList();
            var cashheadList = (await _cashheadRepository.WithDetailsAsync())
            .Where(w => approvalpaperList.Select(s => s.rno).Contains(w.rno))
            .Select(g => new
            {
                rno = g.rno,
                deptid = g.deptid,
                cdate = g.cdate
            })
            .AsNoTracking()
            .ToList();
            var cashamountList = (await _cashamountRepository.WithDetailsAsync())
            .Where(w => approvalpaperList.Select(g => g.rno).Contains(w.rno))
            .Select(s => new
            {
                rno = s.rno,
                currency = s.currency,
                actamt = s.actamt
            }).ToList();
            List<CashFile> filequery = new List<CashFile>();
            List<CashFileDto> filesData = new List<CashFileDto>();
            var bdformList = (await _bdformRepository.WithDetailsAsync()).Where(w => approvalpaperList.Select(s => s.formcode).Contains(w.FormCode)).ToList();
            List<ReportDto> resultQuery = (from efp in approvalpaperList
                                           select new ReportDto
                                           {
                                               rno = efp.rno,
                                               formcode = efp.formcode,
                                               cdate = efp.cdate,
                                               cemplid = efp.cuser,
                                               company = efp.company,
                                               status = efp.status,
                                               expdeptid = FQuery.FirstOrDefault(w => w.rno == efp.rno)?.expdeptid,
                                               scenarioTypeName = FQuery.FirstOrDefault(w => w.rno == efp.rno)?.scenarioTypeName,
                                               deptid = cashheadList.FirstOrDefault(w => w.rno == efp.rno)?.deptid,
                                               cname = cheadList.FirstOrDefault(w => w.rno == efp.rno)?.cname,
                                               currency = cashamountList.FirstOrDefault(w => w.rno == efp.rno)?.currency,
                                               actamt = cashamountList.FirstOrDefault(w => w.rno == efp.rno)?.actamt,
                                               formname = bdformList.FirstOrDefault(w => w.FormCode == efp.formcode)?.FormName,
                                               apid = bdformList.FirstOrDefault(w => w.FormCode == efp.formcode)?.SignMenuKey,
                                               stepname = L["PaperReport-Stepname"] + "/" + efp.emplid
                                           })
                                           .OrderByDescending(i => i.cdate)
                                           .ToList();
            foreach (var item in resultQuery)
            {
                List<InvoiceDto> invList = new List<InvoiceDto>();
                List<string> depts = (item.expdeptid ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries).Distinct().ToList();
                List<string> scenarioTypeNames = (item.scenarioTypeName ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries).Distinct().ToList();
                if (depts.Count > 3)
                {
                    depts = depts.Take(3).ToList();
                    item.expdeptid = String.Join(",", depts) + "...";
                }
                if (scenarioTypeNames.Count > 3)
                {
                    scenarioTypeNames = scenarioTypeNames.Take(3).ToList();
                    item.scenarioTypeName = String.Join(",", scenarioTypeNames) + "...";
                }
                BDForm bdfrom = await _BDFormRepository.GetEnNameByFormcode(item.formcode);
                if (bdfrom != null)
                {
                    item.formname = System.Globalization.CultureInfo.CurrentCulture.Name switch
                    {
                        "zh-TW" => bdfrom.FormName,
                        "zh-CN" => bdfrom.FormNameCN,
                        "en-US" => bdfrom.FormNameEN,
                        "vi" => bdfrom.FormNameVN,
                        "es-MX" => bdfrom.FormNameES,
                        "cs" => bdfrom.FormNameCS,
                        _ => bdfrom.FormNameEN
                    };
                }

                // 根据 rno 查询发票数据
                var invoicequery = (await _invoiceRepository.GetByNo(item.rno)).ToList();

                // 将查询结果映射为 InvoiceDto 列表
                invList = _objectMapper.Map<List<Invoice>, List<InvoiceDto>>(invoicequery);

                // 将映射结果赋值到当前 item 的 invlist 属性
                item.invlist = invList;
            }
            result.data = resultQuery;
            return result;
        }
        // 纸本单据查询数据下载
        public async Task<XSSFWorkbook> DownloadPaper(Request<ReportQueryDto> request)
        {
            var efpaperCount = (await _ApprovalPaperRepository.WithDetailsAsync()).AsNoTracking().Count();
            request.pageIndex = 1;
            request.pageSize = efpaperCount;
            Result<List<ReportDto>> result = await QueryPaperReport(request);
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet");
            if (result != null && result.data.Count() > 0)
            {
                for (int i = 0; i < result.data.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 1);
                    dataRow.CreateCell(0).SetCellValue(result.data[i].company);
                    dataRow.CreateCell(1).SetCellValue(result.data[i].rno);
                    dataRow.CreateCell(2).SetCellValue(result.data[i].formname);
                    dataRow.CreateCell(3).SetCellValue(result.data[i].deptid);
                    dataRow.CreateCell(4).SetCellValue(result.data[i].cemplid);
                    dataRow.CreateCell(5).SetCellValue(result.data[i].cname);
                    dataRow.CreateCell(6).SetCellValue(Convert.ToDateTime(result.data[i].cdate).ToString("yyyy/MM/dd"));
                    dataRow.CreateCell(7).SetCellValue(result.data[i].scenarioTypeName);
                    dataRow.CreateCell(8).SetCellValue(result.data[i].expdeptid);
                    dataRow.CreateCell(9).SetCellValue(result.data[i].currency);
                    dataRow.CreateCell(10).SetCellValue(Convert.ToDouble(result.data[i].actamt ?? 0m));
                    dataRow.CreateCell(11).SetCellValue(result.data[i].stepname ?? result.data[i].status);
                }
            }
            else
            {
                IRow dataRow = sheet.CreateRow(0);
            }
            return workbook;
        }
        // 预支冲账查询（分页）
        public async Task<Result<List<AdvOffsetDto>>> QueryAdvOffsetReport(Request<AdvOffsetQueryDto> request)
        {
            // 預支金單號、公司別、申請人姓名、申請人工號、收款人姓名、收款人工號
            var headQuery = (from ch in (await _cashheadRepository.WithDetailsAsync())
                             where ch.formcode == ERSConsts.FormCode.CASH_3.ToString()
                             select new
                             {
                                 rno = ch.rno,
                                 company = ch.company,
                                 cname = ch.cname,
                                 cuser = ch.cuser,
                                 payname = ch.payeename,
                                 payeeid = ch.payeeId,
                                 cdate = ch.cdate
                             }).ToList();
            // 預支（報銷）場景、摘要
            var detailQuery = (from ch in headQuery
                               join cd in await _cashdetailRepository.WithDetailsAsync()
                               on ch.rno equals cd.rno
                               where cd.formcode == ERSConsts.FormCode.CASH_3.ToString()
                               select new
                               {
                                   rno = ch.rno,
                                   company = ch.company,
                                   cname = ch.cname,
                                   cuser = ch.cuser,
                                   payname = ch.payname,
                                   payeeid = ch.payeeid,
                                   cdate = ch.cdate,
                                   scenarioTypeName = cd.senarioname,
                                   summary = cd.summary
                               }).ToList();
            //申請金額 已沖賬金額
            var amountQuery = (from dq in detailQuery
                               join aq in (await _cashamountRepository.WithDetailsAsync())
                               on dq.rno equals aq.rno
                               where aq.formcode == "CASH_3"
                               select new
                               {
                                   rno = dq.rno,
                                   company = dq.company,
                                   cname = dq.cname,
                                   cuser = dq.cuser,
                                   payname = dq.payname,
                                   payeeid = dq.payeeid,
                                   cdate = dq.cdate,
                                   scenarioTypeName = dq.scenarioTypeName,
                                   summary = dq.summary,
                                   actamt = aq.actamt,
                                   amount = aq.amount,
                                   reverseamt = aq.amount - aq.actamt
                               }).ToList();
            //已繳款金額、未沖賬金額
            var BDCashQuery = (from aq in amountQuery
                               join bcq in await _bdcashreturnRepository.WithDetailsAsync()
                               on aq.rno equals bcq.rno
                               select new
                               {
                                   rno = aq.rno,
                                   company = aq.company,
                                   cname = aq.cname,
                                   cuser = aq.cuser,
                                   payeename = aq.payname,
                                   payeeId = aq.payeeid,
                                   cdate = aq.cdate,
                                   scenarioTypeName = aq.scenarioTypeName,
                                   summary = aq.summary,
                                   amount = aq.amount,
                                   reverseamt = aq.reverseamt,
                                   payamt = bcq.amount,
                                   // 未沖賬金額(unreversamt)=申請金額(CashAmount actamt)-已沖賬金額(reverseamt)-已繳款金額(payamt BDCashReturn-amount)
                                   unreversamt = aq.actamt - bcq.amount
                               }).ToList();
            //沖賬ERS單號
            var ersrnoQuery = from bq in BDCashQuery
                              join ca in (await _chargeagainstRepository.WithDetailsAsync())
                              on bq.rno equals ca.rno into gj
                              from sub in gj.DefaultIfEmpty()
                              select new
                              {
                                  rno = bq.rno,
                                  company = bq.company,
                                  cname = bq.cname,
                                  cuser = bq.cuser,
                                  payeename = bq.payeename,
                                  payeeId = bq.payeeId,
                                  cdate = bq.cdate,
                                  scenarioTypeName = bq.scenarioTypeName,
                                  summary = bq.summary,
                                  amount = bq.amount,
                                  reverseamt = bq.reverseamt,
                                  payamt = bq.amount,
                                  unreversamt = bq.unreversamt,
                                  reverserno = sub?.rerno ?? String.Empty
                              };
            //申請延期日期
            var delaydateQuery = from eq in ersrnoQuery
                                 join ch in (await _cashheadRepository.WithDetailsAsync())
                                 on eq.rno equals ch.rno into se
                                 from sub in se.DefaultIfEmpty()
                                 select new AdvOffsetDto
                                 {
                                     rno = eq.rno,
                                     company = eq.company,
                                     cname = eq.cname,
                                     cuser = eq.cuser,
                                     payeename = eq.payeename,
                                     payeeId = eq.payeeId,
                                     cdate = eq.cdate,
                                     scenarioTypeName = eq.scenarioTypeName,
                                     summary = eq.summary,
                                     amount = eq.amount,
                                     reverseamt = eq.reverseamt,
                                     payamt = eq.amount,
                                     unreversamt = eq.unreversamt,
                                     reverserno = eq?.reverserno ?? String.Empty,
                                     applyextdate = sub?.cdate ?? null
                                 };
            List<AdvOffsetDto> selectDetails = new List<AdvOffsetDto>();
            if (request.data != null)
            {
                string rno = request.data.rno;
                string cuser = request.data.cuser;
                string status = request.data.status;
                List<string> companylist = request.data.company;
                selectDetails = delaydateQuery
                                .WhereIf(!string.IsNullOrEmpty(rno), q => q.rno == rno)
                                .WhereIf(!string.IsNullOrEmpty(cuser), q => q.cuser == cuser)
                                .WhereIf(status == "Y", q => q.unreversamt == 0)
                                .WhereIf(status == "N", q => q.unreversamt != 0)
                                .WhereIf(!companylist.IsNullOrEmpty(), q => companylist.Contains(q.company))
                                .ToList();
            }
            else
            {
                selectDetails = delaydateQuery.ToList();
            }
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            int count = selectDetails.Count();
            selectDetails = selectDetails.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            Result<List<AdvOffsetDto>> result = new Result<List<AdvOffsetDto>>()
            {
                data = selectDetails,
                total = count
            };
            return result;
        }

        public async Task<Result<ExcelDto<EntertainOverspendDetailDto>>> QueryOverspendDetail(GetOverSpendExcelDto input)
        {
            Result<ExcelDto<EntertainOverspendDetailDto>> result = new Result<ExcelDto<EntertainOverspendDetailDto>>();
            ExcelDto<EntertainOverspendDetailDto> excelData = new ExcelDto<EntertainOverspendDetailDto>();
            var unionquery = (from cd in (await _cashdetailRepository.WithDetailsAsync())
                              join ch in (await _cashheadRepository.WithDetailsAsync())
                              on cd.rno equals ch.rno
                              where cd.formcode == "CASH_2" && cd.processmethod == "1"
                              select new
                              {
                                  company = cd.company,
                                  rno = cd.rno,
                                  expdeptid = cd.deptid,
                                  overbudget = cd.overbudget,
                                  payeeId = ch.payeeId,
                                  payeename = ch.payeename
                              })
                              .Where(w => input.companyList.Contains(w.company))
                              .ToList();
            var cashPaylistQuery = (await _CashPaylistRepository.WithDetailsAsync())
                            .Where(w => unionquery.Select(w => w.rno)
                            .Contains(w.Rno))
                            .Select(w => new { w.Rno, w.DocNo, w.PostDate }).ToList();
            var picQuery = (await _approvalflowRepository.WithDetailsAsync())
                            .Where(w => unionquery
                            .Select(w => w.rno)
                            .Contains(w.rno) && w.step == 99)
                            .Select(w => new { w.rno, w.approvername }).ToList();
            DateTime sDate = new DateTime();
            DateTime eDate = new DateTime();
            if (input.startDate.HasValue)
            {
                sDate = Convert.ToDateTime(Convert.ToDateTime(input.startDate).ToString("yyyy/MM/dd"));
            }
            if (input.endDate.HasValue)
            {
                eDate = Convert.ToDateTime(Convert.ToDateTime(input.endDate).ToString("yyyy/MM/dd"));
            }
            var resultQuery = (from a in unionquery
                               join b in cashPaylistQuery
                               on a.rno equals b.Rno
                               join c in picQuery
                               on a.rno equals c.rno
                               select new EntertainOverspendDetailDto
                               {
                                   company = a.company,
                                   rno = a.rno,
                                   expdeptid = a.expdeptid,
                                   overbudget = a.overbudget,
                                   payeeId = a.payeeId,
                                   payeename = a.payeename,
                                   chargesite = a.company,
                                   docno = b.DocNo,
                                   postdate = Convert.ToDateTime(b.PostDate).ToString("yyyy/MM/dd"),
                                   FinancialPic = c.approvername
                               })
                              .WhereIf(input.startDate.HasValue, w => Convert.ToDateTime(w.postdate) >= sDate)
                              .WhereIf(input.endDate.HasValue, w => Convert.ToDateTime(w.postdate) <= eDate)
                              .ToList();
            string[] header = new string[]
            {
                L["CompanyCode"],
                L["Report-payeename"],
                L["Report-payeeId"],
                L["Report-rno"],
                L["Report-docno"],
                L["Report-postingDate"],
                L["Report-chargeSite"],
                L["Report-chargeDeptid"],
                L["Report-overBudget"],
                L["Report-FinancePIC"]
            };
            excelData.header = header;
            excelData.body = resultQuery;
            result.data = excelData;
            return result;
        }

        public async Task<Result<List<BDFormDto>>> QueryFormType()
        {
            Result<List<BDFormDto>> result = new Result<List<BDFormDto>>();

            var formList = (await _bdformRepository.WithDetailsAsync())
                .Select(x => new BDFormDto
                {
                    formcode = x.FormCode,
                    formname = x.FormName
                })
                .ToList();

            result.data = formList;
            return result;
        }

        private async Task<List<string>> NormalizeStatusesByRoleAsync(List<string> requestedStatuses, string userId)
        {
            var financeRoles = new List<string> { "Admin", "Finance", "FinanceAdmin" };
            var approvedExpandedStatuses = new List<string>
            {
                ERSConsts.FormStatus.Posted.ToValue(),
                ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue(),
                ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue(),
                ERSConsts.FormStatus.PendingPaymentApproval.ToValue(),
                ERSConsts.FormStatus.PaymentApproved.ToValue(),
                ERSConsts.FormStatus.Closed.ToValue()
            };

            var isFinanceRole = await _authDomainService.IsAuthRole(userId, financeRoles);
            if (isFinanceRole)
            {
                return requestedStatuses;
            }

            var hiddenStatusSet = new HashSet<string>(approvedExpandedStatuses);
            var normalizedStatuses = (requestedStatuses ?? new List<string>())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct()
                .Where(s => !hiddenStatusSet.Contains(s))
                .ToList();

            if (normalizedStatuses.Contains(ERSConsts.FormStatus.Approved.ToValue()))
            {
                normalizedStatuses.AddRange(approvedExpandedStatuses);
                normalizedStatuses = normalizedStatuses.Distinct().ToList();
            }

            return normalizedStatuses;
        }

        private string ProcessDeptId(string deptid)
        {
            if (deptid == null) return string.Empty;

            // 判断是否为 JSON 格式
            if (deptid.StartsWith("[") && deptid.EndsWith("]"))
            {
                try
                {
                    var deptList = JsonConvert.DeserializeObject<List<departCost>>(deptid);
                    return string.Join(",", deptList.Select(d => d.deptId).Distinct());
                }
                catch (JsonSerializationException)
                {
                    // 解析失败，返回原始字符串
                    return deptid;
                }
            }

            // 如果不是 JSON 格式，直接返回原始值
            return deptid;
        }
        /// <summary>
        /// 获取当前登录人 已申请过的所有收款人列表
        /// </summary>
        public async Task<Result<List<PayeeListDto>>> QueryPayeeList(string userId)
        {
            Result<List<PayeeListDto>> result = new Result<List<PayeeListDto>>();
            List<PayeeListDto> PayeeList = (await _cashheadRepository.WithDetailsAsync())
            .Where(w => w.cuser == userId)
            .GroupBy(s => s.payeeId)
            .Select(g => new PayeeListDto { payeeId = g.Key, payeename = g.First().payeename })
            .ToList();
            if (PayeeList.Count > 0)
            {
                PayeeList = PayeeList
                .OrderByDescending(p => p.payeeId == userId) // 匹配 userId 的排前面
                .ToList();

                result.data = PayeeList;
            }
            else
            {
                result.status = 2;
            }
            return result;
        }

        public async Task<DateTime> ConvertToCompanyTimeZone(DateTime cdate, string company)
        {
            // 默认返回原始时间
            DateTime result = cdate;

            // 查询公司时区
            var BDCompanyCategoryList = await _BDCompanyCategoryRepository.QueryTimeZoneByCompany(company);
            var timezoneBycompany = BDCompanyCategoryList.FirstOrDefault();

            if (timezoneBycompany != null)
            {
                int timeZone = timezoneBycompany.TimeZone;
                // 假设数据库存的是北京时间（+8）
                TimeZoneInfo beijingTz = TimeZoneInfo.FindSystemTimeZoneById("China Standard Time");
                DateTime utcCdate = TimeZoneInfo.ConvertTimeToUtc(cdate, beijingTz);

                // 创建自定义时区
                TimeZoneInfo tzInfo = TimeZoneInfo.CreateCustomTimeZone(
                    $"CustomZone_{timeZone}",
                    TimeSpan.FromHours(timeZone),
                    $"CustomZone_{timeZone}",
                    $"CustomZone_{timeZone}");

                // 转换为公司时区时间
                result = TimeZoneInfo.ConvertTimeFromUtc(utcCdate, tzInfo);
            }

            return result;
        }

        public async Task<Result<List<ApproverResignedDto>>> ChangeAassigned(Request<ChangeAassignedRequestDto> request, string userid)
        {
            Result<List<ApproverResignedDto>> result = new Result<List<ApproverResignedDto>>();

            if (request.data.changeList.Count() <= 0)
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            foreach (var data in request.data.changeList)
            {
                var approvalFlow = await _ApprovalFlowRepository.GetApprovalFlowById(Guid.Parse(data.id));

                // 拆解三個欄位成陣列
                var emplIds = approvalFlow.aassignedemplid.Split(';').ToList();
                var names = approvalFlow.assignedname.Split(';').ToList();
                var deptIds = approvalFlow.assigneddeptid.Split(';').ToList();

                // 找到要替換的 index
                for (int i = 0; i < emplIds.Count; i++)
                {
                    if (emplIds[i] == data.emplid)
                    {
                        // 查詢新的員工資訊
                        var newEmployee = await _employeeInfoRepository.QueryByEmplid(request.data.aassignedEmpild);

                        // 替換三個欄位
                        emplIds[i] = request.data.aassignedEmpild;
                        names[i] = newEmployee.name_a;
                        deptIds[i] = newEmployee.deptid;
                    }
                }

                // 重新組合字串
                var newEmplIds = string.Join(";", emplIds);
                var newNames = string.Join(";", names);
                var newDeptIds = string.Join(";", deptIds);

                var newapprovalFlow = approvalFlow;
                approvalFlow.muser = userid;
                approvalFlow.mdate = DateTime.Now;

                // 刪除舊的紀錄
                await _ApprovalFlowRepository.DeleteAsync(approvalFlow);

                // 建立新的紀錄
                var newApprovalFlow = new ApprovalFlow
                {
                    rno = approvalFlow.rno,
                    step = approvalFlow.step,
                    stepname = approvalFlow.stepname,
                    approveremplid = approvalFlow.approveremplid,
                    approvername = approvalFlow.approvername,
                    approverdeptid = approvalFlow.approverdeptid,
                    status = approvalFlow.status,
                    nextflowid = approvalFlow.nextflowid,
                    comment = approvalFlow.comment,
                    approvedate = approvalFlow.approvedate,
                    count = approvalFlow.count,
                    order = approvalFlow.order,
                    aassignedemplid = newEmplIds,
                    assignedname = newNames,
                    assigneddeptid = newDeptIds,
                    company = approvalFlow.company,
                    cdate = DateTime.Now,
                    cuser = userid
                };

                await _ApprovalFlowRepository.InsertAsync(newApprovalFlow);
            }

            return ResultHelper.Success(result.data);
        }

        /// <summary>
        /// noPage = true  代表 JOB 使用需要再過濾離職的人員
        /// noPage = false 代表前端使用，顯示所有簽核人員，不論離職與否，都需顯示在畫面上
        /// </summary>
        public async Task<Result<List<ApproverResignedDto>>> QueryIsApproverResigned(Request<ApproverResignedRequestDto> request, bool noPage = false)
        {
            if (!request.data.company.Any())
            {
                return ResultHelper.Error(new Result<List<ApproverResignedDto>>(), L["NoDataFound"]);
            }

            // 先過濾 cashHead
            var pendingCashHeads = (await _CashHeadRepository.GetPendingData(ERSConsts.FormStatus.PendingApproval.ToValue()))
                .WhereIf(request.data?.company != null && request.data.company.Count > 0, ch => request.data.company.Contains(ch.company))
                .ToList();

            if (pendingCashHeads == null || pendingCashHeads.Count == 0)
            {
                return ResultHelper.Error(new Result<List<ApproverResignedDto>>());
            }

            // 指過濾 待簽核 和 未來簽核 的流程
            var statuses = new List<string>
            {
                ERSConsts.FormStatus.PendingApproval.ToValue(),
                ERSConsts.FormStatus.FutureApproval.ToValue()
            };

            // 把 rno 欄位取出成 List
            var rnoList = pendingCashHeads.Select(ch => ch.rno).ToList();

            // 查詢所有 approvalFlows
            var approvalFlowTasks = await _ApprovalFlowRepository.GetApprovalFlowByRnoAndStatusesList(rnoList, statuses);

            // 展開所有簽核人
            var allApprovers = approvalFlowTasks
                .SelectMany(flow =>
                    (flow.aassignedemplid ?? string.Empty)
                        .Split(';', StringSplitOptions.RemoveEmptyEntries) // 先拆開成多筆
                        .Select(id => id.Trim())                           // 去掉空白
                        .Select(id => new
                        {
                            FlowId = flow.Id,
                            Rno = flow.rno,
                            Emplid = id,
                            Status = flow.status,
                            StepName = flow.stepname,
                            Company = flow.company
                        })
                )
                .WhereIf(!string.IsNullOrEmpty(request.data?.approverResigend), a => a.Emplid == request.data.approverResigend);

            var resultList = new List<ApproverResignedDto>();
            foreach (var a in allApprovers)
            {
                var employeeInfo = await _employeeInfoRepository.QueryByEmplid(a.Emplid);
                if (employeeInfo == null) continue;

                // 基本條件：都要新增
                var dto = new ApproverResignedDto
                {
                    id = a.FlowId.ToString(),
                    rno = a.Rno,
                    emplid = a.Emplid,
                    stepname = a.StepName,
                    name = employeeInfo.name,
                    termination_dt = employeeInfo.termination_dt,
                    company = a.Company,
                    status = a.Status
                };

                if (noPage)
                {
                    if (employeeInfo.termination_dt.HasValue &&
                        employeeInfo.termination_dt.Value.Date < DateTime.Today)
                    {
                        resultList.Add(dto);
                    }
                }
                else
                {
                    resultList.Add(dto);
                }
            }

            // 分頁邏輯
            if (!noPage)
            {
                int pageIndex = request.pageIndex;
                int pageSize = request.pageSize;

                var pagedList = resultList
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return ResultHelper.Success(pagedList, "Success", resultList.Count);
            }

            return ResultHelper.Success(resultList, "Success", resultList.Count);
        }

        [UnitOfWork]
        public async Task IsApproverResigned()
        {
            Result<List<ApproverResignedDto>> result = await QueryIsApproverResigned(new Request<ApproverResignedRequestDto>(), true);

            // 如果有任何人離職，就發信，並把人員帶入 MailParam
            if (result.data.Any())
            {
                // 依據單號發送信件
                var groupedByRno = result.data.GroupBy(x => new { x.rno, x.company }).ToList();
                foreach (var group in groupedByRno)
                {
                    var cahsHead = await _CashHeadRepository.GetByNo(group.Key.rno);

                    // 把該單據底下所有離職人員整理成清單
                    var resignedEmplids = group
                        .Select(x => new resignedEmplids
                        {
                            emplid = x.emplid,
                            name = x.name,
                            stepname = x.stepname,
                            termination_dt = x.termination_dt
                        })
                        .ToList();

                    var param = new MailParam
                    {
                        rno = group.Key.rno,
                        company = group.Key.company,
                        formcode = cahsHead.formcode,
                        resignedEmplidsList = resignedEmplids
                    };

                    await _mailDomainService.IsApproverResigned(param);
                }
            }
        }

        public async Task<Result<List<AnnouncementDto>>> GetAnnouncementByCompany(string company)
        {
            Result<List<AnnouncementDto>> result = new();
            List<AnnouncementDto> list = (await _announcementRepository.WithDetailsAsync())
            .Where(x => x.company.Equals(company))
            .Select(g => new AnnouncementDto { Type = g.Type, Subject = g.Subject, Company = g.company, Link = g.Link })
            .ToList();
            result.data = list;

            return result;
        }
    }

}

