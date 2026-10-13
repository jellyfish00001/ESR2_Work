

using Abp.Application.Services;
using ERS.DomainServices;
using ERS.Entities.Bank;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing.Common;

namespace ERS.Data
{
    public class FubonPaymentDataDomainService : CommonDomainService, IFubonPaymentDataDomainService
    {
        private readonly IConfiguration _configuration;
        private readonly IARBankFubonRepository _iARBankFubonRepository;
        private readonly IMinioRepository _minioRepository;
        public FubonPaymentDataDomainService(IConfiguration configuration, IARBankFubonRepository iARBankFubonRepository, IMinioRepository minioRepository)
        {
            _configuration = configuration;
            _iARBankFubonRepository = iARBankFubonRepository;
            _minioRepository = minioRepository;
        }

        public async Task FubonPaymentDataSync()
        {
            const string remotePath = "/download/A0000120/10942_Wistron";
            Console.WriteLine("Fubon_PaymentInfoJob Start");
            try
            {
                // 從 appsettings.json 中讀取 SFTP 設定
                //string url = this._Configuration.GetSection("AutoPA:UpdatePaInvoiceStat").Value;
                //"hostAddress": "175.99.137.55",
                //  "userAccount": "10942_Wistron",
                //  "password": "2025W!str0n",
                //  "privateKeyPath": "/download/A0000120/10942_Wistron",
                //  "port": 22,
                var todayLineContents = await _iARBankFubonRepository.GetTodayLineContents();

                string hostAddress = this._configuration.GetSection("FubonSFTP:hostAddress").Value;
                int port =  int.Parse(_configuration.GetSection("FubonSFTP:port").Value);
                string privateKeyPath =  _configuration.GetSection("FubonSFTP:privateKeyPath").Value;
                string username =  _configuration.GetSection("FubonSFTP:userAccount").Value;
                string pwd =  _configuration.GetSection("FubonSFTP:password").Value;
                Console.WriteLine("get param :hostAddress=" + hostAddress + "port=" + port + "privateKeyPath=" + privateKeyPath + "username=" + username + "pwd=" + pwd);
                using var client = new SftpClient(
                    hostAddress,
                    port,
                    username,
                    pwd);

                Console.WriteLine(
                    "开始连接 SFTP:" + hostAddress + port);

                client.Connect();

                if (!client.IsConnected)
                {
                    Console.WriteLine("SFTP 连接失败");
                    return;
                }

                Console.WriteLine(
                    "SFTP 连接成功，开始读取目录：RemotePath" + remotePath);

                var files = client.ListDirectory(remotePath);
                List<ArBankFubon> toAdd = new List<ArBankFubon>();
                var sysTime = DateTime.Now;
                var needSaveFileToMinio = true;
                foreach (var file in files)
                {

                    needSaveFileToMinio = false;
                    // 排除当前目录、上级目录和目录
                    if (file.Name == "." ||
                        file.Name == ".." ||
                        file.IsDirectory)
                    {
                        continue;
                    }
                    Console.WriteLine(
                        $"文件名称：{file.Name}，" +
                        $"完整路径：{file.FullName}，" +
                        $"大小：{file.Length} bytes，" +
                        $"修改时间：{file.LastWriteTime}");
                    // 抓取指定資料夾內當天日期的10942_YYYYMMDD(當天日期).TXT
                    if (!("10942_" + DateTime.Now.ToString("yyyyMMdd") + ".TXT").Equals(file.Name.ToUpper()))
                    {
                        continue;
                    }
                    Console.WriteLine("开始读取文件流" + file.FullName);
                    // 读取 SFTP 远程文件
                    using var stream = client.OpenRead(file.FullName);
                    using var fileBuffer = new MemoryStream();
                    await stream.CopyToAsync(fileBuffer);
                    if (fileBuffer.Length == 0)
                    {
                        Console.WriteLine($"跳过空档案：{file.Name}");
                        continue;
                    }
       

                    // Encoding 需要根据银行文件实际编码调整
                    fileBuffer.Position = 0;
                    using var reader = new StreamReader(
                        fileBuffer,
                        Encoding.UTF8,
                        detectEncodingFromByteOrderMarks: true);

                    string? line;
                    Console.WriteLine("结束读取文件流，开始读取内容写入DB");
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }
                        //当天已经处理过的行资料无需再处理
                        if (todayLineContents.Contains(line))
                        {
                            continue;
                        }
                        Console.WriteLine("current line content:" +  line);
                        // 防止行长度不足导致 Substring 异常
                        if (line.Length < 86)
                        {
                            Console.WriteLine(
                                $"文件 {file.Name} 存在长度不足的行，长度：{line.Length}");
                            continue;
                        }

                        // 交易时间
                        if (!DateTime.TryParseExact(
                                line.Substring(71, 14),
                                "yyyyMMddHHmmss",
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.None,
                                out var txnTime))
                        {
                            Console.WriteLine(
                                $"文件 {file.Name} 的交易时间格式错误：{line.Substring(71, 14)}");
                            continue;
                        }

                        // 金额
                        if (!decimal.TryParse(
                                line.Substring(25, 15).Trim(),
                                NumberStyles.Number | NumberStyles.AllowLeadingSign,
                                CultureInfo.InvariantCulture,
                                out var amount))
                        {
                            Console.WriteLine(
                                $"文件 {file.Name} 的金额格式错误：{line.Substring(25, 15)}");
                            continue;
                        }
                        amount /= 100m;

                        var bankAccount = line.Substring(40, 16).Trim();
                        var systemTime = DateTime.Now;
                        var bankRecord = new ArBankFubon
                        {
                            line_content = line,
                            txn_time = txnTime,
                            bank_account = bankAccount,
                            amount = amount,
                            ar_payment_detail = null,
                            cdate = systemTime,
                            cuser = "system",
                        };
                        bankRecord.cdate = sysTime;
                        bankRecord.SetCUser("System");

                        toAdd.Add(bankRecord);
                        needSaveFileToMinio = true;
                    }
                    if (needSaveFileToMinio)
                    {
                        // 上传原始档案
                        fileBuffer.Position = 0;
                        var objectName = $"FubonPayment/{DateTime.Now:yyyyMMdd}/{DateTime.Now:yyyyMMddHHmmssfff}_{file.Name}";
                        await _minioRepository.PutObjectAsync(
                            objectName,
                            fileBuffer,
                            "application/octet-stream",
                            ERSConsts.InvoiceArea.TW.ToString());

                        Console.WriteLine($"档案上传 MinIO 完成：{objectName}");
                    }
                }

                Console.WriteLine(
                   "目录读取完成：RemotePath" + remotePath);
                if (toAdd.Count > 0)
                {
                    Console.WriteLine("即将更新资料笔数：" + toAdd.Count);
                    await _iARBankFubonRepository.InsertManyAsync(toAdd);
                    Console.WriteLine("资料更新完成！");
                }

                client.Disconnect();


            }
            catch (Renci.SshNet.Common.SshAuthenticationException ex)
            {
                Console.WriteLine(ex.Message, "SFTP 认证失败，请检查用户名和密码");
            }
            catch (Renci.SshNet.Common.SshConnectionException ex)
            {
                Console.WriteLine(ex.Message, "SFTP 连接失败，请检查 IP、端口或网络");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message, "读取 SFTP 目录时发生异常");
            }
        }
    }
}