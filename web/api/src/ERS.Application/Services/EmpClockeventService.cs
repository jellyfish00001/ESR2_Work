using ERS.DomainServices;
using ERS.DTO;
using ERS.DTO.EmpClockevent;
using ERS.IDomainServices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    public class EmpClockeventService : ApplicationService, IEmpClockeventService
    {
        private IEmpClockeventDomainService _EmpClockeventDomainService;
        public EmpClockeventService(IEmpClockeventDomainService EmpClockeventDomainService)
        {
            _EmpClockeventDomainService = EmpClockeventDomainService;
        }

        public async Task<Result<EmpClockeventDto>> GetEmplidClock(string emplid, string baselineDate)
        {
            if (string.IsNullOrWhiteSpace(baselineDate))
            {
                baselineDate = DateTime.Now.ToString("yyyy-MM-dd");
            }
            else
            {
                // 如果不是 yyyy-MM-dd 格式，嘗試轉換
                if (!DateTime.TryParseExact(
                        baselineDate,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out _))
                {
                    if (DateTime.TryParse(baselineDate, out DateTime dt))
                    {
                        baselineDate = dt.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        baselineDate = DateTime.Now.ToString("yyyy-MM-dd");
                    }
                }
            }

            return await _EmpClockeventDomainService.GetEmplidClock(emplid, baselineDate);
        }

        public async Task<Result<List<EmpClockeventDto>>> GetEmplidClockList(
            string emplid,
            string baselineDate)
        {
            if (string.IsNullOrWhiteSpace(baselineDate))
            {
                baselineDate = DateTime.Now.ToString("yyyy-MM-dd");
            }
            else
            {
                if (!DateTime.TryParseExact(
                        baselineDate,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out _))
                {
                    if (DateTime.TryParse(baselineDate, out DateTime dt))
                    {
                        baselineDate = dt.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        baselineDate = DateTime.Now.ToString("yyyy-MM-dd");
                    }
                }
            }

            DateTime currentDate = DateTime.Parse(baselineDate);
            string previousDate = currentDate.AddDays(-1).ToString("yyyy-MM-dd");

            return await _EmpClockeventDomainService.GetEmplidClockList(
                emplid,
                baselineDate,
                previousDate);
        }
    }
}