using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.BDExp;
using ERS.Entities;
using ERS.IDomainServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.International.Converters.TraditionalChineseToSimplifiedConverter;
using System;
using Volo.Abp.Domain.Repositories;
namespace ERS.DomainServices
{
    /// <summary>
    /// 舊 BdExp 表殘留 Domain：目前僅 Cash6 返台會議費用情景仍讀此表。
    /// CRUD／科目維護已改走 BDExpenseSenario。
    /// </summary>
    public class BDExpDomainService : CommonDomainService, IBDExpDomainService
    {
        private IRepository<BdExp, Guid> _bdExpRepository;
        private IRepository<BdAccount, Guid> _bdAccountRepository;
        public BDExpDomainService(
            IRepository<BdExp, Guid> bdExpRepository,
            IRepository<BdAccount, Guid> bdAccountRepository)
        {
            _bdExpRepository = bdExpRepository;
            _bdAccountRepository = bdAccountRepository;
        }
        public async Task<Result<IEnumerable<BDExpDto>>> GetReturnTaiwanExp(string company)
        {
            Result<IEnumerable<BDExpDto>> result = new();
            IEnumerable<BDExpDto> data = await (from a in (await _bdExpRepository.WithDetailsAsync())
                                                join b in (await _bdAccountRepository.WithDetailsAsync())
                                                on a.acctcode equals b.acctcode
                                                where a.company == company && a.expcategory == 3 && a.category == 1
                                                select new BDExpDto
                                                {
                                                    expcode = a.expcode,
                                                    expname = a.expname,
                                                    description = a.description,
                                                    keyword = a.keyword,
                                                    filecategory = a.filecategory,
                                                    isupload = a.isupload,
                                                    filepoints = a.filepoints,
                                                    isinvoice = a.isinvoice,
                                                    expcategory = a.expcategory,
                                                    acctcode = a.acctcode,
                                                    acctname = b.acctname,
                                                    company = a.company,
                                                    category = a.category.ToString(),
                                                }).GroupBy(w => new { w.company, w.expcode }).Select(g => g.FirstOrDefault()).AsNoTracking().ToListAsync();
            foreach (var item in data)
            {
                string keywordText = !String.IsNullOrEmpty(item.keyword) ? (ChineseConverter.Convert(item.keyword, ChineseConversionDirection.TraditionalToSimplified) +
                ChineseConverter.Convert(item.keyword, ChineseConversionDirection.SimplifiedToTraditional)) : String.Empty;
                string descriptionText = !String.IsNullOrEmpty(item.description) ? ChineseConverter.Convert(item.description, ChineseConversionDirection.TraditionalToSimplified) +
                ChineseConverter.Convert(item.description, ChineseConversionDirection.SimplifiedToTraditional) : String.Empty;
                item.keyword = keywordText + descriptionText;
            }
            result.data = data;
            result.total = data.Count();
            return result;
        }
    }
}
