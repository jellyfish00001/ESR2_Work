using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Currency;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using Volo.Abp.Application.Services;
namespace ERS.Application.Services
{
    public class CurrencyService : ApplicationService, ICurrencyService
    {
        private ICurrencyDomainService _currencyDomainService;
        public CurrencyService(ICurrencyDomainService currencyDomainService)
        {
            _currencyDomainService = currencyDomainService;
        }
        public async Task<List<CurrencyDto>> GetQueryCurrency(string userId)
        {
            return await _currencyDomainService.GetQueryCurrency(userId);
        }
        /// <summary>
        /// ²Î¤@¨Ó·½currencyDomainService
        /// </summary>
        public async Task<decimal> queryRate(string ccurfrom, string ccurto)
        {
            return await _currencyDomainService.queryRate2(ccurfrom, ccurto);
        }

        public async Task<Result<string>> queryRateByCompany(string comapny)
        {
            return await _currencyDomainService.queryRateByCompany(comapny);
        }
    }
}
