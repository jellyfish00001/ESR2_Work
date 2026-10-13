using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Job.Util;
using ERS.Minio;
using ERS.UberToERS;
using NPOI.HPSF;
using System.Globalization;
using System.Text;

namespace ERS.Job.Jobs.DataSyncJobs
{
  public class Uber_DownloadTransactionByDaillyJob : IJobBase
  {
    private readonly IConfiguration _configuration;
    private readonly IUberToERSRepository _uberToERSRepository;
    private readonly IMinioRepository _minioRepository;
    private readonly IERSUtilityDomainService _IERSUtilityDomainService;
    private readonly IAppConfigRepository _appConfigRepository;

    public Uber_DownloadTransactionByDaillyJob(
      IConfiguration Configuration,
      IUberToERSRepository uberToERSRepository,
      IMinioRepository minioRepository,
      IERSUtilityDomainService IERSUtilityDomainService,
      IAppConfigRepository appConfigRepository)
    {
      _configuration = Configuration;
      _uberToERSRepository = uberToERSRepository;
      _minioRepository = minioRepository;
      _IERSUtilityDomainService = IERSUtilityDomainService;
      _appConfigRepository = appConfigRepository;

    }
    public async Task Run()
    {
      try
      {
        // Perform the job logic here
        Console.WriteLine("Running Uber_DownloadTransactionByDaillyJob...");
        IList<ERS.UberToERS.Model.uber_group> uberGroup = _uberToERSRepository.GetUberGroup();
        if (uberGroup == null)
        {
          throw new InvalidOperationException("No user accounts found in configuration.");
        }

        string company = (await _appConfigRepository.GetValue("Uber_DownloadTransactionByDaillyJobCompany"))?.value?.Trim() ?? "";
        string dailyTripsDate = (await _appConfigRepository.GetValue("Uber_DownloadTransactionByDaillyJobDailyTripsDate"))?.value?.Trim() ?? "";

        if (!string.IsNullOrWhiteSpace(company))
        {
          uberGroup = uberGroup
            .Where(userAccount => company.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
              .Any(x => string.Equals(userAccount?.company?.Trim(), x.Trim(), StringComparison.OrdinalIgnoreCase)))
            .ToList();
        }

        foreach (ERS.UberToERS.Model.uber_group userAccount in uberGroup)
        {
          if (!string.IsNullOrEmpty(userAccount?.sftp))
          {
            // 1) 先依照既有邏輯，抓取最新一份 Uber CSV
            SFTPUtil sftpUtil = new SFTPUtil(_configuration, userAccount.sftp);
            sftpUtil.dailyTripsDate = dailyTripsDate;
            sftpUtil.UberFolderAction(SFTPUtil.UberFolder.fromUberTripsDailly);
            Console.WriteLine("Scuessfully download Uber transaction by dailly_" + userAccount.group_name);

            // 2) 若成功抓到檔案，先寫入 MinIO，再寫入 DB
            //    這裡是正常每日同步流程，保留原有行為
            if (!string.IsNullOrEmpty(sftpUtil.fileName) && sftpUtil.fileContent != null)
            {
                // 存檔路徑不可預設用當日，如果今日處理當月最後一日的資料會因為執行當日導致路徑月份異常
                // EX : daily_trips-2026_08_31.csv  >  202609/uber/...
                string folderYearMonth = DateTime.Now.ToString("yyyyMM");
                if (DateTime.TryParseExact(
                        Path.GetFileNameWithoutExtension(sftpUtil.fileName).Replace("daily_trips-", ""),
                        "yyyy_MM_dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var fileDate))
                {
                    folderYearMonth = fileDate.ToString("yyyyMM");
                }

                string minioFileName =$"{folderYearMonth}/uber/{CleanSegment(userAccount.company)}/day/{sftpUtil.fileName}";
                //string minioFileName = DateTime.Now.ToString("yyyyMM") + "/uber/" + CleanSegment(userAccount.company) + "/day/" + sftpUtil.fileName;
              byte[] bytes = Encoding.UTF8.GetBytes(sftpUtil.fileContent);
              using var csvStream = new MemoryStream(bytes);
              csvStream.Position = 0;

              // 先存 MinIO，確保資料有留檔
              await _minioRepository.PutObjectAsync(minioFileName, csvStream, "text/csv", "TW");

              // 只有在實際抓到檔案時，才會把 CSV 丟進 DB
              _uberToERSRepository.CsvInsDB(sftpUtil.fileName, sftpUtil.fileContent, company: userAccount.company, minioPath: minioFileName);
              Console.WriteLine("Scuessfully CsvInsDB By dailly");
            }

            // 3) 回補邏輯：檢查最近 3 天是否在 MinIO 缺失，若缺失再從 SFTP 補抓
            //    這樣可以避免「已存在於 MinIO 的資料」又被重抓並再次寫入 DB
            await CheckAndRecoverMissingRecentThreeDaysAsync(userAccount);
          }
        }
        await _IERSUtilityDomainService.SendMessageToTeams("Uber日結資料下載完成", "");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error in Uber_DownloadTransactionByDaillyJob: {ex.Message} \n" +
          $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
          $"StackTrace:\n{ex.StackTrace}");
        await _IERSUtilityDomainService.SendMessageToTeams("Uber日結資料下載失敗", $"Error in Uber_DownloadTransactionByDaillyJob: {ex.Message} \n" +
          $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
          $"StackTrace:\n{ex.StackTrace}", isError: true);
      }
    }

    private async Task CheckAndRecoverMissingRecentThreeDaysAsync(ERS.UberToERS.Model.uber_group userAccount)
    {
      if (userAccount == null || string.IsNullOrWhiteSpace(userAccount.company))
      {
        return;
      }

      // 只檢查今天往前 3 天，且不包含今天；這樣可以避免本日剛剛抓過的檔案被誤判為缺失
      var datesToCheck = Enumerable.Range(1, 3)
          .Select(offset => DateTime.Today.AddDays(-offset))
          .ToList();

      var backfillSuccessDates = new List<string>();
      var backfillErrors = new List<string>();

      foreach (var date in datesToCheck)
      {
        var expectedFileName = $"daily_trips-{date:yyyy_MM_dd}.csv";
        var minioObjectName = $"{date:yyyyMM}/uber/{CleanSegment(userAccount.company)}/day/{expectedFileName}";

        try
        {
          // 若 MinIO 已存在，表示這份檔案已經有留檔，不應再從 SFTP 重抓並重新寫入 DB
          await _minioRepository.StatObjectAsync(minioObjectName, "TW");
          Console.WriteLine($"MinIO file exists, skip backfill: {minioObjectName}");
          continue;
        }
        catch
        {
          // MinIO 不存在時，才代表這份資料可能缺失，需要從 SFTP 補抓
          Console.WriteLine($"MinIO file missing, try SFTP backfill: {minioObjectName}");
        }

        try
        {
          // 重新抓取指定日期的 CSV，並直接覆蓋原本的「只抓最新一份」邏輯
          SFTPUtil sftpUtil = new SFTPUtil(_configuration, userAccount.sftp);
          sftpUtil.dailyTripsDate = date.ToString("yyyy_MM_dd");
          sftpUtil.UberFolderAction(SFTPUtil.UberFolder.fromUberTripsDailly);

          if (string.IsNullOrEmpty(sftpUtil.fileName) || sftpUtil.fileContent == null)
          {
            // 若指定日期在 SFTP 上也不存在，就跳過，不做任何寫入
            Console.WriteLine($"No SFTP file found for backfill date: {date:yyyy-MM-dd}");
            continue;
          }

          string fallbackMinioFileName = $"{date:yyyyMM}/uber/{CleanSegment(userAccount.company)}/day/{sftpUtil.fileName}";
          byte[] bytes = Encoding.UTF8.GetBytes(sftpUtil.fileContent);
          using var csvStream = new MemoryStream(bytes);
          csvStream.Position = 0;

          // 只有在 MinIO 缺失且 SFTP 確實有該日檔案時，才會進行寫入
          await _minioRepository.PutObjectAsync(fallbackMinioFileName, csvStream, "text/csv", "TW");
          _uberToERSRepository.CsvInsDB(sftpUtil.fileName, sftpUtil.fileContent, company: userAccount.company, minioPath: fallbackMinioFileName);

          backfillSuccessDates.Add($"{date:yyyy-MM-dd} ({userAccount.company})");
          Console.WriteLine($"Backfill success for {date:yyyy-MM-dd} -> {fallbackMinioFileName}");
        }
        catch (Exception ex)
        {
          // 只記錄真實發生的異常，避免噴出大量不相關訊息
          var message = $"{date:yyyy-MM-dd} ({userAccount.company}) - {ex.Message}";
          backfillErrors.Add(message);
          Console.WriteLine($"Backfill failed for {date:yyyy-MM-dd}: {ex.Message}");
        }
      }

      // 只有實際回補成功才通知 Teams，內容只列出成功的日期
      if (backfillSuccessDates.Count > 0)
      {
        var successText = string.Join("; ", backfillSuccessDates);
        await _IERSUtilityDomainService.SendMessageToTeams(
          "Uber回補資料成功",
          $"已成功回補以下日期資料：{successText}");
      }

      // 只要有回補失敗，就發錯誤通知，避免靜默失敗
      if (backfillErrors.Count > 0)
      {
        var errorText = string.Join("\n", backfillErrors);
        await _IERSUtilityDomainService.SendMessageToTeams(
          "Uber回補資料異常",
          $"回補失敗資料：\n{errorText}",
          isError: true);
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
