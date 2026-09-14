using ERS.Entities;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IMailtemplateRepository : IRepository<Mailtemplate, Guid>
    {
        Task<Mailtemplate> GetNextApply(string company);
        Task<Mailtemplate> GetFinishApply(string company);
        Task<Mailtemplate> GetRejectApply(string company);
        Task<Mailtemplate> GetPaymentRejectApply(string company);
        Task<Mailtemplate> GetReturnApply(string company);
        Task<Mailtemplate> GetPaymentTemplate(string company);
        Task<Mailtemplate> GetPaymentPendingTemplate(string company);
        Task<Mailtemplate> GetCanceledTemplate(string company);
        Task<Mailtemplate> GetSapErrorTemplate(string company);
        Task<Mailtemplate> GetReminderPostedFailTemplate(string company);
        Task<Mailtemplate> GetNotifyPPostingFailTemplate(string company);
        Task<Mailtemplate> GetRemindMaiTemplate(string company);
        Task<Mailtemplate> GetOverThreeDayRemindMaiTemplate(string company);
        Task<Mailtemplate> GetErrorMaiTemplate(string company);
        Task<Mailtemplate> GetPaperRemindTemplate(string company);
        Task<Mailtemplate> GetReverseReturnTemplate(string company);
        Task<Mailtemplate> GetReverseRejectTemplate(string company);
        Task<Mailtemplate> GetConfirmPostedRejectTemplate(string company);
        Task<Mailtemplate> GetConfirmPostedApproveTemplate(string company);
        Task<Mailtemplate> GetRejectReversingTemplate(string company);
        Task<Mailtemplate> GetApprovedReversingTemplate(string company);
        Task<Mailtemplate> WayTwoErrorTemplate(string company);
        Task<Mailtemplate> ResignedTemplate(string company);

    }
}
