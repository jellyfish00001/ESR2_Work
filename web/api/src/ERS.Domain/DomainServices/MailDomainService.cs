using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ERS.DTO.CashCarryDetail;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.Entities.Payment;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using static ERS.ERSConsts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace ERS.DomainServices
{
    public class MailDomainService : CommonDomainService, IMailDomainService
    {
        private IAppConfigRepository _AppConfigRepository;
        private IBDFormRepository _BDFormRepository;
        private IMailtemplateRepository _MailtemplateRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IConfiguration _Configuration;
        private ICashHeadRepository _CashHeadRepository;
        private ICashCarryheadRepository _CashCarryheadRepository;
        private Common.EmailHelper _EmailHelper;
        private ICashPaymentHeadRepository _cashPaymentHeadRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private ICashPaymentDetailRepository _CashPaymentDetailRepository;
        private IMailLogRepository _MailLogRepository;
        private IBDContactWindowRepository _bDContactWindowRepository;
        private ICompanyRepository _companyRepository;
        private ICashCarrydetailRepository _CashCarrydetailRepository;
        private IArMailDomainService _ArMailDomainService;
        private IArPaymentHeadRepository _ArPaymentHeadRepository;

        public MailDomainService(
            ICashPaymentHeadRepository cashPaymentHeadRepository,
            Common.EmailHelper emailHelper,
            ICashHeadRepository cashHeadRepository,
            ICashCarryheadRepository cashCarryheadRepository,
            IConfiguration configuration,
            IEmployeeInfoRepository employeeInfoRepository,
            IMailtemplateRepository mailtemplateRepository,
            IBDFormRepository bDFormRepository,
            IAppConfigRepository appConfigRepository,
            IApprovalFlowRepository approvalFlowRepository,
            ICashPaymentDetailRepository cashPaymentDetailRepository,
            IMailLogRepository mailLogRepository,
            IBDContactWindowRepository bDContactWindowRepository,
            ICompanyRepository companyRepository,
            ICashCarrydetailRepository cashCarrydetailRepository,
            IArMailDomainService arMailDomainService,
            IArPaymentHeadRepository arPaymentHeadRepository
        )
        {
            _cashPaymentHeadRepository = cashPaymentHeadRepository;
            _EmailHelper = emailHelper;
            _CashHeadRepository = cashHeadRepository;
            _CashCarryheadRepository = cashCarryheadRepository;
            _Configuration = configuration;
            _EmployeeInfoRepository = employeeInfoRepository;
            _MailtemplateRepository = mailtemplateRepository;
            _BDFormRepository = bDFormRepository;
            _AppConfigRepository = appConfigRepository;
            _ApprovalFlowRepository = approvalFlowRepository;
            _CashPaymentDetailRepository = cashPaymentDetailRepository;
            _MailLogRepository = mailLogRepository;
            _bDContactWindowRepository = bDContactWindowRepository;
            _companyRepository = companyRepository;
            _CashCarrydetailRepository = cashCarrydetailRepository;
            _ArMailDomainService = arMailDomainService;
            _ArPaymentHeadRepository = arPaymentHeadRepository;
        }
        async Task<IList<string>> GetReplaceMail(string company) => await _AppConfigRepository.GetReplaceMailBySite(company);
        /// <summary>
        /// 获取邮件通知人
        /// </summary>
        async Task<string> QueryReplaceMail(string company)
        {
            string replaceMail = null;
            IList<string> mails = await GetReplaceMail(company);
            if (mails != null && mails.Count > 0)
            {
                replaceMail = string.Join(";", mails);
            }
            return replaceMail;
        }
        /// <summary>
        /// 签核下一关或完成签核邮件通知
        /// </summary>
        public async Task NextLevelApprovalEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = null;
            string signUser = "";
            string formName = null;
            string cdate = null;
            string cuser = "";
            string formcode = "";

            if (!string.IsNullOrEmpty(mailParam.cuser) && !string.IsNullOrEmpty(mailParam.formcode))
            {
                formcode = mailParam.formcode;
                cuser = mailParam.cuser;
                cdate = DateTime.Now.ToString("yyyy-MM-dd");
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
                if (cashHead != null)
                {
                    cuser = cashHead.cuser;
                    cdate = (cashHead.cdate ?? DateTime.Now).ToString("yyyy-MM-dd");
                }
            }
            else
            {
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
                if (cashHead != null)
                {
                    cuser = cashHead.cuser;
                    cdate = (cashHead.cdate ?? DateTime.Now).ToString("yyyy-MM-dd");
                }
            }
            if (mailParam.finishToSign)
            {
                template = await _MailtemplateRepository.GetTemplate(
                    mailParam.company, (int)MailTemplateType.FinishApply, MailTemplateModule.Ap);
                signUser = mailParam.cuser;
            }
            else
            {
                template = await _MailtemplateRepository.GetTemplate(
                    mailParam.company, (int)MailTemplateType.NextApply, MailTemplateModule.Ap);
                signUser = mailParam.NextSign;
            }

            var emplids = signUser.Split(';', StringSplitOptions.RemoveEmptyEntries);
            var approvals = new List<EmployeeInfo>();
            foreach (var emplid in emplids)
            {
                var emp = await _EmployeeInfoRepository.QueryByEmplid(emplid);
                if (emp != null)
                    approvals.Add(emp);
            }
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (template == null) return;

            string language = template.language;
            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            formName = formdata != null ? language switch
            {
                "tw" => formdata.FormName ?? defaultformName, // 中文繁体
                "vn" => formdata.FormNameVN ?? defaultformName,   // 越南语
                "mx" => formdata.FormNameES ?? defaultformName,   // 西班牙语
                "en" => formdata.FormNameEN ?? defaultformName,   // 英语
                "cn" => formdata.FormNameCN ?? defaultformName,   //简体中文
                _ => formdata.FormNameCN ?? defaultformName,        // 默认语言（例如英文）
            } : defaultformName;
            string signtype = mailParam.mailType == 1 ? "入账确认" : "Reverse签核";
            signtype = (mailParam.mailType, language) switch
            {
                (1, "tw") => "入賬確認",
                (1, "mx") => "Confirmación de la contabilidad",
                (1, "en") => "Confirmation of Posted",
                (1, "cn") => "入账确认",
                (2, "tw") => "Reverse簽核",
                (2, "mx") => "Revisión de reversa",
                (2, "en") => "Reverse Approval",
                (2, "cn") => "Reverse签核",
                (1, _) => "入账确认",
                (2, _) => "Reverse签核",
                _ => "入账确认"
            };

            string subject = string.Format(template.subject, formName, mailParam.rno);
            string postreviewsubject = string.Format(template.subject, signtype, mailParam.rno);

            string content = "";

            if (mailParam.finishToSign)
            {
                content = string.Format(
                    template.mailmsg,
                    applicant?.name_a,
                    formName,
                    mailParam.rno,
                    cdate,
                    _Configuration.GetSection("Report").Value);
                _EmailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "NextLevelApprovalEmail";
                mailLog.remark = "NextLevelApprovalEmail-单据完成";
                mailLog.mailContent = content;
                mailLog.emplid = applicant.emplid;
                mailLog.emailAddress = applicant.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
            else
            {
                foreach (var approval in approvals)
                {
                    if (mailParam.mailType == 1)
                    {
                        string approvePage1 = _Configuration.GetSection("AccountListApprovePage").Value;
                        content = string.Format(
                            template.mailmsg,
                            approval?.name_a,
                            mailParam.rno,
                            formName,
                            cdate,
                            applicant?.name_a,
                            mailParam.remark,
                            approvePage1);
                        _EmailHelper.SendEmail(postreviewsubject, replaceMail ?? approval.email_address_a, "", content);
                        MailLog mailLog = new MailLog();
                        mailLog.cdate = new DateTime();
                        mailLog.company = mailParam.company;
                        mailLog.rno = mailParam.rno;
                        mailLog.formcode = mailParam.formcode;
                        mailLog.status = "Y";
                        mailLog.mail = subject;
                        mailLog.cuser = "NextLevelApprovalEmail";
                        mailLog.remark = "NextLevelApprovalEmail-入账明细待签核";
                        mailLog.mailContent = content;
                        mailLog.emplid = approval.emplid;
                        mailLog.emailAddress = approval.email_address_a;
                        mailLog.isdeleted = false;
                        await _MailLogRepository.InsertAsync(mailLog);
                    }
                    else if (mailParam.mailType == 2)
                    {
                        string approvePage2 = _Configuration.GetSection("ReverseListApprovePage").Value;
                        content = string.Format(
                            template.mailmsg,
                            approval?.name_a,
                            mailParam.rno,
                            formName,
                            cdate,
                            applicant?.name_a,
                            mailParam.remark,
                            approvePage2);
                        _EmailHelper.SendEmail(postreviewsubject, replaceMail ?? approval.email_address_a, "", content);
                        MailLog mailLog = new MailLog();
                        mailLog.cdate = new DateTime();
                        mailLog.company = mailParam.company;
                        mailLog.rno = mailParam.rno;
                        mailLog.formcode = mailParam.formcode;
                        mailLog.status = "Y";
                        mailLog.mail = subject;
                        mailLog.cuser = "NextLevelApprovalEmail";
                        mailLog.remark = "NextLevelApprovalEmail-回转待签核";
                        mailLog.mailContent = content;
                        mailLog.emplid = approval.emplid;
                        mailLog.emailAddress = approval.email_address_a;
                        mailLog.isdeleted = false;
                        await _MailLogRepository.InsertAsync(mailLog);
                    }
                    else
                    {
                        //正常填单签核下一关
                        string url = getSignLink(formcode, mailParam.rno).Result;
                        content = string.Format(
                            template.mailmsg,
                            approval?.name_a,
                            mailParam.rno,
                            formName,
                            cdate,
                            applicant?.name_a,
                            mailParam.remark,
                            _Configuration.GetSection("SignFormPage").Value + url, mailParam.remark);
                        _EmailHelper.SendEmail(subject, replaceMail ?? approval.email_address_a, "", content);
                        MailLog mailLog = new MailLog();
                        mailLog.cdate = new DateTime();
                        mailLog.company = mailParam.company;
                        mailLog.rno = mailParam.rno;
                        mailLog.formcode = mailParam.formcode;
                        mailLog.status = "Y";
                        mailLog.mail = subject;
                        mailLog.cuser = "NextLevelApprovalEmail";
                        mailLog.remark = "NextLevelApprovalEmail-单据普通待签核";
                        mailLog.mailContent = content;
                        mailLog.emplid = approval.emplid;
                        mailLog.emailAddress = approval.email_address_a;
                        mailLog.isdeleted = false;
                        await _MailLogRepository.InsertAsync(mailLog);
                    }
                }
            }
        }
        /// <summary>
        /// 签核拒绝邮件通知
        /// </summary>
        public async Task RejectEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.RejectApply, MailTemplateModule.Ap);
            if (mailParam.mailType == 1)
            {
                template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.PaymentReject, MailTemplateModule.Ap);
            }
            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            string cdate = cashHead.cdate?.ToString("yyyy-MM-dd");
            string cuser = cashHead.cuser;
            string formcode = cashHead.formcode;
            string rno = cashHead.rno;
            string cc = null;
            // 只有当申请人和收款人都存在且不相同时，才带上收款人
            if (!string.IsNullOrEmpty(cashHead.cuser) && !string.IsNullOrEmpty(cashHead.payeeId) && cashHead.cuser != cashHead.payeeId)
            {
                EmployeeInfo ccinfo = await _EmployeeInfoRepository.QueryByEmplid(cashHead.payeeId);
                cc = IsValidEmail(ccinfo?.email_address_a) ? ccinfo.email_address_a : null;
            }

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            EmployeeInfo finance = await _EmployeeInfoRepository.QueryByEmplid(mailParam.cuser);
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string subject = string.Format(template.subject, formName, rno);
            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            //如果是一般单据驳回，邮件需要带上已签核人
            List<string> signMail = new List<string>();
            if (!string.IsNullOrEmpty(mailParam.NextSign))
            {
                string[] NextSigns = mailParam.NextSign.Split(",");
                foreach (var remindSigner in NextSigns)
                {
                    EmployeeInfo sign = await _EmployeeInfoRepository.QueryByEmplid(remindSigner);
                    if (sign != null && IsValidEmail(sign.email_address_a))
                    {
                        signMail.Add(sign.email_address_a);
                    }
                }
            }

            if (mailParam.mailType == 1)
            {
                string content = string.Format(
                    template.mailmsg,
                    applicant.name_a,
                    approval.name_a,
                    mailParam.rno,
                    mailParam.remark,
                    formName,
                    cdate,
                    _Configuration.GetSection("SignFormPage").Value + url);
                _EmailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, cc ?? "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "OperableTypeReject";
                mailLog.remark = "OperableTypeReject-RejectEmail-单据驳回";
                mailLog.mailContent = content;
                mailLog.emplid = applicant.emplid;
                mailLog.emailAddress = applicant.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
            else
            {
                string content = string.Format(
                    template.mailmsg,
                    applicant.name_a,
                    approval.name_a,
                    mailParam.rno,
                    mailParam.remark,
                    formName,
                    cdate,
                    _Configuration.GetSection("SignFormPage").Value + url);

                _EmailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, replaceMail ?? (signMail.Count > 0 ? string.Join(";", signMail) : ""), content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "RejectEmail";
                mailLog.remark = "RejectEmail-单据驳回";
                mailLog.mailContent = content;
                mailLog.emplid = applicant.emplid;
                mailLog.emailAddress = applicant.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }

        /// <summary>
        /// 付款清單拒绝邮件通知
        /// </summary>
        public async Task RejectPaymentEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.PaymentReject, MailTemplateModule.Ap);
            if (template == null) return;  // 模板为空则直接返回
            List<CashPaymentHead> payList = await _cashPaymentHeadRepository.QueryPayListBySysNo(new List<string> { mailParam.rno });
            string cdate = payList.FirstOrDefault()?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = payList.FirstOrDefault()?.cuser ?? "";
            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;
            EmployeeInfo finance = await _EmployeeInfoRepository.QueryByEmplid(mailParam.cuser);
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");
            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;
            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string subject = string.Format(template.subject, formName, mailParam.rno);
            //制作待签核单据的URL
            string url = getSignLink(mailParam.formcode, mailParam.rno).Result;
            string content = string.Format(
                template.mailmsg,
                finance.name_a,
                approval.name_a,
                mailParam.rno,
                mailParam.remark,
                formName,
                cdate,
                _Configuration.GetSection("SignFormPage").Value + url);
            _EmailHelper.SendEmail(subject, replaceMail ?? finance.email_address_a, "", content);
            MailLog mailLog = new MailLog();
            mailLog.cdate = new DateTime();
            mailLog.company = mailParam.company;
            mailLog.rno = mailParam.rno;
            mailLog.formcode = mailParam.formcode;
            mailLog.status = "Y";
            mailLog.mail = subject;
            mailLog.cuser = "RejectPaymentEmail";
            mailLog.remark = "RejectPaymentEmail-付款签核驳回";
            mailLog.mailContent = content;
            mailLog.emplid = applicant.emplid;
            mailLog.emailAddress = applicant.email_address_a;
            mailLog.isdeleted = false;
            await _MailLogRepository.InsertAsync(mailLog);
        }

        /// <summary>
        /// 簽核人員離職通知IT人員
        /// </summary>
        public async Task IsApproverResigned(MailParam mailParam)
        {
            StringBuilder sapMessageTable = new StringBuilder();

            // 模板为空则直接返回
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.Resigned, MailTemplateModule.Ap);
            if (template == null) return;

            // 取得設定該公司別的IT人員Email
            var companyIT = await _bDContactWindowRepository.QueryEmailByCompany(mailParam.company);

            // 如果有找到 IT 人員，就用 ; 串接，否則用模板的 helpdesk
            string replaceMail = (companyIT != null && companyIT.Any())
                ? string.Join(";", companyIT)
                : template.helpdesk;

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;
            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            string subject = string.Format(template.subject, formName, mailParam.rno);

            //制作待签核单据的URL
            string url = getSignLink(mailParam.formcode, mailParam.rno).Result;

            sapMessageTable.Append
            (@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'>
                <tbody><tr><td>Emplid</td><td>StepName</td><td>Name</td><td>Termination Time</td></tr>");
            foreach (var item in mailParam.resignedEmplidsList)
            {
                sapMessageTable.Append($"<tr><td>{item?.emplid}</td><td>{item?.stepname}</td><td>{item?.name}</td><td>{item?.termination_dt}</td></tr>");
            }
            sapMessageTable.Append(@"</tbody></table>");

            string content = string.Format(
                template.mailmsg,
                sapMessageTable,
                _Configuration.GetSection("SignFormPage").Value + url);

            // 寄信
            _EmailHelper.SendEmail(subject, replaceMail, "", content);

            // 信件 LOG
            var mailLog = new MailLog
            {
                cdate = DateTime.Now,
                company = mailParam.company,
                rno = mailParam.rno,
                formcode = mailParam.formcode,
                status = "Y",
                mail = subject,
                cuser = "ApproverResigned",
                remark = "ApproverResigned-簽核人以離職",
                mailContent = content,
                emailAddress = replaceMail,
                isdeleted = false
            };

            await _MailLogRepository.InsertAsync(mailLog);
        }

        /// <summary>
        /// 返回邮件通知
        /// </summary>

        public async Task ReturnEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.ReturnApply, MailTemplateModule.Ap);

            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            string cdate = cashHead?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = cashHead?.cuser ?? "";

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            EmployeeInfo cancel = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string subject = string.Format(template.subject, formName, cashHead.rno);
            //制作待签核单据的URL
            string url = getApplicationLink(cashHead.formcode, cashHead.rno).Result;
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                approval.name_a,
                mailParam.rno,
                mailParam.remark,
                formName,
                cdate,
            _Configuration.GetSection("SignFormPage").Value + url);

            _EmailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
            MailLog mailLog = new MailLog();
            mailLog.cdate = new DateTime();
            mailLog.company = mailParam.company;
            mailLog.rno = mailParam.rno;
            mailLog.formcode = mailParam.formcode;
            mailLog.status = "Y";
            mailLog.mail = subject;
            mailLog.cuser = "ReturnEmail";
            mailLog.remark = "ReturnEmail-单据返回";
            mailLog.mailContent = content;
            mailLog.emplid = applicant.emplid;
            mailLog.emailAddress = applicant.email_address_a;
            mailLog.isdeleted = false;
            await _MailLogRepository.InsertAsync(mailLog);
        }
        /// <summary>
        /// 系統签核拒绝邮件通知
        /// </summary>
        public async Task JobRejectEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.RejectApply, MailTemplateModule.Ap);
            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            string applyuser = cashHead.cuser;
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(applyuser);
            string subject = string.Format(template.subject, applicant.name_a);
            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            string content = string.Format(template.mailmsg, applicant.name_a, "system", mailParam.rno, mailParam.remark, _Configuration.GetSection("SignFormPage").Value + url);
            _EmailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);
            MailLog mailLog = new MailLog();
            mailLog.cdate = new DateTime();
            mailLog.company = mailParam.company;
            mailLog.rno = mailParam.rno;
            mailLog.formcode = mailParam.formcode;
            mailLog.status = "Y";
            mailLog.mail = subject;
            mailLog.cuser = "JobRejectEmail";
            mailLog.remark = "JobRejectEmail-uber使用";
            mailLog.mailContent = content;
            mailLog.emplid = applicant.emplid;
            mailLog.emailAddress = applicant.email_address_a;
            mailLog.isdeleted = false;
            await _MailLogRepository.InsertAsync(mailLog);
        }

        /// <summary>
        /// 單據取消通知簽核待签核和未签核人
        /// </summary>
        public async Task CanceledEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.Canceled, MailTemplateModule.Ap);
            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            string cdate = cashHead?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = cashHead?.cuser ?? "";

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");
            List<string> signMail = new List<string>();
            if (!string.IsNullOrEmpty(mailParam.signUser))
            {
                string[] signUsers = mailParam.signUser.Split(",");
                foreach (var signUser in signUsers)
                {
                    EmployeeInfo sign = await _EmployeeInfoRepository.QueryByEmplid(signUser);
                    if (sign != null && IsValidEmail(sign.email_address_a))
                    {
                        signMail.Add(sign.email_address_a);
                    }
                }
            }
            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            string subject = string.Format(template.subject, formName, cashHead.rno);
            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            // mailtemple mailtype=6：{0}=rno {1}=申請人 {2}=取消原因 {3}=表單名 {4}=申請日 {5}=連結
            string content = string.Format(
                template.mailmsg,
                mailParam.rno,
                applicant.name_a,
                mailParam.remark,
                formName,
                cdate,
                _Configuration.GetSection("SignFormPage").Value + url);

            _EmailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, replaceMail ?? (signMail.Count > 0 ? string.Join(";", signMail) : ""), content);
            MailLog mailLog = new MailLog();
            mailLog.cdate = new DateTime();
            mailLog.company = mailParam.company;
            mailLog.rno = mailParam.rno;
            mailLog.formcode = mailParam.formcode;
            mailLog.status = "Y";
            mailLog.mail = subject;
            mailLog.cuser = "CanceledEmail";
            mailLog.remark = "CanceledEmail-单据取消";
            mailLog.mailContent = content;
            mailLog.emplid = applicant.emplid;
            mailLog.emailAddress = applicant.email_address_a;
            mailLog.isdeleted = false;
            await _MailLogRepository.InsertAsync(mailLog);
        }

        /// <summary>
        /// 付款清单主管待签核邮件
        /// </summary>
        public async Task PayMentPendingApprovalEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.PaymentPending, MailTemplateModule.Ap);
            if (template == null) return;  // 模板为空则直接返回
            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            List<CashPaymentDetail> detailList = await _CashPaymentDetailRepository.QueryPayListByRno(mailParam.rno);
            List<string> sysNoList = detailList.Select(d => d.SysNo).Distinct().ToList();
            CashPaymentHead cashPaymentHead = (await _cashPaymentHeadRepository.QueryPayListBySysNoAndStatus(sysNoList)).FirstOrDefault();
            EmployeeInfo applicant = null;
            if (cashPaymentHead.cuser != null)
            {
                applicant = await _EmployeeInfoRepository.QueryByEmplid(cashPaymentHead.cuser);
            }
            else
            {
                applicant = await _EmployeeInfoRepository.QueryByEmplid(mailParam.cuser);
            }
            EmployeeInfo signer = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string PaymentList = template.language switch
            {
                "tw" => "付款清單",
                "mx" => "付款清单",
                "en" => "Payment List",
                "cn" => "付款清单",
                _ => "Payment List",
            };
            string cdate = (DateTime.Now).ToString("yyyy-MM-dd");
            string subject = string.Format(template.subject);
            string content = string.Format(
                template.mailmsg,
                signer.name_a,
                cashPaymentHead.SysNo,
                PaymentList,
                cdate,
                applicant != null ? applicant.name_a : "",
                _Configuration.GetSection("PaymentListApprovePage").Value);

            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(cashPaymentHead.AssignedEmplid);
            if (approval != null)
            {
                _EmailHelper.SendEmail(subject, replaceMail ?? approval.email_address_a, "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "PayMentPending";
                mailLog.remark = "PayMentPendingApprovalEmail-付款待签核";
                mailLog.mailContent = content;
                mailLog.emplid = applicant.emplid;
                mailLog.emailAddress = applicant.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
            else
            {
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "PayMentPending";
                mailLog.remark = "PayMentPendingApprovalEmail-付款待签核";
                mailLog.mailContent = content;
                mailLog.emailAddress = applicant.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }
        /// <summary>
        /// Sap 入账回传 错误邮件通知
        /// </summary>
        public async Task SapErrorEmail(MailParam mailParam, List<CashCarryDetailDto> allCashCarryDetails)
        {
            StringBuilder sapMessageTable = new StringBuilder();

            // 1.查询收件人信息以及邮件模板
            string recipient = mailParam.signUser;// 收件人
            EmployeeInfo empInfo = await _EmployeeInfoRepository.QueryByEmplid(recipient);
            if (empInfo == null) return;
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company ?? "ALL", (int)MailTemplateType.SapError, MailTemplateModule.Ap);
            if (template == null) return;

            // 4.构建邮件内容
            sapMessageTable.Append(@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr><td>Application Number</td><td>Posting Date</td><td>Company</td><td>Reference</td><td>Posting Key</td><td>Line Text</td><td>Amount in Document Currency</td><td>Post Status</td><td>Error Message</td></tr>");
            foreach (var item in allCashCarryDetails)
            {
                sapMessageTable.Append($"<tr><td>{item.rno}</td><td>{item.postdate}</td><td>{item.companysap}</td><td>{item.@ref}</td><td>{item.postkey}</td><td>{item.linetext}</td><td>{item.actamt1}</td><td>{item.post_status}</td><td>{item.sapmessage}</td></tr>");
            }
            sapMessageTable.Append(@"</tbody></table>");

            string replaceMail = await QueryReplaceMail(mailParam.company);
            string mailSubject = String.Format(template.subject, empInfo.name_a);
            string mailTemplate = template.mailmsg;
            string content = string.Format(template.mailmsg, empInfo.name_a, _Configuration.GetSection("FrontDomain").Value, sapMessageTable.ToString());
            string mailMsg = String.Format(mailTemplate,
                           empInfo.name_a,                     // {0} 收件人姓名
                           _Configuration.GetSection("FrontDomain").Value, // {1} 系统链接
                           sapMessageTable.ToString()// {2} 表格内容
                            );
            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);

            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(empInfo.email_address_a))
                {
                    _EmailHelper.SendEmail(mailSubject, empInfo.email_address_a, "", mailMsg, mailParam.file, mailParam.fileName);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = mailSubject;
                    mailLog.cuser = "SapErrorEmail";
                    mailLog.remark = "Sap 入账回传 错误邮件通知";
                    mailLog.mailContent = mailMsg;
                    mailLog.emplid = replaceMail ?? empInfo.emplid;
                    mailLog.emailAddress = replaceMail ?? empInfo.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(mailSubject, string.Join(";", validEmails) ?? empInfo.email_address_a, "", content, mailParam.file, mailParam.fileName);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = mailSubject;
                mailLog.cuser = "SapErrorEmail";
                mailLog.remark = "Sap 入账回传 错误邮件通知---replaceMail";
                mailLog.mailContent = mailMsg;
                mailLog.emplid = replaceMail ?? empInfo.emplid;
                mailLog.emailAddress = replaceMail ?? empInfo.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }

        /// <summary>
        /// 抛送sap失败，程式错误日志邮件通知
        /// </summary>
        public async Task sapErrorLog(List<ToSapLog> toSapLogList)
        {
            Mailtemplate template = null;
            //A：查询邮件模板，催签模板，
            template = await _MailtemplateRepository.GetTemplate("IT", (int)MailTemplateType.ErrorMail, MailTemplateModule.Ap);

            StringBuilder remindTable = new StringBuilder();
            if (template == null) return;

            remindTable.Append(@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr><td> ErrorType </td><td>Rno</td><td>Company</td><td>Seq</td><td>Message</td></tr>");
            foreach (var item in toSapLogList)
            {
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(item.rno);
                remindTable.Append(@$"<tr><td>{item.logType}</td><td>{item.rno}</td><td>{cashHead.company}</td><td>{item.seq}</td><td>{item.tosapmessage}</td></tr>");
            }
            remindTable.Append(@"</tbody></table>");
            // E:邮件通知人
            string mailSubject = template.subject;
            string mailTemplate = template.mailmsg;
            string mailMsg = String.Format(mailTemplate,
                               remindTable.ToString() // {0} 表格内容
                              );
            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite("IT");
            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                _EmailHelper.SendEmail(mailSubject, "ERS_Helpdesk.WHQ.Wistron@wistron.com", "", mailMsg);

            }
            var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
            _EmailHelper.SendEmail(mailSubject, string.Join(";", validEmails) ?? "jane_jian@wistron.com", "", mailMsg);
            Console.WriteLine("LogEmail successfully sent!");
        }

        /// <summary>
        /// Sap 入账回传 错误邮件通知--Job Use
        /// </summary>
        public async Task ReminderPostedFailMail(MailParam mailParam, List<CashCarryDetailDto> allCashCarryDetails)
        {
            StringBuilder sapMessageTable = new StringBuilder();

            // 1.查询收件人信息以及邮件模板
            string recipient = mailParam.signUser;// 收件人
            EmployeeInfo empInfo = await _EmployeeInfoRepository.QueryByEmplid(recipient);
            if (empInfo == null) return;
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company ?? "ALL", (int)MailTemplateType.ReminderPostedFail, MailTemplateModule.Ap);
            if (template == null) return;
            // 4.构建邮件内容
            sapMessageTable.Append(@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr><td>Application Number</td><td>Posting Date</td><td>Company</td><td>Reference</td><td>Posting Key</td><td>Line Text</td><td>Amount in Document Currency</td><td>Post Status</td><td>Error Message</td></tr>");
            foreach (var item in allCashCarryDetails)
            {
                sapMessageTable.Append($"<tr><td>{item.rno}</td><td>{item.postdate}</td><td>{item.companysap}</td><td>{item.@ref}</td><td>{item.postkey}</td><td>{item.linetext}</td><td>{item.actamt1}</td><td>{item.post_status}</td><td>{item.sapmessage}</td></tr>");
            }
            sapMessageTable.Append(@"</tbody></table>");

            string replaceMail = await QueryReplaceMail(mailParam.company);
            string mailSubject = String.Format(template.subject, empInfo.name_a);
            string mailTemplate = template.mailmsg;
            string mailMsg = String.Format(mailTemplate,
                           empInfo.name_a,                     // {0} 收件人姓名
                           _Configuration.GetSection("FrontDomain").Value, // {1} 系统链接
                           sapMessageTable.ToString()// {2} 表格内容
                            );
            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);

            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(empInfo.email_address_a))
                {
                    _EmailHelper.SendEmail(mailSubject, empInfo.email_address_a, "", mailMsg, mailParam.file, mailParam.fileName);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(mailSubject, string.Join(";", validEmails) ?? empInfo.email_address_a, "", mailMsg, mailParam.file, mailParam.fileName);

            }
        }

        /// <summary>
        /// 抛送sap失败，程式错误日志邮件通知--Job Use
        /// </summary>
        public async Task NotifyPostingFailMail(MailParam mailParam, List<ToSapLog> toSapLogList)
        {
            Mailtemplate template = null;
            //A：查询邮件模板，模板，
            template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.NotifyPostingFail, MailTemplateModule.Ap);

            EmployeeInfo empInfo = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            if (empInfo == null) return;

            StringBuilder remindTable = new StringBuilder();
            if (template == null) return;

            remindTable.Append(@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr><td> ErrorType </td><td>Rno</td><td>Company</td><td>Seq</td><td>Message</td></tr>");
            foreach (var item in toSapLogList)
            {
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(item.rno);
                remindTable.Append(@$"<tr><td>{item.logType}</td><td>{item.rno}</td><td>{cashHead.company}</td><td>{item.seq}</td><td>{item.tosapmessage}</td></tr>");
            }
            remindTable.Append(@"</tbody></table>");
            // E:邮件通知人
            string mailSubject = template.subject;
            string mailTemplate = template.mailmsg;
            string mailMsg = String.Format(mailTemplate,
                               remindTable.ToString() // {0} 表格内容
                              );
            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);

            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(empInfo.email_address_a))
                {
                    _EmailHelper.SendEmail(mailSubject, empInfo.email_address_a, "", mailMsg, mailParam.file, mailParam.fileName);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = mailSubject;
                    mailLog.cuser = "NotifyPostingFailMail";
                    mailLog.remark = "NotifyPostingFailMail-抛送sap失败，程式错误日志邮件通知--Job Use";
                    mailLog.mailContent = mailMsg;
                    mailLog.emplid = empInfo.emplid;
                    mailLog.emailAddress = empInfo.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(mailSubject, string.Join(";", validEmails) ?? empInfo.email_address_a, "", mailMsg, mailParam.file, mailParam.fileName);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = mailSubject;
                mailLog.cuser = "NotifyPostingFailMail";
                mailLog.remark = "NotifyPostingFailMail-抛送sap失败，程式错误日志邮件通知--Job Use(replaceMail)";
                mailLog.mailContent = mailMsg;
                mailLog.emplid = empInfo.emplid;
                mailLog.emailAddress = empInfo.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }

        /// <summary>
        /// 每日提醒郵件
        /// </summary>
        public async Task RemindMail(MailParam mailParam)
        {
            if (mailParam == null || string.IsNullOrWhiteSpace(mailParam.rno))
            {
                return;
            }

            // 單號皆為繳款單時走 AR 催簽（mailtype=8 含繳款狀態 {8}）
            if (await IsArPaymentRemindAsync(mailParam))
            {
                mailParam.module = MailTemplateModule.Ar;
                await _ArMailDomainService.RemindMail(mailParam);
                return;
            }

            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = null;
            //A：查询邮件模板，催签模板，
            template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.Remind, MailTemplateModule.Ap);
            if (template == null)
            {
                template = await _MailtemplateRepository.GetTemplate("ALL", (int)MailTemplateType.Remind, MailTemplateModule.Ap);
            }
            StringBuilder remindTable = new StringBuilder();
            if (template == null) return;
            // B:拆分单号
            var rnoList = mailParam.rno.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

            // C:查询所有相关的 CashHead 数据
            var cashHeadList = await _CashHeadRepository.GetCashHead(rnoList);
            if (cashHeadList == null || !cashHeadList.Any())
            {
                return;
            }
            string language = template.language;

            //D: 构建邮件表格
            string formtypeMail = "Application Type";
            string rnoMail = "Application No";
            string cdateMail = "Application Date";
            string cemplidMail = "Application Name";
            switch (language)
            {
                case "cn":
                    formtypeMail = "单据类型";
                    rnoMail = "申请单号";
                    cdateMail = "申请日期";
                    cemplidMail = "申请人";
                    break;

                case "tw":
                    formtypeMail = "單據類型";
                    rnoMail = "申請單號";
                    cdateMail = "申請日期";
                    cemplidMail = "申請人";
                    break;
                default:
                    formtypeMail = "Application Type";
                    rnoMail = "Application No";
                    cdateMail = "Application Date";
                    cemplidMail = "Application Name";
                    break;
            }

            remindTable.Append(@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr><td>{formtypeMail}</td><td>{rnoMail}</td><td>{cdateMail}</td><td>{cemplidMail}</td></tr>");
            foreach (var item in cashHeadList)
            {

                BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(item.formcode);
                string defaultformName = formdata.FormName;
                string formname = formdata != null ? language switch
                {
                    "tw" => formdata.FormName ?? defaultformName, // 中文繁体
                    "vn" => formdata.FormNameVN ?? defaultformName,   // 越南语
                    "mx" => formdata.FormNameES ?? defaultformName,   // 西班牙语
                    "en" => formdata.FormNameEN ?? defaultformName,   // 英语
                    "cn" => formdata.FormNameCN ?? defaultformName,   //简体中文
                    _ => formdata.FormNameCN ?? defaultformName,        // 默认语言（例如英文）
                } : defaultformName;
                string cdate = item?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
                EmployeeInfo info = await _EmployeeInfoRepository.QueryByEmplid(item.cuser);
                string cname = info != null ? info.name_a : item.cname;
                remindTable.Append(@$"<tr><td>{formname}</td><td>{item.rno}</td><td>{cdate}</td><td>{cname}</td></tr>");
            }
            remindTable.Append(@"</tbody></table>");

            int totalPendingDocuments = cashHeadList.Count;

            // E:邮件通知人
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string mailSubject = String.Format(template.subject, employeeInfo != null ? employeeInfo.name_a : cashHeadList.FirstOrDefault().cuser, totalPendingDocuments);
            string mailTemplate = template.mailmsg;
            string recipientName = employeeInfo != null ? employeeInfo.name_a : cashHeadList.FirstOrDefault().cuser;
            string frontDomain = _Configuration.GetSection("FrontDomain").Value;
            // AP 催簽僅用 {0}{1}{2}；多傳 {3}~{8} 以免誤用含繳款狀態占位的範本時 Format 例外
            string content = string.Format(
                template.mailmsg,
                recipientName,
                frontDomain,
                remindTable.ToString(),
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty);
            string mailMsg = String.Format(
                mailTemplate,
                recipientName,
                frontDomain,
                remindTable.ToString(),
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty);
            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(cashHeadList.FirstOrDefault().company);
            if ((replaceEmployees == null || replaceEmployees.Count == 0)
                && employeeInfo != null
                && IsValidEmail(employeeInfo.email_address_a))
            {
                _EmailHelper.SendEmail(mailSubject, employeeInfo.email_address_a, "", mailMsg);
            }
            else
            {
                Console.Write("remindMail--------------");
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(mailSubject, string.Join(";", validEmails) ?? employeeInfo.email_address_a, "", content);

            }

        }

        /// <summary>
        /// 催簽單號是否皆為繳款單（ar_payment_head）
        /// </summary>
        private async Task<bool> IsArPaymentRemindAsync(MailParam mailParam)
        {
            if (string.Equals(mailParam.module, MailTemplateModule.Ar, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            List<string> rnoList = mailParam.rno
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            if (rnoList.Count == 0)
            {
                return false;
            }

            List<ArPaymentHead> arHeads = await _ArPaymentHeadRepository.GetByRnoAsyncList(rnoList);
            return arHeads != null && arHeads.Count > 0 && arHeads.Count == rnoList.Count;
        }

        public async Task OverThreeDayRemind(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = null;
            //A：查询邮件模板

            template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.OverThreeDayRemind, MailTemplateModule.Ap);
            if (template == null)
            {
                template = await _MailtemplateRepository.GetTemplate("ALL", (int)MailTemplateType.OverThreeDayRemind, MailTemplateModule.Ap);
            }
            if (template == null || string.IsNullOrEmpty(template.mailmsg))
            {
                Console.WriteLine($"No valid mail template found for company: {mailParam.company} or 'ALL'. Stopping email.");
                return;
            }
            // B:拆分单号
            var rnoList = mailParam.rno.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

            // C:查询所有相关的 CashHead 数据
            var cashHeadList = await _CashHeadRepository.GetCashHead(rnoList);
            if (cashHeadList == null || !cashHeadList.Any())
            {
                return;
            }
            string language = template.language;

            //D: 构建邮件表格
            string formtypeMail = "Application Type";
            string rnoMail = "Application No";
            string cdateMail = "Application Date";
            string cemplidMail = "Application Name";
            string pendingOnMail = "Pending On";
            string pendingDaysMail = "Pending Days";
            switch (language)
            {
                case "cn":
                    formtypeMail = "单据类型";
                    rnoMail = "申请单号";
                    cdateMail = "申请日期";
                    cemplidMail = "申请人";
                    pendingOnMail = "待签核人";
                    pendingDaysMail = "停留天数";
                    break;

                case "tw":
                    formtypeMail = "單據類型";
                    rnoMail = "申請單號";
                    cdateMail = "申請日期";
                    cemplidMail = "申請人";
                    pendingOnMail = "待簽核人";
                    pendingDaysMail = "停留天數";
                    break;
                default:
                    formtypeMail = "Application Type";
                    rnoMail = "Application No";
                    cdateMail = "Application Date";
                    cemplidMail = "Application Name";
                    pendingOnMail = "Pending On";
                    pendingDaysMail = "Pending Days";
                    break;
            }

            StringBuilder remindTable = new StringBuilder();
            remindTable.Append(@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr><td>{formtypeMail}</td><td>{rnoMail}</td><td>{cdateMail}</td><td>{cemplidMail}</td><td>{pendingOnMail}</td><td>{pendingDaysMail}</td></tr>");
            var hasValidData = false; // 标记是否至少有一个有效的流程

            foreach (var item in cashHeadList)
            {
                if (template == null) return;

                BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(item.formcode);
                string defaultformName = formdata.FormName;

                string formname = formdata != null ? language switch
                {
                    "tw" => formdata.FormName ?? defaultformName, // 中文繁体
                    "vn" => formdata.FormNameVN ?? defaultformName,   // 越南语
                    "mx" => formdata.FormNameES ?? defaultformName,   // 西班牙语
                    "en" => formdata.FormNameEN ?? defaultformName,   // 英语
                    "cn" => formdata.FormNameCN ?? defaultformName,   //简体中文
                    _ => formdata.FormNameCN ?? defaultformName,        // 默认语言（例如英文）
                } : defaultformName;

                ApprovalFlow flow = (await _ApprovalFlowRepository.GetApprovalFlowByRnoAndStatus(item.rno, ERSConsts.FormStatus.PendingApproval.ToValue()))
                                     .FirstOrDefault();
                if (flow == null)
                {
                    continue;
                }
                var emplIds = flow.aassignedemplid.Split(';');
                var pendingNames = new List<string>();
                foreach (var emplid in emplIds)
                {
                    var pendingInfo = await _EmployeeInfoRepository.QueryByEmplid(emplid);
                    if (pendingInfo != null)
                    {
                        pendingNames.Add(pendingInfo.emplid + "(" + pendingInfo.name_a + ")");
                    }
                    else
                    {
                        pendingNames.Add(emplid);
                    }
                }
                string pendingNameresult = string.Join(", ", pendingNames);
                int pendingDays = 0;
                var prevStep = (await _ApprovalFlowRepository.GetApprovalFlowByRno(flow.rno))
                    .Where(f => f.count == flow.count && f.step == flow.step - 1 && f.status == ERSConsts.FormStatus.Approved.ToValue())
                    .OrderByDescending(f => f.step)
                    .FirstOrDefault();

                DateTime? startDate = prevStep?.approvedate ?? prevStep?.mdate ?? prevStep?.cdate;
                if (!startDate.HasValue)
                    continue;

                DateTime now = DateTime.Now;
                DateTime temp = startDate.Value.Date;
                while (temp < now.Date)
                {
                    if (temp.DayOfWeek != DayOfWeek.Saturday && temp.DayOfWeek != DayOfWeek.Sunday)
                        pendingDays++;
                    temp = temp.AddDays(1);
                }
                hasValidData = true; // 标记为有有效的流程
                string mailformname = !string.IsNullOrEmpty(formname) ? formname : defaultformName;
                string mailrno = !string.IsNullOrEmpty(item.rno) ? item.rno : "";
                string cdate = item?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
                EmployeeInfo info = await _EmployeeInfoRepository.QueryByEmplid(item.cuser);
                string cname = info != null ? info.name_a : item.cname;
                remindTable.Append(@$"<tr><td>{mailformname}</td><td>{mailrno}</td><td>{cdate}</td><td>{cname}</td><td>{pendingNameresult}</td><td>{pendingDays}</td></tr>");
            }
            remindTable.Append(@"</tbody></table>");
            // 如果没有有效数据，提前退出方法
            if (!hasValidData)
            {
                Console.WriteLine("No valid data found to populate Remind Table. Stopping email.");
                return;
            }

            // E:邮件通知人
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string mailSubject = String.Format(template.subject, employeeInfo.name_a);
            string mailTemplate = template.mailmsg;
            string finalContent = String.Format(template.mailmsg,
                                    employeeInfo.name_a,
                                    _Configuration.GetSection("FrontDomain").Value,
                                    remindTable.ToString()
                                    );
            // 验证 remindTable
            if (string.IsNullOrEmpty(remindTable.ToString()) || remindTable.ToString().Contains("<tbody></tbody>"))
            {
                return;
            }
            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(cashHeadList.FirstOrDefault().company);

            // 然后根据逻辑发送给接收者
            if (replaceEmployees == null || !replaceEmployees.Any())
            {
                if (IsValidEmail(employeeInfo.email_address_a))
                {
                    _EmailHelper.SendEmail(mailSubject, employeeInfo.email_address_a, "", finalContent);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = mailSubject;
                    mailLog.cuser = "OverThreeDayRemind";
                    mailLog.remark = "OverThreeDayRemind-三天未签核邮件";
                    mailLog.mailContent = finalContent;
                    mailLog.emplid = employeeInfo.emplid;
                    mailLog.emailAddress = employeeInfo.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(mailSubject, string.Join(";", validEmails) ?? employeeInfo.email_address_a, "", finalContent);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = mailSubject;
                mailLog.cuser = "OverThreeDayRemind";
                mailLog.remark = "OverThreeDayRemind-三天未签核邮件--replaceMail";
                mailLog.mailContent = finalContent;
                mailLog.emplid = employeeInfo.emplid;
                mailLog.emailAddress = employeeInfo.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }

        }

        /// <summary>
        /// 付款后发送邮件 給收款人
        /// </summary>
        public async Task SendMailToUserForPaymenttest(MailParam mailParam, string payment)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.Payment, MailTemplateModule.Ap);
            List<CashHead> cashHeads = new List<CashHead>
            {
                new CashHead {
                    payeeId = "K24020138",
                    amount = 20000,
                    cname= "韋淅強",
                    formcode = "中國建設銀行",
                    cuser="Wiwi Wei",
                    rno = "A25071500001",
                    deptid = "ML3321",
                    payeeaccount= "2025/07/20",
                    bank = "中國建設銀行",
                }
            };
            StringBuilder paymentTable = new StringBuilder();
            paymentTable.Append(@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr><td>{L["PaymentMail-Deptid"]}</td><td>{L["PaymentMail-Emplid"]}</td><td>{L["PaymentMail-AccountName"]}</td><td>{L["PaymentMail-Bankid"]}</td><td>{L["PaymentMail-Amount"]}</td><td>{L["PaymentMail-Purpose"]}</td><td>{L["PaymentMail-Summons"]}</td><td>{L["PaymentMail-PostingDate"]}</td><td>{L["PaymentMail-Reference"]}</td><td>{L["PaymentMail-Content"]}</td><td>{L["PaymentMail-Payment"]}</td></tr>");
            foreach (var item in cashHeads)
            {
                paymentTable.Append(@$"<tr><td>{item.deptid}</td><td>{item.payeeId}</td><td>{item.cname}</td><td>{item.bank}</td><td>{item.amount}</td><td>{item.formcode}</td><td>{item.company}</td><td>{item.cdate}</td><td>{item.rno}</td><td>{item.payment}</td><td>{item.payeeaccount}</td></tr>");
            }
            paymentTable.Append(@"</tbody></table>");
            //邮件通知人
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(mailParam.cuser);
            string subject = string.Format(template.subject, mailParam.rno, "薪資請款");
            string content = string.Format(template.mailmsg, employeeInfo.name_a, replaceMail == null ? mailParam.signTable : paymentTable.ToString(), payment, _Configuration.GetSection("FrontDomain").Value);
            _EmailHelper.SendEmail(subject, replaceMail ?? employeeInfo.email_address_a, "", content, mailParam.file, mailParam.fileName);
        }
        public async Task<bool> SendMail(string mailLists, string msg, string subject)
        {
            if (!string.IsNullOrEmpty(mailLists))
            {
                _EmailHelper.SendEmail(subject, mailLists, "", msg);
            }
            else
            {
                _EmailHelper.SendEmail(subject, "Jane_Jian@wistron.com", "", msg);
            }
            return true;
        }

        /// <summary>
        /// 入賬簽核同意通知(通知會計初審1&2），type=9
        /// </summary>
        public async Task AgreeCreditEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.ConfirmPostedApprove, MailTemplateModule.Ap);

            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            CashCarryhead cashCarryhead = await _CashCarryheadRepository.GetByRno(mailParam.rno);

            string cdate = cashHead?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = cashHead?.cuser ?? "";
            string cc = null;
            // 只有当申请人和收款人都存在且不相同时，才带上收款人
            if (!string.IsNullOrEmpty(cashHead.cuser) && !string.IsNullOrEmpty(cashHead.payeeId) && cashHead.cuser != cashHead.payeeId)
            {
                EmployeeInfo ccinfo = await _EmployeeInfoRepository.QueryByEmplid(cashHead.payeeId);
                cc = IsValidEmail(ccinfo?.email_address_a) ? ccinfo.email_address_a : null;
            }

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            EmployeeInfo finance1 = await _EmployeeInfoRepository.QueryByEmplid(cashCarryhead.Acctant);
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string subject = string.Format(template.subject, formName, cashHead.rno);

            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            string content = string.Format(
                template.mailmsg,
                finance1.name_a,
                formName,
                mailParam.rno,
                cdate,
                applicant.name_a,
                _Configuration.GetSection("SignFormPage").Value + url);

            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);
            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(finance1.email_address_a))
                {
                    _EmailHelper.SendEmail(subject, finance1.email_address_a, "", content);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = subject;
                    mailLog.cuser = "AgreeCreditEmail";
                    mailLog.remark = "AgreeCreditEmail-入账结果签核同意";
                    mailLog.mailContent = content;
                    mailLog.emplid = finance1.emplid;
                    mailLog.emailAddress = finance1.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(subject, string.Join(";", validEmails) ?? finance1.email_address_a, "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "AgreeCreditEmail";
                mailLog.remark = "AgreeCreditEmail-入账结果签核同意-replaceMail";
                mailLog.mailContent = content;
                mailLog.emplid = finance1.emplid;
                mailLog.emailAddress = finance1.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);

            }
        }
        /// <summary>
        /// 入賬簽核退回通知(通知會計初審1&2），type=10
        /// </summary>
        public async Task RejectCreditEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.ConfirmPostedReject, MailTemplateModule.Ap);

            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            CashCarryhead cashCarryhead = await _CashCarryheadRepository.GetByRno(mailParam.rno);

            string cdate = cashHead?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = cashHead?.cuser ?? "";
            string cc = null;
            // 只有当申请人和收款人都存在且不相同时，才带上收款人
            if (!string.IsNullOrEmpty(cashHead.cuser) && !string.IsNullOrEmpty(cashHead.payeeId) && cashHead.cuser != cashHead.payeeId)
            {
                EmployeeInfo ccinfo = await _EmployeeInfoRepository.QueryByEmplid(cashHead.payeeId);
                cc = IsValidEmail(ccinfo?.email_address_a) ? ccinfo.email_address_a : null;
            }

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            EmployeeInfo finance1 = await _EmployeeInfoRepository.QueryByEmplid(cashCarryhead.Acctant);//入帐会计
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string subject = string.Format(template.subject, formName, cashHead.rno);
            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            string content = string.Format(
                template.mailmsg,
                finance1.name_a,
                formName,
                mailParam.rno,
                cdate,
                applicant.name_a,
                mailParam.remark,
                _Configuration.GetSection("SignFormPage").Value + url);

            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);
            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(finance1.email_address_a))
                {
                    _EmailHelper.SendEmail(subject, finance1.email_address_a, "", content);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = subject;
                    mailLog.cuser = "RejectCreditEmail";
                    mailLog.remark = "RejectCreditEmail-入账结果签核驳回";
                    mailLog.mailContent = content;
                    mailLog.emplid = finance1.emplid;
                    mailLog.emailAddress = finance1.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(subject, string.Join(";", validEmails) ?? finance1.email_address_a, "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "RejectCreditEmail";
                mailLog.remark = "RejectCreditEmail-入账结果签核驳回-replaceMail";
                mailLog.mailContent = content;
                mailLog.emplid = finance1.emplid;
                mailLog.emailAddress = finance1.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }
        public async Task PaperRemind(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.PaperRemind, MailTemplateModule.Ap);
            if (template == null) {
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "N";
                mailLog.mail = "Template 不存在！";
                mailLog.cuser = "PaperRemind";
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
                return;
            }
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(mailParam.cuser);
            string subject = string.Format(template.subject, mailParam.rno);
            string content = string.Format(template.mailmsg, applicant.name_a, mailParam.rno, _Configuration.GetSection("Print").Value);
            _EmailHelper.SendEmail(subject, replaceMail ?? applicant.email_address_a, "", content);

            MailLog mailLog2 = new MailLog();
            mailLog2.cdate = new DateTime();
            mailLog2.company = mailParam.company;
            mailLog2.rno = mailParam.rno;
            mailLog2.formcode = mailParam.formcode;
            mailLog2.status = "Y";
            mailLog2.mail = subject;
            mailLog2.cuser = "PaperRemind";
            mailLog2.remark = "纸本缴交提醒";
            mailLog2.mailContent = content;
            mailLog2.emplid = applicant.emplid;
            mailLog2.emailAddress = applicant.email_address_a;
            mailLog2.isdeleted = false;
            await _MailLogRepository.InsertAsync(mailLog2);
        }

        /// <summary>
        /// 付款清单 签核下一关或完成签核邮件通知
        /// </summary>
        public async Task PaymentNextLevelApprovalEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.NextApply, MailTemplateModule.Ap);
            string signUser = mailParam.NextSign;
            string formName = L["PaymentList"];

            if (template == null) return;

            string language = template.language;
            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;
            formName = formdata != null ? language switch
            {
                "tw" => formdata.FormName ?? defaultformName, // 中文繁体
                "vn" => formdata.FormNameVN ?? defaultformName,   // 越南语
                "mx" => formdata.FormNameES ?? defaultformName,   // 西班牙语
                "en" => formdata.FormNameEN ?? defaultformName,   // 英语
                "cn" => formdata.FormNameCN ?? defaultformName,   //简体中文
                _ => formdata.FormNameCN ?? defaultformName,        // 默认语言（例如英文）
            } : defaultformName;
            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(signUser);
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(mailParam.cuser);
            string cdate = DateTime.TryParse(mailParam?.cdate, out DateTime parsedDate)
                ? parsedDate.ToString("yyyy-MM-dd")
                : DateTime.Now.ToString("yyyy-MM-dd");
            if (template == null) return;
            string subject = string.Format(template.subject, formName, mailParam.rno);
            string content = string.Format(template.mailmsg, approval?.name_a, mailParam.rno, formName, cdate, applicant?.name_a, _Configuration.GetSection("PaymentListApprovePage").Value);
            _EmailHelper.SendEmail(subject, replaceMail ?? approval.email_address_a, "", content);
            MailLog mailLog = new MailLog();
            mailLog.cdate = new DateTime();
            mailLog.company = mailParam.company;
            mailLog.rno = mailParam.rno;
            mailLog.formcode = mailParam.formcode;
            mailLog.status = "Y";
            mailLog.mail = subject;
            mailLog.cuser = "PaymentNextLevel";
            mailLog.remark = "PaymentNextLevelApprovalEmail";
            mailLog.mailContent = content;
            mailLog.emplid = approval.emplid;
            mailLog.emailAddress = approval.email_address_a;
            mailLog.isdeleted = false;
            await _MailLogRepository.InsertAsync(mailLog);
        }

        /// <summary>
        /// 部分回转，会计返回给申请人，type=19
        /// </summary>
        public async Task ReverseReturnEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.ReverseReturn, MailTemplateModule.Ap);
            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            string cdate = cashHead?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = cashHead?.cuser ?? "";

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            EmployeeInfo signUserinfo = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);

            string subject = string.Format(template.subject, formName, cashHead.rno);
            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                signUserinfo.name,//会计
                mailParam.rno,
                mailParam.remark,
                formName,
                cdate,
                _Configuration.GetSection("SignFormPage").Value + url);

            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);
            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(applicant.email_address_a))
                {
                    _EmailHelper.SendEmail(subject, applicant.email_address_a, "", content);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = subject;
                    mailLog.cuser = "ReverseReturnEmail";
                    mailLog.remark = "ReverseReturnEmail-reverse后部分回转给签核人";
                    mailLog.mailContent = content;
                    mailLog.emplid = applicant.emplid;
                    mailLog.emailAddress = applicant.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(subject, string.Join(";", validEmails) ?? applicant.email_address_a, "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "ReverseReturnEmail";
                mailLog.remark = "ReverseReturnEmail-reverse后部分回转给签核人(replaceMail)";
                mailLog.mailContent = content;
                mailLog.emplid = applicant.emplid;
                mailLog.emailAddress = applicant.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }

        /// <summary>
        /// 全部回转，会计驳回，type=18
        /// </summary>
        public async Task ReverseRejectEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.ReverseReject, MailTemplateModule.Ap);
            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            string cdate = cashHead?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = cashHead?.cuser ?? "";

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            string signBossMail = mailParam.signUser;

            string subject = string.Format(template.subject, formName, cashHead.rno);
            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            string content = string.Format(
                template.mailmsg,
                applicant.name_a,
                mailParam.signUser,//会计
                mailParam.rno,
                mailParam.remark,
                formName,
                cdate,
                _Configuration.GetSection("SignFormPage").Value + url);

            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);
            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(applicant.email_address_a))
                {
                    _EmailHelper.SendEmail(subject, applicant.email_address_a, "", content);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = subject;
                    mailLog.cuser = "ReverseRejectEmail";
                    mailLog.remark = "ReverseRejectEmail-全部回转，会计驳回";
                    mailLog.mailContent = content;
                    mailLog.emplid = applicant.emplid;
                    mailLog.emailAddress = applicant.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(subject, string.Join(";", validEmails) ?? applicant.email_address_a, "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "ReverseRejectEmail";
                mailLog.remark = "ReverseRejectEmail-全部回转，会计驳回(replaceMail)";
                mailLog.mailContent = content;
                mailLog.emplid = applicant.emplid;
                mailLog.emailAddress = applicant.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }

        //会计回转，主管签核，Rject: Posted，type=21
        public async Task RejectReversingEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.RejectReversing, MailTemplateModule.Ap);

            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            CashCarryhead cashCarryhead = await _CashCarryheadRepository.GetByRno(mailParam.rno);
            string cdate = cashHead?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = cashHead?.cuser ?? "";

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            EmployeeInfo finance1 = await _EmployeeInfoRepository.QueryByEmplid(cashCarryhead.Acctant);
            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            string subject = string.Format(template.subject, cashHead.rno);
            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            string content = string.Format(
                template.mailmsg,
                finance1.name_a,
                mailParam.remark,
                formName,
                mailParam.rno,
                cdate,
                _Configuration.GetSection("SignFormPage").Value + url);

            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);
            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(finance1.email_address_a))
                {
                    _EmailHelper.SendEmail(subject, finance1.email_address_a, "", content);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = subject;
                    mailLog.cuser = "RejectReversingEmail";
                    mailLog.remark = "RejectReversingEmail-会计回转，主管签核";
                    mailLog.mailContent = content;
                    mailLog.emplid = finance1.emplid;
                    mailLog.emailAddress = finance1.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(subject, string.Join(";", validEmails) ?? finance1.email_address_a, "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "RejectReversingEmail";
                mailLog.remark = "RejectReversingEmail-会计回转，主管签核(replaceMail)";
                mailLog.mailContent = content;
                mailLog.emplid = finance1.emplid;
                mailLog.emailAddress = finance1.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }

        //会计回转，主管签核同意，Approved: Reverse，type=20
        public async Task ApprovedReversingEmail(MailParam mailParam)
        {
            string replaceMail = await QueryReplaceMail(mailParam.company);
            Mailtemplate template = await _MailtemplateRepository.GetTemplate(mailParam.company, (int)MailTemplateType.ApprovedReversing, MailTemplateModule.Ap);

            if (template == null) return;  // 模板为空则直接返回

            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(mailParam.rno);
            CashCarryhead cashCarryhead = await _CashCarryheadRepository.GetByRno(mailParam.rno);

            string cdate = cashHead?.cdate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            string cuser = cashHead?.cuser ?? "";

            BDForm formdata = await _BDFormRepository.GetEnNameByFormcode(mailParam.formcode);
            string defaultformName = formdata.FormName;

            EmployeeInfo applicant = await _EmployeeInfoRepository.QueryByEmplid(cuser);
            if (applicant == null)
                throw new NullReferenceException($"Applicant not found for user: {cuser}");

            string formName = formdata != null ? template.language switch
            {
                "tw" => formdata.FormName ?? defaultformName,
                "vn" => formdata.FormNameVN ?? defaultformName,
                "mx" => formdata.FormNameES ?? defaultformName,
                "en" => formdata.FormNameEN ?? defaultformName,
                "cn" => formdata.FormNameCN ?? defaultformName,
                _ => formdata.FormNameCN ?? defaultformName,
            } : defaultformName;

            EmployeeInfo finance1 = await _EmployeeInfoRepository.QueryByEmplid(cashCarryhead.Acctant);

            EmployeeInfo approval = await _EmployeeInfoRepository.QueryByEmplid(mailParam.signUser);
            string subject = string.Format(template.subject, cashHead.rno);
            //制作待签核单据的URL
            string url = getSignLink(cashHead.formcode, cashHead.rno).Result;
            string content = string.Format(
                template.mailmsg,
                finance1.name_a,
                formName,
                mailParam.rno,
                cdate,
                approval.name_a,
                _Configuration.GetSection("SignFormPage").Value + url);

            var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite(mailParam.company);
            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                if (IsValidEmail(finance1.email_address_a))
                {
                    _EmailHelper.SendEmail(subject, finance1.email_address_a, "", content);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = mailParam.company;
                    mailLog.rno = mailParam.rno;
                    mailLog.formcode = mailParam.formcode;
                    mailLog.status = "Y";
                    mailLog.mail = subject;
                    mailLog.cuser = "ApprovedReversingEmail";
                    mailLog.remark = "ApprovedReversingEmail-会计回转，主管签核同意";
                    mailLog.mailContent = content;
                    mailLog.emplid = finance1.emplid;
                    mailLog.emailAddress = finance1.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
                _EmailHelper.SendEmail(subject, string.Join(";", validEmails) ?? finance1.email_address_a, "", content);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = mailParam.company;
                mailLog.rno = mailParam.rno;
                mailLog.formcode = mailParam.formcode;
                mailLog.status = "Y";
                mailLog.mail = subject;
                mailLog.cuser = "ApprovedReversingEmail";
                mailLog.remark = "ApprovedReversingEmail-会计回转，主管签核同意(replaceMail)";
                mailLog.mailContent = content;
                mailLog.emplid = finance1.emplid;
                mailLog.emailAddress = finance1.email_address_a;
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }

        //付款后发送邮件
        public async Task SendMailToUserForPayment(string emplid, string sysno, string rno)
        {
            bool isSalary = false;
            var cashPaylist = (await _CashPaymentDetailRepository.WithDetailsAsync())
            .Where(w => w.SysNo == sysno && w.PayeeId == emplid)
            .Select(s => new
            {
                deptid = s.DeptId,
                payeeid = s.PayeeId,
                scname = s.ScName,
                payeeaccount = s.PayeeAccount,
                bank = s.Bank,
                amt = s.Amt,
                usage = s.Usage,
                docno = s.DocNo,
                postdate = s.PostDate.HasValue ? s.PostDate.Value.ToString("yyyy/MM/dd") : string.Empty,
                formcode = s.FormCode,
                rno = s.Rno,
                contnt = s.Contnt,
                payment = s.PaymentDate.HasValue ? Convert.ToDateTime(s.PaymentDate).ToString("yyyy/MM/dd") : string.Empty,
                company = s.company,
                paymentmethod = s.PaymentMethod
            }).ToList();

            EmployeeInfo empInfo = await (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => w.emplid == emplid).FirstOrDefaultAsync();
            //empInfoMail 是 empInfo 的“邮箱有效版本”
            EmployeeInfo empInfoMail = empInfo != null && !string.IsNullOrWhiteSpace(empInfo.email_address_a) && IsValidEmail(empInfo.email_address_a) ? empInfo : null;

            if (rno == null)
            {
                isSalary = false;
            }
            else
            {
                CashHead cashHead = await _CashHeadRepository.GetByNo(rno);
                if (cashHead == null)
                {
                    isSalary = false;
                }
                else
                {
                    isSalary = cashHead.formcode == ERSConsts.FormCode.CASH_X.ToString();
                }

                if (empInfo == null || string.IsNullOrWhiteSpace(empInfo.email_address_a) || !IsValidEmail(empInfo.email_address_a))
                {
                    if (cashHead != null)
                    {
                        empInfo = await (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => w.emplid == cashHead.cuser).FirstOrDefaultAsync();
                        empInfoMail = empInfo != null && !string.IsNullOrWhiteSpace(empInfo.email_address_a) && IsValidEmail(empInfo.email_address_a) ? empInfo : null;
                    }
                }
            }
            //读取模板
            var mail = (await _MailtemplateRepository.GetTemplate(cashPaylist.FirstOrDefault().company, (int)MailTemplateType.Payment, MailTemplateModule.Ap));
            string language = mail.language;

            string companyCode = cashPaylist.FirstOrDefault()?.company;
            BDCompanyCategory companyCategory = !string.IsNullOrEmpty(companyCode)
                ? await _companyRepository.GetCompanyByCode(companyCode)
                : null;
            bool isTwArea = string.Equals(companyCategory?.Area, "TW", StringComparison.OrdinalIgnoreCase);

            // 支付方式來源與查看明細相同：優先 paymentmethod，其次 carry PayTyp
            List<string> rnoList = cashPaylist.Select(x => x.rno).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            string creditPostKey = ERSConsts.SAPPostingKeyEnum.Credit.ToValue();
            var carryPayTypMap = (await _CashCarrydetailRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno) && w.PostKey == creditPostKey)
                .Select(w => new { w.rno, w.docno, w.PayTyp })
                .AsNoTracking()
                .ToList()
                .GroupBy(w => w.rno + "|" + (w.docno ?? string.Empty))
                .ToDictionary(g => g.Key, g => g.FirstOrDefault()?.PayTyp ?? string.Empty);

            string FormName = isSalary ? "Salary reimbursement" : "Expense reimbursement";
            string PaymentMailDeptid = "Department Code";
            string PaymentMailEmplid = "Employee ID";
            string PaymentMailAccountName = "Account Name";
            string PaymentMailBankid = "Bank";
            string PaymentMailAmount = "Amount";
            string PaymentMailPurpose = "Purpose";
            string PaymentMailSummons = "Document Number";
            string PaymentMailPostingDate = "Posting date";
            string PaymentMailContent = "Content";
            string PaymentMailPayment = "Payment Date";
            string PaymentMailFinance = "Finance";
            string PaymentMailPayMethod = "Payment Method";
            switch (language)
            {
                case "cn":
                    FormName = isSalary ? "薪资请款" : "费用报帐";
                    PaymentMailDeptid = "部门代码";
                    PaymentMailEmplid = "工号";
                    PaymentMailAccountName = "户名";
                    PaymentMailBankid = "银行";
                    PaymentMailAmount = "金额";
                    PaymentMailPurpose = "用途";
                    PaymentMailSummons = "传票号";
                    PaymentMailPostingDate = "会计入账日";
                    PaymentMailContent = "內容";
                    PaymentMailPayment = "付款日期";
                    PaymentMailFinance = "会计";
                    PaymentMailPayMethod = "支付方式";
                    break;

                case "tw":
                    FormName = isSalary ? "薪資請款" : "費用報帳";
                    PaymentMailDeptid = "部門代碼";
                    PaymentMailEmplid = "工號";
                    PaymentMailAccountName = "戶名";
                    PaymentMailBankid = "銀行";
                    PaymentMailAmount = "金額";
                    PaymentMailPurpose = "用途";
                    PaymentMailSummons = "傳票號";
                    PaymentMailPostingDate = "會計入帳日";
                    PaymentMailContent = "內容";
                    PaymentMailPayment = "付款日期";
                    PaymentMailFinance = "會計";
                    PaymentMailPayMethod = "支付方式";
                    break;
                default:
                    FormName = isSalary ? "Salary reimbursement" : "Expense reimbursement";
                    PaymentMailDeptid = "Department Code";
                    PaymentMailEmplid = "Employee ID";
                    PaymentMailAccountName = "Account Name";
                    PaymentMailBankid = "Bank";
                    PaymentMailAmount = "Amount";
                    PaymentMailPurpose = "Purpose";
                    PaymentMailSummons = "Document Number";
                    PaymentMailPostingDate = "Posting date";
                    PaymentMailContent = "Content";
                    PaymentMailPayment = "Payment Date";
                    PaymentMailFinance = "Finance";
                    PaymentMailPayMethod = "Payment Method";
                    break;
            }

            StringBuilder paymentTable = new StringBuilder();
            paymentTable.Append(@$"<table style='border-color:#d3d3d3; text-align: center; margin-top: 10px; margin-bottom: 10px; border-collapse: collapse;border-width:0px;' cellspacing='0' border='1'><tbody><tr><td>{PaymentMailDeptid}</td><td>{PaymentMailEmplid}</td><td>{PaymentMailAccountName}</td><td>{PaymentMailBankid}</td><td>{PaymentMailAmount}</td><td>{PaymentMailPurpose}</td><td>{PaymentMailSummons}</td><td>{PaymentMailPostingDate}</td><td>Reference</td><td>{PaymentMailContent}</td><td>{PaymentMailPayment}</td><td>{PaymentMailPayMethod}</td><td>{PaymentMailFinance}</td></tr>");
            foreach (var item in cashPaylist)
            {
                List<ApprovalFlow> approvalFlows = await _ApprovalFlowRepository.GetApprovalFlowByRnoAndStepNameAndStatus(item.rno, ERSConsts.FinanceSignType.Finance1.ToValue(), ERSConsts.FormStatus.Approved.ToValue());
                string financeName = approvalFlows.FirstOrDefault()?.approvername;
                string payMethodCode = item.paymentmethod;
                if (string.IsNullOrEmpty(payMethodCode))
                {
                    string carryKey = (item.rno ?? string.Empty) + "|" + (item.docno ?? string.Empty);
                    if (!carryPayTypMap.TryGetValue(carryKey, out payMethodCode) || string.IsNullOrEmpty(payMethodCode))
                    {
                        // 以 rno 再找一次（與查看明細 fallback 一致）
                        var rnoMatch = carryPayTypMap.FirstOrDefault(kv => kv.Key.StartsWith((item.rno ?? string.Empty) + "|"));
                        payMethodCode = rnoMatch.Value ?? string.Empty;
                    }
                }
                string payMethodDisplay = ConvertPaymentMethodForMail(payMethodCode, isTwArea, language);
                paymentTable.Append(@$"<tr><td>{item.deptid}</td><td>{item.payeeid}</td><td>{item.scname}</td><td>{item.bank}</td><td>{item.amt}</td><td>{item.usage}</td><td>{item.docno}</td><td>{item.postdate}</td><td>{item.rno}</td><td>{item.contnt}</td><td>{item.payment}</td><td>{payMethodDisplay}</td><td>{financeName}</td></tr>");
            }
            paymentTable.Append(@"</tbody></table>");
            string mailSubject = String.Format(mail.subject, empInfo.name, FormName);
            string mailTemplate = mail.mailmsg;
            string mailMsg =
                String.Format(
                mailTemplate,
                !string.IsNullOrWhiteSpace(empInfo.name_a) ? empInfo.name_a : empInfo.name,
                paymentTable.ToString(),
                cashPaylist.FirstOrDefault().payment,
                _Configuration.GetSection("SignFormPage").Value);
            var replaceMails = await _AppConfigRepository.GetReplaceMailBySite(cashPaylist.FirstOrDefault().company);
            if (empInfoMail == null || string.IsNullOrWhiteSpace(empInfoMail.email_address_a))
            {
                return;
            }
            if (replaceMails == null || replaceMails.Count == 0)
            {
                if (empInfoMail != null && !string.IsNullOrWhiteSpace(empInfoMail.email_address_a))
                {
                    _EmailHelper.SendEmail(mailSubject, empInfoMail.email_address_a, "", mailMsg);
                    MailLog mailLog = new MailLog();
                    mailLog.cdate = new DateTime();
                    mailLog.company = cashPaylist.FirstOrDefault().company;
                    mailLog.rno = rno;
                    mailLog.status = "Y";
                    mailLog.mail = mailSubject;
                    mailLog.cuser = "SendMailToUser";
                    mailLog.remark = "SendMailToUserForPayment-付款后发送邮件给收款人";
                    mailLog.mailContent = mailMsg;
                    mailLog.emplid = empInfoMail.emplid;
                    mailLog.emailAddress = empInfoMail.email_address_a;
                    mailLog.isdeleted = false;
                    await _MailLogRepository.InsertAsync(mailLog);
                }
            }
            else
            {
                _EmailHelper.SendEmail(mailSubject, string.Join(";", replaceMails), "", mailMsg);
                MailLog mailLog = new MailLog();
                mailLog.cdate = new DateTime();
                mailLog.company = cashPaylist.FirstOrDefault().company;
                mailLog.rno = rno;
                mailLog.status = "Y";
                mailLog.mail = mailSubject;
                mailLog.cuser = "SendMailToUser";
                mailLog.remark = "SendMailToUserForPayment-付款后发送邮件给收款人(replaceMial)";
                mailLog.mailContent = mailMsg;
                mailLog.emplid = empInfoMail.emplid;
                mailLog.emailAddress = string.Join(";", replaceMails);
                mailLog.isdeleted = false;
                await _MailLogRepository.InsertAsync(mailLog);
            }
        }

        /// <summary>
        /// 將支付方式代碼轉為信件顯示文字。
        /// TW（對照 GetPayTypForTW）：T=現金，8/9=匯款；非 TW（對照 CN PayTyp=T 為匯款）：T/9=匯款，8=現金。
        /// </summary>
        private static string ConvertPaymentMethodForMail(string payMethodCode, bool isTwArea, string language)
        {
            if (string.IsNullOrWhiteSpace(payMethodCode))
            {
                return string.Empty;
            }

            string code = payMethodCode.Trim().ToUpperInvariant();
            if (code != "T" && code != "8" && code != "9")
            {
                return payMethodCode;
            }

            bool isCash;
            if (isTwArea)
            {
                // TW：現金是 T，匯款是 8／9
                isCash = code == "T";
            }
            else
            {
                // 非 TW：T／9 為匯款，8 為現金
                isCash = code == "8";
            }

            switch (language)
            {
                case "cn":
                    return isCash ? "现金" : "汇款";
                case "tw":
                    return isCash ? "現金" : "匯款";
                default:
                    return isCash ? "Cash" : "Remittance";
            }
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            // 去前后空白
            email = email.Trim();
            // 排除常见无效邮箱
            if (email.Equals("N/A@wistron.com", StringComparison.OrdinalIgnoreCase)
                || email.Equals("NA@wistron.com", StringComparison.OrdinalIgnoreCase)
                || email.Equals("NONE", StringComparison.OrdinalIgnoreCase)
                || email.Equals("N/A", StringComparison.OrdinalIgnoreCase)
                || email.Equals("NA", StringComparison.OrdinalIgnoreCase))
                return false;
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // 加密方法
        public string Encrypt(string data)
        {
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
            {
                des.Key = Encoding.UTF8.GetBytes("ERSKey25");
                des.Mode = CipherMode.ECB; // ECB模式
                des.Padding = PaddingMode.PKCS7; // PKCS7填充

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] inputBytes = Encoding.UTF8.GetBytes(data);
                        cs.Write(inputBytes, 0, inputBytes.Length);
                        cs.FlushFinalBlock();
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        public async Task<string> getSignLink(string formCode, string rno)
        {
            //制作待签核单据的URL
            var bdforms = await _BDFormRepository.GetListAsync();
            string apid = bdforms.Where(w => w.FormCode == formCode).FirstOrDefault().SignMenuKey;
            var data = new
            {
                rno = rno
            };
            var jsonStr = JsonConvert.SerializeObject(data);
            string url = apid?.ToLower() + "?data=%7B" + jsonStr.Replace("{", "").Replace("}", "").Replace("\\", "") + "%7D&preUrl=form104";

            return url;
        }
        public async Task<string> getApplicationLink(string formCode, string rno)
        {
            //制作待签核单据的URL
            var bdforms = await _BDFormRepository.GetListAsync();
            string apid = bdforms.Where(w => w.FormCode == formCode).FirstOrDefault().SignMenuKey;
            var data = new
            {
                rno = rno
            };
            var jsonStr = JsonConvert.SerializeObject(data);
            string url = apid?.ToLower() + "?data=%7B" + jsonStr.Replace("{", "").Replace("}", "").Replace("\\", "") + "%7D&preUrl=form104";

            return url;
        }
    }
}

