using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Application.CashX;
using ERS.DTO.Print;
using ERS.DTO.Payment;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model.Print;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using static ERS.ERSConsts;
using ERS.Domain.IDomainServices;
using ERS.Entities.Payment;

namespace ERS.DomainServices
{
    public class PrintDomainService : CommonDomainService, IPrintDomainService
    {
        private IRepository<BDForm, Guid> _bdformRepository;
        private ICashDetailRepository _cashdetailRepository;
        private ICashHeadRepository _cashheadRepository;
        private ICashAmountRepository _cashamountRepository;
        private IInvoiceRepository _invoiceRepository;
        private IObjectMapper _objectMapper;
        private IConfiguration _configuration;
        private IApprovalFlowDomainService _ApprovalFlowDomainService;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IBDInvoiceFolderRepository _bdInvoiceFolderRepository;
        private IPmcsPjcodeRepository _PmcsPjcodeRepository;
        private ICashCarrydetailRepository _cashCarrydetailRepository;
        private ICashCarryheadRepository _CashCarryheadRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private IBDVenderRepository _bdvenderRepository;
        private IBDCompanyCategoryRepository _bdcCompanyCategoryRepository;
        private ICashXDomainService _cashXDomainService;
        private IApplicationDomainService _applicationDomainService;
        private IPaymentDomainService _paymentDomainService;
        private ICashPaymentDetailRepository _cashPaymentDetailRepository;
        private ICashPaymentHeadRepository _cashPaymentHeadRepository;

        public PrintDomainService(
            IRepository<BDForm, Guid> bdformRepository,
            ICashHeadRepository cashheadRepository,
            ICashDetailRepository cashdetailRepository,
            ICashAmountRepository cashamountRepository,
            IInvoiceRepository invoiceRepository,
            IObjectMapper objectMapper,
            IConfiguration configuration,
            IEmployeeInfoRepository employeeInfoRepository,
            IApprovalFlowDomainService ApprovalFlowDomainService,
            IBDInvoiceFolderRepository bdInvoiceFolderRepository,
            IPmcsPjcodeRepository pmcsPjcodeRepository,
            ICashCarrydetailRepository cashCarrydetailRepository,
            ICashCarryheadRepository cashCarryheadRepository,
            IApprovalFlowRepository approvalFlowRepository,
            IBDVenderRepository bDVenderRepository,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            ICashXDomainService cashXDomainService,
            IApplicationDomainService applicationDomainService,
            IPaymentDomainService paymentDomainService,
            ICashPaymentDetailRepository cashPaymentDetailRepository,
            ICashPaymentHeadRepository cashPaymentHeadRepository
        )
        {
            _bdformRepository = bdformRepository;
            _cashheadRepository = cashheadRepository;
            _cashdetailRepository = cashdetailRepository;
            _cashamountRepository = cashamountRepository;
            _invoiceRepository = invoiceRepository;
            _objectMapper = objectMapper;
            _configuration = configuration;
            _ApprovalFlowDomainService = ApprovalFlowDomainService;
            _EmployeeInfoRepository = employeeInfoRepository;
            _bdInvoiceFolderRepository = bdInvoiceFolderRepository;
            _PmcsPjcodeRepository = pmcsPjcodeRepository;
            _cashCarrydetailRepository = cashCarrydetailRepository;
            _CashCarryheadRepository = cashCarryheadRepository;
            _ApprovalFlowRepository = approvalFlowRepository;
            _bdvenderRepository = bDVenderRepository;
            _bdcCompanyCategoryRepository = bDCompanyCategoryRepository;
            _cashXDomainService = cashXDomainService;
            _applicationDomainService = applicationDomainService;
            _paymentDomainService = paymentDomainService;
            _cashPaymentDetailRepository = cashPaymentDetailRepository;
            _cashPaymentHeadRepository = cashPaymentHeadRepository;
        }

        public async Task<Result<string>> GetPettyListPrintHtml(UpdatePaymentDto request)
        {
            var result = new Result<string> { status = 2, data = string.Empty };
            if (request == null || string.IsNullOrWhiteSpace(request.sysno) || string.IsNullOrWhiteSpace(request.bank))
            {
                result.message = "Invalid parameters";
                return result;
            }

            // 依照原本 Excel 下載的欄位來源查詢（company/identification/postdate/contnt/Prepared 皆需）
            var query =
                (from t in (await _cashPaymentDetailRepository.WithDetailsAsync())
                 join e in (await _EmployeeInfoRepository.WithDetailsAsync())
                     on t.cuser equals e.emplid
                 join h in (await _cashPaymentHeadRepository.WithDetailsAsync())
                     on t.SysNo equals h.SysNo
                 where t.SysNo == request.sysno && t.Bank == request.bank
                 select new PettyListPrintRowDto
                 {
                     seq = t.Seq,
                     deptid = t.DeptId,
                     payeeid = t.PayeeId,
                     scname = t.ScName,
                     bank = t.Bank,
                     amt = t.Amt,
                     usage = t.Usage,
                     docno = t.DocNo,
                     postdate = t.PostDate,
                     contnt = t.Contnt,
                     identification = t.Identification,
                     payment = t.PostDate,
                     company = t.company,
                     ename = e.name,
                     approveName = h.ApproverName
                 })
                .OrderBy(w => w.docno)
                .ToList();

            if (query == null || query.Count == 0)
            {
                result.message = "No data";
                return result;
            }

            var first = query.First();
            var title = request.bank + L["erspaymentList"];
            var suffix = (request.bank == "中國工商銀行" || request.bank == "中国工商银行") ? "I" : "C";
            var headerName = $"{first.company}-{Convert.ToDateTime(first.payment).ToString("yyyyMMdd")}-{first.identification}{suffix}";
            var totalAmt = query.Sum(x => x.amt);
            var approveName = query.First()?.approveName;

            var html = BuildPettyListBodyHtml(title, headerName, query, totalAmt, approveName);
            result.status = 1;
            result.data = html;
            return result;
        }

        private string BuildPettyListBodyHtml(string title, string headerName, List<PettyListPrintRowDto> rows, decimal totalAmt, string approveName)
        {
            var sb = new StringBuilder();
            sb.Append(@"
            <style>
              body { font-family: 'Times New Roman','Microsoft JhengHei', Arial, sans-serif; font-size: 12px; color: #000; }
              .title { text-align: center; font-weight: bold; font-size: 18px; margin-top: 6px; }
              .subtitle { text-align: center; font-weight: bold; font-size: 14px; margin: 6px 0 10px 0; }
              table { width: 100%; border-collapse: collapse; }
              th, td { border: 1px solid #000; padding: 6px; vertical-align: middle; }
              th { font-weight: bold; }
              .num { text-align: right; }
              .center { text-align: center; }
              .nowrap { white-space: nowrap; }
              td { white-space: normal; overflow-wrap: anywhere; word-break: break-word; }
              td.content { overflow-wrap: anywhere; word-break: break-word; }
              @media print { @page { size: A4 landscape; margin: 10mm; } }
            </style>
            ");
            sb.Append($"<div class='title'>{System.Net.WebUtility.HtmlEncode(title)}</div>");
            sb.Append($"<div class='subtitle'>{System.Net.WebUtility.HtmlEncode(headerName)}</div>");
            sb.Append("<table><thead><tr>");
            sb.Append($"<th style='width:40px;' class='center nowrap'>{L["Seq"]}</th>");
            sb.Append($"<th style='width:100px;' class='center nowrap'>{L["Deptid"]}</th>");
            sb.Append($"<th style='width:80px;' class='center nowrap'>{L["Emplid"]}</th>");
            sb.Append($"<th style='width:100px;' class='center nowrap'>{L["AccountName"]}</th>");
            sb.Append($"<th style='width:120px;' class='center nowrap'>{L["Bankid"]}</th>");
            sb.Append($"<th style='width:100px;' class='center nowrap'>{L["Amount"]}</th>");
            sb.Append($"<th style='width:90px;' class='center nowrap'>{L["Purpose"]}</th>");
            sb.Append($"<th style='width:100px;' class='center nowrap'>{L["Summons"]}</th>");
            sb.Append($"<th style='width:100px;' class='center nowrap'>{L["PostingDate"]}</th>");
            sb.Append($"<th class='center nowrap'>{L["Content"]}</th>");
            sb.Append("</tr></thead><tbody>");

            foreach (var r in rows)
            {
                sb.Append("<tr>");
                sb.Append($"<td class='center'>{System.Net.WebUtility.HtmlEncode(r.seq)}</td>");
                sb.Append($"<td class='center'>{System.Net.WebUtility.HtmlEncode(r.deptid)}</td>");
                sb.Append($"<td class='center'>{System.Net.WebUtility.HtmlEncode(r.payeeid)}</td>");
                sb.Append($"<td>{System.Net.WebUtility.HtmlEncode(r.scname)}</td>");
                sb.Append($"<td class='center'>{System.Net.WebUtility.HtmlEncode(r.bank)}</td>");
                sb.Append($"<td class='num'>{r.amt:N2}</td>");
                sb.Append($"<td class='center'>{System.Net.WebUtility.HtmlEncode(r.usage)}</td>");
                sb.Append($"<td class='center'>{System.Net.WebUtility.HtmlEncode(r.docno)}</td>");
                sb.Append($"<td class='center'>{System.Net.WebUtility.HtmlEncode(r.postdate?.ToString("yyyyMMdd") ?? string.Empty)}</td>");
                sb.Append($"<td class='content'>{System.Net.WebUtility.HtmlEncode(r.contnt)}</td>");
                sb.Append("</tr>");
            }

            sb.Append("<tr>");
            sb.Append($"<td colspan='5' class='center' style='font-weight:bold;'>{System.Net.WebUtility.HtmlEncode(L["PettyListTotal"])}</td>");
            sb.Append($"<td class='num' style='font-weight:bold;'>{totalAmt:N2}</td>");
            sb.Append("<td colspan='4'></td>");
            sb.Append("</tr>");

            sb.Append("</tbody></table>");

            var prepared = rows.FirstOrDefault()?.ename ?? string.Empty;
            sb.Append("<table style='margin-top:18px;'>");
            sb.Append("<tr>");
            sb.Append($"<td style='border:0;'>Approve：{System.Net.WebUtility.HtmlEncode(approveName)} </td>");
            sb.Append("<td style='border:0;'>Review：</td>");
            sb.Append($"<td style='border:0; text-align:right;'>Prepared： {System.Net.WebUtility.HtmlEncode(prepared)}</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append($"<td style='border:0;'>{L["Certigier1"]}</td>");
            sb.Append($"<td style='border:0;'>{L["Certigier2"]}</td>");
            sb.Append($"<td style='border:0; text-align:right;'>{System.Net.WebUtility.HtmlEncode(L["Review"])}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;{System.Net.WebUtility.HtmlEncode(L["ResponsiblePerson"])}</td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            return FormatPrintHtmlResult(sb.ToString());
        }

        /// <summary>
        /// 取得列印共用資料
        /// </summary>
        private async Task<PrintCommonDataModel> GetPrintCommonDataAsync(string rno)
        {
            var model = new PrintCommonDataModel();

            // 確認有該單據
            var head = await _cashheadRepository.GetCashHeadByNo(rno);
            if (head == null)
            {
                return model;
            }

            // 取得申請人基本資料
            EmployeeInfo EmployeeInfos = await _EmployeeInfoRepository.QueryByEmplid(head.cuser);

            // 單據
            model.HeadDto = _objectMapper.Map<CashHead, CashHeadDto>(head);
            // 明細
            model.DetailEntities = await _cashdetailRepository.GetCashDetailsByNo(rno);
            // 發票夾
            model.InvoiceFolders = await _bdInvoiceFolderRepository.GetInvInfoByRno(rno) ?? new List<BDInvoiceFolder>();
            // 明細發票
            model.Invoices = await _invoiceRepository.GetByNoPrint(rno);
            // 簽核流程
            model.SignLogs = await _ApprovalFlowDomainService.GetCurrentApprovalFlowList(rno);
            // 申請人電話
            model.ApplicantPhone = EmployeeInfos?.phone_a ?? string.Empty;

            // 明細(多筆)
            if (model.DetailEntities.Count > 0)
            {
                // 明細
                model.DetailDtos = _objectMapper.Map<List<CashDetail>, List<CashDetailDto>>(model.DetailEntities);
                // 第一筆明細
                model.FirstDetailDto = model.DetailDtos.FirstOrDefault();
            }

            // 總金額
            var amount = await _cashamountRepository.GetCashAmountByNo(rno);
            if (amount != null)
            {
                model.AmountDto = _objectMapper.Map<CashAmount, CashAmountDto>(amount);
            }

            return model;
        }
        /// <summary>
        /// 建立列印模板上下文
        /// </summary>
        private PrintTemplateContext CreateTemplateContext()
        {
            var context = new PrintTemplateContext
            {
                ReadHtml = PrintHtmlDto.PrintTemplateHtml
            };
            context.BodyHtml = context.ReadHtml.Substring(
                context.ReadHtml.IndexOf("<body>") + "<body>".Length,
                context.ReadHtml.IndexOf("</body>") - (context.ReadHtml.IndexOf("<body>") + "<body>".Length)
            );
            context.HtmlContent.Append(context.BodyHtml);
            return context;
        }
        /// <summary>
        /// 格式化列印結果
        /// </summary>
        private string FormatPrintHtmlResult(string html)
        {
            if (string.IsNullOrEmpty(html))
            {
                return string.Empty;
            }

            string formatted = html.Replace("\n", "").Replace("\r", "");
            formatted = Regex.Replace(formatted, @"""(.+?)""", m => "" + m.Groups[1].Value + "");
            return formatted;
        }

        /// <summary>
        /// 列印用數字格式：最多顯示到指定小數位數並移除尾端 0（例如 12.00 -> 12、12.30 -> 12.3）。
        /// </summary>
        private static string FormatPrintNumber(decimal? value, int decimals = 2, bool rightStyle = true)
        {
            if (!value.HasValue)
            {
                return string.Empty;
            }

            if (decimals < 0)
            {
                decimals = 0;
            }

            var format = decimals == 0
                ? "#,0"
                : "#,0." + new string('#', decimals);

            // 數字靠右
            if (rightStyle)
            {
                return $"<span style='display:block;text-align:right;'>{value.Value.ToString(format)}</span>";
            }
            else
            {
                return $"<span>{value.Value.ToString(format)}</span>";
            }
        }

        // 列印查询（分页）
        public async Task<Result<List<PrintDto>>> QueryPagePrint(Request<PrintQueryDto> request, string timeZone)
        {

            Result<List<PrintDto>> result = new Result<List<PrintDto>>();

            // 先获取审批流只获取第一笔，避免出现重复数据
            var approvalList = await _ApprovalFlowRepository.WithDetailsAsync();

            // 使用表连接查询数据
            var query = from cashHead in (await _cashheadRepository.WithDetailsAsync())
                        join bdForm in (await _bdformRepository.WithDetailsAsync())
                            on cashHead.formcode equals bdForm.FormCode into bdFormGroup
                        from bdForm in bdFormGroup.DefaultIfEmpty()
                        let approval = approvalList
                            .Where(a => a.rno == cashHead.rno && a.stepname == FinanceSignType.Finance1.ToValue() && a.status == FormStatus.Approved.ToValue())
                            .FirstOrDefault()
                        where (((!request.data.startdate.HasValue || !request.data.enddate.HasValue) ||
                              (cashHead.cdate != null &&
                               cashHead.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date >= request.data.startdate.Value.Date &&
                               cashHead.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date <= request.data.enddate.Value.Date))
                            && (string.IsNullOrEmpty(request.data.rno) || cashHead.rno == request.data.rno)
                            && (cashHead.status != FormStatus.Temporary.ToValue())
                            && (string.IsNullOrEmpty(request.data.cuser) || (!string.IsNullOrEmpty(cashHead.cuser) && cashHead.cuser.ToUpper() == request.data.cuser.ToUpper()))
                            && (request.data.formcode == null || request.data.formcode.Count == 0 || request.data.formcode.Contains(cashHead.formcode))
                            && (request.data.company == null || request.data.company.Count == 0 || request.data.company.Contains(cashHead.company))
                            && (request.data.status == null || request.data.status.Count == 0 || request.data.status.Contains(cashHead.status))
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
                            bdForm.ApplicationMenuKey,
                            bdForm.SignMenuKey,
                            bdForm.FormName,
                            bdForm.FormNameES,
                            bdForm.FormNameVN,
                            bdForm.FormNameEN,
                            ApproverEmplId = approval == null ? null : approval.approveremplid
                        };

            // 根據簽核人再次過濾
            if (query.Any())
            {
                query = query.WhereIf(!string.IsNullOrEmpty(request.data.aemplid),
                    q => q.ApproverEmplId == request.data.aemplid);
            }

            // 分頁設定
            int pageIndex = request?.pageIndex ?? 1;
            int pageSize = request?.pageSize ?? 10;
            if (pageIndex < 1 || pageSize <= 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }

            var count = query.Count(); // 總數
            var pagedQuery = query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            // AutoMapper 后处理逻辑
            result.data = pagedQuery.Select(q =>
            {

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

                return new PrintDto
                {
                    rno = q.rno,
                    formcode = q.formcode,
                    formname = switchformname,
                    company = q.company,
                    status = q.status,
                    cdate = q.cdate,
                    cuser = q.cuser,
                    cname = q.cname,
                    stepname = q.status,
                    // Fix for the problematic line in the code
                    payment = q.payment != null ? q.payment.ToString() : null,
                    paymentdate = q.paymentdate,
                    apid = (q.status == ERSConsts.FormStatus.Temporary.ToValue() || q.status == ERSConsts.FormStatus.Canceled.ToValue())
                              ? q.ApplicationMenuKey
                              : (q.status == ERSConsts.FormStatus.Rejected.ToValue()
                              ? q.SignMenuKey
                              : q.SignMenuKey),
                };
            }).ToList();
            // 根据 formcode 给每个 PrintDto 的 apid 赋值
            foreach (var printDto in result.data)
            {
                var carryDetail = (await (_cashCarrydetailRepository.WithDetailsAsync())).Where(x => x.rno == printDto.rno).FirstOrDefault();
                if (carryDetail != null)
                {
                    printDto.documentNo = carryDetail.docno;
                }
                var carryHead = (await (_CashCarryheadRepository.WithDetailsAsync())).Where(x => x.Rno == printDto.rno).FirstOrDefault();
                if (carryDetail != null)
                {
                    printDto.postStatus = carryHead.PostStatus;
                }

            }

            result.total = count;

            return result;
        }

        /// <summary>
        /// 一般交际费列印(html)
        /// </summary>
        public async Task<string> EntertainmentExpPrintAsync(string rno, string token)
        {
            string result = "";
            string htmlresult = "";
            var template = CreateTemplateContext();
            StringBuilder html = template.Html;
            StringBuilder htmlcontent = template.HtmlContent;
            // rno 列印資料
            var commonData = await GetPrintCommonDataAsync(rno);
            // CN 不顯示統一編號/TaxId
            bool isCn = false;
            var cnCompanyList = await _bdcCompanyCategoryRepository.QueryCompanyByArea("CN");
            if (commonData.HeadDto != null && cnCompanyList.Contains(commonData.HeadDto.company))
            {
                isCn = true;
            }
            if (commonData.HeadDto != null && commonData.DetailDtos != null && commonData.AmountDto != null)
            {
                // 單據資料
                CashHeadDto chdata = commonData.HeadDto;
                // 明細資料
                List<CashDetailDto> cddata = commonData.DetailDtos;
                // 單據總金額
                CashAmountDto amdata = commonData.AmountDto;
                string phone = commonData.ApplicantPhone;
                List<BDInvoiceFolder> invfolder = commonData.InvoiceFolders;
                // 明細發票
                List<Invoice> invoices = commonData.Invoices;
                var signlogs = commonData.SignLogs;
                //单据标题填充
                string documentheader = L["EntertainmentExpense"];
                string header = "";
                header += @$"<tr>
                                <td>{L["CompanyCode"]}：" + chdata.company + @"</td>" +
                                @$"<td>{L["ExpenseClassNo"]}：" + chdata.dtype + @"</td>" +
                                @"<td>Project Code：" + chdata.projectcode + @"</td>" +
                                @$"<td>{L["RequestNo"]}：" + chdata.rno + @"</td>" +
                            @"</tr>";
                //一般交际费主体content = 费用表格 + 分隔线 + 费用汇总
                //一般交际费单据费用（表格、费用汇总）数据填充
                //费用表格表头
                string taxIdHeaderCell = isCn ? "" : $"<td style='width:60px;'>{L["TaxId"]}</td>";
                string feeheader = @$"<table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                                <tbody>
                                    <tr>
                                        <td style='width:70px;'>{L["ExpenseDate"]}</td>
                                        <td style='width:30px;'>{L["currency"]}</td>
                                        <td style='width:60px;'>{L["expenseamount"]}</td>
                                        <td style='width:60px;'>{L["convertcurrency"]}</td>
                                        <td style='width:70px;'>{L["expensedept"]}</td>
                                        <td style='width:30px;'>{L["entertainobject"]}</td>
                                        <td style='width:50px;'>{L["companyescort"]}</td>
                                        <td style='width:80px;'>{L["remarks"]}</td>
                                        {taxIdHeaderCell}
                                        <td style='width:70px;'>{L["DownloadInvList-InvNo"]}</td>
                                        <td style='width:60px;'>{L["Download-amount-before-tax"]}</td>
                                        <td style='width:60px;'>{L["Business-Tax"]}</td>
                                    </tr>";
                //费用表格数据
                string feecontent = "";
                for (int i = 0; i < cddata.Count; i++)
                {
                    var sellertaxid = "";
                    var invno = "";
                    decimal? amount = 0;
                    decimal? taxamount = 0;
                    if (invoices.Count == 1)
                    {
                        sellertaxid = invoices.FirstOrDefault().sellerTaxId;
                        invno = invoices.FirstOrDefault().invno;
                        amount = invoices.FirstOrDefault().amount;
                        taxamount = invoices.FirstOrDefault().taxamount;
                    }
                    else
                    {
                        var sellerTaxIdParts = new List<string>();
                        var invnoParts = new List<string>();
                        foreach (var inv in invoices)
                        {
                            if (inv.seq != cddata[i].seq)
                                continue;
                            if (!string.IsNullOrEmpty(inv.sellerTaxId))
                                sellerTaxIdParts.Add(inv.sellerTaxId);
                            if (!string.IsNullOrEmpty(inv.invno))
                                invnoParts.Add(inv.invno);
                            amount = inv.amount + amount;
                            taxamount = inv.taxamount + taxamount;
                        }
                        sellertaxid = string.Join(",", sellerTaxIdParts);
                        invno = string.Join(",", invnoParts);
                    }
                    var taxIdCell = isCn ? "" : (@"<td>" + sellertaxid + @"</td>");
                    feecontent += @"<tr><td>" +
                    cddata[i].rdate?.ToString("yyyy/MM/dd") + @"</td>" +
                    @"<td>" + cddata[i].currency + " " + @"</td>" +
                    @"<td>" + FormatPrintNumber(cddata[i].amount1) + @"</td>" +
                    @"<td>" + FormatPrintNumber(cddata[i].baseamt) + @"</td>" +
                    @"<td>" + cddata[i].deptid + @"</td>" + @"<td>" + cddata[i].@object + @"</td>" +
                    @"<td>" + cddata[i].keep + @"</td>" + @"<td>" + cddata[i].summary + @"</td>" +
                    taxIdCell +
                    @"<td>" + invno + @"</td>" +
                    @"<td>" + FormatPrintNumber(amount) + @"</td>" +
                    @"<td>" + FormatPrintNumber(taxamount) +
                    @"</td></tr>";
                }
                string feeendtag = @"</tbody></table>";
                string feetable = feeheader + feecontent + feeendtag;
                //费用汇总
                string feesummary = "";
                string feesummary1 = "";
                feesummary += @$"<tr>
                                    <td>{L["ExpenseAmountCount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.amount, 2, false) + @"</td>" + @"
                                </tr>" +
                                $@"<tr>
                                    <td>{L["ActualPayAmount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + $@"</td>
                                    <td>{L["ActPayment"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + $@"</td>
                                </tr>";
                feesummary1 += @$"<tr>
                                    <td>{L["payeeid"]}：" + chdata.payeeId + @"</td>" +
                                    @$"<td>{L["payeename"]}：" + chdata.payeename + @"</td>" +
                                    @$"<td>{L["Bank"]}：" + chdata.bank + @"</td>" +
                                @"</tr>";
                string summary = feesummary + feesummary1;
                //汇总部分结束
                //一般交际费单据主体内容合并（表格、汇总部分）
                string doccontent = @"<table style='width:85%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
            <tr>
                <td colspan='22'>" + feetable + @"</td>
            </tr>
        </table>
        <table align='center' border='0'>
            <tr style='height: 10px;'></tr>
            <tr>
                <td style='display: flex; justify-content: center;'>
                    <div style='width: 90%; border-width:0px;border-top:1pt solid Black'></div>
                </td>
            </tr>
            <tr style='height: 10px;'></tr>
        </table>
        <table align='center' border='0' style='width:85%;'>
            <tr>
                <td colspan='22'>
                    <table cellspacing='0' cellpadding='0' align='center'>
                        <tbody>" + summary + @"</tbody>
                    </table>
                </td>
            </tr>
        </table>";
                //簽核步驟內容填充
                string signtable = "";
                string signheader = @$"<tr>
                                <td style='width:20px;'>#</td>
                                <td style='width:120px;'>{L["signstep"]}</td>
                                <td style='width:60px;'>{L["signdept"]}</td>
                                <td style='width:80px;'>{L["approvingofficer"]}</td>
                                <td style='width:120px;'>{L["signdate"]}</td>
                                <td style='width:120px;'>{L["signresult"]}</td>
                                <td style='width:180px;'>{L["signopinion"]}</td>
                            </tr>";
                string signcontent = "";
                if (signlogs.data != null)
                {
                    int index = 1;
                    foreach (var item in signlogs.data)
                    {
                        // 如流程到會記一，但還未簽核則不顯示在列印中
                        if (item.stepname == FinanceSignType.Finance1.ToValue() && item.status == FormStatus.PendingApproval.ToValue())
                        {
                            break;
                        }
                        // 待签和未签，不显示签核时间
                        string signDateStr = (item.status == FormStatus.PendingApproval.ToValue() || item.status == FormStatus.FutureApproval.ToValue()) ? string.Empty : item.approvedate?.ToString("yyyy/MM/dd HH:mm:ss");

                        signcontent += @$"<tr>
                            <td>{index}</td>
                                <td>{item.stepname}</td>
                                <td>{item.approverdeptid}</td>
                                <td>{item.approvername}</td>
                                <td>{signDateStr}</td>
                                <td>{item.status}</td>
                                <td>{item.comment}</td>
                            </tr>";
                        index++;
                    }
                }

                signtable = signheader + signcontent;
                //申请人、部门数据填充
                string applyuser = "";
                applyuser += $"{L["applicant"]}：" + chdata.deptid + " " + chdata.cname + " #" + phone;
                //申请日期数据填充
                string applydate = "Request date:" +
                    chdata.cdate.Value.ToString("yyyy/M/d tt HH:mm:ss", new CultureInfo("zh-TW"));
                //替换字典
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("header", header);
                dic.Add("doccontent", doccontent);
                dic.Add("applyuser", applyuser);
                dic.Add("applydate", applydate);
                dic.Add("signtable", signtable);
                dic.Add("documentheader", documentheader);
                foreach (KeyValuePair<string, string> d in dic)
                {
                    //替换数据
                    htmlcontent.Replace(
                        string.Format("${0}$", d.Key),
                        d.Value);
                }
                string s = htmlcontent.ToString();
                s = s.Replace("\n", "");
                s = s.Replace("\r", "");
                s = Regex.Replace(s, @"""(.+?)""", m => "" + m.Groups[1].Value + "");
                html.Append(htmlcontent.ToString());
            }
            htmlresult = FormatPrintHtmlResult(html.ToString());
            return htmlresult;
        }
        /// <summary>
        /// 交际费（餐饮宴客）列印(html)
        /// </summary>
        public async Task<string> CateringGuestsPrintAsync(string rno, string token)
        {
            string result = "";
            string htmlresult = "";
            var template = CreateTemplateContext();
            StringBuilder html = template.Html;
            string readhtml = template.ReadHtml;
            StringBuilder htmlcontent = template.HtmlContent;
            string bodyhtml = template.BodyHtml;
            // 取單號列印資料
            var commonData = await GetPrintCommonDataAsync(rno);
            // CN 不顯示統一編號/TaxId
            bool isCn = false;
            var cnCompanyList = await _bdcCompanyCategoryRepository.QueryCompanyByArea("CN");
            if (commonData.HeadDto != null && cnCompanyList.Contains(commonData.HeadDto.company))
            {
                isCn = true;
            }
            if (commonData.HeadDto != null && commonData.FirstDetailDto != null && commonData.AmountDto != null)
            {
                // 單據
                CashHeadDto chdata = commonData.HeadDto;
                CashDetailDto cddata = commonData.FirstDetailDto;
                // 總金額
                CashAmountDto amdata = commonData.AmountDto;
                string phone = commonData.ApplicantPhone;
                List<BDInvoiceFolder> invfolder = commonData.InvoiceFolders;
                // 明細發票
                List<Invoice> invoices = commonData.Invoices;
                DateTime? invqueryDate = invfolder.FirstOrDefault()?.invdate;
                var signlogs = commonData.SignLogs;
                //单据标题
                string documentheader = L["CateringAndBanqueting"];
                //单据头部信息填充
                string header = "";
                header += @$"<tr>
                                <td>{L["CompanyCode"]}：" + chdata.company + @"</td>" +
                                @$"<td>{L["ExpenseClassNo"]}：" + chdata.dtype + @"</td>" +
                                @"<td>Project Code：" + chdata.projectcode + @"</td>" +
                                @$"<td>{L["RequestNo"]}：" + chdata.rno + @"</td>" +
                            @"</tr>";
                //单据主体内容填充
                /*交际费（餐饮宴客）单据主体内容(doccontent) = 是否取得權責主管核准（approve） + 餐饮宴客时间段（timequantum） +
                宴客明細表格（entertaintable） + 客戶參加人員（clienttable） + 公司參加人員（companytable） + (是否符合我方人數規範 + 费用汇总表格)(feesummary)*/
                string doccontent = "";
                //是否取得權責主管核准
                string approve = "";
                if (chdata.whetherapprove == "Y")
                {
                    approve =
                    @$"<table style='width:80%; margin-inline-start: 10%; margin-top: 10x; margin-bottom: 50px;' align='center' border='0'>
                            <tr>
                                <td colspan='22'>
                                    <table align='center' cellspacing='0' cellpadding='0'>
                                        <tbody>
                                            <tr>
                                                <td>{L["WHETHERAPPROVE0"]}</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </td>
                            </tr>
                        </table>";
                }
                else if (chdata.whetherapprove == "N")
                {
                    approve =
                    @$"<table style='width:80%; margin-inline-start: 10%; margin-top: 10x; margin-bottom: 50px;' align='center' border='0'>
                            <tr>
                                <td colspan='22'>
                                    <table align='center' cellspacing='0' cellpadding='0'>
                                        <tbody>
                                            <tr>
                                                <td>{L["WHETHERAPPROVE1"]}" + chdata.approvereason + @"</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </td>
                            </tr>
                        </table>";
                }
                //發票費用明細
                StringBuilder costquantumtable = new StringBuilder();
                string costquantumTaxIdHeaderCell = isCn ? "" : $"<td>{L["TaxId"]}</td>";
                string costquantumheader = @$"<table style='width:80%; margin-bottom: 15px; margin-inline-start: 10%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
                                                    <tr>
                                                        <td colspan='22'>
                                                            <table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3' align='center' cellspacing='0' border='1'>
                                                                <tbody>
                                                                    <tr>
                                                                        <td>{L["ReimbursementScene"]}</td>
                                                                        <td>{L["ExpenseDate"]}</td>
                                                                        <td>{L["DownloadInvList-InvNo"]}</td>
                                                                        <td>{L["Applyamount"]}</td>
                                                                        <td>{L["Invoice-Amount"]}</td>
                                                                        <td>{L["Invoice-Amount-BeforeTax"]}</td>
                                                                        <td>{L["Business-Tax"]}</td>
                                                                        {costquantumTaxIdHeaderCell}
                                                                    </tr>";
                var sellertaxid = "";
                var invno = "";
                decimal? amount = 0;
                decimal? taxamount = 0;
                if (invoices.Count == 1)
                {
                    sellertaxid = invoices.FirstOrDefault().sellerTaxId;
                    invno = invoices.FirstOrDefault().invno;
                    amount = invoices.FirstOrDefault().amount;
                    taxamount = invoices.FirstOrDefault().taxamount;
                }
                else
                {
                    var sellerTaxIds = new List<string>();
                    var invoiceNos = new List<string>();
                    decimal totalAmount = 0m;
                    decimal totalTaxAmount = 0m;

                    foreach (var inv in invoices.Where(x => x.seq == cddata.seq))
                    {
                        if (!string.IsNullOrEmpty(inv.sellerTaxId))
                        {
                            sellerTaxIds.Add(inv.sellerTaxId);
                        }
                        if (!string.IsNullOrEmpty(inv.invno))
                        {
                            invoiceNos.Add(inv.invno);
                        }
                        totalAmount += (inv.amount ?? 0m);
                        totalTaxAmount += (inv.taxamount ?? 0m);
                    }

                    sellertaxid = string.Join("<br/>", sellerTaxIds);
                    invno = string.Join("<br/>", invoiceNos);
                    amount = totalAmount;
                    taxamount = totalTaxAmount;
                }

                var costquantumTaxIdCell = isCn ? "" : $@"<td>{sellertaxid}</td>";
                string costquantumdata = $@"<tr>
                            <td>{cddata.senarioname}</td>
                            <td>{Convert.ToDateTime(invqueryDate).ToString("yyyy/MM/dd")}</td>
                            <td>{invno}</td>
                            <td>{FormatPrintNumber(cddata.baseamt)}</td>
                            <td>{FormatPrintNumber(cddata.amount)}</td>
                            <td>{FormatPrintNumber(amount)}</td>
                            <td>{FormatPrintNumber(taxamount)}</td>
                            {costquantumTaxIdCell}
                        </tr>";

                string costquantumend = @"</tbody></table></td></tr></table>";

                costquantumtable.Append(costquantumheader);
                costquantumtable.Append(costquantumdata);
                costquantumtable.Append(costquantumend);

                //宴客明細表格
                StringBuilder entertaintable = new StringBuilder();
                //宴客明細标题
                string entertaintitle = @$"<table  style='width:80%; margin-inline-start: 10%;' align='center' border='0'>
                                                <tr>
                                                    <td colspan='22'>
                                                        <table align='center' cellspacing='0' cellpadding='0'>
                                                            <tbody>
                                                                <tr>
                                                                    <td rowspan='5'>{L["banquetdetail"]}：</td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>";
                //宴客明细表头
                string entertainheader = @$"<table style='width:80%; margin-bottom: 15px; margin-inline-start: 10%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
                                                    <tr>
                                                        <td colspan='22'>
                                                            <table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3' align='center' cellspacing='0' border='1'>
                                                                <tbody>
                                                                    <tr>
                                                                        <td>{L["Banquetcustomer"]}</td>
                                                                        <td>{L["Banquetplace"]}</td>
                                                                        <td>{L["expdeptid"]}</td>
                                                                        <td>{L["Banquetdate"]}</td>
                                                                        <td>{L["currency"]}</td>
                                                                    </tr>";
                //宴客明细数据
                string entertaindata = "";
                entertaindata += $@"<tr>
                                    <td>{cddata.@object}</td>
                                    <td>{cddata.treataddress}</td>
                                    <td>{cddata.deptid}</td>
                                    <td>{Convert.ToDateTime(cddata.rdate).ToString("yyyy/MM/dd")}</td>
                                    <td>{cddata.currency}</td>
                                </tr>";
                //宴客明细表尾
                string entertaintag = @"</tbody></table></td></tr></table>";
                //宴客明细表格拼接
                entertaintable.Append(entertaintitle);
                entertaintable.Append(entertainheader);
                entertaintable.Append(entertaindata);
                entertaintable.Append(entertaintag);
                //客户参加人员表格
                StringBuilder clienttable = new StringBuilder();
                string clienttitle = @$"<table style='width:80%; margin-inline-start: 10%;' align='center' border='0'>
                                                <tr>
                                                    <td colspan='22'>
                                                        <table align='center' cellspacing='0' cellpadding='0'>
                                                            <tbody>
                                                                <tr>
                                                                    <td rowspan='5'>{L["Customerparticipants"]}:</td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>";
                string clientheader = @$"<table style='width:80%; margin-bottom: 15px; margin-inline-start: 10%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
                                                <tr>
                                                    <td colspan='22'>
                                                        <table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3' align='center' cellspacing='0' border='1'>
                                                            <tbody>
                                                                <tr>
                                                                    <td>{L["Name/titleOfCustomerTopSupervisor"]}</td>
                                                                    <td>{L["OtherCustomerMembers"]}</td>
                                                                    <td>{L["NumberOfCustomer"]}</td>
                                                                </tr>";
                string clientdata = "";
                clientdata += @$"<tr>
                                        <td>{cddata.custsuperme}</td>
                                        <td>{cddata.otherobject}</td>
                                        <td>{string.Format("{0:#}", cddata.objectsum)}</td>
                                     </tr>";
                string clienttag = @"</tbody></table></td></tr></table>";
                clienttable.Append(clienttitle);
                clienttable.Append(clientheader);
                clienttable.Append(clientdata);
                clienttable.Append(clienttag);
                StringBuilder companytable = new StringBuilder();
                string companytitle = @$"<table style='width:80%; margin-inline-start: 10%;' align='center' border='0'>
                                                <tr>
                                                    <td colspan='22'>
                                                        <table align='center' cellspacing='0' cellpadding='0'>
                                                            <tbody>
                                                                <tr>
                                                                    <td rowspan='5'>{L["Companyparticipants"]}:</td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>";
                string companyheader = @$"<table style='width:80%; margin-bottom: 15px; margin-inline-start: 10%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
                                                <tr>
                                                    <td colspan='22'>
                                                        <table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3' align='center' cellspacing='0' border='1'>
                                                            <tbody>
                                                                <tr>
                                                                    <td>{L["Name/titleOfCompanyTopSupervisor"]}</td>
                                                                    <td>{L["CategoryOfCompanyTopSupervisor"]}</td>
                                                                    <td>{L["othercompanymembers"]}</td>
                                                                    <td>{L["NumberOfCompany"]}</td>
                                                                </tr>";
                string companydata = "";
                string keepcname = (await _EmployeeInfoRepository.QueryByEmplid(cddata.keep)).name;
                companydata += @$"<tr>
                                        <td>{cddata.keep}/{keepcname}</td>
                                        <td>{cddata.keepcategory}</td>
                                        <td>{cddata.otherkeep}</td>
                                        <td>{string.Format("{0:#}", cddata.keepsum)}</td>
                                     </tr>";
                string companytag = @"</tbody></table></td></tr></table>";
                companytable.Append(companytitle);
                companytable.Append(companyheader);
                companytable.Append(companydata);
                companytable.Append(companytag);
                string isaccordnumber = "";//是否符合人数规范
                if (cddata.isaccordnumber == "Y")
                {
                    isaccordnumber = @$"<table style='width:80%; margin-inline-start: 10%;' align='center' border='0'>
                                            <tr>
                                                <td colspan='22'>
                                                    <table align='center' cellspacing='0' cellpadding='0'>
                                                        <tbody>
                                                            <tr>
                                                                <td rowspan='5'>{L["ISACCORDNUMBER0"]}</td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>";
                }
                else if (cddata.isaccordnumber == "N")
                {
                    isaccordnumber = @$"<table style='width:80%; margin-inline-start: 10%;' align='center' border='0'>
                                            <tr>
                                                <td colspan='22'>
                                                    <table align='center' cellspacing='0' cellpadding='0'>
                                                        <tbody>
                                                            <tr>
                                                                <td rowspan='5'>{L["ISACCORDNUMBER1"]}" + $"{cddata.notaccordreason}" + @"</td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>";
                }
                string isaccordcost = "";//是否符合费用规范
                if (cddata.isaccordcost == "Y")
                {
                    isaccordcost = @$"<td>{L["ISACCORDCOST0"]}</td>";
                }
                else if (cddata.isaccordcost == "N")
                {
                    if (cddata.processmethod == "self")
                    {
                        isaccordcost = @$"<td>{L["ISACCORDCOST1"]}{cddata.overbudget}</td>";
                    }
                    else if (cddata.processmethod == "company")
                    {
                        isaccordcost = @$"<td>{L["ISACCORDCOST1"]}{cddata.overbudget}</td>";
                    }
                }
                string feesummary = isaccordnumber + @$"
<table style='width:80%; margin-inline-start: 10%;' align='center' border='0'>
            <tr>
                <td colspan='22'>
                    <table cellspacing='0' cellpadding='0' align='center'>
                        <tbody>
                            <tr>
                                <td>{L["TotalBudgetbyQty"]}：{cddata.currency}{" "}{FormatPrintNumber(cddata.amount2, 2, false)}</td>
                                <td>{L["ActualExpenditure"]}：{cddata.currency}{" "}{FormatPrintNumber(cddata.actualexpense, 2, false)}</td>" +
                            isaccordcost +
                        @$"</tr>
                            <tr>
                                <td>{L["ActualPayAmount"]}：{amdata.currency}{" "}{FormatPrintNumber(cddata.amount, 2, false)}</td>
                            </tr>
                            <tr>
                                <td>{L["payeeid"]}：{chdata.payeeId}</td>
                                <td>{L["payeename"]}：{chdata.payeename}</td>
                                <td>{L["Bank"]}：{chdata.bank}</td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
        </table>";
                doccontent = approve + costquantumtable.ToString() + entertaintable.ToString() + clienttable.ToString() + companytable.ToString() + feesummary;
                //签核表格
                string signtable = "";
                string signheader = @$"<tr>
                                <td style='width:20px;'>#</td>
                                <td style='width:120px;'>{L["signstep"]}</td>
                                <td style='width:60px;'>{L["signdept"]}</td>
                                <td style='width:80px;'>{L["approvingofficer"]}</td>
                                <td style='width:120px;'>{L["signdate"]}</td>
                                <td style='width:120px;'>{L["signresult"]}</td>
                                <td style='width:180px;'>{L["signopinion"]}</td>
                            </tr>";
                string signcontent = "";
                if (signlogs.data != null)
                {
                    int index = 1;
                    foreach (var item in signlogs.data)
                    {
                        // 流程到會記一，但還未簽核則不顯示在列印中
                        if (item.stepname == FinanceSignType.Finance1.ToValue() && item.status == FormStatus.PendingApproval.ToValue())
                        {
                            break;
                        }

                        //待签和未签，不显示签核时间
                        string signDateStr = (item.status == FormStatus.PendingApproval.ToValue() || item.status == FormStatus.FutureApproval.ToValue()) ? string.Empty : item.approvedate?.ToString("yyyy/MM/dd HH:mm:ss");

                        signcontent += @$"<tr>
                            <td>{index}</td>
                                <td>{item.stepname}</td>
                                <td>{item.approverdeptid}</td>
                                <td>{item.approvername}</td>
                                <td>{signDateStr}</td>
                                <td>{item.status}</td>
                                <td>{item.comment}</td>
                            </tr>";
                        index++;
                    }
                }

                signtable = signheader + signcontent;
                //申请人、部门数据
                string applyuser = "";
                applyuser += $"{L["applicant"]}：" + chdata.deptid + " " + chdata.cname + " #" + phone;
                //申请日期数据填充
                string applydate = "Request date:" +
                    chdata.cdate.Value.ToString("yyyy/M/d tt HH:mm:ss", new CultureInfo("zh-TW"));
                //替换字典
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("documentheader", documentheader);
                dic.Add("header", header);
                dic.Add("doccontent", doccontent);
                dic.Add("signtable", signtable);
                dic.Add("applyuser", applyuser);
                dic.Add("applydate", applydate);
                foreach (KeyValuePair<string, string> d in dic)
                {
                    //替换数据
                    htmlcontent.Replace(
                        string.Format("${0}$", d.Key),
                        d.Value);
                }
                html.Append(htmlcontent.ToString());
            }
            htmlresult = FormatPrintHtmlResult(html.ToString());
            //去除body标签内所有内容
            result = readhtml.Replace(bodyhtml, "");
            result = result.Replace("<body>", "<body>" + htmlresult);
            result = result.Replace("\n", "");
            result = result.Replace("\r", "");
            result = Regex.Replace(result, @"""(.+?)""", m => "" + m.Groups[1].Value + "");
            return htmlresult;
        }
        /// <summary>
        /// 一般费用报销列印(html)
        /// </summary>
        public async Task<string> GENCommExpPrintAsync(string rno, string token)
        {
            string htmlresult = "";
            var template = CreateTemplateContext();
            StringBuilder html = template.Html;
            StringBuilder htmlcontent = template.HtmlContent;
            // 取單號列印資料
            var commonData = await GetPrintCommonDataAsync(rno);
            // 是否為 TW 公司
            bool isTw = false;
            // TW 公司列表
            var twCompanyList = await _bdcCompanyCategoryRepository.QueryCompanyByArea("TW");
            if (commonData.HeadDto != null && twCompanyList.Contains(commonData.HeadDto.company))
            {
                isTw = true;
            }
            // 是否為 CN 公司（CN 不顯示統一編號/TaxId）
            bool isCn = false;
            var cnCompanyList = await _bdcCompanyCategoryRepository.QueryCompanyByArea("CN");
            if (commonData.HeadDto != null && cnCompanyList.Contains(commonData.HeadDto.company))
            {
                isCn = true;
            }
            // 明細發票
            List<Invoice> invoices = commonData.Invoices;
            var invoiceBySeq = invoices
                .OrderBy(x => x.seq)
                .ThenBy(x => x.item)
                .GroupBy(x => x.seq)
                .ToDictionary(g => g.Key, g => g.FirstOrDefault());
            //获取签核数据
            if (commonData.HeadDto != null && commonData.DetailDtos != null && commonData.AmountDto != null)
            {
                // 單據
                CashHeadDto chdata = commonData.HeadDto;
                // 明細
                List<CashDetailDto> cddata = commonData.DetailDtos;
                // 總金額
                CashAmountDto amdata = commonData.AmountDto;
                string phone = commonData.ApplicantPhone;
                var signlogs = commonData.SignLogs;
                //单据标题填充
                string documentheader = L["GeneralExpenses"];
                //单据头部信息填充
                string header = "";
                header += @$"<tr>
                                <td>{L["CompanyCode"]}：" + chdata.company + @"</td>" +
                                @$"<td>{L["ExpenseClassNo"]}：" + chdata.dtype + @"</td>" +
                                @"<td>Project Code：" + chdata.projectcode + @"</td>" +
                                @$"<td>{L["RequestNo"]}：" + chdata.rno + @"</td>" +
                            @"</tr>";
                //费用表格数据
                StringBuilder feecontent = new StringBuilder();
                //费用表格表头
                string feeheader = "";
                decimal selfTaxSum = 0;//汇总个人承担税金
                for (int i = 0; i < cddata.Count; i++)
                {
                    if (cddata[i].deptid.StartsWith("[") && cddata[i].deptid.EndsWith("]"))
                    {
                        string taxIdHeaderCell = isCn ? "" : $"<td style='width:60px;'>{L["TaxId"]}</td>";
                        feeheader = @$"<table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                                <tbody>
                                    <tr>
                                        <td style='width:80px;'>{L["ExpenseDate"]}</td>
                                        <td style='width:60px;'>{L["ReimbursementScene"]}</td>
                                        <td style='width:80px;'>{L["Summary"]}</td>
                                        <td style='width:70px;'>{L["expensedept"]}</td>
                                        <td style='width:40px;'>{L["currency"]}</td>
                                        <td style='width:60px;'>{L["Applyamount"]}</td>
                                        <td style='width:70px;'>{L["convertcurrency"]}</td>
                                        {taxIdHeaderCell}
                                        <td style='width:60px;'>{L["DownloadInvList-InvNo"]}</td>
                                        <td style='width:70px;'>{L["Invoice-Amount"]}</td>
                                        <td style='width:60px;'>{L["Business-Tax"]}</td>
                                    </tr>";

                        List<departCost> costData = JsonConvert.DeserializeObject<List<departCost>>(cddata[i].deptid);

                        // 費用發生日期
                        feecontent.Append(@"<tr><td>");
                        feecontent.Append(cddata[i].rdate?.ToString("yyyy/MM/dd"));
                        feecontent.Append(@"</td>");
                        // 報銷場景
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].senarioname ?? "");
                        feecontent.Append(@"</td>");
                        // 報銷場景摘要
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].summary ?? "");
                        feecontent.Append(@"</td>");
                        // 費用歸屬部門
                        feecontent.Append(@"<td>");
                        foreach (var item in costData)
                        {
                            feecontent.Append(@"<span>");
                            feecontent.Append(item.deptId ?? "");
                            feecontent.Append(@"</span><br>");
                        }
                        feecontent.Append(@"</td>");
                        // 幣別
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].currency ?? "" + " ");
                        feecontent.Append(@"</td>");
                        // 申請金額
                        feecontent.Append(@"<td>");
                        foreach (var item in costData)
                        {
                            feecontent.Append(@"<span>");
                            feecontent.Append(isTw
                                ? String.Format("{0:N0}", item.amount)
                                : FormatPrintNumber(item.amount)
                            );
                            feecontent.Append(@"</span><br>");
                        }
                        feecontent.Append(@"</td>");
                        // 折算本位位幣
                        feecontent.Append(@"<td>");
                        foreach (var item in costData)
                        {
                            feecontent.Append(@"<span>");
                            feecontent.Append(isTw
                                ? String.Format("{0:N0}", item.baseamount)
                                : FormatPrintNumber(item.baseamount)
                            );
                            feecontent.Append(@"</span><br>");
                        }
                        feecontent.Append(@"</td>");

                        // 避免該名戲沒有發票造成錯誤
                        var currentInvoice = invoiceBySeq.TryGetValue(cddata[i].seq, out var matchedInvoice)
                            ? matchedInvoice
                            : null;

                        // 統一編號（CN 不顯示）
                        if (!isCn)
                        {
                            feecontent.Append(@"<td>");
                            feecontent.Append(currentInvoice?.sellerTaxId ?? "");
                            feecontent.Append(@"</td>");
                        }
                        // 發票號碼
                        feecontent.Append(@"<td>");
                        if (!commonData.Invoices.IsNullOrEmpty())
                        {
                            if(commonData.Invoices.Where(x => x.seq == cddata[i].seq).ToList().Count == 1)
                            {
                                feecontent.Append(commonData.Invoices.Where(x => x.seq == cddata[i].seq).ToList()[0].invno);
                            } else
                            {
                                feecontent.Append(L["more"]);
                            }
                        }
                        else
                        {
                            feecontent.Append("");
                        }
                        feecontent.Append(@"</td>");
                        // 稅前金額
                        feecontent.Append(@"<td>");
                        //if (currentInvoice?.amount.HasValue == true)
                        //{
                        //    feecontent.Append(isTw
                        //        ? String.Format("{0:N0}", currentInvoice.amount)
                        //        : FormatPrintNumber(currentInvoice.amount)
                        //    );
                        //}
                        feecontent.Append(!commonData.Invoices.IsNullOrEmpty() ? commonData.Invoices.Where(x => x.seq == cddata[i].seq).Sum(x => x.amount) : null);
                        feecontent.Append(@"</td>");
                        // 發票稅金
                        feecontent.Append(@"<td>");
                        //if (currentInvoice?.taxamount.HasValue == true)
                        //{
                        //    feecontent.Append(isTw
                        //        ? String.Format("{0:N0}", currentInvoice.taxamount)
                        //        : FormatPrintNumber(currentInvoice.taxamount)
                        //    );
                        //}
                        feecontent.Append(!commonData.Invoices.IsNullOrEmpty() ? commonData.Invoices.Where(x => x.seq == cddata[i].seq).Sum(x => x.taxamount) : null);
                        feecontent.Append(@"</td></tr>");
                    }
                    else
                    {
                        string taxIdHeaderCell = isCn ? "" : $"<td style='width:60px;'>{L["TaxId"]}</td>";
                        feeheader = @$"<table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                                <tbody>
                                    <tr>
                                        <td style='width:60px;'>{L["ExpenseDate"]}</td>
                                        <td style='width:80px;'>{L["ReimbursementScene"]}</td>
                                        <td style='width:120px;'>{L["Summary"]}</td>
                                        <td style='width:90px;'>{L["expensedept"]}</td>
                                        <td style='width:40px;'>{L["currency"]}</td>
                                        <td style='width:60px;'>{L["Applyamount"]}</td>
                                        <td style='width:70px;'>{L["convertcurrency"]}</td>
                                        {taxIdHeaderCell}
                                        <td style='width:60px;'>{L["DownloadInvList-InvNo"]}</td>
                                        <td style='width:60px;'>{L["Invoice-Amount"]}</td>
                                        <td style='width:60px;'>{L["Business-Tax"]}</td>
                                    </tr>";

                        List<departCost> costData = JsonConvert.DeserializeObject<List<departCost>>(cddata[i].deptid);

                        // 費用發生日期
                        feecontent.Append(@"<tr><td>");
                        feecontent.Append(cddata[i].rdate?.ToString("yyyy/MM/dd"));
                        feecontent.Append(@"</td>");
                        // 報銷場景
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].senarioname);
                        feecontent.Append(@"</td>");
                        // 報銷場景摘要
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].summary);
                        feecontent.Append(@"</td>");
                        // 費用歸屬部門
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].deptid);
                        feecontent.Append(@"</td>");
                        // 幣別
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].currency + " ");
                        feecontent.Append(@"</td>");
                        // 申請金額
                        feecontent.Append(@"<td>");
                        foreach (var item in costData)
                        {
                            feecontent.Append(@"<span>");
                            feecontent.Append(FormatPrintNumber(item.amount));
                            feecontent.Append(@"</span><br>");
                        }
                        feecontent.Append(@"</td>");
                        // 折算本位位幣
                        feecontent.Append(@"<td>");
                        foreach (var item in costData)
                        {
                            feecontent.Append(@"<span>");
                            feecontent.Append(FormatPrintNumber(item.baseamount));
                            feecontent.Append(@"</span><br>");
                        }
                        feecontent.Append(@"</td>");
                        // 統一編號（CN 不顯示）
                        if (!isCn)
                        {
                            feecontent.Append(@"<td>");
                            feecontent.Append(cddata[i].unifycode ?? "");
                            feecontent.Append(@"</td>");
                        }
                        // 發票號碼
                        feecontent.Append(@"<td>");
                        if (!commonData.Invoices.IsNullOrEmpty())
                        {
                            if (commonData.Invoices.Where(x => x.seq == cddata[i].seq).ToList().Count == 1)
                            {
                                feecontent.Append(commonData.Invoices.Where(x => x.seq == cddata[i].seq).ToList()[0].invno);
                            }
                            else
                            {
                                feecontent.Append(L["more"]);
                            }
                        }
                        else
                        {
                            feecontent.Append("");
                        }
                        feecontent.Append(@"</td>");
                        // 稅前金額
                        feecontent.Append(@"<td>");
                        //feecontent.Append(FormatPrintNumber(cddata[i].pretaxamount));
                        feecontent.Append(!commonData.Invoices.IsNullOrEmpty() ? commonData.Invoices.Where(x => x.seq == cddata[i].seq).Sum(x => x.oamount) : null);
                        feecontent.Append(@"</td>");
                        // 發票稅金
                        feecontent.Append(@"<td>");
                        //feecontent.Append(FormatPrintNumber(cddata[i].taxexpense));
                        feecontent.Append(!commonData.Invoices.IsNullOrEmpty() ? commonData.Invoices.Where(x => x.seq == cddata[i].seq).Sum(x => x.taxamount) : null);
                        feecontent.Append(@"</td></tr>");
                    }
                }
                string feeendtag = @"</tbody></table>";
                string feetable = feeheader + feecontent + feeendtag;
                //费用汇总
                string feesummary = "";
                string feesummary1 = "";
                feesummary += @$"<tr>
                                    <td>{L["ReimbursableAmount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.amount, 2, false) + @"</td>" +
                                    @"<td>" + @"</td>
                                </tr>" +
                                $@"<tr>
                                    <td>{L["ActualReimbursableAmount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + @"</td>" +
                                    $@"<td>{L["ActPayment"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + @"</td>" +
                                @"</tr>";
                feesummary1 += @$"<tr>
                                    <td>{L["payeeid"]}：" + chdata.payeeId + @"</td>" +
                                    @$"<td>{L["payeename"]}：" + chdata.payeename + @"</td>" +
                                    @$"<td>{L["Bank"]}：" + chdata.bank + @"</td>" +
                                @"</tr>";
                string summary = feesummary + feesummary1;
                string doccontent = @"<table style='text-align: center; width:85%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
            <tr>
                <td colspan='22'>" + feetable + @"</td>
            </tr>
        </table>
        <table align='center' border='0'>
            <tr style='height: 10px;'></tr>
            <tr>
                <td style='display: flex; justify-content: center;'>
                    <div style='width: 90%; border-width:0px;border-top:2pt solid Black'></div>
                </td>
            </tr>
            <tr style='height: 10px;'></tr>
        </table>
        <table align='center' border='0' style='width:85%;'>
            <tr>
                <td colspan='22'>
                    <table style='border-collapse: separate; border-spacing: 0px 20px;' cellspacing='0' cellpadding='0' align='center'>
                        <tbody>" + summary + @"</tbody>
                    </table>
                </td>
            </tr>
        </table>";
                //簽核步驟內容填充
                string signtable = "";
                string signheader = @$"<tr>
                                <td style='width:20px;'>#</td>
                                <td style='width:120px;'>{L["signstep"]}</td>
                                <td style='width:60px;'>{L["signdept"]}</td>
                                <td style='width:80px;'>{L["approvingofficer"]}</td>
                                <td style='width:120px;'>{L["signdate"]}</td>
                                <td style='width:120px;'>{L["signresult"]}</td>
                                <td style='width:180px;'>{L["signopinion"]}</td>
                            </tr>";
                string signcontent = "";
                if (signlogs.data != null)
                {
                    int index = 1;
                    foreach (var item in signlogs.data)
                    {
                        // 流程到會記一，但還未簽核則不顯示在列印中
                        if (item.stepname == FinanceSignType.Finance1.ToValue() && item.status == FormStatus.PendingApproval.ToValue())
                        {
                            break;
                        }

                        //待签和未签，不显示签核时间
                        string signDateStr = (item.status == FormStatus.PendingApproval.ToValue() || item.status == FormStatus.FutureApproval.ToValue()) ? string.Empty : item.approvedate?.ToString("yyyy/MM/dd HH:mm:ss");

                        signcontent += @$"<tr>
                            <td>{index}</td>
                                <td>{item.stepname}</td>
                                <td>{item.approverdeptid}</td>
                                <td>{item.approvername}</td>
                                <td>{signDateStr}</td>
                                <td>{item.status}</td>
                                <td>{item.comment}</td>
                            </tr>";
                        index++;
                    }
                }
                signtable = signheader + signcontent;
                //申请人、部门数据填充
                string applyuser = "";
                applyuser += $"{L["applicant"]}：" + chdata.deptid + " " + chdata.cname + " #" + phone;
                //申请日期数据填充
                string applydate = "Request date:" +
                    chdata.cdate.Value.ToString("yyyy/M/d tt HH:mm:ss", new CultureInfo("zh-TW"));

                //替换字典
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("header", header);
                dic.Add("doccontent", doccontent);
                dic.Add("applyuser", applyuser);
                dic.Add("applydate", applydate);
                dic.Add("signtable", signtable);
                dic.Add("documentheader", documentheader);
                foreach (KeyValuePair<string, string> d in dic)
                {
                    //替换数据
                    htmlcontent.Replace(
                        string.Format("${0}$", d.Key),
                        d.Value);
                }
                html.Append(htmlcontent.ToString());
            }
            htmlresult = FormatPrintHtmlResult(html.ToString());
            return htmlresult;
        }
        /// <summary>
        /// 預支金列印(html)
        /// </summary>
        public async Task<string> AdvancePaymentPrintAsync(string rno, string token)
        {
            string result = "";
            string htmlresult = "";
            var template = CreateTemplateContext();
            StringBuilder html = template.Html;
            StringBuilder htmlcontent = template.HtmlContent;
            // 取得此單號列印所需的共用資料（DTO、發票、簽核、申請人電話）。
            var commonData = await GetPrintCommonDataAsync(rno);
            var signlogs = commonData.SignLogs;
            // 是否為TW公司
            bool isTw = false;
            var twCompanyList = await _bdcCompanyCategoryRepository.QueryCompanyByArea("TW");
            if (commonData.HeadDto != null && twCompanyList.Contains(commonData.HeadDto.company))
            {
                isTw = true;
            }

            if (commonData.HeadDto != null && commonData.DetailDtos != null && commonData.AmountDto != null)
            {
                // 單據
                CashHeadDto chdata = commonData.HeadDto;
                // 明細
                List<CashDetailDto> cddata = commonData.DetailDtos;
                // 總金額
                CashAmountDto amdata = commonData.AmountDto;
                string phone = commonData.ApplicantPhone;
                //单据标题
                string documentheader = L["AdvancePayment"];
                //单据头部信息
                string header = "";
                header += @$"<tr>
                                <td>{L["CompanyCode"]}：" + chdata.company + @"</td>" +
                                @$"<td>{L["ExpenseClassNo"]}：" + chdata.dtype + @"</td>" +
                                @"<td>Project Code：" + chdata.projectcode + @"</td>" +
                                @$"<td>{L["RequestNo"]}：" + chdata.rno + @"</td>" +
                            @"</tr>";
                //预支金申请单主体内容 = 费用表格 + 分隔线 + 费用汇总
                //费用表格表头 revsdate（预定冲账日期）
                string feeheader = @$"<table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                                <tbody>
                                    <tr>
                                        <td style='width:80px;'>{L["AdvanceDate"]}</td>
                                        <td style='width:80px;'>{L["Summary"]}</td>
                                        <td style='width:60px;'>{L["AdvanceScene"]}</td>
                                        <td style='width:90px;'>{L["ChargeDate"]}</td>
                                        <td style='width:60px;'>{L["PaymentMethod"]}</td>
                                        <td style='width:40px;'>{L["currency"]}</td>
                                        <td style='width:70px;'>{L["Applyamount"]}</td>
                                        <td style='width:70px;'>{L["convertcurrency"]}</td>
                                        <td style='width:100px;'>{L["remarks"]}</td>
                                    </tr>";
                //费用表格数据
                string feecontent = "";
                for (int i = 0; i < cddata.Count; i++)
                {
                    feecontent += @"<tr><td>" + cddata[i].rdate?.ToString("yyyy/MM/dd") + @"</td>" + @"<td>" + cddata[i].summary + @"</td>" + @"<td>" + cddata[i].senarioname + @"</td>" + @"<td>" + cddata[i].revsdate?.ToString("yyyy/MM/dd") + @"</td>" + @"<td>" + cddata[i].payname + @"</td>" + @"<td>" + cddata[i].currency + " " + @"</td>" + @"<td>" + cddata[i].amount1 + @"</td>" + @"<td>" + cddata[i].baseamt + @"</td>" + @"<td>" + cddata[i].remarks + @"</td></tr>";
                }
                string feeendtag = @"</tbody></table>";
                string feetable = feeheader + feecontent + feeendtag;
                //费用汇总
                string feesummary = "";
                string feesummary1 = "";
                feesummary += @$"<tr>
                                    <td>{L["TotalReimbursement"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.amount, 2, false) + @"</td>" +
                                    @"<td></td>" +
                                    $@"<td>{L["ActPayment"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + @"</td>
                                </tr>";
                feesummary1 += @$"<tr>
                                    <td>{L["payeeid"]}：" + chdata.payeeId + @"</td>" +
                                    @$"<td>{L["payeename"]}：" + chdata.payeename + @"</td>" +
                                    @$"<td>{L["Bank"]}：" + chdata.bank + @"</td>" +
                                @"</tr>";
                string summary = feesummary + feesummary1;
                //单据主体内容合并（表格、汇总部分）
                string doccontent = @"<table style='width:85%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
            <tr>
                <td colspan='22'>" + feetable + @"</td>
            </tr>
        </table>
        <table align='center' border='0'>
            <tr style='height: 10px;'></tr>
            <tr>
                <td style='display: flex; justify-content: center;'>
                    <div style='width: 90%; border-width:0px;border-top:1pt solid Black'></div>
                </td>
            </tr>
            <tr style='height: 10px;'></tr>
        </table>
        <table align='center' border='0' style='width:85%;'>
            <tr>
                <td colspan='22'>
                    <table cellspacing='0' style='border-collapse: separate; border-spacing: 0px 20px;' cellpadding='0' align='center'>
                        <tbody>" + summary + @"</tbody>
                    </table>
                </td>
            </tr>
        </table>";
                //簽核步驟內容填充
                string signtable = "";
                string signheader = @$"<tr>
                                <td style='width:20px;'>#</td>
                                <td style='width:120px;'>{L["signstep"]}</td>
                                <td style='width:60px;'>{L["signdept"]}</td>
                                <td style='width:80px;'>{L["approvingofficer"]}</td>
                                <td style='width:120px;'>{L["signdate"]}</td>
                                <td style='width:120px;'>{L["signresult"]}</td>
                                <td style='width:180px;'>{L["signopinion"]}</td>
                            </tr>";
                string signcontent = "";
                if (signlogs.data != null)
                {
                    int index = 1;
                    foreach (var item in signlogs.data)
                    {
                        // 流程到會記一，但還未簽核則不顯示在列印中
                        if (item.stepname == FinanceSignType.Finance1.ToValue() && item.status == FormStatus.PendingApproval.ToValue())
                        {
                            break;
                        }

                        //待签和未签，不显示签核时间
                        string signDateStr = (item.status == FormStatus.PendingApproval.ToValue() || item.status == FormStatus.FutureApproval.ToValue()) ? string.Empty : item.approvedate?.ToString("yyyy/MM/dd HH:mm:ss");

                        signcontent += @$"<tr>
                            <td>{index}</td>
                                <td>{item.stepname}</td>
                                <td>{item.approverdeptid}</td>
                                <td>{item.approvername}</td>
                                <td>{signDateStr}</td>
                                <td>{item.status}</td>
                                <td>{item.comment}</td>
                            </tr>";
                        index++;
                    }
                }
                signtable = signheader + signcontent;
                //申请人、部门数据填充
                string applyuser = "";
                applyuser += $"{L["applicant"]}：" + chdata.deptid + " " + chdata.cname + " #" + phone;
                //申请日期数据填充
                string applydate = "Request date:" +
                    chdata.cdate.Value.ToString("yyyy/M/d tt HH:mm:ss", new CultureInfo("zh-TW"));
                //替换字典
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("header", header);
                dic.Add("doccontent", doccontent);
                dic.Add("applyuser", applyuser);
                dic.Add("applydate", applydate);
                dic.Add("signtable", signtable);
                dic.Add("documentheader", documentheader);
                foreach (KeyValuePair<string, string> d in dic)
                {
                    //替换数据
                    htmlcontent.Replace(
                        string.Format("${0}$", d.Key),
                        d.Value);
                }
                html.Append(htmlcontent.ToString());
            }
            htmlresult = FormatPrintHtmlResult(html.ToString());
            return htmlresult;
        }
        /// <summary>
        /// 批量报销列印（html）
        /// </summary>
        public async Task<string> BatchReimbursementPrintAsync(string rno, string token)
        {
            string htmlresult = "";
            var template = CreateTemplateContext();
            StringBuilder html = template.Html;
            StringBuilder htmlcontent = template.HtmlContent;
            // 取得此單號列印所需的共用資料（DTO、發票、簽核、申請人電話）。
            var commonData = await GetPrintCommonDataAsync(rno);
            if (commonData.HeadDto != null && commonData.DetailDtos != null && commonData.AmountDto != null)
            {
                // 單據
                CashHeadDto chdata = commonData.HeadDto;
                // 是否為 CN 公司（CN 不顯示統一編號/TaxId）
                bool isCn = false;
                var cnCompanyList = await _bdcCompanyCategoryRepository.QueryCompanyByArea("CN");
                if (cnCompanyList.Contains(chdata.company))
                {
                    isCn = true;
                }
                // 明細
                List<CashDetailDto> cddata = commonData.DetailDtos;
                // 總金額
                CashAmountDto amdata = commonData.AmountDto;
                string phone = commonData.ApplicantPhone;
                var signlogs = commonData.SignLogs;
                //单据标题
                string documentheader = L["BatchReimbursement"];
                //单据头部信息填充：公司別、費用簽核項目、ProjectCode、報銷單號
                string header = "";
                header += @$"<tr>
                                <td>{L["CompanyCode"]}：" + chdata.company + @"</td>" +
                                @$"<td>{L["ExpenseClassNo"]}：" + chdata.dtype + @"</td>" +
                                @"<td>Project Code：" + chdata.projectcode + @"</td>" +
                                @$"<td>{L["RequestNo"]}：" + chdata.rno + @"</td>" +
                            @"</tr>";
                //费用表格表头：費用發生日期、受款人工號、受款人名稱、報銷情景、銀行名稱、摘要、費用歸屬部門、幣別、申請金額、折算本位幣
                string feeheader = @$"<table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                                <tbody>
                                    <tr>
                                        <td style='width:90px;'>{L["ExpenseDate"]}</td>
                                        <td style='width:70px;'>{L["payeeid"]}</td>
                                        <td style='width:40px;'>{L["payeename"]}</td>
                                        <td style='width:60px;'>{L["ReimbursementScene"]}</td>
                                        <td style='width:60px;'>{L["Bank"]}</td>
                                        <td style='width:70px;'>{L["Summary"]}</td>
                                        <td style='width:70px;'>{L["expensedept"]}</td>
                                        <td style='width:30px;'>{L["currency"]}</td>
                                        <td style='width:60px;'>{L["Applyamount"]}</td>
                                        <td style='width:70px;'>{L["convertcurrency"]}</td>
                                        <td style='width:70px;'>{L["PersonalTaxLiability"]}</td>
                                        <td style='width:70px;'>{L["ActualExpenseAmount"]}</td>
                                    </tr>";
                //费用表格数据
                string feecontent = "";
                for (int i = 0; i < cddata.Count; i++)
                {
                    feecontent += @"<tr><td>" + cddata[i].rdate?.ToString("yyyy/MM/dd") + @"</td>" +
                                @"<td>" + cddata[i].payeeid + @"</td>" +
                                @"<td>" + cddata[i].payeename + @"</td>" +
                                @"<td>" + cddata[i].senarioname + @"</td>" +
                                @"<td>" + cddata[i].bank + @"</td>" +
                                @"<td>" + cddata[i].summary + @"</td>" +
                                @"<td>" + cddata[i].deptid + @"</td>" +
                                @"<td>" + cddata[i].currency + " " + @"</td>" +
                                @"<td>" + FormatPrintNumber(cddata[i].amount1) + @"</td>" +
                                @"<td>" + FormatPrintNumber(cddata[i].baseamt) +
                                @"<td>" + FormatPrintNumber(cddata[i].taxloss) + @"</td>" +
                                @"<td>" + FormatPrintNumber(cddata[i].amount) +
                                @"</td></tr>";
                }
                string feeendtag = @"</tbody></table>";
                string feetable = feeheader + feecontent + feeendtag;
                //费用汇总
                string feesummary = "";
                string feesummary1 = "";
                //wei標記了此處
                feesummary += @$"<tr>
                                    <td>{L["ActualExpenseAmount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.amount, 2, false) + @"</td>"
                                     + @"</tr>"
                                     +
                                $@"<tr><td>
                                </td></tr>";
                feesummary1 += @$"<tr>
                                    <td>{L["ActualReimbursableAmount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + @"</td>" +
                                    @$"<td>{L["ActPayment"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + @"</td>" +
                                @"</tr>";
                string summary = feesummary + feesummary1;
                string doccontent = @"<table style='width:85%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
            <tr>
                <td colspan='22'>" + feetable + @"</td>
            </tr>
        </table>
        <table align='center' border='0'>
            <tr style='height: 10px;'></tr>
            <tr>
                <td style='display: flex; justify-content: center;'>
                    <div style='width: 90%; border-width:0px;border-top:1pt solid Black'></div>
                </td>
            </tr>
            <tr style='height: 10px;'></tr>
        </table>
        <table align='center' border='0' style='width:85%;'>
            <tr>
                <td colspan='22'>
                    <table style='border-collapse: separate; border-spacing: 0px 15px;' cellspacing='0' cellpadding='0' align='center'>
                        <tbody>" + summary + @"</tbody>
                    </table>
                </td>
            </tr>
        </table>";
                //簽核步驟內容填充
                string signtable = "";
                string signheader = @$"<tr>
                                <td style='width:20px;'>#</td>
                                <td style='width:120px;'>{L["signstep"]}</td>
                                <td style='width:60px;'>{L["signdept"]}</td>
                                <td style='width:80px;'>{L["approvingofficer"]}</td>
                                <td style='width:120px;'>{L["signdate"]}</td>
                                <td style='width:120px;'>{L["signresult"]}</td>
                                <td style='width:180px;'>{L["signopinion"]}</td>
                            </tr>";
                string signcontent = "";
                if (signlogs.data != null)
                {
                    int index = 1;
                    foreach (var item in signlogs.data)
                    {
                        // 流程到會記一，但還未簽核則不顯示在列印中
                        if (item.stepname == FinanceSignType.Finance1.ToValue() && item.status == FormStatus.PendingApproval.ToValue())
                        {
                            break;
                        }

                        //待签和未签，不显示签核时间
                        string signDateStr = (item.status == FormStatus.PendingApproval.ToValue() || item.status == FormStatus.FutureApproval.ToValue()) ? string.Empty : item.approvedate?.ToString("yyyy/MM/dd HH:mm:ss");

                        signcontent += @$"<tr>
                            <td>{index}</td>
                                <td>{item.stepname}</td>
                                <td>{item.approverdeptid}</td>
                                <td>{item.approvername}</td>
                                <td>{signDateStr}</td>
                                <td>{item.status}</td>
                                <td>{item.comment}</td>
                            </tr>";
                        index++;
                    }
                }
                signtable = signheader + signcontent;
                //申请人、部门数据填充
                string applyuser = "";
                applyuser += $"{L["applicant"]}：" + chdata.deptid + " " + chdata.cname + " #" + phone;
                //申请日期数据填充
                string applydate = "Request date:" +
                    chdata.cdate.Value.ToString("yyyy/M/d tt HH:mm:ss", new CultureInfo("zh-TW"));
                //替换字典
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("header", header);
                dic.Add("doccontent", doccontent);
                dic.Add("applyuser", applyuser);
                dic.Add("applydate", applydate);
                dic.Add("signtable", signtable);
                dic.Add("documentheader", documentheader);
                foreach (KeyValuePair<string, string> d in dic)
                {
                    //替换数据
                    htmlcontent.Replace(
                        string.Format("${0}$", d.Key),
                        d.Value);
                }
                html.Append(htmlcontent.ToString());
            }
            htmlresult = FormatPrintHtmlResult(html.ToString());
            return htmlresult;
        }
        /// <summary>
        /// 返台会议单据列印
        /// </summary>
        public async Task<string> ReturnTaiwanMeetingPrint(string rno, string token)
        {
            string htmlresult = "";
            var template = CreateTemplateContext();
            StringBuilder html = template.Html;
            StringBuilder htmlcontent = template.HtmlContent;
            // 取單號列印資料
            var commonData = await GetPrintCommonDataAsync(rno);
            var signlogs = commonData.SignLogs;

            if (commonData.HeadDto != null && commonData.DetailDtos.Count > 0 && commonData.AmountDto != null)
            {
                // 單據
                CashHeadDto chdata = commonData.HeadDto;
                // 明細
                List<CashDetailDto> cddata = commonData.DetailDtos;
                // 總金額
                CashAmountDto amdata = commonData.AmountDto;
                string phone = commonData.ApplicantPhone;

                //单据标题
                string documentheader = L["Print-ReurnTaiwanMeeting"];
                //单据头部信息填充
                string header = "";
                header += @$"<tr>
                                    <td>{L["CompanyCode"]}：" + chdata.company + @"</td>" +
                                @$"<td>{L["ExpenseClassNo"]}：" + chdata.dtype + @"</td>" +
                                @"<td>Project Code：" + chdata.projectcode + @"</td>" +
                                @$"<td>{L["RequestNo"]}：" + chdata.rno + @"</td>" +
                            @"</tr>";
                //费用表格表头
                string feeheader = "";
                //费用表格数据
                StringBuilder feecontent = new StringBuilder();
                feeheader = @$"<table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                                    <tbody>
                                        <tr>
                                            <td style='width:90px;'>{L["ExpenseDate"]}</td>
                                            <td style='width:80px;'>{L["ReimbursementScene"]}</td>
                                            <td style='width:120px;'>{L["Summary"]}</td>
                                            <td style='width:70px;'>{L["expensedept"]}</td>
                                            <td style='width:40px;'>{L["currency"]}</td>
                                            <td style='width:80px;'>{L["Applyamount"]}</td>
                                            <td style='width:80px;'>{L["convertcurrency"]}</td>
                                            <td style='width:70px;'>{L["PersonalTaxLiability"]}</td>
                                            <td style='width:70px;'>{L["ActualExpenseAmount"]}</td>
                                        </tr>";
                for (int i = 0; i < cddata.Count; i++)
                {
                    feecontent.Append(@"<tr><td>");
                    feecontent.Append(cddata[i].rdate?.ToString("yyyy/MM/dd"));
                    feecontent.Append(@"</td>");
                    feecontent.Append(@"<td>");
                    feecontent.Append(cddata[i].senarioname);
                    feecontent.Append(@"</td>");
                    feecontent.Append(@"<td>");
                    feecontent.Append(cddata[i].summary);
                    feecontent.Append(@"</td>");
                    feecontent.Append(@"<td>");
                    feecontent.Append(cddata[i].deptid);
                    feecontent.Append(@"</td>");
                    feecontent.Append(@"<td>");
                    feecontent.Append(cddata[i].currency + " ");
                    feecontent.Append(@"</td>");
                    feecontent.Append(@"<td>");
                    feecontent.Append(FormatPrintNumber(cddata[i].amount1));
                    feecontent.Append(@"</td>");
                    feecontent.Append(@"<td>");
                    feecontent.Append(FormatPrintNumber(cddata[i].baseamt));
                    feecontent.Append(@"</td>");
                    feecontent.Append(@"<td>");
                    feecontent.Append(FormatPrintNumber(cddata[i].baseamt - cddata[i].amount));
                    feecontent.Append(@"</td>");
                    feecontent.Append(@"<td>");
                    feecontent.Append(FormatPrintNumber(cddata[i].amount));
                    feecontent.Append(@"</td></tr>");
                }
                string feeendtag = @"</tbody></table>";
                string feetable = feeheader + feecontent + feeendtag;
                //费用汇总
                string feesummary = "";
                string feesummary1 = "";
                feesummary += @$"<tr>
                                        <td>{L["ExpenseAmountCount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.amount, 2, false) + @"</td>" + @"</td>
                                    </tr>" +
                                $@"<tr>
                                        <td>{L["ActualReimbursableAmount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + $@"</td>" +
                                    $@"<td>{L["PersonalTaxLiability"]}" + amdata.currency + " " + FormatPrintNumber(amdata.amount - amdata.actamt, 2, false) +
                                    $@"<td>{L["ActPayment"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + @"</td>
                                    </tr>";
                feesummary1 += @$"<tr>
                                        <td>{L["payeeid"]}：" + chdata.payeeId + @"</td>" +
                                    @$"<td>{L["payeename"]}：" + chdata.payeename + @"</td>" +
                                    @$"<td>{L["Bank"]}：" + chdata.bank + @"</td>" +
                                @"</tr>";
                string summary = feesummary + feesummary1;
                string doccontent = @"<table style='text-align: center; width:85%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
                <tr>
                    <td colspan='22'>" + feetable + @"</td>
                </tr>
            </table>
            <table align='center' border='0'>
                <tr style='height: 10px;'></tr>
                <tr>
                    <td style='display: flex; justify-content: center;'>
                        <div style='width: 90%; border-width:0px;border-top:2pt solid Black'></div>
                    </td>
                </tr>
                <tr style='height: 10px;'></tr>
            </table>
            <table align='center' border='0' style='width:85%;'>
                <tr>
                    <td colspan='22'>
                        <table style='border-collapse: separate; border-spacing: 0px 20px;' cellspacing='0' cellpadding='0' align='center'>
                            <tbody>" + summary + @"</tbody>
                        </table>
                    </td>
                </tr>
            </table>";
                //簽核步驟內容填充
                string signtable = "";
                string signheader = @$"<tr>
                                    <td style='width:20px;'>#</td>
                                    <td style='width:120px;'>{L["signstep"]}</td>
                                    <td style='width:60px;'>{L["signdept"]}</td>
                                    <td style='width:80px;'>{L["approvingofficer"]}</td>
                                    <td style='width:120px;'>{L["signdate"]}</td>
                                    <td style='width:120px;'>{L["signresult"]}</td>
                                    <td style='width:180px;'>{L["signopinion"]}</td>
                                </tr>";
                string signcontent = "";
                if (signlogs.data != null)
                {
                    int index = 1;
                    foreach (var item in signlogs.data)
                    {
                        // 流程到會記一，但還未簽核則不顯示在列印中
                        if (item.stepname == FinanceSignType.Finance1.ToValue() && item.status == FormStatus.PendingApproval.ToValue())
                        {
                            break;
                        }

                        //待签和未签，不显示签核时间
                        string signDateStr = (item.status == FormStatus.PendingApproval.ToValue() || item.status == FormStatus.FutureApproval.ToValue()) ? string.Empty : item.approvedate?.ToString("yyyy/MM/dd HH:mm:ss");

                        signcontent += @$"<tr>
                            <td>{index}</td>
                                <td>{item.stepname}</td>
                                <td>{item.approverdeptid}</td>
                                <td>{item.approvername}</td>
                                <td>{signDateStr}</td>
                                <td>{item.status}</td>
                                <td>{item.comment}</td>
                            </tr>";
                        index++;
                    }
                }

                signtable = signheader + signcontent;
                //申请人、部门数据填充
                string applyuser = "";
                applyuser += $"{L["applicant"]}：" + chdata.deptid + " " + chdata.cname + " #" + phone;
                //申请日期数据填充
                string applydate = "Request date:" +
                    chdata.cdate.Value.ToString("yyyy/M/d tt HH:mm:ss", new CultureInfo("zh-TW"));
                //替换字典
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("header", header);
                dic.Add("doccontent", doccontent);
                dic.Add("applyuser", applyuser);
                dic.Add("applydate", applydate);
                dic.Add("signtable", signtable);
                dic.Add("documentheader", documentheader);
                foreach (KeyValuePair<string, string> d in dic)
                {
                    //替换数据
                    htmlcontent.Replace(
                        string.Format("${0}$", d.Key),
                        d.Value);
                }
                html.Append(htmlcontent.ToString());
            }
            htmlresult = FormatPrintHtmlResult(html.ToString());
            return htmlresult;
        }
        /// <summary>
        /// 薪資請款列印
        /// </summary>
        public async Task<string> PayrollRequestPrintAsync(string rno, string token)
        {
            string htmlresult = "";
            var template = CreateTemplateContext();
            StringBuilder html = template.Html;
            string readhtml = template.ReadHtml;
            StringBuilder htmlcontent = template.HtmlContent;
            string bodyhtml = template.BodyHtml;
            // 取得此單號列印所需的共用資料（DTO、發票、簽核、申請人電話）
            var commonData = await GetPrintCommonDataAsync(rno);
            if (commonData.HeadDto != null && commonData.DetailDtos != null && commonData.AmountDto != null)
            {
                // 單頭資料（公司別、申請人、單號等）。
                CashHeadDto chdata = commonData.HeadDto;
                // 單身明細資料（費用項目明細）。
                List<CashDetailDto> cddata = commonData.DetailDtos;
                // 金額彙總資料（可報銷金額、實際支付金額）。
                CashAmountDto amdata = commonData.AmountDto;
                string phone = commonData.ApplicantPhone;
                var signlogs = commonData.SignLogs;
                //单据标题
                string documentheader = L["PayrollRequest"];
                //单据头部信息填充：公司別、費用簽核項目、ProjectCode、報銷單號
                string header = "";
                header += @$"<tr>
                                <td>{L["CompanyCode"]}：" + chdata.company + @"</td>" +
                                @$"<td>{L["ExpenseClassNo"]}：" + chdata.dtype + @"</td>" +
                                @"<td>Project Code：" + chdata.projectcode + @"</td>" +
                                @$"<td>{L["RequestNo"]}：" + chdata.rno + @"</td>" +
                            @"</tr>";
                //费用表格表头：companycode、報銷情景（detail的expname）、需款日期、銀行、請款方式、幣別、報銷金額、摘要（detail的remarks）
                string feeheader = @$"<table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                                <tbody>
                                    <tr>
                                        <td style='width:30px;'>{L["CashX-CompanyCode"]}</td>
                                        <td style='width:80px;'>{L["CashX-Print-ExpName"]}</td>
                                        <td style='width:80px;'>{L["CashX-ExpenseDate"]}</td>
                                        <td style='width:70px;'>{L["CashX-SalaryPeriod"]}</td>
                                        <td style='width:60px;'>{L["CashX-Print-Bank"]}</td>
                                        <td style='width:60px;'>{L["PaymentMethod"]}</td>
                                        <td style='width:30px;'>{L["currency"]}</td>
                                        <td style='width:60px; text-align:right;' >{L["Applyamount"]}</td>
                                        <td style='width:60px; text-align:right;' >{L["CashX-Payamount"]}</td>
                                        <td style='width:90px;'>{L["Summary"]}</td>
                                    </tr>";
                //费用表格数据
                string feecontent = "";
                for (int i = 0; i < cddata.Count; i++)
                {
                    string generatedSummary = cddata[i].remarks;
                    SummaryInfoDto summaryInfo = new SummaryInfoDto
                    {
                        summary = cddata[i].summary,
                        payname = cddata[i].payname,
                        company = chdata.company,
                        companycode = cddata[i].companycode,
                        feeDate = cddata[i].rdate?.ToString("yyyy/MM/dd"),
                        scenarioTypeName = cddata[i].senarioname,
                        digest = cddata[i].remarks
                    };
                    var summaryResult = await _cashXDomainService.GenerateSummary(summaryInfo);
                    if (!string.IsNullOrWhiteSpace(summaryResult?.data))
                    {
                        generatedSummary = summaryResult.data;
                    }

                    feecontent += @"<tr><td>" + cddata[i].companycode + @"</td>" +
                                @"<td>" + cddata[i].senarioname + @"</td>" +
                                @"<td>" + Convert.ToDateTime(cddata[i].rdate).ToString("yyyy/MM/dd") + @"</td>" +
                                 @"<td>" + cddata[i].summary + @"</td>" +
                                @"<td>" + cddata[i].bank + @"</td>" +
                                @"<td>" + cddata[i].payname + @"</td>" +
                                @"<td>" + cddata[i].currency + " " + @"</td>" +
                                @"<td style='text-align:right;' >" + FormatPrintNumber(cddata[i].amount1) + @"</td>" +
                                @"<td style='text-align:right;' >" + FormatPrintNumber(cddata[i].baseamt) + @"</td>" +
                                @"<td>" + generatedSummary +
                                @"</td></tr>";
                }
                string feeendtag = @"</tbody></table>";
                string feetable = feeheader + feecontent + feeendtag;
                //费用汇总
                string feesummary = "";
                feesummary += @$"<tr>
                                    <td>{L["CashX-Print-Amount"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.amount, 2, false) + @"</td>" +
                                    @$"<td>{L["CashX-Print-Actamt"]}：" + amdata.currency + " " + FormatPrintNumber(amdata.actamt, 2, false) + @"</td>" +
                                @"</tr>";
                string summary = feesummary;
                string doccontent = @"<table style='width:85%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
            <tr>
                <td colspan='22'>" + feetable + @"</td>
            </tr>
        </table>
        <table align='center' border='0'>
            <tr style='height: 10px;'></tr>
            <tr>
                <td style='display: flex; justify-content: center;'>
                    <div style='width: 90%; border-width:0px;border-top:1pt solid Black'></div>
                </td>
            </tr>
            <tr style='height: 10px;'></tr>
        </table>
        <table align='center' border='0' style='width:85%;'>
            <tr>
                <td colspan='22'>
                    <table style='border-collapse: separate; border-spacing: 0px 15px;' cellspacing='0' cellpadding='0' align='center'>
                        <tbody>" + summary + @"</tbody>
                    </table>
                </td>
            </tr>
        </table>";
                //簽核步驟內容填充
                string signtable = "";
                string signheader = @$"<tr>
                                <td style='width:20px;'>#</td>
                                <td style='width:120px;'>{L["signstep"]}</td>
                                <td style='width:60px;'>{L["signdept"]}</td>
                                <td style='width:80px;'>{L["approvingofficer"]}</td>
                                <td style='width:120px;'>{L["signdate"]}</td>
                                <td style='width:120px;'>{L["signresult"]}</td>
                                <td style='width:180px;'>{L["signopinion"]}</td>
                            </tr>";
                string signcontent = "";
                if (signlogs.data != null)
                {
                    int index = 1;
                    foreach (var item in signlogs.data)
                    {
                        // 流程到會記一，但還未簽核則不顯示在列印中
                        if (item.stepname == FinanceSignType.Finance1.ToValue() && item.status == FormStatus.PendingApproval.ToValue())
                        {
                            break;
                        }

                        //待签和未签，不显示签核时间
                        string signDateStr = (item.status == FormStatus.PendingApproval.ToValue() || item.status == FormStatus.FutureApproval.ToValue()) ? string.Empty : item.approvedate?.ToString("yyyy/MM/dd HH:mm:ss");

                        signcontent += @$"<tr>
                            <td>{index}</td>
                                <td>{item.stepname}</td>
                                <td>{item.approverdeptid}</td>
                                <td>{item.approvername}</td>
                                <td>{signDateStr}</td>
                                <td>{item.status}</td>
                                <td>{item.comment}</td>
                            </tr>";
                        index++;
                    }
                }
                signtable = signheader + signcontent;
                //申请人、部门数据填充
                string applyuser = "";
                applyuser += $"{L["applicant"]}：" + chdata.deptid + " " + chdata.cname + " #" + phone;
                //申请日期数据填充
                string applydate = "Request date:" +
                    chdata.cdate.Value.ToString("yyyy/M/d tt HH:mm:ss", new CultureInfo("zh-TW"));
                //替换字典
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("header", header);
                dic.Add("doccontent", doccontent);
                dic.Add("applyuser", applyuser);
                dic.Add("applydate", applydate);
                dic.Add("signtable", signtable);
                dic.Add("documentheader", documentheader);
                foreach (KeyValuePair<string, string> d in dic)
                {
                    //替换数据
                    htmlcontent.Replace(
                        string.Format("${0}$", d.Key),
                        d.Value);
                }
                html.Append(htmlcontent.ToString());
            }
            htmlresult = FormatPrintHtmlResult(html.ToString());
            return htmlresult;
        }

        /// <summary>
        /// 廠商與總務報銷(html)
        /// </summary>
        public async Task<string> CashFivePrintAsync(string rno, string token)
        {
            string htmlresult = "";
            var template = CreateTemplateContext();
            StringBuilder html = template.Html;
            StringBuilder htmlcontent = template.HtmlContent;

            // 取單號列印資料
            var commonData = await GetPrintCommonDataAsync(rno);
            if (commonData.HeadDto != null && commonData.DetailDtos != null && commonData.AmountDto != null)
            {
                // 單據
                CashHeadDto chdata = commonData.HeadDto;
                // 是否為 CN 公司（CN 不顯示統一編號/TaxId）
                bool isCn = false;
                var cnCompanyList = await _bdcCompanyCategoryRepository.QueryCompanyByArea("CN");
                if (cnCompanyList.Contains(chdata.company))
                {
                    isCn = true;
                }
                // 明細
                List<CashDetailDto> cddata = commonData.DetailDtos;

                // 手動設定欄位 projectcode
                foreach (var cd in cddata)
                {
                    var originalDetail = commonData.DetailEntities.FirstOrDefault(x => x.Id == cd.Id);
                    if (originalDetail.projectcode != null)
                    {
                        var pjCode = await _PmcsPjcodeRepository.QueryPjcodeForDto(originalDetail.projectcode);
                        cd.vendorCode = pjCode.code;
                        cd.vendorCodeName = pjCode.description;
                    }
                    else
                    {
                        cd.vendorCode = "";
                        cd.vendorCodeName = "";
                    }
                }
                // 總金額
                CashAmountDto amdata = commonData.AmountDto;
                EmployeeInfo phone = commonData.EmployeeInfos.FirstOrDefault(w => w.name == chdata.cname);
                var signlogs = commonData.SignLogs;

                // 單據標題
                string documentheader = L["ManufacturerReimbursement"];

                // 單據基本資料
                string header = "";
                header += @$"<tr>
                                <td>{L["CompanyCode"]}：" + chdata.company + @"</td>" +
                                @$"<td>{L["ExpenseClassNo"]}：" + chdata.dtype + @"</td>" +
                                @$"<td>{L["RequestNo"]}：" + chdata.rno + @"</td>" +
                            @"</tr>";

                var paymentDateText = chdata.paymentdate.HasValue
                    ? chdata.paymentdate.Value.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)
                    : string.Empty;

                // 廠商資訊
                if (chdata.expensetype == ERSConsts.CASH5_vendor && !string.IsNullOrEmpty(chdata.vendor))
                {
                    var vendorData = (await _bdvenderRepository.WithDetailsAsync()).Where(w => w.VenderCode == chdata.vendor).FirstOrDefault();
                    if (vendorData != null)
                    {
                        var vendorTaxIdCell = isCn ? "" : (@$"<td>{L["TaxId"]}：" + vendorData.UnifyCode + @"</td>");
                        header += @$"<tr>
                                {vendorTaxIdCell}
                                <td>{L["PaymentMail-Payment"]}：{paymentDateText}</td>
                                <td>Vendor Code：{chdata.vendor}</td>
                                <td>{L["ManufacturerName"]}：{vendorData.VenderName}</td>
                           </tr>";
                    }
                }
                else
                {
                    var vendorTaxIdCell = isCn ? "" : (@$"<td>{L["TaxId"]}：" + string.Empty + @"</td>");
                    header += @$"<tr>
                        {vendorTaxIdCell}
                        <td>{L["PaymentMail-Payment"]}：{paymentDateText}</td>
                        <td>Vendor Code：{string.Empty}</td>
                        <td>{L["ManufacturerName"]}：{string.Empty}</td>
                   </tr>";
                }

                // 費用
                StringBuilder feecontent = new StringBuilder();
                string feeheader = "";
                for (int i = 0; i < cddata.Count; i++)
                {
                    if (cddata[i].deptid.StartsWith("[") && cddata[i].deptid.EndsWith("]"))
                    {
                        string taxIdHeaderCell = isCn ? "" : $"<td style='width:50px;'>{L["TaxId"]}</td>";
                        feeheader = @$"<table style='border-collapse: collapse; border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                            <tbody>
                                <tr>
                                    <td style='width:50px;'>{L["ReimbursementScene"]}</td>
                                    <td style='width:45px;'>{L["expdeptid"]}</td>
                                    {taxIdHeaderCell}
                                    <td style='width:70px;'>{L["Summary"]}</td>
                                    <td style='width:60px;'>{L["Report-ID"]}</td>
                                    <td style='width:50px;'>{L["DownloadInvList-InvNo"]}</td>
                                    <td style='width:60px;'>{L["ExpenseDate"]}</td>
                                    <td style='width:60px;'>{L["Invoice-Amount-BeforeTax"]}</td>
                                    <td style='width:40px;'>{L["Business-Tax"]}</td>
                                    <td style='width:60px;'>{L["Total-TaxFees"]}</td>
                                    <td style='width:40px;'>{L["Taxbase"]}</td>
                                    <td style='width:40px;'>{L["col.exchange-rate"]}</td>
                                    <td style='width:50px;'>{L["Project Code"]}</td>
                                </tr>";

                        List<departCost> costData = JsonConvert.DeserializeObject<List<departCost>>(cddata[i].deptid);

                        // 報銷情景
                        feecontent.Append(@"<tr><td>");
                        feecontent.Append(cddata[i].senarioname);
                        feecontent.Append(@"</td>");
                        //費用歸屬部門
                        feecontent.Append(@"<td>");
                        foreach (var item in costData)
                        {
                            feecontent.Append(@"<span>");
                            feecontent.Append(item.deptId);
                            feecontent.Append(@"</span><br>");
                        }
                        feecontent.Append(@"</td>");
                        // 統一編號（CN 不顯示）
                        if (!isCn)
                        {
                            feecontent.Append(@"<td>");
                            feecontent.Append(cddata[i].unifycode);
                            feecontent.Append(@"</td>");
                        }
                        // 摘要
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].summary);
                        feecontent.Append(@"</td>");
                        // 報單號碼
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].requestrno);
                        feecontent.Append(@"</td>");
                        // 發票號碼
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].invoice);
                        feecontent.Append(@"</td>");
                        // 費用發生日期
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].rdate?.ToString("yyyy/MM/dd"));
                        feecontent.Append(@"</td>");
                        // 稅前金額
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].pretaxamount));
                        feecontent.Append(@"</td>");
                        // 發票稅金
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].taxexpense));
                        feecontent.Append(@"</td>");
                        // 稅費合計
                        feecontent.Append(@"<td>");
                        foreach (var item in costData)
                        {
                            feecontent.Append(@"<span>");
                            feecontent.Append(FormatPrintNumber(item.amount));
                            feecontent.Append(@"</span><br>");
                        }
                        feecontent.Append(@"</td>");
                        // 稅基
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].taxbaseamount));
                        feecontent.Append(@"</td>");
                        // 匯率
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].rate, 4));
                        feecontent.Append(@"</td>");
                        // Project Code
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].vendorCode + "-" + cddata[i].vendorCodeName);
                        feecontent.Append(@"</td></tr>");

                    }
                    else
                    {
                        string taxIdHeaderCell = isCn ? "" : $"<td style='width:50px;'>{L["TaxId"]}</td>";
                        feeheader = @$"<table style='border-collapse: collapse;border-width:0px; border-color:#d3d3d3; table-layout: fixed; width: 100%;' align='center' cellspacing='0' border='1'>
                                <tbody>
                                    <tr>
                                    <td style='width:50px;'>{L["DownloadInvList-Scene"]}</td>
                                    <td style='width:45px;'>{L["expdeptid"]}</td>
                                    {taxIdHeaderCell}
                                    <td style='width:70px;'>{L["Summary"]}</td>
                                    <td style='width:60px;'>{L["Report-ID"]}</td>
                                    <td style='width:60px;'>{L["DownloadInvList-InvNo"]}</td>
                                    <td style='width:70px;'>{L["ExpenseDate"]}</td>
                                    <td style='width:60px;'>{L["Invoice-Amount-BeforeTax"]}</td>
                                    <td style='width:50px;'>{L["Business-Tax"]}</td>
                                    <td style='width:60px;'>{L["Total-TaxFees"]}</td>
                                    <td style='width:50px;'>{L["Taxbase"]}</td>
                                    <td style='width:40px;'>{L["col.exchange-rate"]}</td>
                                    <td style='width:50px;'>{L["Project Code"]}</td>
                                    </tr>";

                        // 報銷情景
                        feecontent.Append(@"<tr><td>");
                        feecontent.Append(cddata[i].senarioname);
                        feecontent.Append(@"</td>");
                        //費用歸屬部門
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].deptid);
                        feecontent.Append(@"</td>");
                        // 統一編號（CN 不顯示）
                        if (!isCn)
                        {
                            feecontent.Append(@"<td>");
                            feecontent.Append(cddata[i].unifycode);
                            feecontent.Append(@"</td>");
                        }
                        // 摘要
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].summary);
                        feecontent.Append(@"</td>");
                        // 報單號碼
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].requestrno);
                        feecontent.Append(@"</td>");
                        // 發票號碼
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].invoice);
                        feecontent.Append(@"</td>");
                        // 費用發生日期
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].rdate?.ToString("yyyy/MM/dd"));
                        feecontent.Append(@"</td>");
                        // 稅前金額
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].pretaxamount));
                        feecontent.Append(@"</td>");
                        // 發票稅金
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].taxexpense));
                        feecontent.Append(@"</td>");
                        // 稅費合計
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].amount1));
                        feecontent.Append(@"</td>");
                        // 稅基
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].taxbaseamount));
                        feecontent.Append(@"</td>");
                        // 匯率
                        feecontent.Append(@"<td>");
                        feecontent.Append(FormatPrintNumber(cddata[i].rate, 4));
                        feecontent.Append(@"</td>");
                        // Project Code
                        feecontent.Append(@"<td>");
                        feecontent.Append(cddata[i].vendorCode + "-" + cddata[i].vendorCodeName);
                        feecontent.Append(@"</td></tr>");
                    }
                }
                string feeendtag = @"</tbody></table>";
                string feetable = feeheader + feecontent + feeendtag;
                //费用汇总
                string feesummary = "";
                feesummary += @$"<tr>
                                    <td>{L["ExpenseAmountCount"]}：" + amdata.forex + " " + FormatPrintNumber(amdata.forexamount, 2, false) + @"</td>" +
                                    @"<td>" + @"</td>
                                </tr>" +
                                $@"<tr>
                                    <td>{L["ActualRequestedAmount"]}：" + amdata.forex + " " + FormatPrintNumber(amdata.forexactamt, 2, false) + @"</td>" +
                                    $@"<td>{L["ActPayment"]}：" + amdata.forex + " " + FormatPrintNumber(amdata.forexactamt, 2, false) + @"</td>" +
                                @"</tr>";
                string summary = feesummary;
                string doccontent = @"<table style='text-align: center; width:85%; border-collapse: collapse; border-style:hidden;' align='center' border='1' cellspacing='0' cellpadding='0'>
            <tr>
                <td colspan='22'>" + feetable + @"</td>
            </tr>
        </table>
        <table align='center' border='0'>
            <tr style='height: 10px;'></tr>
            <tr>
                <td style='display: flex; justify-content: center;'>
                    <div style='width: 90%; border-width:0px;border-top:2pt solid Black'></div>
                </td>
            </tr>
            <tr style='height: 10px;'></tr>
        </table>
        <table align='center' border='0' style='width:85%;'>
            <tr>
                <td colspan='22'>
                    <table style='border-collapse: separate; border-spacing: 0px 20px;' cellspacing='0' cellpadding='0' align='center'>
                        <tbody>" + summary + @"</tbody>
                    </table>
                </td>
            </tr>
        </table>";
                //簽核步驟內容填充
                string signtable = "";
                string signheader = @$"<tr>
                                <td style='width:20px;'>#</td>
                                <td style='width:120px;'>{L["signstep"]}</td>
                                <td style='width:60px;'>{L["signdept"]}</td>
                                <td style='width:80px;'>{L["approvingofficer"]}</td>
                                <td style='width:120px;'>{L["signdate"]}</td>
                                <td style='width:120px;'>{L["signresult"]}</td>
                                <td style='width:180px;'>{L["signopinion"]}</td>
                            </tr>";
                string signcontent = "";
                if (signlogs.data != null)
                {
                    int index = 1;
                    foreach (var item in signlogs.data)
                    {
                        // 流程到會記一，但還未簽核則不顯示在列印中
                        if (item.stepname == FinanceSignType.Finance1.ToValue() && item.status == FormStatus.PendingApproval.ToValue())
                        {
                            break;
                        }

                        //待签和未签，不显示签核时间
                        string signDateStr = (item.status == FormStatus.PendingApproval.ToValue() || item.status == FormStatus.FutureApproval.ToValue()) ? string.Empty : item.approvedate?.ToString("yyyy/MM/dd HH:mm:ss");

                        signcontent += @$"<tr>
                            <td>{index}</td>
                                <td>{item.stepname}</td>
                                <td>{item.approverdeptid}</td>
                                <td>{item.approvername}</td>
                                <td>{signDateStr}</td>
                                <td>{item.status}</td>
                                <td>{item.comment}</td>
                            </tr>";
                        index++;
                    }
                }
                signtable = signheader + signcontent;
                //申请人、部门数据填充
                string applyuser = "";
                applyuser += $"{L["applicant"]}：" + chdata.deptid + " " + chdata.cname + " #" + (phone?.phone_a ?? "");
                //申请日期数据填充
                string applydate = "Request date:" +
                    chdata.cdate.Value.ToString("yyyy/M/d tt HH:mm:ss", new CultureInfo("zh-TW"));
                //替换字典
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("header", header);
                dic.Add("doccontent", doccontent);
                dic.Add("applyuser", applyuser);
                dic.Add("applydate", applydate);
                dic.Add("signtable", signtable);
                dic.Add("documentheader", documentheader);
                foreach (KeyValuePair<string, string> d in dic)
                {
                    //替换数据
                    htmlcontent.Replace(
                        string.Format("${0}$", d.Key),
                        d.Value);
                }
                html.Append(htmlcontent.ToString());
            }
            htmlresult = FormatPrintHtmlResult(html.ToString());
            return htmlresult;
        }
    }
}

