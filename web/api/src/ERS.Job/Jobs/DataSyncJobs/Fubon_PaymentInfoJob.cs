
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Job.Util;
using Renci.SshNet;
using SharpCifs.Util.Sharpen;
using System.Data.Entity;
using System.Globalization;
using System.Text;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class Fubon_PaymentInfoJob : IJobBase
    {
        private readonly IFubonPaymentDataDomainService _fubonPaymentDataSyncService;
        public Fubon_PaymentInfoJob (IFubonPaymentDataDomainService fubonPaymentDataSyncService)
        {
            _fubonPaymentDataSyncService = fubonPaymentDataSyncService;
        }
        /// <summary>
        /// 连接 SFTP 服务器，并打印指定目录下的文件和文件夹
        /// </summary>
        public async Task Run()
        {
            await _fubonPaymentDataSyncService.FubonPaymentDataSync();
        }

    }
}