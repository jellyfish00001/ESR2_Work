using System.Text;
using ERS.IDomainServices;
using ERS.Job.Util;
using ERS.Minio;
using ERS.UberToERS;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class Uber_DownloadTransactionByMonthyJob : IJobBase
    {
        private IConfiguration _configuration;
        private IUberToERSRepository _uberToERSRepository;
        private IMinioRepository _minioRepository;
        private IERSUtilityDomainService _IERSUtilityDomainService;
        public Uber_DownloadTransactionByMonthyJob(
            IConfiguration Configuration,
            IUberToERSRepository uberToERSRepository,
            IMinioRepository minioRepository,
            IERSUtilityDomainService IERSUtilityDomainService)
        {
            _configuration = Configuration;
            _uberToERSRepository = uberToERSRepository;
            _minioRepository = minioRepository;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }
        public async Task Run()
        {
            try
            {
                // Perform the job logic here
                Console.WriteLine("Running Uber_DownloadTransactionByMonthyJob...");
                IList<ERS.UberToERS.Model.uber_group> uberGroup = _uberToERSRepository.GetUberGroup();
                if (uberGroup == null)
                {
                    throw new InvalidOperationException("No user accounts found in configuration.");
                }

                foreach (ERS.UberToERS.Model.uber_group userAccount in uberGroup)
                {
                    if (!string.IsNullOrEmpty(userAccount?.sftp))
                    {
                        SFTPUtil sftpUtil = new SFTPUtil(_configuration, userAccount.sftp);
                        sftpUtil.UberFolderAction(SFTPUtil.UberFolder.fromUberTripsMonthy);
                        Console.WriteLine("Scuessfully download Uber transaction by monthy_" + userAccount.group_name);

                        if (!string.IsNullOrEmpty(sftpUtil.fileName) && sftpUtil.fileContent != null)
                        {
                            string minioFileName = DateTime.Now.ToString("yyyyMM") + "/uber/" + CleanSegment(userAccount.company) + "/month/" + sftpUtil.fileName;
                            byte[] bytes = Encoding.UTF8.GetBytes(sftpUtil.fileContent);
                            using var csvStream = new MemoryStream(bytes);
                            csvStream.Position = 0;
                            await _minioRepository.PutObjectAsync(minioFileName, csvStream, "text/csv", "TW");
                            _uberToERSRepository.CsvInsDB(sftpUtil.fileName, sftpUtil.fileContent, false, company: userAccount.company, minioPath: minioFileName);
                            Console.WriteLine("Scuessfully CsvInsDB By Monthy");
                        }
                    }
                }
                await _IERSUtilityDomainService.SendMessageToTeams("Uber月結資料下載完成", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Uber_DownloadTransactionByMonthyJob: {ex.Message}");
                await _IERSUtilityDomainService.SendMessageToTeams("Uber月結資料下載失敗", $"Error in Uber_DownloadTransactionByMonthyJob: {ex.Message} \n" +
                  $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                  $"StackTrace:\n{ex.StackTrace}", isError: true);
            }
        }

        private static string CleanSegment(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "other";
            }

            return value.Trim().Replace("/", "_").Replace("\\", "_");
        }
    }
}
