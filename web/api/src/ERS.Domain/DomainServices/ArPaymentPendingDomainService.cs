using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Volo.Abp.Domain.Repositories;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款待簽核（列表／分攤上下傳）
    /// </summary>
    public class ArPaymentPendingDomainService : CommonDomainService, IArPaymentPendingDomainService
    {
        public const string PaymentTypeInternalSales = "AR04";
        /// <summary>
        /// 對齊 ERSConsts.FinanceSignType.PersonInCharge2nd
        /// </summary>
        public static readonly string StepPersonInCharge2nd =
            ERSConsts.FinanceSignType.PersonInCharge2nd.ToValue();
        private const string AllocateHint =
            "如無需分攤或無需壓project_code請刪除整行，分攤欄位不可為空；標 * 的黃底欄位為必填，上傳後會更新分攤資料";
        private const string RequiredHeaderMark = "*";
        private static readonly int[] AllocateRequiredColumns = { 12, 13, 14 };

        private readonly IRepository<ArApprovalFlow, Guid> _arApprovalFlowRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IRepository<ArPaymentDetail, Guid> _arPaymentDetailRepository;
        private readonly IRepository<ArPaymentProject, Guid> _arPaymentProjectRepository;
        private readonly IRepository<ArSysPaymentType, Guid> _paymentTypeRepository;
        private readonly IRepository<ArSysPaymentItem, Guid> _paymentItemRepository;
        private readonly IPmcsPjcodeRepository _pmcsPjcodeRepository;
        private readonly IArBankStmtDomainService _bankStmtDomainService;

        public ArPaymentPendingDomainService(
            IRepository<ArApprovalFlow, Guid> arApprovalFlowRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IRepository<ArPaymentDetail, Guid> arPaymentDetailRepository,
            IRepository<ArPaymentProject, Guid> arPaymentProjectRepository,
            IRepository<ArSysPaymentType, Guid> paymentTypeRepository,
            IRepository<ArSysPaymentItem, Guid> paymentItemRepository,
            IPmcsPjcodeRepository pmcsPjcodeRepository,
            IArBankStmtDomainService bankStmtDomainService)
        {
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _arPaymentDetailRepository = arPaymentDetailRepository;
            _arPaymentProjectRepository = arPaymentProjectRepository;
            _paymentTypeRepository = paymentTypeRepository;
            _paymentItemRepository = paymentItemRepository;
            _pmcsPjcodeRepository = pmcsPjcodeRepository;
            _bankStmtDomainService = bankStmtDomainService;
        }

        /// <summary>
        /// 待簽核列表分頁查詢
        /// </summary>
        public async Task<Result<List<ArPaymentPendingListDto>>> QueryPendingList(
            Request<ArPaymentPendingQueryDto> request, string userId)
        {
            Result<List<ArPaymentPendingListDto>> result = new Result<List<ArPaymentPendingListDto>>();
            try
            {
                List<ArPaymentPendingListDto> all = await BuildPendingListAsync(request?.data, userId);
                int total = all.Count;
                int pageIndex = request?.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request?.pageSize > 0 ? request.pageSize : 10;

                List<ArPaymentPendingListDto> page = all
                    .OrderByDescending(x => x.applyDate)
                    .ThenByDescending(x => x.rno)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                return ResultHelper.Success(page, "Success", total);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 公司別下拉
        /// </summary>
        public async Task<Result<List<string>>> GetPendingCompanies(string userId)
        {
            Result<List<string>> result = new Result<List<string>>();
            try
            {
                List<ArPaymentPendingListDto> all = await BuildPendingListAsync(null, userId);
                List<string> companies = all
                    .Select(x => x.company)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();
                return ResultHelper.Success(companies, "Success", companies.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        public async Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes()
        {
            Result<List<ArPaymentPendingOptionDto>> result = new Result<List<ArPaymentPendingOptionDto>>();
            try
            {
                List<ArSysPaymentType> types = (await _paymentTypeRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(x => !x.isdeleted)
                    .OrderBy(x => x.payment_type_code)
                    .ToList();
                List<ArPaymentPendingOptionDto> options = types.Select(t => new ArPaymentPendingOptionDto
                {
                    code = t.payment_type_code,
                    name = ResolveTypeName(t)
                }).ToList();
                return ResultHelper.Success(options, "Success", options.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 下載分攤 Excel
        /// </summary>
        public async Task<byte[]> DownloadAllocateExcel(ArPaymentAllocateDownloadDto request, string userId)
        {
            List<string> rnoList = request?.rnoList?
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList() ?? new List<string>();

            if (rnoList.Count == 0)
            {
                ArPaymentPendingQueryDto query = request?.query ?? new ArPaymentPendingQueryDto
                {
                    paymentType = PaymentTypeInternalSales
                };
                if (string.IsNullOrWhiteSpace(query.paymentType))
                {
                    query.paymentType = PaymentTypeInternalSales;
                }

                List<ArPaymentPendingListDto> pending = await BuildPendingListAsync(query, userId);
                rnoList = pending
                    .Where(x => x.canAllocate)
                    .Select(x => x.rno)
                    .Distinct()
                    .ToList();
            }
            else
            {
                await EnsureCanAllocateAsync(rnoList, userId);
            }

            List<AllocateExcelRow> rows = await BuildAllocateRowsAsync(rnoList);

            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("allocate");
            string[] headers = GetAllocateHeaders();
            IRow headerRow = sheet.CreateRow(0);
            ICellStyle requiredHeaderStyle = CreateRequiredHeaderStyle(workbook);
            for (int i = 0; i < headers.Length; i++)
            {
                ICell headerCell = headerRow.CreateCell(i);
                if (AllocateRequiredColumns.Contains(i))
                {
                    headerCell.SetCellValue(RequiredHeaderMark + headers[i]);
                    headerCell.CellStyle = requiredHeaderStyle;
                }
                else
                {
                    headerCell.SetCellValue(headers[i]);
                }
            }

            IRow hintRow = sheet.CreateRow(1);
            hintRow.CreateCell(0).SetCellValue(AllocateHint);

            ICellStyle amountStyle = workbook.CreateCellStyle();
            amountStyle.DataFormat = workbook.CreateDataFormat().GetFormat("#,##0.00");

            int rowIndex = 2;
            foreach (AllocateExcelRow item in rows)
            {
                IRow dataRow = sheet.CreateRow(rowIndex);
                WriteAllocateRow(dataRow, item, amountStyle);
                rowIndex++;
            }

            using MemoryStream ms = new MemoryStream();
            workbook.Write(ms);
            ms.Flush();
            return ms.ToArray();
        }

        /// <summary>
        /// 上傳分攤 Excel
        /// </summary>
        public async Task<Result<string>> UploadAllocateExcel(IFormFile excelFile, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (excelFile == null)
                {
                    return ResultHelper.Error(result, "請上傳 Excel 檔案");
                }

                string fileName = excelFile.FileName ?? "";
                bool isExcelByName = fileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)
                    || fileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase);
                string contentType = excelFile.ContentType ?? "";
                bool isExcelByType = contentType == "application/vnd.ms-excel"
                    || contentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                if (!isExcelByName && !isExcelByType)
                {
                    return ResultHelper.Error(result, "檔案格式須為 Excel（.xlsx / .xls）");
                }

                System.Data.DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile, 0);
                List<string> errors = new List<string>();
                List<AllocateUploadRow> parsed = new List<AllocateUploadRow>();
                int rowNo = 1;
                foreach (System.Data.DataRow dataRow in dt.Rows)
                {
                    rowNo++;
                    string first = GetCell(dataRow, 0);
                    if (string.IsNullOrWhiteSpace(first) || first.Contains("無需分攤") || first.Contains("project_code"))
                    {
                        continue;
                    }

                    string rno = first.Trim();
                    string lineNo = GetCell(dataRow, 1).Trim();
                    string projectCode = GetCell(dataRow, 12).Trim();
                    string amountText = GetCell(dataRow, 13).Trim();
                    string netText = GetCell(dataRow, 14).Trim();

                    if (string.IsNullOrWhiteSpace(rno) || string.IsNullOrWhiteSpace(lineNo))
                    {
                        errors.Add($"第 {rowNo} 列：申請單號與項次不可空白");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(projectCode) || string.IsNullOrWhiteSpace(amountText) || string.IsNullOrWhiteSpace(netText))
                    {
                        errors.Add($"申請單 {rno}、項次 {lineNo}：分攤欄位不可空白。Project code、含稅金額、未稅金額都要填；不需要分攤請刪除整行");
                        continue;
                    }

                    if (!decimal.TryParse(amountText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount)
                        || !decimal.TryParse(netText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal netAmount))
                    {
                        errors.Add($"申請單 {rno}、項次 {lineNo}：分攤金額不是有效數字");
                        continue;
                    }

                    bool pjOk = await _pmcsPjcodeRepository.CheckPjcode(projectCode);
                    if (!pjOk)
                    {
                        errors.Add($"申請單 {rno}、項次 {lineNo}：Project code「{projectCode}」不存在");
                        continue;
                    }

                    parsed.Add(new AllocateUploadRow
                    {
                        Rno = rno,
                        LineNo = lineNo,
                        ProjectCode = projectCode,
                        Amount = amount,
                        NetAmount = netAmount
                    });
                }

                if (parsed.Count == 0)
                {
                    if (errors.Count > 0)
                    {
                        return ResultHelper.Error(result, string.Join("\n", errors));
                    }

                    return ResultHelper.Error(result, "沒有讀到可上傳的分攤列。不需要分攤請刪除整行；若要分攤，請至少留下一列完整資料");
                }

                List<string> rnoList = parsed.Select(x => x.Rno).Distinct().ToList();
                await EnsureCanAllocateAsync(rnoList, userId);

                Dictionary<string, ArPaymentHead> headMap = (await _arPaymentHeadRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(h => !h.isdeleted && rnoList.Contains(h.rno))
                    .ToDictionary(h => h.rno, h => h);

                List<ArPaymentDetail> details = (await _arPaymentDetailRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(d => !d.isdeleted && rnoList.Contains(d.rno))
                    .ToList();

                foreach (IGrouping<string, AllocateUploadRow> byRno in parsed.GroupBy(x => x.Rno))
                {
                    foreach (IGrouping<string, AllocateUploadRow> byLine in byRno.GroupBy(x => x.LineNo))
                    {
                        ArPaymentDetail detail = details.FirstOrDefault(d => d.rno == byRno.Key && d.line_no == byLine.Key);
                        if (detail == null)
                        {
                            errors.Add($"申請單 {byRno.Key}、項次 {byLine.Key}：找不到這一列繳款明細");
                            continue;
                        }

                        // detail.amount 為繳款金額（含稅）；未稅＝含稅 − 稅額（與簽核畫面未稅金額一致）
                        decimal expectTaxInclusive = detail.amount ?? 0;
                        decimal expectNet = expectTaxInclusive - (detail.tax_amount ?? 0);
                        decimal sumNet = byLine.Sum(x => x.NetAmount);
                        decimal sumTax = byLine.Sum(x => x.Amount);
                        if (sumNet != expectNet || sumTax != expectTaxInclusive)
                        {
                            errors.Add(
                                $"申請單 {byRno.Key}、項次 {byLine.Key}：分攤合計和這一列的繳款金額不一致。"
                                + $"含稅：填寫合計 {FormatMoney(sumTax)}，應為 {FormatMoney(expectTaxInclusive)}。"
                                + $"未稅：填寫合計 {FormatMoney(sumNet)}，應為 {FormatMoney(expectNet)}");
                        }
                    }
                }

                if (errors.Count > 0)
                {
                    return ResultHelper.Error(result, string.Join("\n", errors));
                }

                DateTime now = DateTime.Now;
                List<ArPaymentProject> existing = (await _arPaymentProjectRepository.WithDetailsAsync())
                    .Where(p => !p.isdeleted && rnoList.Contains(p.rno))
                    .ToList();
                foreach (ArPaymentProject old in existing)
                {
                    old.isdeleted = true;
                    old.mdate = now;
                    old.muser = userId;
                }

                foreach (AllocateUploadRow row in parsed)
                {
                    ArPaymentHead head = headMap[row.Rno];
                    ArPaymentDetail detail = details.First(d => d.rno == row.Rno && d.line_no == row.LineNo);
                    string deptid = !string.IsNullOrWhiteSpace(detail.payee_dept)
                        ? detail.payee_dept
                        : (head.applicant_dept ?? "");
                    ArPaymentProject entity = new ArPaymentProject
                    {
                        rno = row.Rno,
                        line_no = row.LineNo,
                        project_code = row.ProjectCode,
                        deptid = deptid,
                        amount = row.Amount,
                        net_amount = row.NetAmount,
                        tax_amount = row.Amount - row.NetAmount,
                        company = head.company ?? "",
                        cdate = now,
                        cuser = userId,
                        mdate = now,
                        muser = userId,
                        isdeleted = false
                    };
                    await _arPaymentProjectRepository.InsertAsync(entity);
                }

                return ResultHelper.Success("OK", "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        private async Task<List<ArPaymentPendingListDto>> BuildPendingListAsync(
            ArPaymentPendingQueryDto query, string userId)
        {
            string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
            List<ArApprovalFlow> flows = (await _arApprovalFlowRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(f => !f.isdeleted
                    && f.status == pendingStatus)
                .ToList()
                .Where(f => StringHelper.ContainsId(f.aassignedemplid, userId))
                .ToList();

            if (flows.Count == 0)
            {
                return new List<ArPaymentPendingListDto>();
            }

            List<string> rnos = flows.Select(f => f.rno).Distinct().ToList();
            List<ArPaymentHead> heads = (await _arPaymentHeadRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(h => !h.isdeleted && rnos.Contains(h.rno))
                .ToList();

            if (!string.IsNullOrWhiteSpace(query?.rno))
            {
                heads = heads.Where(h => h.rno == query.rno.Trim()).ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.company))
            {
                heads = heads.Where(h => h.company == query.company.Trim()).ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.applicantEmplid))
            {
                heads = heads.Where(h => h.cuser == query.applicantEmplid.Trim()).ToList();
            }

            if (query?.startDate != null)
            {
                DateTime start = query.startDate.Value.Date;
                heads = heads.Where(h => h.cdate != null && h.cdate.Value.Date >= start).ToList();
            }

            if (query?.endDate != null)
            {
                DateTime end = query.endDate.Value.Date;
                heads = heads.Where(h => h.cdate != null && h.cdate.Value.Date <= end).ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.paymentType))
            {
                heads = heads.Where(h => h.payment_type == query.paymentType.Trim()).ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.paymentSubject))
            {
                heads = heads.Where(h => h.payment_subject == query.paymentSubject.Trim()).ToList();
            }

            HashSet<string> headRnos = heads.Select(h => h.rno).ToHashSet();
            flows = flows.Where(f => headRnos.Contains(f.rno)).ToList();

            List<ArPaymentDetail> details = (await _arPaymentDetailRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(d => !d.isdeleted && headRnos.Contains(d.rno))
                .ToList();

            Dictionary<string, string> typeNameMap = (await _paymentTypeRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(t => !t.isdeleted)
                .ToDictionary(t => t.payment_type_code, ResolveTypeName);

            DateTime now = DateTime.UtcNow;
            List<ArPaymentPendingListDto> list = new List<ArPaymentPendingListDto>();
            foreach (ArApprovalFlow flow in flows)
            {
                ArPaymentHead head = heads.FirstOrDefault(h => h.rno == flow.rno);
                if (head == null)
                {
                    continue;
                }

                ArPaymentDetail firstDetail = details
                    .Where(d => d.rno == head.rno)
                    .OrderBy(d => d.line_no)
                    .FirstOrDefault();

                // 關卡送出時一次建立，推進到本關時才更新 mdate；首關無 mdate 用 cdate
                DateTime? arrivedAt = flow.mdate ?? flow.cdate;
                int pendingDays = 0;
                if (arrivedAt != null)
                {
                    pendingDays = (int)Math.Floor((now - arrivedAt.Value.ToUniversalTime()).TotalDays);
                    if (pendingDays < 0)
                    {
                        pendingDays = 0;
                    }
                }

                string typeName = head.payment_type;
                if (typeNameMap.TryGetValue(head.payment_type ?? "", out string mappedName))
                {
                    typeName = mappedName;
                }

                list.Add(new ArPaymentPendingListDto
                {
                    company = head.company,
                    rno = head.rno,
                    formType = head.formcode,
                    paymentType = head.payment_type,
                    paymentTypeName = typeName,
                    paymentSubject = head.payment_subject,
                    currency = firstDetail?.currency,
                    amount = head.total_amount,
                    applicantEmplid = head.cuser,
                    applicantName = head.applicant_name,
                    applicantDept = head.applicant_dept,
                    applyDate = head.cdate,
                    stepName = flow.stepname,
                    pendingDays = pendingDays,
                    canAllocate = head.payment_type == PaymentTypeInternalSales
                        && flow.stepname == StepPersonInCharge2nd
                });
            }

            return list
                .OrderByDescending(x => x.pendingDays)
                .ThenBy(x => x.rno)
                .ToList();
        }

        private async Task EnsureCanAllocateAsync(List<string> rnoList, string userId)
        {
            string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
            List<ArApprovalFlow> flows = (await _arApprovalFlowRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(f => !f.isdeleted
                    && f.status == pendingStatus
                    && rnoList.Contains(f.rno)
                    && f.stepname == StepPersonInCharge2nd)
                .ToList()
                .Where(f => StringHelper.ContainsId(f.aassignedemplid, userId))
                .ToList();

            List<ArPaymentHead> heads = (await _arPaymentHeadRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(h => !h.isdeleted && rnoList.Contains(h.rno) && h.payment_type == PaymentTypeInternalSales)
                .ToList();

            foreach (string rno in rnoList)
            {
                bool hasFlow = flows.Any(f => f.rno == rno);
                bool hasHead = heads.Any(h => h.rno == rno);
                if (!hasFlow || !hasHead)
                {
                    throw new Exception($"{rno}：這張單必須是內部銷售，而且要輪到你做承辦人二次簽核，才能上傳分攤");
                }
            }
        }

        private async Task<List<AllocateExcelRow>> BuildAllocateRowsAsync(List<string> rnoList)
        {
            List<AllocateExcelRow> rows = new List<AllocateExcelRow>();
            if (rnoList.Count == 0)
            {
                return rows;
            }

            List<ArPaymentHead> heads = (await _arPaymentHeadRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(h => !h.isdeleted && rnoList.Contains(h.rno))
                .ToList();
            List<ArPaymentDetail> details = (await _arPaymentDetailRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(d => !d.isdeleted && rnoList.Contains(d.rno))
                .OrderBy(d => d.rno)
                .ThenBy(d => d.line_no)
                .ToList();
            List<ArPaymentProject> projects = (await _arPaymentProjectRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(p => !p.isdeleted && rnoList.Contains(p.rno))
                .ToList();
            List<string> companies = heads.Select(h => h.company).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().ToList();
            List<ArSysPaymentItem> paymentItems = (await _paymentItemRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(i => companies.Contains(i.company))
                .ToList();

            foreach (ArPaymentDetail detail in details)
            {
                ArPaymentHead head = heads.FirstOrDefault(h => h.rno == detail.rno);
                if (head == null)
                {
                    continue;
                }

                List<ArPaymentProject> lineProjects = projects
                    .Where(p => p.rno == detail.rno && p.line_no == detail.line_no)
                    .ToList();

                // 對齊繳款單簽核：Payable＝繳款金額、Paid＝實際繳款、Amount excluding tax＝未稅
                decimal payableAmount = detail.amount ?? 0;
                decimal amountExcludingTax = payableAmount - (detail.tax_amount ?? 0);
                decimal paidAmount = await ResolvePaidAmountAsync(detail);
                string responsible = ResolveResponsible(paymentItems, head);
                string checkStatus = FormatCheckStatus(
                    string.IsNullOrWhiteSpace(detail.check_status) ? head.check_status : detail.check_status);

                if (lineProjects.Count == 0)
                {
                    // 尚無 ar_payment_project：輸出 detail 預設一列，分攤欄位留空供填寫或刪行
                    rows.Add(new AllocateExcelRow
                    {
                        Rno = detail.rno,
                        LineNo = detail.line_no,
                        PaymentSubject = head.payment_subject,
                        ApplicationDt = head.cdate,
                        Applicant = head.cuser,
                        Name = head.applicant_name,
                        Product = detail.product_name,
                        Responsible = responsible,
                        TotalAmount = head.total_amount ?? payableAmount,
                        PayableAmount = payableAmount,
                        Paid = paidAmount,
                        AmountExcludingTax = amountExcludingTax,
                        ProjectCode = "",
                        AllocatedTaxInclusive = null,
                        AllocatedExcludingTax = null,
                        Difference = checkStatus,
                        Remark = detail.description,
                        PrintPaperInvoice = head.print_invoice
                    });
                    continue;
                }

                foreach (ArPaymentProject project in lineProjects)
                {
                    rows.Add(new AllocateExcelRow
                    {
                        Rno = detail.rno,
                        LineNo = detail.line_no,
                        PaymentSubject = head.payment_subject,
                        ApplicationDt = head.cdate,
                        Applicant = head.cuser,
                        Name = head.applicant_name,
                        Product = detail.product_name,
                        Responsible = responsible,
                        TotalAmount = head.total_amount ?? payableAmount,
                        PayableAmount = payableAmount,
                        Paid = paidAmount,
                        AmountExcludingTax = amountExcludingTax,
                        ProjectCode = project.project_code,
                        AllocatedTaxInclusive = project.amount,
                        AllocatedExcludingTax = project.net_amount,
                        Difference = checkStatus,
                        Remark = detail.description,
                        PrintPaperInvoice = head.print_invoice
                    });
                }
            }

            return rows;
        }

        /// <summary>
        /// 實際繳款金額：已繳款查對帳單；未繳款為 0（對齊簽核畫面）
        /// </summary>
        private async Task<decimal> ResolvePaidAmountAsync(ArPaymentDetail detail)
        {
            string status = detail.check_status ?? "";
            if (!string.Equals(status, ERSConsts.ArPaymentCheckStatus.Paid.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return 0m;
            }

            ArPaymentDetailDto dto = new ArPaymentDetailDto
            {
                stmt_id = detail.stmt_id,
                bank_account = detail.bank_account,
                check_status = detail.check_status
            };
            Result<string> actualResult = await _bankStmtDomainService.GetActialAmount(dto);
            string raw = actualResult?.data;
            if (actualResult.status != 1)
            {
                return 0m;
            }

            // 富邦可能回傳逗號分隔多筆，加總後寫入 Excel
            decimal sum = 0m;
            foreach (string part in raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (decimal.TryParse(part, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value))
                {
                    sum += value;
                }
            }

            return sum;
        }

        private static string[] GetAllocateHeaders()
        {
            return new[]
            {
                "Application No.",
                "line item",
                "Payment Subject",
                "Application Dt",
                "Applicant",
                "Name",
                "Product",
                "Responsible",
                "Total Amount",
                "Payable Amount",
                "Paid",
                "Amount excluding tax",
                "Project code",
                "Allocated amount (tax-inclusive)",
                "Allocated amount (excluding tax)",
                "Difference",
                "Remark",
                "Print Paper Invoice?"
            };
        }

        /// <summary>
        /// 必填／上傳會更新的表頭樣式：黃底粗體
        /// </summary>
        private static ICellStyle CreateRequiredHeaderStyle(XSSFWorkbook workbook)
        {
            ICellStyle style = workbook.CreateCellStyle();
            style.FillForegroundColor = IndexedColors.Yellow.Index;
            style.FillPattern = FillPattern.SolidForeground;
            IFont font = workbook.CreateFont();
            font.IsBold = true;
            style.SetFont(font);
            return style;
        }

        private static void WriteAllocateRow(IRow dataRow, AllocateExcelRow item, ICellStyle amountStyle)
        {
            dataRow.CreateCell(0).SetCellValue(item.Rno ?? "");
            dataRow.CreateCell(1).SetCellValue(item.LineNo ?? "");
            dataRow.CreateCell(2).SetCellValue(item.PaymentSubject ?? "");
            dataRow.CreateCell(3).SetCellValue(item.ApplicationDt?.ToString("yyyy-MM-dd") ?? "");
            dataRow.CreateCell(4).SetCellValue(item.Applicant ?? "");
            dataRow.CreateCell(5).SetCellValue(item.Name ?? "");
            dataRow.CreateCell(6).SetCellValue(item.Product ?? "");
            dataRow.CreateCell(7).SetCellValue(item.Responsible ?? "");
            SetDecimalCell(dataRow.CreateCell(8), item.TotalAmount, amountStyle);
            SetDecimalCell(dataRow.CreateCell(9), item.PayableAmount, amountStyle);
            SetDecimalCell(dataRow.CreateCell(10), item.Paid, amountStyle);
            SetDecimalCell(dataRow.CreateCell(11), item.AmountExcludingTax, amountStyle);
            dataRow.CreateCell(12).SetCellValue(item.ProjectCode ?? "");
            SetDecimalCell(dataRow.CreateCell(13), item.AllocatedTaxInclusive, amountStyle);
            SetDecimalCell(dataRow.CreateCell(14), item.AllocatedExcludingTax, amountStyle);
            dataRow.CreateCell(15).SetCellValue(item.Difference ?? "");
            dataRow.CreateCell(16).SetCellValue(item.Remark ?? "");
            dataRow.CreateCell(17).SetCellValue(item.PrintPaperInvoice ?? "");
        }

        /// <summary>
        /// 金額寫入數字並套千分位格式；空值留白
        /// </summary>
        private static void SetDecimalCell(ICell cell, decimal? value, ICellStyle amountStyle)
        {
            cell.CellStyle = amountStyle;
            if (value == null)
            {
                cell.SetCellValue("");
                return;
            }

            cell.SetCellValue((double)value.Value);
        }

        /// <summary>
        /// 繳款事項承辦人工號，多位以分號串接
        /// </summary>
        private static string ResolveResponsible(List<ArSysPaymentItem> items, ArPaymentHead head)
        {
            ArSysPaymentItem item = items.FirstOrDefault(i =>
                i.company == head.company
                && i.payment_type_code == head.payment_type
                && i.payment_subject == head.payment_subject);
            List<string> ids = StringHelper.SplitIds(item?.person_in_charge);
            return string.Join(";", ids);
        }

        /// <summary>
        /// 繳款狀態代碼轉成畫面上的中文
        /// </summary>
        private static string FormatCheckStatus(string status)
        {
            if (string.Equals(status, ERSConsts.ArPaymentCheckStatus.Paid.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return "已繳款";
            }

            if (string.Equals(status, ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, ERSConsts.ArPaymentDetailCheckStatus.Unpaid.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return "未繳款";
            }

            if (string.Equals(status, ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return "金額有誤";
            }

            if (string.Equals(status, ERSConsts.ArPaymentDetailCheckStatus.Even.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return "金額一致";
            }

            if (string.Equals(status, ERSConsts.ArPaymentDetailCheckStatus.Overpaid.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return "溢繳";
            }

            if (string.Equals(status, ERSConsts.ArPaymentDetailCheckStatus.Shortfall.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return "短缺";
            }

            return status ?? "";
        }

        /// <summary>
        /// 金額千分位、固定兩位小數
        /// </summary>
        private static string FormatMoney(decimal value)
        {
            return value.ToString("#,##0.00", CultureInfo.InvariantCulture);
        }

        private static string GetCell(System.Data.DataRow row, int index)
        {
            if (index >= row.Table.Columns.Count)
            {
                return "";
            }

            object value = row[index];
            if (value == null || value == DBNull.Value)
            {
                return "";
            }

            return value.ToString() ?? "";
        }

        private static string ResolveTypeName(ArSysPaymentType type)
        {
            if (type == null)
            {
                return "";
            }

            if (!string.IsNullOrWhiteSpace(type.payment_type_name_zhtw))
            {
                return type.payment_type_name_zhtw;
            }

            if (!string.IsNullOrWhiteSpace(type.payment_type_name_en))
            {
                return type.payment_type_name_en;
            }

            return type.payment_type_name_zhcn ?? type.payment_type_code;
        }

        private class AllocateExcelRow
        {
            public string Rno { get; set; }
            public string LineNo { get; set; }
            public string PaymentSubject { get; set; }
            public DateTime? ApplicationDt { get; set; }
            public string Applicant { get; set; }
            public string Name { get; set; }
            public string Product { get; set; }
            public string Responsible { get; set; }
            public decimal? TotalAmount { get; set; }
            public decimal? PayableAmount { get; set; }
            public decimal? Paid { get; set; }
            public decimal? AmountExcludingTax { get; set; }
            public string ProjectCode { get; set; }
            public decimal? AllocatedTaxInclusive { get; set; }
            public decimal? AllocatedExcludingTax { get; set; }
            public string Difference { get; set; }
            public string Remark { get; set; }
            public string PrintPaperInvoice { get; set; }
        }

        private class AllocateUploadRow
        {
            public string Rno { get; set; }
            public string LineNo { get; set; }
            public string ProjectCode { get; set; }
            public decimal Amount { get; set; }
            public decimal NetAmount { get; set; }
        }
    }
}
