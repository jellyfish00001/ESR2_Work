using ERS.DTO;
using ERS.DTO.ArSysSdCustomer;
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
        private readonly IRepository<ArSysSdCustomer, Guid> _vcfCustomerRepository;
        private readonly IObjectMapper _objectMapper;

        public ArSysVcfCustomerDomainService(
            IRepository<ArSysSdCustomer, Guid> vcfCustomerRepository,
            IObjectMapper objectMapper)
        {
            _vcfCustomerRepository = vcfCustomerRepository;
            _objectMapper = objectMapper;
        }

        /// <summary>
        /// 客戶代碼主檔分頁查詢
        /// </summary>
        public async Task<Result<List<ArSysSdCustomerDto>>> QueryPageArSysVcfCustomer(
            Request<ArSysSdCustomerDto> request, bool nopage)
        {
            Result<List<ArSysSdCustomerDto>> result = new Result<List<ArSysSdCustomerDto>>();
            try
            {
                if (request == null)
                {
                    request = new Request<ArSysSdCustomerDto>();
                }
                if (request.data == null)
                {
                    request.data = new ArSysSdCustomerDto();
                }

                string codeKeyword = request.data.customer_code?.Trim();
                string nameKeyword = request.data.customer_name?.Trim();
                string companyCode = request.data.company_code?.Trim();

                IQueryable<ArSysSdCustomer> query = (await _vcfCustomerRepository.WithDetailsAsync())
                    .Where(w => w.isdeleted == false);

                if (!string.IsNullOrWhiteSpace(companyCode))
                {
                    query = query.Where(w => w.company_code == companyCode);
                }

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

                List<ArSysSdCustomer> items = query.OrderBy(w => w.customer_code).ToList();
                List<ArSysSdCustomerDto> mapped = _objectMapper.Map<List<ArSysSdCustomer>, List<ArSysSdCustomerDto>>(items);

                if (nopage)
                {
                    return ResultHelper.Success(mapped, "Success", mapped.Count);
                }

                int pageIndex = request.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request.pageSize > 0 ? request.pageSize : 10;
                List<ArSysSdCustomerDto> paged = mapped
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
        public async Task<byte[]> GetArSysVcfCustomerExcel(Request<ArSysSdCustomerDto> request)
        {
            Result<List<ArSysSdCustomerDto>> query = await QueryPageArSysVcfCustomer(request, true);
            List<ArSysSdCustomerDto> source = query.data ?? new List<ArSysSdCustomerDto>();
            List<string> headers = new List<string>
            {
                L["ArSysVcfCustomer-CustomerCode"],
                L["ArSysVcfCustomer-CustomerName"],
                L["ArSysVcfCustomer-AccountGroup"],
                L["ArSysVcfCustomer-CompanyCode"],
                L["ArSysVcfCustomer-VatNo"]
            };
            List<object[]> rows = new List<object[]>();
            foreach (ArSysSdCustomerDto item in source)
            {
                rows.Add(new object[]
                {
                    item.customer_code ?? "",
                    item.customer_name ?? "",
                    item.account_group ?? "",
                    item.company_code ?? "",
                    item.vat_no ?? ""
                });
            }

            return NPOIHelper.CreateExcelBytes(headers, rows, "sheet");
        }

        /// <summary>
        /// 公司別下拉：客戶主檔 company_code 取唯一
        /// </summary>
        public async Task<Result<List<string>>> GetCompanyCodes()
        {
            Result<List<string>> result = new Result<List<string>>();
            try
            {
                List<string> companies = (await _vcfCustomerRepository.WithDetailsAsync())
                    .Where(w => w.isdeleted == false && w.company_code != null && w.company_code != "")
                    .Select(w => w.company_code)
                    .Distinct()
                    .OrderBy(w => w)
                    .ToList();
                return ResultHelper.Success(companies, "Success", companies.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }
    }
}
