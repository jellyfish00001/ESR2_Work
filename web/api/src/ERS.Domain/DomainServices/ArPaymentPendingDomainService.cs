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
            "如無需分攤或無需壓project_code請刪除整行，分攤欄位不可為空";

        private readonly IRepository<ArApprovalFlow, Guid> _arApprovalFlowRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IRepository<ArPaymentDetail, Guid> _arPaymentDetailRepository;
        private readonly IRepository<ArPaymentProject, Guid> _arPaymentProjectRepository;
        private readonly IRepository<ArSysPaymentType, Guid> _paymentTypeRepository;
        private readonly IPmcsPjcodeRepository _pmcsPjcodeRepository;

        public ArPaymentPendingDomainService(
            IRepository<ArApprovalFlow, Guid> arApprovalFlowRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IRepository<ArPaymentDetail, Guid> arPaymentDetailRepository,
            IRepository<ArPaymentProject, Guid> arPaymentProjectRepository,
            IRepository<ArSysPaymentType, Guid> paymentTypeRepository,
            IPmcsPjcodeRepository pmcsPjcodeRepository)
        {
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _arPaymentDetailRepository = arPaymentDetailRepository;
            _arPaymentProjectRepository = arPaymentProjectRepository;
            _paymentTypeRepository = paymentTypeRepository;
            _pmcsPjcodeRepository = pmcsPjcodeRepository;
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
            for (int i = 0; i < headers.Length; i++)
            {
                headerRow.CreateCell(i).SetCellValue(headers[i]);
            }

            IRow hintRow = sheet.CreateRow(1);
            hintRow.CreateCell(0).SetCellValue(AllocateHint);

            int rowIndex = 2;
            foreach (AllocateExcelRow item in rows)
            {
                IRow dataRow = sheet.CreateRow(rowIndex);
                WriteAllocateRow(dataRow, item);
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
                        errors.Add($"第 {rowNo} 列：申請單號／line item 不可為空");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(projectCode) || string.IsNullOrWhiteSpace(amountText) || string.IsNullOrWhiteSpace(netText))
                    {
                        errors.Add($"第 {rowNo} 列：分攤欄位不可為空（Project code／含稅／未稅）；無需分攤請刪除整行");
                        continue;
                    }

                    if (!decimal.TryParse(amountText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount)
                        || !decimal.TryParse(netText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal netAmount))
                    {
                        errors.Add($"第 {rowNo} 列：分攤金額格式錯誤");
                        continue;
                    }

                    bool pjOk = await _pmcsPjcodeRepository.CheckPjcode(projectCode);
                    if (!pjOk)
                    {
                        errors.Add($"第 {rowNo} 列：Project code 不存在（{projectCode}）");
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
                        return ResultHelper.Error(result, string.Join("；", errors));
                    }

                    return ResultHelper.Error(result, "未讀到有效分攤列；若無需分攤請刪除整行後仍需至少一筆有效分攤資料");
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
                            errors.Add($"{byRno.Key}/{byLine.Key}：找不到對應明細 line item");
                            continue;
                        }

                        decimal expectNet = detail.amount ?? 0;
                        decimal expectTaxInclusive = expectNet + (detail.tax_amount ?? 0);
                        decimal sumNet = byLine.Sum(x => x.NetAmount);
                        decimal sumTax = byLine.Sum(x => x.Amount);
                        if (sumNet != expectNet || sumTax != expectTaxInclusive)
                        {
                            errors.Add(
                                $"{byRno.Key}/{byLine.Key}：分攤金額加總不符（含稅 {sumTax}/{expectTaxInclusive}，未稅 {sumNet}/{expectNet}）");
                        }
                    }
                }

                if (errors.Count > 0)
                {
                    return ResultHelper.Error(result, string.Join("；", errors));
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
                .Where(f => IsAssignedToUser(f.aassignedemplid, userId))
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

                int pendingDays = 0;
                if (flow.cdate != null)
                {
                    pendingDays = (int)Math.Floor((now - flow.cdate.Value.ToUniversalTime()).TotalDays);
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
                .Where(f => IsAssignedToUser(f.aassignedemplid, userId))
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
                    throw new Exception($"{rno}：須為 AR04 內部銷售且待簽關卡為「{StepPersonInCharge2nd}」（簽核人須為目前登入者）");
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

                decimal taxInclusive = (detail.amount ?? 0) + (detail.tax_amount ?? 0);
                decimal net = detail.amount ?? 0;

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
                        TotalAmount = head.total_amount ?? taxInclusive,
                        PayableAmount = taxInclusive,
                        Paid = taxInclusive,
                        AmountExcludingTax = net,
                        ProjectCode = "",
                        AllocatedTaxInclusive = null,
                        AllocatedExcludingTax = null,
                        Difference = "",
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
                        TotalAmount = head.total_amount ?? taxInclusive,
                        PayableAmount = taxInclusive,
                        Paid = taxInclusive,
                        AmountExcludingTax = net,
                        ProjectCode = project.project_code,
                        AllocatedTaxInclusive = project.amount,
                        AllocatedExcludingTax = project.net_amount,
                        Difference = "Even",
                        Remark = detail.description,
                        PrintPaperInvoice = head.print_invoice
                    });
                }
            }

            return rows;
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

        private static void WriteAllocateRow(IRow dataRow, AllocateExcelRow item)
        {
            dataRow.CreateCell(0).SetCellValue(item.Rno ?? "");
            dataRow.CreateCell(1).SetCellValue(item.LineNo ?? "");
            dataRow.CreateCell(2).SetCellValue(item.PaymentSubject ?? "");
            dataRow.CreateCell(3).SetCellValue(item.ApplicationDt?.ToString("yyyy-MM-dd") ?? "");
            dataRow.CreateCell(4).SetCellValue(item.Applicant ?? "");
            dataRow.CreateCell(5).SetCellValue(item.Name ?? "");
            dataRow.CreateCell(6).SetCellValue(item.Product ?? "");
            dataRow.CreateCell(7).SetCellValue(item.Responsible ?? "");
            SetDecimalCell(dataRow.CreateCell(8), item.TotalAmount);
            SetDecimalCell(dataRow.CreateCell(9), item.PayableAmount);
            SetDecimalCell(dataRow.CreateCell(10), item.Paid);
            SetDecimalCell(dataRow.CreateCell(11), item.AmountExcludingTax);
            dataRow.CreateCell(12).SetCellValue(item.ProjectCode ?? "");
            SetDecimalCell(dataRow.CreateCell(13), item.AllocatedTaxInclusive);
            SetDecimalCell(dataRow.CreateCell(14), item.AllocatedExcludingTax);
            dataRow.CreateCell(15).SetCellValue(item.Difference ?? "");
            dataRow.CreateCell(16).SetCellValue(item.Remark ?? "");
            dataRow.CreateCell(17).SetCellValue(item.PrintPaperInvoice ?? "");
        }

        private static void SetDecimalCell(ICell cell, decimal? value)
        {
            if (value == null)
            {
                cell.SetCellValue("");
                return;
            }

            cell.SetCellValue((double)value.Value);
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

        /// <summary>
        /// 判斷工號是否在指派清單（分號／逗號分隔）內
        /// </summary>
        private static bool IsAssignedToUser(string assignedCsv, string userId)
        {
            if (string.IsNullOrWhiteSpace(assignedCsv) || string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            string[] parts = assignedCsv.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                if (string.Equals(part.Trim(), userId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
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
