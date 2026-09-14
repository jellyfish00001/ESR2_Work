﻿using ERS.DTO.CashCarryDetail;
using ERS.Entities;
using ERS.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    public interface IMailDomainService : IDomainService
    {
        // 申请单待签核&签核完成
        Task NextLevelApprovalEmail(MailParam mailParam);
        // 申请单驳回
        Task RejectEmail(MailParam mailParam);
        //系統駁回申請單
        Task JobRejectEmail(MailParam mailParam);
        Task<bool> SendMail(string mailLists, string msg, string subject);
        // 申请单取消（有主管签核或待签核时才需要）
        Task CanceledEmail(MailParam mailParam);
        // 付款清单待签核
        Task PayMentPendingApprovalEmail(MailParam mailParam);
        // 修复了方法签名中的语法错误
        Task SapErrorEmail(MailParam mailParam, List<CashCarryDetailDto> allCashCarryDetails);
        Task sapErrorLog(List<ToSapLog> toSapLogList);
        Task ReminderPostedFailMail(MailParam mailParam, List<CashCarryDetailDto> allCashCarryDetails);
        Task NotifyPostingFailMail(MailParam mailParam, List<ToSapLog> toSapLogList);

        // 每日提醒 待签核
        Task RemindMail(MailParam mailParam);

        // 超过三天未签核提醒主管
        Task OverThreeDayRemind(MailParam mailParam);

        // 通知收款人已付款
        Task SendMailToUserForPaymenttest(MailParam mailParam, string payment);

        // 入賬簽核同意通知(通知會計初審1&2）
        Task AgreeCreditEmail(MailParam mailParam);
        // 入賬簽核退回通知(通知會計初審1&2）
        Task RejectCreditEmail(MailParam mailParam);

        // 付款清单待签核&签核完成
        Task PaymentNextLevelApprovalEmail(MailParam mailParam);
        Task ReverseReturnEmail(MailParam mailParam);
        Task ReverseRejectEmail(MailParam mailParam);
        //纸本签核提醒
        Task PaperRemind(MailParam mailParam);
        // 申请单返回
        Task ReturnEmail(MailParam mailParam);
        //会计点击回转 会计主管签核驳回
        Task RejectReversingEmail(MailParam mailParam);
        //会计点击回转 会计主管签核同意
        Task ApprovedReversingEmail(MailParam mailParam);
        //付款后发送邮件
        Task SendMailToUserForPayment(string emplid, string sysno, string rno);
        // 付款清單驳回
        Task RejectPaymentEmail(MailParam mailParam);

        // 簽核人離職信件
        Task IsApproverResigned(MailParam mailParam);

    }
}
