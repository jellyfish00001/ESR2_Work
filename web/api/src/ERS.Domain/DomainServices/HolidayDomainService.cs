using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class HolidayDomainService : CommonDomainService, IHolidayDomainService
    {
        private readonly IHolidayRepository _holidayRepository;

        public HolidayDomainService (
            IHolidayRepository holidayRepository)
        {
            _holidayRepository = holidayRepository;
        }

        public async Task<bool> CheckHolidayByCompany(string company, DateTime date)
        { 
            return await _holidayRepository.CheckIsHolidayByCompany(company, date);
        }

    }
}
