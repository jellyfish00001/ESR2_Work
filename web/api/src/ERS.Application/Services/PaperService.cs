using ERS.Application.Contracts.DTO.PapreSign;
using ERS.DTO;
using ERS.DTO.PapreSign;
using ERS.Entities;
using ERS.IDomainServices;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Services
{
    public class PaperService : ApplicationService, IPaperService
    {
        private IApprovalPaperDomainService _ApprovalPaperDomainService;
        public PaperService(IApprovalPaperDomainService EFormPaperDomainService)
        {
            _ApprovalPaperDomainService = EFormPaperDomainService;
        }
        public async Task<Result<List<PaperDto>>> GetUnsignPaper(Request<PaperQueryDto> request)
        {
            return await _ApprovalPaperDomainService.QueryUnsignPaperByemplid(request);
        }
        public async Task<PaperDto> queryPaper(string rno)
        {
            ApprovalPaper eFormPaper = await _ApprovalPaperDomainService.queryPaper(rno);
            PaperDto paperDto = new PaperDto();
            paperDto.rno = eFormPaper.rno;
            paperDto.status = eFormPaper.status;
            paperDto.emplid = eFormPaper.emplid;
            return paperDto;
        }
        public async Task<Result<string>> SignPaper(List<string> rno, string emplid)
        {
            return await _ApprovalPaperDomainService.SignPaper(rno, emplid);
        }
    }
}
