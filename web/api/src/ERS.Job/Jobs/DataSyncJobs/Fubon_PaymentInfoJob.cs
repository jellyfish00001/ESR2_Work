
using ERS.Entities;
using ERS.IRepositories;
using ERS.Job.Util;
using Renci.SshNet;
using SharpCifs.Util.Sharpen;
using System.Globalization;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class Fubon_PaymentInfoJob : IJobBase
    {
        private readonly IConfiguration _configuration;
        private readonly IARBankFubonRepository _iARBankFubonRepository;
        public Fubon_PaymentInfoJob (IConfiguration configuration, IARBankFubonRepository iARBankFubonRepository)
        {
            _configuration = configuration;
            _iARBankFubonRepository = iARBankFubonRepository;
        }
        /// <summary>
        /// 连接 SFTP 服务器，并打印指定目录下的文件和文件夹
        /// </summary>
        public async Task Run()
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
                string hostAddress = "175.99.137.55";// this._configuration.GetSection("FubonSFTP:hostAddress").Value;
                int port = 22;// int.Parse(_configuration.GetSection("FubonSFTP:port").Value);
                string privateKeyPath = "/download/A0000120/10942_Wistron";// _configuration.GetSection("FubonSFTP:privateKeyPath").Value;
                string username = "10942_Wistron";// _configuration.GetSection("FubonSFTP:userAccount").Value;
                string pwd = "2025W!str0n";// _configuration.GetSection("FubonSFTP:password").Value;
                Console.WriteLine("get param :hostAddress=" + hostAddress+"port=" + port+ "privateKeyPath=" + privateKeyPath + "username=" + username +"pwd=" + pwd);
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
                List<ARBankFubon> toAdd = new List<ARBankFubon>();
                foreach (var file in files)
                {
                    // 排除当前目录和上级目录
                    if (file.Name == "." || file.Name == "..")
                    {
                        continue;
                    }
                    string[] lines = File.ReadAllLines(file.FullName);
                    var existFile = (await _iARBankFubonRepository.WithDetailsAsync()).Where(x => x.FileName == file.Name).ToList();

                    if (existFile.Count == 0)
                    {
                        foreach (var line in lines) {
                            ARBankFubon aRBankFubon = new ARBankFubon();
                            aRBankFubon.FileName = file.Name;
                            aRBankFubon.TxnTime = DateTime.ParseExact(line.Substring(72, 16), "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                            aRBankFubon.BankAccount = line.Substring(41, 16);
                            aRBankFubon.Amount = decimal.Parse(line.Substring(26, 15));
                            toAdd.Add(aRBankFubon);

                        }
                        
                    }

                    var fileType = file.IsDirectory ? "目录" : "文件";

                    Console.WriteLine(
                        "FileType 名称：Name，完整路径：FullName，大小：Length bytes，修改时间：LastWriteTime"+fileType+file.Name+file.FullName+file.Length +file.LastWriteTime);
                }
                Console.WriteLine(
                   "目录读取完成：RemotePath" + remotePath);
                if (toAdd.Count > 0)
                {
                    Console.WriteLine("即将更新资料笔数：" + toAdd.Count);
                    await _iARBankFubonRepository.UpdateManyAsync(toAdd);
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