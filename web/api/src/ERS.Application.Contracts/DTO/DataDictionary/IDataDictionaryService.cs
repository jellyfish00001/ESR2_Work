using ERS.DTO.AppConfig;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.DataDictionary
{
    public interface IDataDictionaryService
    {
        Task<Result<List<QueryDataDictionaryDto>>> GetPageDataDictionary(Request<QueryDataDictionaryDto> request);
        Task<Result<List<AppConfigDto>>> GetPageAppconfig([FromBody] Request<AppConfigDto> request);
        Task<Result<List<QueryDataDictionaryDto>>> GetDictionaryByCategory(string category, string criteria);
        Task<Result<QueryDataDictionaryDto>> GetDictionaryByValue(string value, string category);
    }
}