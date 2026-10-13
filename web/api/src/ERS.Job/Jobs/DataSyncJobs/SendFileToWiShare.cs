using ERS.DTO;
using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class SendFileToWiShare : IJobBase
    {
        private IConfiguration _configuration;
        private IServiceProvider _serviceProvider;
        private IERSUtilityDomainService _IERSUtilityDomainService;

        public SendFileToWiShare
        (
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            IERSUtilityDomainService IERSUtilityDomainService

        )
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {

            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    var uberDomainService = scope.ServiceProvider.GetRequiredService<ISendFileToWiShareDomainService>();

                    // 環境設定配置
                    var globalConfig = _configuration.GetSection("EnvironmentConfig").Get<GlobalConfig>();
                    ;
                    // Step 1 (save PD To Minio)
                    if ((await uberDomainService.FromSavePdfToMinioAsync()).status != 1)
                    {
                        await _IERSUtilityDomainService.SendMessageToTeams("SendFileToWiShare執行失敗", "FromSavePdfToMinioAsync status != 1", isError: true);
                        return;
                    }

                    // Step 2 (Send File To WiShare )
                    await uberDomainService.SendFileToWiShare(globalConfig.QAS);

                    await _IERSUtilityDomainService.SendMessageToTeams("SendFileToWiShare執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in SendFileToWiShare: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("SendFileToWiShare執行失敗", $"Error in SendFileToWiShare: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
