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
    }
}
