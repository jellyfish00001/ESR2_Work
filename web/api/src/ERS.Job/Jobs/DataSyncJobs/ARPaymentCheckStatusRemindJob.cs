
using ERS.IDomainServices;
using ERS.Job.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ERS.Job.Jobs.DataSyncJobs
{
    public class ARPaymentCheckStatusRemidnJob : IJobBase
    {
        private IArPaymentCheckStatusSyncDomainService _arPaymentCheckStatusSyncDomainService;

        public ARPaymentCheckStatusRemidnJob(IArPaymentCheckStatusSyncDomainService arPaymentCheckStatusSyncDomainService)
        {
            _arPaymentCheckStatusSyncDomainService = arPaymentCheckStatusSyncDomainService;
        }

        public async Task Run()
        {
            await _arPaymentCheckStatusSyncDomainService.CheckPaymentStatus();
        }
    }
}