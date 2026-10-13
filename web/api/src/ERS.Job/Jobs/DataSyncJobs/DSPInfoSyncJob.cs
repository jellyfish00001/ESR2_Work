using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    /// <summary>
    /// DSP 相關資料排程：人事 DSP、銀行檔、客戶主檔訂閱等；各步驟獨立 try/catch
    /// </summary>
    public class DSPInfoSyncJob : IJobBase    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IEmployeeDomainService _EmployeeDomainService;
        private readonly IBankCodeSyncService _bankCodeSyncService;
        private readonly IBankCodeSyncDomainService _bankCodeSyncDomainService;
        private readonly IVcfCustomerSyncDomainService _vcfCustomerSyncDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;
        public DSPInfoSyncJob(IServiceProvider serviceProvider,
                              IEmployeeDomainService EmployeeDomainService,
                              IBankCodeSyncService bankCodeSyncService,
                              IBankCodeSyncDomainService bankCodeSyncDomainService,
                              IVcfCustomerSyncDomainService vcfCustomerSyncDomainService,
                              IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _EmployeeDomainService = EmployeeDomainService;
            _bankCodeSyncService = bankCodeSyncService;
            _bankCodeSyncDomainService = bankCodeSyncDomainService;
            _vcfCustomerSyncDomainService = vcfCustomerSyncDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }
        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    await _EmployeeDomainService.SyncDsp();
                    await SafeSendMessageToTeams("SyncDsp資料同步執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in SyncDsp: {ex.Message}");
                    await SafeSendMessageToTeams("SyncDsp資料同步執行失敗", $"Error in SyncDsp: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }

                try
                {
                    Console.WriteLine($"{DateTime.Now}: DownloadBankCodeAndSync Start");
                    await _bankCodeSyncDomainService.DownloadBankCodeAndSync();
                    await SafeSendMessageToTeams("DownloadBankCodeAndSync同步執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in DownloadBankCodeAndSync: {ex.Message}");
                    await SafeSendMessageToTeams("DownloadBankCodeAndSync同步執行失敗", $"Error in DownloadBankCodeAndSync: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }

                try
                {
                    // 客戶主檔：訂閱 API → sub_vcf_customer → procedure → ar_sys_vcf_customer
                    await _vcfCustomerSyncDomainService.DownloadAndSync();
                    await SafeSendMessageToTeams("VcfCustomer DownloadAndSync同步執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in VcfCustomer DownloadAndSync: {ex.Message}");
                    await SafeSendMessageToTeams("VcfCustomer DownloadAndSync同步執行失敗", $"Error in VcfCustomer DownloadAndSync: {ex.Message} \n" +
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
