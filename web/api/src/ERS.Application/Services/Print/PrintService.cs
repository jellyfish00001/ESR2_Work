using DinkToPdf;
using DinkToPdf.Contracts;
using ERS.DTO;
using ERS.DTO.Payment;
using ERS.DTO.Print;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Localization;
using ERS.Minio;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.ObjectMapping;
namespace ERS.Services.Print
{
    public class PrintService : ApplicationService, IPrintService
    {
        private IPrintDomainService _printDomainService;
        private IObjectMapper _objectMapper;
        private IMinioRepository _minioRepository;
        private IMinioDomainService _minioDomainService;
        private ICashFileRepository _cashFileRepository;
        private ICashHeadRepository _cashHeadRepository;
        private ICashDetailRepository _cashDetailRepository;
        private ICashCarrydetailRepository _cashCarrydetailRepository;
        public PrintService(
            IPrintDomainService printDomainService,
            IObjectMapper objectMapper,
            IMinioRepository minioRepository,
            ICashFileRepository cashFileRepository,
            IMinioDomainService minioDomainService,
            ICashHeadRepository cashHeadRepository,
            ICashCarrydetailRepository cashCarrydetailRepository,
            ICashDetailRepository cashDetailRepository)
        {
            _printDomainService = printDomainService;
            _objectMapper = objectMapper;
            _minioRepository = minioRepository;
            _cashFileRepository = cashFileRepository;
            LocalizationResource = typeof(ERSResource);
            _minioDomainService = minioDomainService;
            _cashHeadRepository = cashHeadRepository;
            _cashCarrydetailRepository = cashCarrydetailRepository;
            _cashDetailRepository = cashDetailRepository;
        }

        public Result<string> StoreFormDetails(List<string> rnolist, string token, string userId)
        {
            string area = _minioDomainService.GetMinioArea(userId).Result;
            rnolist.ForEach(async rno =>
            {
                List<string> rnoList = new List<string> { rno };
                var htmlResult = await GetPrintAsync(rnoList, token);
                if (htmlResult == null || string.IsNullOrEmpty(htmlResult.data))
                {
                    return;
                }
                // Convert HTML to PDF
                var pdfDocument = new HtmlToPdfDocument()
                {
                    GlobalSettings = {
                        ColorMode = ColorMode.Color,
                        Orientation = Orientation.Landscape,
                        PaperSize = PaperKind.A4
                    },
                    Objects = {
                        new ObjectSettings() {
                            PagesCount = true,
                            HtmlContent = htmlResult.data,
                            WebSettings = { DefaultEncoding = "utf-8" },
                            HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                            FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Footer" }
                        }
                    }
                };
                IConverter _converter = new SynchronizedConverter(new PdfTools());
                byte[] pdf = _converter.Convert(pdfDocument);
                string Taday = DateTime.Now.ToString("yyyyMM");
                // Upload PDF to MinIO
                string fileName = rno + ".pdf";
                string objectName = Taday + "/" + rno + "/" + fileName;
                using (var stream = new MemoryStream(pdf))
                {
                    await _minioRepository.PutObjectAsync(objectName, stream, "application/pdf", area);
                }
                CashHead cashHead = await _cashHeadRepository.GetByNo(rno);
                CashFile cashFile = new CashFile
                {
                    rno = rno + "-FORM",
                    company = cashHead.company,
                    seq = 1,
                    item = 1,
                    category = "FORM",//类型
                    filetype = "application/pdf",//类型名称
                    path = objectName,//存储路径
                    filename = fileName,//文件名称
                    formcode = cashHead.formcode,
                    tofn = fileName,//原名称
                    ishead = "N",//是否为head附件
                    cdate = System.DateTime.Now,
                    cuser = "system"
                };
                await _cashFileRepository.InsertAsync(cashFile);
            });
            return new Result<string> { message = "PDF file generated and uploaded to MinIO successfully." };
        }
        public async Task<Result<string>> GetPrintAsync(List<string> rnolist, string token)
        {
            StringBuilder content = new StringBuilder(); //接收domain传来的填充完数据的html片段
            Result<string> results = new Result<string>();
            string contentresult = "";
            string htmlframe = @"
                                <!DOCTYPE html>
                                <html>
                                <head>
                                    <meta charset='UTF-8'>
                                    <meta http-equiv='X-UA-Compatible' content='IE=edge'>
                                    <meta name='viewport' content='width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no'>
                                    <title>Document</title>
                                    <style>
                                        /*
                                         * 行內 style、<colgroup>/<col>、表內 <style> 會覆寫預設
                                         */
                                        html, body {
                                            max-width: 100%;
                                            width: 100%;
                                            height: 100%;
                                            margin: 0 auto;
                                        }
                                        table {
                                            width: 90%;
                                            max-width: 100%;
                                            font-family: Simsun, Arial, sans-serif;
                                            font-size: 10pt;
                                            border-collapse: collapse;
                                        }
                                        /*
                                         * 不對 td 強制 width，各表單可在 HTML 內用 colgroup / 行內 style 自訂欄寬。
                                         */
                                        table td {
                                            word-wrap: break-word;
                                            white-space: normal;
                                        }
                                        @media print {
                                          @page {
                                            size: A4 landscape;
                                            margin: 10mm;
                                          }
                                          body {
                                            zoom: 1; /* 保证打印时不改变布局比例 */
                                            margin: 0;
                                          }

                                          table {
                                            width: 95%; /* 保持适配宽度 */
                                            word-wrap: break-word; /* 表格内容自动换行 */
                                          }

                                          table td {
                                            word-break: break-word;
                                            overflow-wrap: break-word;
                                            white-space: normal; /* 内容可跨行显示 */
                                          }
                                        }
                                    </style>
                                </head>
                                <body></body>
                                </html>";

            string result = "";
            // 1. 查询所有 rno 下所有明细，收集 (rno, docno, formcode)
            var detailSet = new HashSet<(string rno, string docno, string formcode)>();
            // 批量查出所有 cashhead，构建 rno->formcode 字典
            var cashHeads = await _cashHeadRepository.GetCashHead(rnolist.Select(x => x.Trim()).ToList());
            var rnoFormcodeDict = cashHeads.ToDictionary(x => x.rno, x => x.formcode);

            foreach (var rno in rnolist)
            {
                var details = await _cashCarrydetailRepository.GetListByRno(rno.Trim());
                if (details != null && details.Count > 0)
                {
                    foreach (var d in details)
                    {
                        detailSet.Add((rno, d.docno, d.formcode));
                    }
                }
                else
                {
                    string formcode = null;
                    rnoFormcodeDict.TryGetValue(rno, out formcode);
                    detailSet.Add((rno, null, formcode));
                }
            }
            var detailList = detailSet.ToList();
            // 2. 按 docno 升序排序
            var sortedList = detailList.OrderBy(x => x.docno).ToList();
            List<string> printRnoList = new List<string>();
            // 3. 按排序后顺序打印
            foreach (var item in sortedList)
            {
                if (printRnoList.Contains(item.rno))
                {
                    continue;
                }
                var rno = item.rno;
                printRnoList.Add(rno);
                var formcode = item.formcode;
                if (formcode == "CASH_2")
                {
                    content.Append(await _printDomainService.EntertainmentExpPrintAsync(rno, token));
                }
                else if (formcode == "CASH_2A")
                {
                    content.Append(await _printDomainService.CateringGuestsPrintAsync(rno, token));
                }
                else if (formcode == "CASH_3")
                {
                    content.Append(await _printDomainService.AdvancePaymentPrintAsync(rno, token));
                }
                else if (formcode == "CASH_1")
                {
                    content.Append(await _printDomainService.GENCommExpPrintAsync(rno, token));
                }
                else if (formcode == "CASH_4")
                {
                    content.Append(await _printDomainService.BatchReimbursementPrintAsync(rno, token));
                }
                else if (formcode == "CASH_6")
                {
                    content.Append(await _printDomainService.ReturnTaiwanMeetingPrint(rno, token));
                }
                else if (formcode == "CASH_5")
                {
                    content.Append(await _printDomainService.CashFivePrintAsync(rno, token));
                }
                else if (formcode == "CASH_X")
                {
                    content.Append(await _printDomainService.PayrollRequestPrintAsync(rno, token));
                }
            }
            contentresult = content.ToString();
            result = htmlframe.Replace("<body>", "<body>" + contentresult);
            result = result.Replace("\n", "");
            result = result.Replace("\r", "");
            result = Regex.Replace(result, @"""(.+?)""", m => "" + m.Groups[1].Value + "");
            results.data = result;
            return results;
        }

        public async Task<Result<string>> GetPettyListPrintHtml(UpdatePaymentDto request)
        {
            return await _printDomainService.GetPettyListPrintHtml(request);
        }
        public async Task<Result<List<PrintDto>>> GetQueryPagePrint(Request<PrintQueryDto> request, string timeZone)
        {
            return await _printDomainService.QueryPagePrint(request, timeZone);
        }
    }
}