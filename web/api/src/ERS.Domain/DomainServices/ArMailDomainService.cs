using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Volo.Abp.Domain.Repositories;
using static ERS.ERSConsts;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款（AR）發信：範本 module=AR，單據讀 ar_payment_head
    /// </summary>
    public class ArMailDomainService : CommonDomainService, IArMailDomainService
    {
        private readonly IAppConfigRepository _appConfigRepository;
        private readonly IBDFormRepository _bdFormRepository;
        private readonly IMailtemplateRepository _mailtemplateRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IConfiguration _configuration;
        private readonly Common.EmailHelper _emailHelper;
        private readonly IMailLogRepository _mailLogRepository;

        /// <summary>
        /// 繳款發信領域服務
        /// </summary>
        public ArMailDomainService(
            IAppConfigRepository appConfigRepository,
            IBDFormRepository bdFormRepository,
            IMailtemplateRepository mailtemplateRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IConfiguration configuration,
            Common.EmailHelper emailHelper,
            IMailLogRepository mailLogRepository)
        {
            _appConfigRepository = appConfigRepository;
            _bdFormRepository = bdFormRepository;
            _mailtemplateRepository = mailtemplateRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _configuration = configuration;
            _emailHelper = emailHelper;
            _mailLogRepository = mailLogRepository;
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

            string formName = ResolveFormName(await _bdFormRepository.GetEnNameByFormcode(formcode), template.language, formcode);
            string subject = string.Format(template.subject, formName, head.rno);

            if (mailParam.finishToSign)
            {
                string content = string.Format(
                    template.mailmsg,
                    applicant.name_a,
                    formName,
                    head.rno,
                    cdate,
                    _configuration.GetSection("Report").Value);
                _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
                await InsertMailLog(head, formcode, subject, content, applicant, "ArNextLevelApprovalEmail", "FinishApply");
                return;
            }

            if (string.IsNullOrWhiteSpace(signUser))
            {
                return;
            }

            string url = await TryGetSignLink(formcode, head.rno);
            string[] emplids = signUser.Split(';', StringSplitOptions.RemoveEmptyEntries);
            foreach (string emplid in emplids)
            {
                EmployeeInfo approval = await _employeeInfoRepository.QueryByEmplid(emplid.Trim());
                if (approval == null)
                {
                    continue;
                }

                string content = string.Format(
                    template.mailmsg,
                    approval.name_a,
                    head.rno,
                    formName,
                    cdate,
                    applicant.name_a,
                    mailParam.remark,
                    _configuration.GetSection("SignFormPage").Value + url,
                    mailParam.remark);
                _emailHelper.SendEmail(subject, replaceMail ?? approval.email_address_a, "", content);
                await InsertMailLog(head, formcode, subject, content, approval, "ArNextLevelApprovalEmail", "NextApply");
            }
        }

        /// <summary>
        /// 繳款駁回（對齊 AP RejectEmail 一般填單路徑；無 payee CC）
        /// </summary>
        public async Task RejectEmail(MailParam mailParam)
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
                head.company, (int)MailTemplateType.RejectApply, MailTemplateModule.Ar);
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

            string formName = ResolveFormName(await _bdFormRepository.GetEnNameByFormcode(formcode), template.language, formcode);
            string subject = string.Format(template.subject, formName, head.rno);
            string url = await TryGetSignLink(formcode, head.rno);
            string replaceMail = await QueryReplaceMail(head.company);
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                approval?.name_a,
                head.rno,
                mailParam.remark,
                formName,
                FormatHeadDate(head),
                _configuration.GetSection("SignFormPage").Value + url);
            _emailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
            await InsertMailLog(head, formcode, subject, content, applicant, "ArRejectEmail", "RejectApply");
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
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                head.rno,
                mailParam.remark ?? string.Empty);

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
        /// 依範本語系取表單顯示名
        /// </summary>
        private static string ResolveFormName(BDForm formdata, string language, string fallback)
        {
            if (formdata == null)
            {
                return fallback ?? string.Empty;
            }

            string defaultName = formdata.FormName ?? fallback ?? string.Empty;
            if (string.Equals(language, "tw", StringComparison.OrdinalIgnoreCase))
            {
                return formdata.FormName ?? defaultName;
            }

            if (string.Equals(language, "vn", StringComparison.OrdinalIgnoreCase))
            {
                return formdata.FormNameVN ?? defaultName;
            }

            if (string.Equals(language, "mx", StringComparison.OrdinalIgnoreCase))
            {
                return formdata.FormNameES ?? defaultName;
            }

            if (string.Equals(language, "en", StringComparison.OrdinalIgnoreCase))
            {
                return formdata.FormNameEN ?? defaultName;
            }

            if (string.Equals(language, "cn", StringComparison.OrdinalIgnoreCase))
            {
                return formdata.FormNameCN ?? defaultName;
            }

            return formdata.FormNameCN ?? defaultName;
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
        /// 待簽核連結；bd_form 沒有 AR 列則空字串
        /// </summary>
        private async Task<string> TryGetSignLink(string formCode, string rno)
        {
            try
            {
                List<BDForm> bdforms = await _bdFormRepository.GetListAsync();
                BDForm form = bdforms.FirstOrDefault(w => w.FormCode == formCode);
                if (form == null || string.IsNullOrWhiteSpace(form.SignMenuKey))
                {
                    return string.Empty;
                }

                var data = new { rno = rno };
                string jsonStr = JsonConvert.SerializeObject(data);
                return form.SignMenuKey.ToLower()
                    + "?data=%7B"
                    + jsonStr.Replace("{", "").Replace("}", "").Replace("\\", "")
                    + "%7D&preUrl=form104";
            }
            catch (Exception)
            {
                return string.Empty;
            }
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
            MailLog mailLog = new MailLog();
            mailLog.cdate = DateTime.Now;
            mailLog.company = head.company;
            mailLog.rno = head.rno;
            mailLog.formcode = formcode;
            mailLog.status = "Y";
            mailLog.mail = subject;
            mailLog.cuser = cuser;
            mailLog.remark = remark;
            mailLog.mailContent = content;
            mailLog.emplid = recipient.emplid;
            mailLog.emailAddress = recipient.email_address_a;
            mailLog.isdeleted = false;
            await _mailLogRepository.InsertAsync(mailLog);
        }
    }
}
