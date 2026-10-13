using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class Uber_ERSRejectJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public Uber_ERSRejectJob(
            IServiceProvider serviceProvider,
            IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    // 每月五日自動駁回單據
                    var uberDomainService = scope.ServiceProvider.GetRequiredService<IUberDomainService>();
                    await uberDomainService.TransactionToReject();
                    await _IERSUtilityDomainService.SendMessageToTeams("Uber駁回Job執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in Uber_ERSRejectJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("Uber駁回Job執行失敗", $"Error in Uber_ERSRejectJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
