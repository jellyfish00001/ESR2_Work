using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class HandleSapDataJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IOutSapMessageDomainService _OutSapMessageDomainService;
        private readonly IInsapErsSaPostDomainService _InsapErsSaPostDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public HandleSapDataJob(IServiceProvider serviceProvider,
                                IOutSapMessageDomainService OutSapMessageDomainService,
                                IInsapErsSaPostDomainService InsapErsSaPostDomainService,
                                IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _OutSapMessageDomainService = OutSapMessageDomainService;
            _InsapErsSaPostDomainService = InsapErsSaPostDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    await _OutSapMessageDomainService.HandleSapData();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in HandleSapData: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("HandleSapData執行失敗", $"Error in HandleSapData: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }

                try
                {
                    await _InsapErsSaPostDomainService.HandleSapData_SA();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in HandleSapData_SA: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("HandleSapData_SA執行失敗", $"Error in HandleSapData_SA: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
