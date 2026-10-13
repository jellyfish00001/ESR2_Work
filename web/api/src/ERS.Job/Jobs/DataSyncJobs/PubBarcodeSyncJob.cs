using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class PubBarcodeSyncJob : IJobBase
    {
        private readonly IPubAirflowBarcodeDomainService _pubAirflowBarcodeDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;
        private readonly IServiceProvider _serviceProvider;

        public PubBarcodeSyncJob(IPubAirflowBarcodeDomainService pubAirflowBarcodeDomainService,
                                 IERSUtilityDomainService iERSUtilityDomainService,
                                 IServiceProvider serviceProvider)
        {
            _pubAirflowBarcodeDomainService = pubAirflowBarcodeDomainService;
            _IERSUtilityDomainService = iERSUtilityDomainService;
            _serviceProvider = serviceProvider;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope()){
              try{
                await _pubAirflowBarcodeDomainService.PubBarcodeSync();
                await SafeSendMessageToTeams("PubBarcode Sync執行完成", "");
              }
              catch (Exception ex)
              {
                  await SafeSendMessageToTeams("PubBarcode Sync執行失敗", ex.Message);
              }
            }
        }

        // 為了確保即使發送Teams消息失敗也不會影響主流程，將發送消息的邏輯包裹在一個獨立的方法中，並在其中捕獲異常。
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