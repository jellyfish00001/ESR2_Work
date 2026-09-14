using System;
using System.Threading.Tasks;
using ERS.DTO;

namespace ERS.IDomainServices
{
    public interface IHolidayDomainService
    {
        Task<bool> CheckHolidayByCompany(string company, DateTime date);
    }
}
