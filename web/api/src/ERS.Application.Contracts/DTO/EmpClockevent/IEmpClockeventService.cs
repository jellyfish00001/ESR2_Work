using System.Threading.Tasks;
using System.Collections.Generic;

namespace ERS.DTO.EmpClockevent
{
    public interface IEmpClockeventService
    {
        
        Task<Result<EmpClockeventDto>> GetEmplidClock(string emplid, string baselineDate);

        Task<Result<List<EmpClockeventDto>>> GetEmplidClockList(string emplid, string baselineDate);
    }
}