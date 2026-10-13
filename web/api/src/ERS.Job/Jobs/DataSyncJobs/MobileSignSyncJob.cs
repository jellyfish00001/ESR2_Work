using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class MobileSignSyncJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IMobileSignSyncDomainService _MobileSignSyncDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public MobileSignSyncJob(IServiceProvider serviceProvider,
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
                    await _MobileSignSyncDomainService.MobileSignDataSync();
                    // Console.WriteLine("Getting token from MCP...");
                    // var token = await _MobileSignSyncDomainService.GetTokenAsync();
                    // Console.WriteLine($"Token received from MCP: {token}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in MobileSignSyncJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("MobileSignSyncJob執行失敗", $"Error in MobileSignSyncJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}