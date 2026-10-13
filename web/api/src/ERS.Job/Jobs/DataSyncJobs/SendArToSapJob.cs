using ERS.IDomainServices;
using ERS.Job.Util;
using Microsoft.Extensions.DependencyInjection;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class SendArToSapJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;

        public SendArToSapJob(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var arCashCarryHeadDetailDomainService = scope.ServiceProvider
                    .GetRequiredService<IArCashCarryHeadDetailDomainService>();
                var ersUtilityDomainService = scope.ServiceProvider
                    .GetRequiredService<IERSUtilityDomainService>();

                try
                {
                    await arCashCarryHeadDetailDomainService.SendArToSap();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in SendArToSap: {ex.Message}");
                    await ersUtilityDomainService.SendMessageToTeams("SendArToSap執行失敗", $"Error in SendArToSap: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
