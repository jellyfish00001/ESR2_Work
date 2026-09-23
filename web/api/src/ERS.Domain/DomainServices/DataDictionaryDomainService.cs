using ERS.DTO;
using ERS.DTO.AppConfig;
using ERS.DTO.DataDictionary;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class DataDictionaryDomainService : CommonDomainService, IDataDictionaryDomainService
    {
        private IDataDictionaryRepository _DataDictionaryRepository;
        private IDataDictionaryCriteriaRepository _IDataDictionaryCriteriaRepository;
        private IObjectMapper _ObjectMapper;
        private IAppConfigRepository _AppConfigRepository;
        public DataDictionaryDomainService(
            IDataDictionaryRepository iDataDictionaryRepository,
            IDataDictionaryCriteriaRepository iDataDictionaryCriteriaRepository,
            IObjectMapper ObjectMapper,
            IAppConfigRepository AppConfigRepository
        )
        {
            _DataDictionaryRepository = iDataDictionaryRepository;
            _IDataDictionaryCriteriaRepository = iDataDictionaryCriteriaRepository;
            _ObjectMapper = ObjectMapper;
            _AppConfigRepository = AppConfigRepository;
        }

        /// <summary>
        /// 查詢單一字典
        /// </summary>
        public async Task<Result<QueryDataDictionaryDto>> GetDictionaryByValue(string value , string category)
        {
            //Fetch data filtered by category
            DataDictionary dictionaryList = (await _DataDictionaryRepository.WithDetailsAsync())
                                              .Where(w => w.Category == category && w.Value == value).FirstOrDefault();

            if (dictionaryList is null)
            {
                return new Result<QueryDataDictionaryDto>
                {
                    status = 2,
                    message = "illegal request"
                };
            }

            // Map the data to the DTO
            QueryDataDictionaryDto resultdata = _ObjectMapper.Map<DataDictionary, QueryDataDictionaryDto>(dictionaryList);

            return new Result<QueryDataDictionaryDto>
            {
                data = resultdata,
                status = 1,
                message = "success"
            };
        }

        /// <summary>
        /// 查询所有数据字典设定
        /// </summary>
        public async Task<Result<List<QueryDataDictionaryDto>>> QueryPageDataDictionary(Request<QueryDataDictionaryDto> request)
        {
            Result<List<QueryDataDictionaryDto>> result = new Result<List<QueryDataDictionaryDto>>()
            {
                data = new List<QueryDataDictionaryDto>()
            };

            if (request == null || request.data == null)
            {
                result.message = "illegal request";
                result.status = 2;
                return result;
            }

            List<QueryDataDictionaryDto> resultdata = await GetDictionary(request.data.Category, request.data.Criteria);

            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            int count = resultdata.Count;
            result.data = resultdata.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = count;
            return result;
        }
        /// <summary>
        /// 查询appconfig设定
        /// </summary>
        public async Task<Result<List<AppConfigDto>>> GetPageAppconfig(Request<AppConfigDto> request)
        {
            // 建立回傳物件
            var result = new Result<List<AppConfigDto>> { data = new List<AppConfigDto>() };

            // 檢核傳入參數是否完整
            if (request?.data == null)
            {
                result.message = "illegal request";
                result.status = 2;
                return result;
            }

            // 取得查詢 key 並去除前後空白
            string keyFilter = request.data.key?.Trim() ?? string.Empty;

            // 依 key 條件從資料庫取出 AppConfig 集合
            List<AppConfig> entities = (await _AppConfigRepository.WithDetailsAsync())
                           .AsNoTracking()
                           .Where(a => string.IsNullOrWhiteSpace(keyFilter)
                                       || a.key == keyFilter
                                       || EF.Functions.Like(a.key, $"%{keyFilter}%"))
                           .OrderBy(a => a.key)
                           .ToList();

            // 如果有公司別再篩選一次
            if (!string.IsNullOrWhiteSpace(request.data.company))
            {
                entities = entities
                           .Where(a => a.company == request.data.company.Trim())
                           .ToList();
            }

            // 將 value 依特殊符號分割成多筆 AppConfigDto
            List<AppConfigDto> dtoList = entities.SelectMany(ent =>
            {
                // 沒有 value 時直接回傳一筆空值紀錄避免後續錯誤
                if (string.IsNullOrWhiteSpace(ent.value))
                {
                    return new[] { new AppConfigDto { Id = ent.Id, key = ent.key, value = ent.value } };
                }

                // 依逗號或斜線拆分 value 並產生多筆 DTO
                return ent.value
                          .Split(new[] { ',', '/' }, StringSplitOptions.RemoveEmptyEntries)
                          .Select(part => part.Trim())
                          .Where(part => !string.IsNullOrEmpty(part))
                          .DefaultIfEmpty(ent.value.Trim())
                          .Select(part => new AppConfigDto { Id = ent.Id, key = ent.key, value = part });
            }).ToList();

            // 設定回傳結果與總筆數
            result.data = dtoList;
            result.total = dtoList.Count;
            return result;
        }
        /// <summary>
        /// 根据category和条件查询所有数据字典设定
        /// </summary>
        /// <param name="criteria">多个条件用逗号拼接</param>
        public async Task<Result<List<QueryDataDictionaryDto>>> GetDictionaryByCategory(string category, string criteria)
        {
            Result<List<QueryDataDictionaryDto>> result = new Result<List<QueryDataDictionaryDto>>()
            {
                data = new List<QueryDataDictionaryDto>()
            };

            if (string.IsNullOrWhiteSpace(category))
            {
                result.message = "The parameter cannot be null.";
                result.status = 2;
                return result;
            }

            // Map the data to the DTO
            List<QueryDataDictionaryDto> resultdata = await GetDictionary(category, criteria);

            result.data = resultdata;
            result.total = resultdata.Count;
            result.status = 1;
            result.message = "success";

            return result;
        }

        /// <summary>
        /// 根据category和条件查询所有数据字典设定
        /// </summary>
        /// <param name="criteria">多个条件用逗号拼接</param>
        private async Task<List<QueryDataDictionaryDto>> GetDictionary(string category, string criteria)
        {
            //Fetch data filtered by category
            List<DataDictionary> dictionaryList = (await _DataDictionaryRepository.WithDetailsAsync())
                                             .WhereIf(!string.IsNullOrEmpty(category), dd => dd.Category.ToUpper().Contains(category.ToUpper().Trim()))
                                             .OrderBy(dd => dd.Category).ThenBy(dd => dd.SortOrder)
                                             .ToList();

            // Fetch criteria data from the data_dictionary_criteria table with criteria filter
            List<DataDictionaryCriteria> criteriaList = await _IDataDictionaryCriteriaRepository.GetListAsync();
            if (!string.IsNullOrWhiteSpace(criteria))
            {
                criteriaList = criteriaList
                              .Where(c => criteria.Trim().Contains(c.Criteria, StringComparison.OrdinalIgnoreCase))
                              .ToList();

                // Filter dictionaryList to include only entries where Id matches dictionary_id in criteriaList
                dictionaryList = dictionaryList
                               .Where(dd => criteriaList.Any(c => c.DictionaryId == dd.Id))
                               .ToList();
            }

            // Map the data to the DTO
            List<QueryDataDictionaryDto> resultdata = _ObjectMapper.Map<List<DataDictionary>, List<QueryDataDictionaryDto>>(dictionaryList);

            // Populate the criteria field in the DTO and sort by criteria
            foreach (var dto in resultdata)
            {
                var relatedCriteria = criteriaList
                    .Where(c => c.DictionaryId == dto.Id)
                    .OrderBy(c => c.Criteria)
                    .Select(c => c.Criteria)
                    .ToList();

                dto.Criteria = string.Join(", ", relatedCriteria); // 拼接成字符串
            }

            return resultdata;
        }
    }
}

