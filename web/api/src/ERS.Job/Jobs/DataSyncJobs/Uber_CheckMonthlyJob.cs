using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    /// <summary>
    ///     Uber 資料轉化為包銷單據  ERS 2.0
    /// </summary>
    ///
    public class Uber_CheckMonthlyJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public Uber_CheckMonthlyJob(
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
                    var uberDomainService = scope.ServiceProvider.GetRequiredService<IUberDomainService>();
                    await uberDomainService.MonthlyData();
                    await _IERSUtilityDomainService.SendMessageToTeams("Uber月度檢查Job執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in Uber_CheckMonthlyJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("Uber月度檢查Job執行失敗", $"Error in Uber_CheckMonthlyJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
