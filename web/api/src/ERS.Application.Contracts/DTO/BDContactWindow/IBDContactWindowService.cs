using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.BDContactWindow
{
    public interface IBDContactWindowService
    {
        Task<Result<List<ContactWindowDto>>> GetContactWindowPeopleList(Request<ContactWindowDto> request);
    }
}