using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ERS;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Localization;
using static ERS.ERSConsts;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款（AR）發信：範本 module=AR，單據讀 ar_payment_head
    /// </summary>
    public class ArMailDomainService : CommonDomainService, IArMailDomainService
    {
        private readonly IAppConfigRepository _appConfigRepository;
        private readonly IMailtemplateRepository _mailtemplateRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IArCashCarryheadRepository _arCashCarryheadRepository;
        private readonly IConfiguration _configuration;
        private readonly Common.EmailHelper _emailHelper;
        private readonly IMailLogRepository _mailLogRepository;
        private readonly ILogger<ArMailDomainService> _logger;

        /// <summary>
        /// 繳款發信領域服務
        /// </summary>
        public ArMailDomainService(
            IAppConfigRepository appConfigRepository,
            IMailtemplateRepository mailtemplateRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IArCashCarryheadRepository arCashCarryheadRepository,
            IConfiguration configuration,
            Common.EmailHelper emailHelper,
            IMailLogRepository mailLogRepository,
            ILogger<ArMailDomainService> logger)
        {
            _appConfigRepository = appConfigRepository;
            _mailtemplateRepository = mailtemplateRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _arCashCarryheadRepository = arCashCarryheadRepository;
            _configuration = configuration;
            _emailHelper = emailHelper;
            _mailLogRepository = mailLogRepository;
            _logger = logger;
        }

        /// <summary>
        /// 繳款待簽核或簽核完成（對齊 AP NextLevelApprovalEmail 一般填單路徑）
        /// </summary>
        public async Task NextLevelApprovalEmail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            ArPaymentHead head = await FindHeadByRno(mailParam.rno);
            if (head == null)
            {
                return;
            }

            string replaceMail = await QueryReplaceMail(head.company);
            string formcode = ResolveFormcode(head, mailParam);
            string cuser = string.IsNullOrWhiteSpace(head.cuser) ? mailParam.cuser : head.cuser;
            string cdate = FormatHeadDate(head);
            string payStatus = head.check_status;

            Mailtemplate template;
            string signUser;
            if (mailParam.finishToSign)
            {
                template = await _mailtemplateRepository.GetTemplate(
                    head.company, (int)MailTemplateType.FinishApply, MailTemplateModule.Ar);
                signUser = cuser;
            }
            else
            {
                template = await _mailtemplateRepository.GetTemplate(
                    head.company, (int)MailTemplateType.NextApply, MailTemplateModule.Ar);
                signUser = mailParam.NextSign;
            }

            if (template == null)
            {
                return;
            }

            EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
            {
                return;
            }

            string formName = ResolvePaymentFormDisplayName(template.language);
            string subject = string.Format(template.subject, formName, head.rno);

            if (mailParam.finishToSign)
            {
                // 結案信改導 AR 開立／已申請 deep link（勿用 AP Report 頁）
                string finishLink = BuildArSlipLink(head.rno, "ar-payment-report-submitted");
                string content = string.Format(
                    template.mailmsg,
                    applicant.name_a,
                    formName,
                    head.rno,
                    cdate,
                    finishLink);
                _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
                await InsertMailLog(head, formcode, subject, content, applicant, "ArNextLevelApprovalEmail", "FinishApply");
                return;
            }

            if (string.IsNullOrWhiteSpace(signUser))
            {
                return;
            }

            // 與 flow 寫入一致：;／, 皆可；舊「工號 姓名」只取工號
            List<string> emplids = StringHelper.SplitIds(signUser);
            string pendingLink = BuildArSlipLink(head.rno, "ar-payment-report-pending-approval");
            foreach (string emplid in emplids)
            {
                EmployeeInfo approval = await _employeeInfoRepository.QueryByEmplid(emplid);
                if (approval == null)
                {
                    continue;
                }

                // 待簽核 deep link（帶 rno；勿只丟 pending 列表）
                string content = string.Format(
                    template.mailmsg,
                    approval.name_a,
                    head.rno,
                    formName,
                    cdate,
                    applicant.name_a,
                    mailParam.remark,
                    pendingLink,
                    mailParam.remark,
                    FormatPayStatus(payStatus, template.language));
                _emailHelper.SendEmail(subject, replaceMail ?? approval.email_address_a, "", content);
                await InsertMailLog(head, formcode, subject, content, approval, "ArNextLevelApprovalEmail", "NextApply");
            }
        }

        public string FormatPayStatus(string status, string language)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return string.Empty;
            }

            string lang = language ?? string.Empty;
            bool isTw = lang.Equals("tw", StringComparison.OrdinalIgnoreCase);
            bool isCn = lang.Equals("cn", StringComparison.OrdinalIgnoreCase);

            if (status.Equals("Unpaid", StringComparison.OrdinalIgnoreCase))
            {
                if (isTw)
                {
                    return "<span style=\"color:#000000;\">未繳款</span>";
                }

                if (isCn)
                {
                    return "<span style=\"color:#000000;\">未缴款</span>";
                }

                return "<span style=\"color:#000000;\">Unpaid</span>";
            }

            if (status.Equals("Paid", StringComparison.OrdinalIgnoreCase)
                || status.Equals("Even", StringComparison.OrdinalIgnoreCase))
            {
                string label;
                if (isTw)
                {
                    label = status.Equals("Even", StringComparison.OrdinalIgnoreCase) ? "金額一致" : "已繳款";
                }
                else if (isCn)
                {
                    label = status.Equals("Even", StringComparison.OrdinalIgnoreCase) ? "金额一致" : "已缴款";
                }
                else
                {
                    label = status;
                }

                return "<span style=\"color:#008000;\">" + label + "</span>";
            }

            if (status.Equals("IncorrectAmount", StringComparison.OrdinalIgnoreCase))
            {
                if (isTw)
                {
                    return "<span style=\"color:#FF0000;\">金額有誤</span>";
                }

                if (isCn)
                {
                    return "<span style=\"color:#FF0000;\">金额有误</span>";
                }

                return "<span style=\"color:#FF0000;\">Incorrect Amount</span>";
            }

            if (status.Equals("Overpaid", StringComparison.OrdinalIgnoreCase))
            {
                if (isTw)
                {
                    return "<span style=\"color:#FF0000;\">溢繳</span>";
                }

                if (isCn)
                {
                    return "<span style=\"color:#FF0000;\">溢缴</span>";
                }

                return "<span style=\"color:#FF0000;\">Overpaid</span>";
            }

            if (status.Equals("Shortfall", StringComparison.OrdinalIgnoreCase))
            {
                if (isTw)
                {
                    return "<span style=\"color:#FF0000;\">短缺</span>";
                }

                if (isCn)
                {
                    return "<span style=\"color:#FF0000;\">短缺</span>";
                }

                return "<span style=\"color:#FF0000;\">Shortfall</span>";
            }

            return status;
        }

        /// <summary>
        /// 繳款催簽（mailtype=8；{0}收件人 {1}連結 {2}清單表 {8}繳款狀態摘要）
        /// </summary>
        public async Task RemindMail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            List<string> rnoList = mailParam.rno
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            if (rnoList.Count == 0)
            {
                return;
            }

            List<ArPaymentHead> heads = await (await _arPaymentHeadRepository.GetQueryableAsync())
                .Where(h => rnoList.Contains(h.rno) && !h.isdeleted)
                .ToListAsync();
            if (heads == null || heads.Count == 0)
            {
                return;
            }

            string company = mailParam.company ?? heads.First().company;
            Mailtemplate template = await _mailtemplateRepository.GetTemplate(
                company, (int)MailTemplateType.Remind, MailTemplateModule.Ar);
            if (template == null)
            {
                template = await _mailtemplateRepository.GetTemplate(
                    "ALL", (int)MailTemplateType.Remind, MailTemplateModule.Ar);
            }

            if (template == null || string.IsNullOrWhiteSpace(template.mailmsg))
            {
                return;
            }

            string language = template.language ?? "tw";
            string formTypeMail = "Application Type";
            string rnoMail = "Application No";
            string cdateMail = "Application Date";
            string cemplidMail = "Application Name";
            string payStatusMail = "Payment Status";
            if (string.Equals(language, "cn", StringComparison.OrdinalIgnoreCase))
            {
                formTypeMail = "单据类型";
                rnoMail = "申请单号";
                cdateMail = "申请日期";
                cemplidMail = "申请人";
                payStatusMail = "缴款状态";
            }
            else if (string.Equals(language, "tw", StringComparison.OrdinalIgnoreCase))
            {
                formTypeMail = "單據類型";
                rnoMail = "申請單號";
                cdateMail = "申請日期";
                cemplidMail = "申請人";
                payStatusMail = "繳款狀態";
            }

            string formName = ResolvePaymentFormDisplayName(language);
            System.Text.StringBuilder remindTable = new System.Text.StringBuilder();
            remindTable.Append(
                "<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr>"
                + $"<td>{formTypeMail}</td><td>{rnoMail}</td><td>{cdateMail}</td><td>{cemplidMail}</td><td>{payStatusMail}</td></tr>");

            foreach (ArPaymentHead head in heads.OrderBy(h => h.rno))
            {
                string cdate = FormatHeadDate(head);
                EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(head.cuser);
                string cname = applicant != null ? applicant.name_a : head.cuser;
                string statusHtml = FormatPayStatus(head.check_status, language);
                remindTable.Append(
                    $"<tr><td>{formName}</td><td>{head.rno}</td><td>{cdate}</td><td>{cname}</td><td>{statusHtml}</td></tr>");
            }

            remindTable.Append("</tbody></table>");

            EmployeeInfo employeeInfo = await _employeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string recipientName = employeeInfo != null
                ? employeeInfo.name_a
                : (mailParam.signUser ?? heads.First().cuser);
            string subject = string.Format(
                template.subject,
                recipientName,
                heads.Count);
            // 催簽連結：單筆 deep link；多筆則 pending 列表（仍避免裸 /ers/）
            string remindLink;
            if (heads.Count == 1)
            {
                remindLink = BuildArSlipLink(heads[0].rno, "ar-payment-report-pending-approval");
            }
            else
            {
                string signFormPage = _configuration.GetSection("SignFormPage").Value ?? string.Empty;
                remindLink = signFormPage + "ar-payment-report-pending-approval";
            }

            string payStatusSummary = FormatRemindPayStatusSummary(heads, language);
            // {0}=收件人 {1}=連結 {2}=清單 {3..7}=保留 {8}=繳款狀態摘要（與範本繳款狀態欄對齊）
            string content = string.Format(
                template.mailmsg,
                recipientName,
                remindLink,
                remindTable.ToString(),
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                payStatusSummary);

            string replaceMail = await QueryReplaceMail(company);
            string toMail = replaceMail;
            if (string.IsNullOrWhiteSpace(toMail) && employeeInfo != null && IsValidEmail(employeeInfo.email_address_a))
            {
                toMail = employeeInfo.email_address_a;
            }

            if (string.IsNullOrWhiteSpace(toMail))
            {
                return;
            }

            _emailHelper.SendEmail(subject, toMail, "", content);
            await InsertMailLog(
                heads.First(),
                ResolveFormcode(heads.First(), mailParam),
                subject,
                content,
                employeeInfo ?? new EmployeeInfo { emplid = mailParam.signUser, email_address_a = toMail },
                "ArRemindMail",
                "Remind");
        }

        /// <summary>
        /// 催簽信 {8}：單筆帶狀態；多筆則略過（清單表已有狀態欄）
        /// </summary>
        private string FormatRemindPayStatusSummary(List<ArPaymentHead> heads, string language)
        {
            if (heads == null || heads.Count == 0)
            {
                return string.Empty;
            }

            if (heads.Count == 1)
            {
                return FormatPayStatus(heads[0].check_status, language);
            }

            return string.Empty;
        }

        /// <summary>
        /// 繳款駁回（對齊 AP RejectEmail 一般填單路徑；無 payee CC）
        /// </summary>
        public async Task RejectEmail(MailParam mailParam)
        {
            await SendApplicantSignResultEmail(mailParam, MailTemplateType.RejectApply, "ArRejectEmail", "RejectApply");
        }

        /// <summary>
        /// 繳款返回申請人（mailtype=15；範本參數與駁回相同）
        /// </summary>
        public async Task ReturnEmail(MailParam mailParam)
        {
            await SendApplicantSignResultEmail(mailParam, MailTemplateType.ReturnApply, "ArReturnEmail", "ReturnApply");
        }

        /// <summary>
        /// 駁回／返回通知申請人：{0}申請人 {1}簽核人 {2}單號 {3}意見 {4}表單名 {5}申請日 {6}連結
        /// </summary>
        private async Task SendApplicantSignResultEmail(
            MailParam mailParam,
            MailTemplateType mailType,
            string logCuser,
            string logRemark)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            ArPaymentHead head = await FindHeadByRno(mailParam.rno);
            if (head == null)
            {
                return;
            }

            Mailtemplate template = await _mailtemplateRepository.GetTemplate(
                head.company, (int)mailType, MailTemplateModule.Ar);
            if (template == null)
            {
                return;
            }

            string formcode = ResolveFormcode(head, mailParam);
            string cuser = string.IsNullOrWhiteSpace(head.cuser) ? mailParam.cuser : head.cuser;
            EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
            {
                return;
            }

            EmployeeInfo approval = null;
            if (!string.IsNullOrWhiteSpace(mailParam.signUser))
            {
                approval = await _employeeInfoRepository.QueryByEmplid(mailParam.signUser);
            }

            string formName = ResolvePaymentFormDisplayName(template.language);
            string subject = string.Format(template.subject, formName, head.rno);
            string rejectLink = BuildArSlipLink(head.rno, "ar-payment-report-submitted");
            string replaceMail = await QueryReplaceMail(head.company);
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                approval?.name_a,
                head.rno,
                mailParam.remark,
                formName,
                FormatHeadDate(head),
                rejectLink);
            _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
            await InsertMailLog(head, formcode, subject, content, applicant, logCuser, logRemark);
        }

        /// <summary>
        /// 繳款單取消通知（對齊 AP CanceledEmail；module=AR）
        /// </summary>
        public async Task CanceledEmail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            ArPaymentHead head = await FindHeadByRno(mailParam.rno);
            if (head == null)
            {
                return;
            }

            Mailtemplate template = await _mailtemplateRepository.GetTemplate(
                head.company, (int)MailTemplateType.Canceled, MailTemplateModule.Ar);
            if (template == null)
            {
                _logger.LogWarning(
                    "AR CanceledEmail skipped: mailtemple missing module=AR mailtype={MailType} company={Company} rno={Rno}; run api/scripts/mailtemple_ar_canceled.sql",
                    (int)MailTemplateType.Canceled,
                    head.company,
                    head.rno);
                return;
            }

            string formcode = ResolveFormcode(head, mailParam);
            string cuser = string.IsNullOrWhiteSpace(head.cuser) ? mailParam.cuser : head.cuser;
            EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
            {
                _logger.LogWarning(
                    "AR CanceledEmail skipped: applicant not found cuser={Cuser} rno={Rno}",
                    cuser,
                    head.rno);
                return;
            }

            List<string> signMails = new List<string>();
            if (!string.IsNullOrWhiteSpace(mailParam.signUser))
            {
                string[] signUsers = mailParam.signUser.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string signUser in signUsers)
                {
                    EmployeeInfo sign = await _employeeInfoRepository.QueryByEmplid(signUser.Trim());
                    if (sign != null && IsValidEmail(sign.email_address_a))
                    {
                        signMails.Add(sign.email_address_a);
                    }
                }
            }

            string formName = ResolvePaymentFormDisplayName(template.language);
            string subject = string.Format(template.subject, formName, head.rno);
            string cancelLink = BuildArSlipLink(head.rno, "ar-payment-report-submitted");
            string replaceMail = await QueryReplaceMail(head.company);
            // mailtemple mailtype=6：{0}=rno {1}=申請人 {2}=取消原因 {3}=表單名 {4}=申請日 {5}=連結
            string content = string.Format(
                template.mailmsg,
                head.rno,
                applicant.name_a,
                mailParam.remark,
                formName,
                FormatHeadDate(head),
                cancelLink);

            string cc = signMails.Count > 0 ? string.Join(";", signMails.Distinct()) : string.Empty;
            _emailHelper.SendEmail(
                subject,
                replaceMail ?? applicant.email_address_a,
                replaceMail ?? cc,
                content);
            await InsertMailLog(head, formcode, subject, content, applicant, "ArCanceledEmail", "CanceledEmail");
        }

        /// <summary>
        /// 繳款 TW 虛擬帳號／QR 通知
        /// </summary>
        public async Task VirtualAccountEmail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            ArPaymentHead head = await FindHeadByRno(mailParam.rno);
            if (head == null)
            {
                return;
            }

            Mailtemplate template = await _mailtemplateRepository.GetTemplate(
                head.company, (int)MailTemplateType.ArVirtualAccount, MailTemplateModule.Ar);
            if (template == null)
            {
                return;
            }

            string cuser = string.IsNullOrWhiteSpace(head.cuser) ? mailParam.cuser : head.cuser;
            EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
            {
                return;
            }

            string subject = string.Format(template.subject, head.rno);
            string slipLink = BuildArSlipLink(head.rno, "ar-payment-report-submitted");
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                head.rno,
                mailParam.remark ?? string.Empty,
                slipLink);

            string replaceMail = await QueryReplaceMail(head.company);
            List<(Stream File, string FileName)> files = new List<(Stream File, string FileName)>();
            if (mailParam.files != null)
            {
                foreach (MailFile item in mailParam.files)
                {
                    if (item?.file != null && !string.IsNullOrWhiteSpace(item.fileName))
                    {
                        files.Add((item.file, item.fileName));
                    }
                }
            }

            if (files.Count > 0)
            {
                _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content, files);
            }
            else
            {
                _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
            }

            string formcode = ResolveFormcode(head, mailParam);
            await InsertMailLog(head, formcode, subject, content, applicant, "ArVirtualAccountEmail", "ArVirtualAccount");
        }

        /// <summary>
        /// 繳款短缺補繳通知（虛擬帳號／補繳金額／QR）
        /// </summary>
        public async Task MakeupShortfallEmail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            ArPaymentHead head = await FindHeadByRno(mailParam.rno);
            if (head == null)
            {
                return;
            }

            string cuser = string.IsNullOrWhiteSpace(head.cuser) ? mailParam.cuser : head.cuser;
            EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
            {
                _logger.LogWarning(
                    "AR MakeupShortfallEmail skipped: applicant not found cuser={Cuser} rno={Rno}",
                    cuser,
                    head.rno);
                return;
            }

            Mailtemplate template = await _mailtemplateRepository.GetTemplate(
                head.company, (int)MailTemplateType.ArMakeupShortfall, MailTemplateModule.Ar);
            if (template == null)
            {
                string missing =
                    $"mailtemple missing module=AR mailtype={(int)MailTemplateType.ArMakeupShortfall}; run api/scripts/mailtemple_ar_makeup_shortfall.sql";
                _logger.LogWarning(
                    "AR MakeupShortfallEmail skipped: {Reason} company={Company} rno={Rno}",
                    missing,
                    head.company,
                    head.rno);
                // 仍寫 maillog，便於查「未收到補繳信」是否缺範本
                await InsertMailLogSkipped(
                    head,
                    ResolveFormcode(head, mailParam),
                    $"[ERS] Makeup payment required for {head.rno}",
                    missing,
                    applicant,
                    "ArMakeupShortfallEmail",
                    "ArMakeupShortfall");
                return;
            }

            string subject = string.Format(template.subject, head.rno);
            string slipLink = BuildArSlipLink(head.rno, "ar-payment-report-submitted");
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                head.rno,
                mailParam.remark ?? string.Empty,
                slipLink);

            string replaceMail = await QueryReplaceMail(head.company);
            List<(Stream File, string FileName)> files = new List<(Stream File, string FileName)>();
            if (mailParam.files != null)
            {
                foreach (MailFile item in mailParam.files)
                {
                    if (item?.file != null && !string.IsNullOrWhiteSpace(item.fileName))
                    {
                        files.Add((item.file, item.fileName));
                    }
                }
            }

            if (files.Count > 0)
            {
                _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content, files);
            }
            else
            {
                _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
            }

            string formcode = ResolveFormcode(head, mailParam);
            await InsertMailLog(head, formcode, subject, content, applicant, "ArMakeupShortfallEmail", "ArMakeupShortfall");
        }

        /// <summary>
        /// 繳款完成通知申請人（mailtype=4；{0}申請人 {1}表單名＋單號 {2}繳款確認日 {3}連結）
        /// </summary>
        public async Task PaymentEmail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            ArPaymentHead head = await FindHeadByRno(mailParam.rno);
            if (head == null)
            {
                return;
            }

            Mailtemplate template = await _mailtemplateRepository.GetTemplate(
                head.company, (int)MailTemplateType.Payment, MailTemplateModule.Ar);
            if (template == null)
            {
                return;
            }

            string cuser = string.IsNullOrWhiteSpace(head.cuser) ? mailParam.cuser : head.cuser;
            EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
            {
                return;
            }

            string formcode = ResolveFormcode(head, mailParam);
            string formName = ResolvePaymentFormDisplayName(template.language);
            string subject = string.Format(template.subject, applicant.name_a, formName);
            string paidLink = BuildArSlipLink(head.rno, "ar-payment-report-submitted");
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                formName + " " + head.rno,
                DateTime.Now.ToString("yyyy-MM-dd"),
                paidLink);
            string replaceMail = await QueryReplaceMail(head.company);
            _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
            await InsertMailLog(head, formcode, subject, content, applicant, "ArPaymentEmail", "Payment");
        }

        /// <summary>
        /// Post Review 入帳結果同意，通知入帳會計（mailtype=9；{0}會計 {1}單號 {2}表單名 {3}申請日 {4}申請人 {5}連結）
        /// </summary>
        public async Task AgreeCreditEmail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            ArPaymentHead head = await FindHeadByRno(mailParam.rno);
            if (head == null)
            {
                return;
            }

            Mailtemplate template = await _mailtemplateRepository.GetTemplate(
                head.company, (int)MailTemplateType.ConfirmPostedApprove, MailTemplateModule.Ar);
            if (template == null)
            {
                return;
            }

            EmployeeInfo acctant = await FindPostAcctant(head.rno);
            EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(head.cuser);
            if (acctant == null || applicant == null)
            {
                return;
            }

            string formcode = ResolveFormcode(head, mailParam);
            string formName = ResolvePaymentFormDisplayName(template.language);
            string subject = string.Format(template.subject, formName, head.rno);
            string slipLink = BuildArSlipLink(head.rno, "ar-payment-report-submitted");
            string content = string.Format(
                template.mailmsg,
                acctant.name_a,
                head.rno,
                formName,
                FormatHeadDate(head),
                applicant.name_a,
                slipLink);
            string replaceMail = await QueryReplaceMail(head.company);
            _emailHelper.SendEmail(subject, replaceMail ?? acctant.email_address_a, "", content);
            await InsertMailLog(head, formcode, subject, content, acctant, "ArAgreeCreditEmail", "ConfirmPostedApprove");
        }

        /// <summary>
        /// Post Review 入帳結果駁回，通知入帳會計（mailtype=10；主旨 {0}申請人；內文 {0}會計 {1}連結）
        /// </summary>
        public async Task RejectCreditEmail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            ArPaymentHead head = await FindHeadByRno(mailParam.rno);
            if (head == null)
            {
                return;
            }

            Mailtemplate template = await _mailtemplateRepository.GetTemplate(
                head.company, (int)MailTemplateType.ConfirmPostedReject, MailTemplateModule.Ar);
            if (template == null)
            {
                return;
            }

            EmployeeInfo acctant = await FindPostAcctant(head.rno);
            EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(head.cuser);
            if (acctant == null || applicant == null)
            {
                return;
            }

            string formcode = ResolveFormcode(head, mailParam);
            string subject = string.Format(template.subject, applicant.name_a);
            string slipLink = BuildArSlipLink(head.rno, "ar-payment-report-submitted");
            string content = string.Format(template.mailmsg, acctant.name_a, slipLink);
            string replaceMail = await QueryReplaceMail(head.company);
            _emailHelper.SendEmail(subject, replaceMail ?? acctant.email_address_a, "", content);
            await InsertMailLog(head, formcode, subject, content, acctant, "ArRejectCreditEmail", "ConfirmPostedReject");
        }

        /// <summary>
        /// 依 rno 取入帳會計（ar_cash_carryhead.Acctant）
        /// </summary>
        private async Task<EmployeeInfo> FindPostAcctant(string rno)
        {
            List<ArCashCarryhead> carryHeads = await _arCashCarryheadRepository.GetListByRno(rno);
            string acctantId = carryHeads
                .Select(c => c.Acctant)
                .FirstOrDefault(a => !string.IsNullOrWhiteSpace(a));
            if (string.IsNullOrWhiteSpace(acctantId))
            {
                _logger.LogWarning("AR credit mail skipped: no acctant on carry head rno={Rno}", rno);
                return null;
            }

            return await _employeeInfoRepository.QueryByEmplid(acctantId);
        }

        /// <summary>
        /// 依 rno 查繳款主檔
        /// </summary>
        private async Task<ArPaymentHead> FindHeadByRno(string rno)
        {
            return await (await _arPaymentHeadRepository.GetQueryableAsync())
                .FirstOrDefaultAsync(h => h.rno == rno && !h.isdeleted);
        }

        /// <summary>
        /// 解析 formcode；空白則 AR_1
        /// </summary>
        private static string ResolveFormcode(ArPaymentHead head, MailParam mailParam)
        {
            if (!string.IsNullOrWhiteSpace(head.formcode))
            {
                return head.formcode;
            }

            if (mailParam != null && !string.IsNullOrWhiteSpace(mailParam.formcode))
            {
                return mailParam.formcode;
            }

            return "AR_1";
        }

        /// <summary>
        /// 申請日期字串
        /// </summary>
        private static string FormatHeadDate(ArPaymentHead head)
        {
            if (head.cdate.HasValue)
            {
                return head.cdate.Value.ToString("yyyy-MM-dd");
            }

            return DateTime.Now.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 繳款信件單據類型：固定多語「繳款單」（不依 formcode／bd_form）
        /// </summary>
        private string ResolvePaymentFormDisplayName(string language)
        {
            string cultureName = "zh-CN";
            if (string.Equals(language, "tw", StringComparison.OrdinalIgnoreCase))
            {
                cultureName = "zh-TW";
            }
            else if (string.Equals(language, "vn", StringComparison.OrdinalIgnoreCase))
            {
                cultureName = "vi-VN";
            }
            else if (string.Equals(language, "mx", StringComparison.OrdinalIgnoreCase))
            {
                cultureName = "es-MX";
            }
            else if (string.Equals(language, "en", StringComparison.OrdinalIgnoreCase))
            {
                cultureName = "en";
            }
            else if (string.Equals(language, "cn", StringComparison.OrdinalIgnoreCase))
            {
                cultureName = "zh-CN";
            }

            using (CultureHelper.Use(new CultureInfo(cultureName)))
            {
                return L["ar-account-report.form-type-payment"];
            }
        }

        /// <summary>
        /// 環境取代收件
        /// </summary>
        private async Task<string> QueryReplaceMail(string company)
        {
            IList<string> mails = await _appConfigRepository.GetReplaceMailBySite(company);
            if (mails != null && mails.Count > 0)
            {
                return string.Join(";", mails);
            }

            return null;
        }

        /// <summary>
        /// 組 AR 開立／簽核 deep link（對齊 UI openDetail：明文 rno／preUrl；crypto 目前為直通）
        /// </summary>
        private string BuildArSlipLink(string rno, string preUrl)
        {
            string signFormPage = _configuration.GetSection("SignFormPage").Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(rno))
            {
                return signFormPage.TrimEnd('/') + "/ar-payment-slip";
            }

            string safePreUrl = string.IsNullOrWhiteSpace(preUrl)
                ? "ar-payment-report-submitted"
                : preUrl.Trim();
            var data = new { rno = rno.Trim(), preUrl = safePreUrl };
            string json = JsonConvert.SerializeObject(data);
            return signFormPage + "ar-payment-slip?data=" + Uri.EscapeDataString(json);
        }

        /// <summary>
        /// 簡易信箱格式檢查
        /// </summary>
        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            return email.Contains("@") && email.Contains(".");
        }

        /// <summary>
        /// 寫 maillog
        /// </summary>
        private async Task InsertMailLog(
            ArPaymentHead head,
            string formcode,
            string subject,
            string content,
            EmployeeInfo recipient,
            string cuser,
            string remark)
        {
            MailLog mailLog = BuildMailLog(head, formcode, subject, content, recipient, cuser, remark, "Y", null);
            await _mailLogRepository.InsertAsync(mailLog);
        }

        /// <summary>
        /// 寫略過寄送的 maillog（status=N，exception 記原因）
        /// </summary>
        private async Task InsertMailLogSkipped(
            ArPaymentHead head,
            string formcode,
            string subject,
            string reason,
            EmployeeInfo recipient,
            string cuser,
            string remark)
        {
            MailLog mailLog = BuildMailLog(head, formcode, subject, reason, recipient, cuser, remark, "N", reason);
            await _mailLogRepository.InsertAsync(mailLog);
        }

        /// <summary>
        /// 組 maillog 實體
        /// </summary>
        private static MailLog BuildMailLog(
            ArPaymentHead head,
            string formcode,
            string subject,
            string content,
            EmployeeInfo recipient,
            string cuser,
            string remark,
            string status,
            string exception)
        {
            MailLog mailLog = new MailLog();
            mailLog.cdate = DateTime.Now;
            mailLog.company = head.company;
            mailLog.rno = head.rno;
            mailLog.formcode = formcode;
            mailLog.status = status;
            mailLog.mail = subject;
            mailLog.cuser = cuser;
            mailLog.remark = remark;
            mailLog.mailContent = content;
            mailLog.exception = exception;
            mailLog.emplid = recipient.emplid;
            mailLog.emailAddress = recipient.email_address_a;
            mailLog.isdeleted = false;
            return mailLog;
        }
    }
}
