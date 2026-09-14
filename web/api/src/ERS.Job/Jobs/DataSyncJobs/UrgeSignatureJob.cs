using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class UrgeSignatureJob : IJobBase
    {
        private readonly IApprovalFlowDomainService _approvalFlowDomainService;

        public UrgeSignatureJob(IApprovalFlowDomainService approvalFlowDomainService)
        {
            _approvalFlowDomainService = approvalFlowDomainService;
        }

        public async Task Run()
        {
            await _approvalFlowDomainService.UrgeSignature();
        }
    }
}
