using ERS.DTO;
using ERS.DTO.BDContactWindow;
using ERS.IDomainServices;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Services
{
    public class BDContactWindowService : ApplicationService, IBDContactWindowService
    {
        private IBDContactWindowDomainService _BDContactWindowDomainService;
        public BDContactWindowService(
            IBDContactWindowDomainService BDContactWindowDomainService
        )
        {
            _BDContactWindowDomainService = BDContactWindowDomainService;
        }
        public async Task<Result<List<ContactWindowDto>>> GetContactWindowPeopleList(Request<ContactWindowDto> request)
        {
            return await _BDContactWindowDomainService.GetContactWindowPeopleList(request);
        }
    }
}