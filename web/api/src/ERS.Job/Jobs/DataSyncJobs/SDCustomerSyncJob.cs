using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Job.Util;


namespace ERS.Job.Jobs.DataSyncJobs
{
    public class SDCustomerSyncJob : IJobBase
    {
        private readonly ISDCustomerDomainService _SDCustomerDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        private readonly IServiceProvider _serviceProvider;

        public SDCustomerSyncJob(
            ISDCustomerDomainService SDCustomerDomainService,
            IERSUtilityDomainService IERSUtilityDomainService,
            IServiceProvider serviceProvider)
        {
            _SDCustomerDomainService = SDCustomerDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
            _serviceProvider = serviceProvider;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope()){
              try
                  {
                      // 客戶主檔：訂閱 API → sub_vcf_customer → procedure → ar_sys_vcf_customer
                      await _SDCustomerDomainService.SDCustomerSync();
                      await SafeSendMessageToTeams("SDCustomer Sync執行完成", "");
                  }
                  catch (Exception ex)
                  {
                      Console.WriteLine($"Error in SDCustomerSync: {ex.Message}");
                      await SafeSendMessageToTeams("SDCustomerSync同步執行失敗", $"Error in SDCustomerSync: {ex.Message} \n" +
                          $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                          $"StackTrace:\n{ex.StackTrace}", isError: true);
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