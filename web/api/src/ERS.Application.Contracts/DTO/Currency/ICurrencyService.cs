using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;

namespace ERS.Application.Contracts.DTO.Currency
{
    public interface ICurrencyService
    {
        Task<List<CurrencyDto>> GetQueryCurrency(string userId);
        Task<decimal> queryRate(string ccurfrom, string ccurto);
        Task<Result<string>> queryRateByCompany(string company);
    }
}