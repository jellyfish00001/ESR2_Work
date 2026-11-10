using ERS.Model;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款（AR）發信；與報銷 MailDomainService 分開，單據來源為 ar_payment_head
    /// </summary>
    public interface IArMailDomainService : IDomainService
    {
        /// <summary>
        /// 繳款待簽核或簽核完成
        /// </summary>
        Task NextLevelApprovalEmail(MailParam mailParam);

        /// <summary>
        /// 繳款駁回
        /// </summary>
        Task RejectEmail(MailParam mailParam);

        /// <summary>
        /// 繳款 TW 虛擬帳號／QR 通知
        /// </summary>
        Task VirtualAccountEmail(MailParam mailParam);

        /// <summary>
        /// 繳款單取消通知（申請人 TO；已簽／待簽 CC）
        /// </summary>
        Task CanceledEmail(MailParam mailParam);

        /// <summary>
        /// 繳款短缺補繳通知（虛擬帳號／補繳金額／QR）
        /// </summary>
        Task MakeupShortfallEmail(MailParam mailParam);

        /// <summary>
        /// 繳款催簽（mailtype=8；mailmsg 含繳款狀態 {8}）
        /// </summary>
        Task RemindMail(MailParam mailParam);

        /// <summary>
        /// 繳款返回申請人（mailtype=15）
        /// </summary>
        Task ReturnEmail(MailParam mailParam);

        /// <summary>
        /// 繳款完成通知申請人（mailtype=4）
        /// </summary>
        Task PaymentEmail(MailParam mailParam);

        /// <summary>
        /// Post Review 入帳結果同意通知入帳會計（mailtype=9）
        /// </summary>
        Task AgreeCreditEmail(MailParam mailParam);

        /// <summary>
        /// Post Review 入帳結果駁回通知入帳會計（mailtype=10）
        /// </summary>
        Task RejectCreditEmail(MailParam mailParam);
    }
}
