using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class HandleArSapDataJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IOutArSapMessageDomainService _OutArSapMessageDomainService;
        private readonly IInsapErsSaPostDomainService _InsapErsSaPostDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public HandleArSapDataJob(IServiceProvider serviceProvider,
                                IOutArSapMessageDomainService OutArSapMessageDomainService,
                                IInsapErsSaPostDomainService InsapErsSaPostDomainService,
                                IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _OutArSapMessageDomainService = OutArSapMessageDomainService;
            _InsapErsSaPostDomainService = InsapErsSaPostDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    await _OutArSapMessageDomainService.HandleArSapDataJob_DR();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in HandleArSapDataJob_DR: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("HandleArSapDataJob_DR執行失敗", $"Error in HandleArSapDataJob_DR: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }

                try
                {
                    await _InsapErsSaPostDomainService.HandleArSapDataJob_SA();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in HandleArSapDataJob_SA: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("HandleArSapDataJob_SA執行失敗", $"Error in HandleArSapDataJob_SA: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
