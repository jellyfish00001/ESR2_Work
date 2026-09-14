﻿using ERS.DTO;
using ERS.DTO.AppConfig;
using ERS.DTO.DataDictionary;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ERS.IDomainServices
{
    public interface IDataDictionaryDomainService
    {
        Task<Result<List<QueryDataDictionaryDto>>> QueryPageDataDictionary(Request<QueryDataDictionaryDto> request);
        Task<Result<List<AppConfigDto>>> GetPageAppconfig(Request<AppConfigDto> request);
        Task<Result<List<QueryDataDictionaryDto>>> GetDictionaryByCategory(string category, string criteria);
        Task<Result<QueryDataDictionaryDto>> GetDictionaryByValue(string value , string category);
    }
}
