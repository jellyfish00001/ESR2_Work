using ERS.DTO;
using ERS.DTO.BDContactWindow;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IBDContactWindowDomainService : IDomainService
    {
        Task<Result<List<ContactWindowDto>>> GetContactWindowPeopleList(Request<ContactWindowDto> request);
    }
}