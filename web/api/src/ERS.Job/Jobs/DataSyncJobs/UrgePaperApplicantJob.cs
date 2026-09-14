using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class UrgePaperApplicantJob : IJobBase
    {
        private readonly IApprovalFlowDomainService _approvalFlowDomainService;

        public UrgePaperApplicantJob(IApprovalFlowDomainService approvalFlowDomainService)
        {
            _approvalFlowDomainService = approvalFlowDomainService;
        }

        public async Task Run()
        {
            await _approvalFlowDomainService.UrgePaperApplicant();
        }
    }
}