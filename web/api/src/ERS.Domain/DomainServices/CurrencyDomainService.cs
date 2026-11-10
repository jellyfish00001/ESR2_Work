using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.Application.Contracts.DTO.Currency;
using ERS.Domain.IDomainServices;
using ERS.Entities;
using ERS.IDomainServices;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
namespace ERS.Domain.DomainServices
{
    public class CurrencyDomainService : ICurrencyDomainService
    {
        private IRepository<SAPExchRate, Guid> _sAPExchRateRepository;
        private IBDCompanyCategoryDomainService _IBDCompanyCategoryDomainService;
        public CurrencyDomainService(
            IRepository<SAPExchRate, Guid> sAPExchRateRepository,
            IBDCompanyCategoryDomainService bdCompanyCategoryDomainService)
        {
            _sAPExchRateRepository = sAPExchRateRepository;
            _IBDCompanyCategoryDomainService = bdCompanyCategoryDomainService;
        }
        //只取能从转换为本位币的币别
        public async Task<List<CurrencyDto>> GetQueryCurrency(string userId)
        {
            List<CurrencyDto> result = new List<CurrencyDto>();

            string basecurr = "USD"; //默认是USD
            var companyCategoryListResult = await _IBDCompanyCategoryDomainService.GetCategoryListByUserId(userId);
            if (companyCategoryListResult.data != null)
            {
                basecurr = companyCategoryListResult.data[0].BaseCurrency;
            }
            result.Add(new CurrencyDto()
            {
                basecurr = basecurr,
                currency = basecurr,
                rate = 1,
                currency_desc = basecurr
            });

            var ccurList = await (await _sAPExchRateRepository.WithDetailsAsync()).Where(w => w.ccurto == basecurr).AsNoTracking().ToListAsync();
            ccurList.Select(s => s.ccurfrom).Distinct().ToList().ForEach(ccurfrom =>
            {
                var latestRate = ccurList
                    .Where(r => r.ccurfrom == ccurfrom && r.ccurto == basecurr)
                    .OrderByDescending(r => r.date_fm)
                    .FirstOrDefault();

                result.Add(new CurrencyDto()
                {
                    basecurr = basecurr,
                    currency = ccurfrom,
                    currency_desc = ccurfrom,
                    rate = latestRate?.ccurrate ?? 0
                });
            });
            return result;
        }
        /// <summary>
        /// 匯率查詢 (非實際匯率)。<paramref name="rateDate"/> 有值時依入帳月份查詢，否則取最新一筆。
        /// </summary>
        public async Task<SAPExchRate> queryRate(string ccurfrom, string ccurto, DateTime? rateDate = null)
        {
            var rates = await (await _sAPExchRateRepository.GetQueryableAsync())
                .Where(w => w.ccurfrom == ccurfrom && w.ccurto == ccurto)
                .AsNoTracking()
                .ToListAsync();

            SAPExchRate matchedRate = rateDate.HasValue
                ? ResolveRateForDate(rates, rateDate.Value)
                : rates.OrderByDescending(w => w.date_fm).FirstOrDefault();

            if (matchedRate != null)
                return matchedRate;

            return CreateDefaultRate(ccurfrom, ccurto);
        }

        /// <summary>
        /// 依指定日期解析匯率：有效區間 → 同年同月 → 不大於該日之最新一筆。
        /// </summary>
        private static SAPExchRate ResolveRateForDate(List<SAPExchRate> rates, DateTime rateDate)
        {
            if (rates == null || rates.Count == 0)
                return null;

            DateTime targetDate = rateDate.Date;

            SAPExchRate rateInRange = rates
                .Where(w => w.date_fm.HasValue
                    && w.date_fm.Value.Date <= targetDate
                    && (!w.date_to.HasValue || w.date_to.Value.Date >= targetDate))
                .OrderByDescending(w => w.date_fm)
                .FirstOrDefault();
            if (rateInRange != null)
                return rateInRange;

            SAPExchRate rateInSameMonth = rates
                .Where(w => w.date_fm.HasValue
                    && w.date_fm.Value.Year == targetDate.Year
                    && w.date_fm.Value.Month == targetDate.Month)
                .OrderByDescending(w => w.date_fm)
                .FirstOrDefault();
            if (rateInSameMonth != null)
                return rateInSameMonth;

            return rates
                .Where(w => w.date_fm.HasValue && w.date_fm.Value.Date <= targetDate)
                .OrderByDescending(w => w.date_fm)
                .FirstOrDefault();
        }

        /// <summary>
        /// 計算後的實際匯率
        /// </summary>
        public async Task<decimal> queryRate2(string ccurfrom, string ccurto, DateTime? rateDate = null)
        {
            if (ccurfrom == ccurto)
                return 1;
            SAPExchRate sAPExch = await queryRate(ccurfrom, ccurto, rateDate);
            return ComputeActualRate(sAPExch);
        }

        /// <summary>
        /// 從公司別找出本位幣後 計算實際匯率
        /// </summary>
        public async Task<Result<string>> queryRateByCompany(string company)
        {
            return await _IBDCompanyCategoryDomainService.GetBaseCurry(company);
        }

        /// <summary>
        /// 1.實際計算匯率 2.入 SAP 未除倍率匯率 3.放大倍率
        /// </summary>
        public async Task<(decimal actualRate, decimal rawRate, decimal ratio)> queryRate3(string ccurfrom, string ccurto, DateTime? rateDate = null)
        {
            if (ccurfrom == ccurto)
                return (1, 1, 1);

            SAPExchRate sAPExch = await queryRate(ccurfrom, ccurto, rateDate);
            decimal actualRate = ComputeActualRate(sAPExch);
            return (actualRate, sAPExch.ccurrate, sAPExch.ratiofrom);
        }

        /// <summary>
        /// 由 SAP 匯率資料計算實際匯率
        /// </summary>
        private static decimal ComputeActualRate(SAPExchRate sAPExch)
        {
            if (sAPExch == null || sAPExch.ratiofrom == 0)
                return 0;
            return (sAPExch.ccurrate * sAPExch.ratioto) / sAPExch.ratiofrom;
        }

        // 返回預設匯率
        private SAPExchRate CreateDefaultRate(string ccurfrom, string ccurto)
        {
            return new SAPExchRate
            {
                ccurrate = ccurfrom == ccurto ? 1 : 0, // 匯率為同一幣別則為 1，不同幣別為 0
                ratioto = 1
            };
        }
    }
}
