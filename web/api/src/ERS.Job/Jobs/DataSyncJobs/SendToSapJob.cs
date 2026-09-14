using ERS.IDomainServices;
using ERS.Job.Util;
using Microsoft.Extensions.DependencyInjection;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class SendToSapJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;

        public SendToSapJob(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var cashCarryDetailDomainService = scope.ServiceProvider
                    .GetRequiredService<ICashCarryDetailDomainService>();
                var ersUtilityDomainService = scope.ServiceProvider
                    .GetRequiredService<IERSUtilityDomainService>();

                try
                {
                    await cashCarryDetailDomainService.SendToSap();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in SendToSapJob: {ex.Message}");
                    await ersUtilityDomainService.SendMessageToTeams("SendToSapJob執行失敗", $"Error in SendToSapJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
