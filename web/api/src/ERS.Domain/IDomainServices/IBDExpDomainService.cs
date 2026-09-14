using ERS.DTO;
using ERS.DTO.BDExp;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IBDExpDomainService : IDomainService
    {
        /// <summary>返台會議費用情景（舊 BdExp 表；Cash6/expscene）</summary>
        Task<Result<IEnumerable<BDExpDto>>> GetReturnTaiwanExp(string company);
    }
}
