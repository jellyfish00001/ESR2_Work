using ERS.DTO;
using ERS.DTO.ArSysVcfCustomer;
using ERS.Entities;
using ERS.IDomainServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    /// <summary>
    /// 客戶代碼主檔
    /// </summary>
    public class ArSysVcfCustomerDomainService : CommonDomainService, IArSysVcfCustomerDomainService
    {
        private readonly IRepository<ArSysVcfCustomer, Guid> _vcfCustomerRepository;
        private readonly IObjectMapper _objectMapper;

        public ArSysVcfCustomerDomainService(
            IRepository<ArSysVcfCustomer, Guid> vcfCustomerRepository,
            IObjectMapper objectMapper)
        {
            _vcfCustomerRepository = vcfCustomerRepository;
            _objectMapper = objectMapper;
        }

        /// <summary>
        /// 客戶代碼主檔分頁查詢
        /// </summary>
        public async Task<Result<List<ArSysVcfCustomerDto>>> QueryPageArSysVcfCustomer(
            Request<ArSysVcfCustomerDto> request, bool nopage)
        {
            Result<List<ArSysVcfCustomerDto>> result = new Result<List<ArSysVcfCustomerDto>>();
            try
            {
                if (request == null)
                {
                    request = new Request<ArSysVcfCustomerDto>();
                }
                if (request.data == null)
                {
                    request.data = new ArSysVcfCustomerDto();
                }

                string codeKeyword = request.data.customer_code?.Trim();
                string nameKeyword = request.data.customer_name?.Trim();

                IQueryable<ArSysVcfCustomer> query = (await _vcfCustomerRepository.WithDetailsAsync())
                    .Where(w => w.isdeleted == false);

                if (!string.IsNullOrWhiteSpace(codeKeyword))
                {
                    string codeLower = codeKeyword.ToLower();
                    query = query.Where(w => w.customer_code != null && w.customer_code.ToLower().Contains(codeLower));
                }
                if (!string.IsNullOrWhiteSpace(nameKeyword))
                {
                    string nameLower = nameKeyword.ToLower();
                    query = query.Where(w => w.customer_name != null && w.customer_name.ToLower().Contains(nameLower));
                }

                List<ArSysVcfCustomer> items = query.OrderBy(w => w.customer_code).ToList();
                List<ArSysVcfCustomerDto> mapped = _objectMapper.Map<List<ArSysVcfCustomer>, List<ArSysVcfCustomerDto>>(items);

                if (nopage)
                {
                    return ResultHelper.Success(mapped, "Success", mapped.Count);
                }

                int pageIndex = request.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request.pageSize > 0 ? request.pageSize : 10;
                List<ArSysVcfCustomerDto> paged = mapped
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                return ResultHelper.Success(paged, "Success", mapped.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 下載客戶代碼主檔（依查詢條件全量）
        /// </summary>
        public async Task<byte[]> GetArSysVcfCustomerExcel(Request<ArSysVcfCustomerDto> request)
        {
            Result<List<ArSysVcfCustomerDto>> query = await QueryPageArSysVcfCustomer(request, true);
            List<ArSysVcfCustomerDto> source = query.data ?? new List<ArSysVcfCustomerDto>();
            List<string> headers = new List<string>
            {
                L["ArSysVcfCustomer-CustomerCode"],
                L["ArSysVcfCustomer-CustomerName"]
            };
            List<object[]> rows = new List<object[]>();
            foreach (ArSysVcfCustomerDto item in source)
            {
                rows.Add(new object[]
                {
                    item.customer_code ?? "",
                    item.customer_name ?? ""
                });
            }

            return NPOIHelper.CreateExcelBytes(headers, rows, "sheet");
        }
    }
}
