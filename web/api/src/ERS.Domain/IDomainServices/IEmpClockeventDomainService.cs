using System.Threading.Tasks;
using System.Collections.Generic;
using ERS.DTO;
using ERS.DTO.EmpClockevent;
namespace ERS.IDomainServices
{
    public interface IEmpClockeventDomainService
    {
        Task<Result<EmpClockeventDto>> GetEmplidClock(string userId, string baselineDate);

        Task<Result<List<EmpClockeventDto>>> GetEmplidClockList(string userId, string baselineDate, string previousDate);
    }
}