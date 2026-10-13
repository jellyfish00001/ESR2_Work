using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class ReminderSapErrorToAcctJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IOutSapMessageDomainService _OutSapMessageDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public ReminderSapErrorToAcctJob(IServiceProvider serviceProvider,
                                         IOutSapMessageDomainService OutSapMessageDomainService,
                                         IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _OutSapMessageDomainService = OutSapMessageDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    await _OutSapMessageDomainService.ReminderPostedFailMail();
                    await SafeSendMessageToTeams("ReminderPostedFailMail執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in ReminderPostedFailMail: {ex.Message}");
                    await SafeSendMessageToTeams("ReminderPostedFailMail執行失敗", $"Error in ReminderPostedFailMail: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }

                try
                {
                    await _OutSapMessageDomainService.NotifyPostingFailMail();
                    await SafeSendMessageToTeams("NotifyPostingFailMail執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in NotifyPostingFailMail: {ex.Message}");
                    await SafeSendMessageToTeams("NotifyPostingFailMail執行失敗", $"Error in NotifyPostingFailMail: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }

        private async Task SafeSendMessageToTeams(string title, string content, bool isError = false)
        {
            try
            {
                await _IERSUtilityDomainService.SendMessageToTeams(title, content, isError);
            }
            catch (Exception notifyEx)
            {
                Console.WriteLine($"SendMessageToTeams failed: {notifyEx.Message}");
            }
        }
    }

}
