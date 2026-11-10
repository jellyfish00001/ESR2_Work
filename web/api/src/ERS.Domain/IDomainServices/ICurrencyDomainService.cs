using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.Application.Contracts.DTO.Currency;
using ERS.Entities;
using Volo.Abp.Domain.Services;
namespace ERS.Domain.IDomainServices
{
    public interface ICurrencyDomainService : IDomainService
    {
        //根据公司别获取币别
        Task<List<CurrencyDto>> GetQueryCurrency(string userId);
        /// <summary>
        /// 查詢匯率；<paramref name="rateDate"/> 有值時依該日所屬月份查詢，否則取最新一筆。
        /// </summary>
        Task<SAPExchRate> queryRate(string ccurfrom, string ccurto, DateTime? rateDate = null);
        /// <summary>
        /// 查詢匯率並回傳計算後的小數匯率值
        /// </summary>
        Task<decimal> queryRate2(string ccurfrom, string ccurto, DateTime? rateDate = null);
        Task<Result<string>> queryRateByCompany(string company);

        /// <summary>
        /// 1.實際計算匯率 2.入 SAP 未除倍率匯率 3.放大倍率
        /// </summary>
        Task<(decimal actualRate, decimal rawRate, decimal ratio)> queryRate3(string ccurfrom, string ccurto, DateTime? rateDate = null);
    }
}