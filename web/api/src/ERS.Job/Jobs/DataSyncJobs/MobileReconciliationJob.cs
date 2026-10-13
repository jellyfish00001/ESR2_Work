using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class MobileReconciliationJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IMobileSignSyncDomainService _MobileSignSyncDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public MobileReconciliationJob(IServiceProvider serviceProvider,
                                       IMobileSignSyncDomainService MobileSignSyncDomainService,
                                       IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _MobileSignSyncDomainService = MobileSignSyncDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    await _MobileSignSyncDomainService.MobileReconciliation();
                    await _IERSUtilityDomainService.SendMessageToTeams("MobileReconciliationJob執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in MobileReconciliationJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("MobileReconciliationJob執行失敗", $"Error in MobileReconciliationJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}