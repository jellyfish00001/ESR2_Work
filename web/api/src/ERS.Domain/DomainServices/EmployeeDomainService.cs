using ERS.DTO;
using ERS.DTO.Employee;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.DomainServices
{
    public class EmployeeDomainService : IEmployeeDomainService
    {
        private IRepository<EmpOrgLv, Guid> _EmpOrgLvRepository;
        private IRepository<SuperCategory, Guid> _SuperCategoryRepository;
        private IRepository<BDCompanyCategory, Guid> _CompanyRepository;
        private IProxyCashRepository _ProxyCashRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IBankinfoRepository _bankinfoRepository;
        public EmployeeDomainService(
        IRepository<EmpOrgLv, Guid> EmpOrgLvRepository,
        IRepository<SuperCategory, Guid> SuperCategoryRepository,
        IRepository<BDCompanyCategory, Guid> CompanyRepository,
        IEmployeeInfoRepository employeeInfoRepository,
        IProxyCashRepository ProxyCashRepository,
        IBankinfoRepository bankinfoRepository)
        {
            _EmpOrgLvRepository = EmpOrgLvRepository;
            _SuperCategoryRepository = SuperCategoryRepository;
            _CompanyRepository = CompanyRepository;
            _ProxyCashRepository = ProxyCashRepository;
            _EmployeeInfoRepository = employeeInfoRepository;
            _bankinfoRepository = bankinfoRepository;
        }
        public async Task<string> GetCompanyCodeAsync(string user)
        {
            return (await _EmployeeInfoRepository.WithDetailsAsync()).Where(i => i.emplid == user).Select(i => i.company).FirstOrDefault();
        }
        //查询用户id返回员工信息
        public async Task<EmployeeInfo> QueryEmployeeAsync(string user)
        {
            return (await _EmployeeInfoRepository.WithDetailsAsync()).Where(i => i.emplid == user).FirstOrDefault();
        }
        public async Task<Bankinfo> QueryAccount(string userId)
        {
            return (await _bankinfoRepository.WithDetailsAsync()).Where(b => b.emplid == userId).FirstOrDefault();
        }
        public async Task<List<EmployeeInfo>> QueryCompany(string user)
        {
            return (await _EmployeeInfoRepository.WithDetailsAsync()).Where(i => (i.termination_dt == null) && (i.emplid.ToUpper().Contains(user.ToUpper()) || i.name.ToUpper().Contains(user.ToUpper()) || i.name_a.ToUpper().Contains(user.ToUpper()))).GroupBy(w => w.emplid).Select(g => g.First()).Take(10).ToList();
        }
        public async Task<List<EmployeeInfo>> QueryCompanyResignation(string user)
        {
            return (await _EmployeeInfoRepository.WithDetailsAsync()).Where(i => (i.termination_dt != null) && (i.emplid.ToUpper().Contains(user.ToUpper()) || i.name.ToUpper().Contains(user.ToUpper()) || i.name_a.ToUpper().Contains(user.ToUpper()))).GroupBy(w => w.emplid).Select(g => g.First()).Take(10).ToList();
        }

        public async Task<EmpOrgLv> QueryEmporgLv(string level)
        {
            return (await _EmpOrgLvRepository.WithDetailsAsync()).Where(b => b.officer_level == level).FirstOrDefault();
        }
        public async Task<SuperCategory> QuerySuperCategory(int categoryid, string category, string company)
        {
            string area = "out";
            if (category == "0")
                area = "in";
            return (await _SuperCategoryRepository.WithDetailsAsync()).Where(b => b.categoryid == categoryid && b.area == area && b.company == company).FirstOrDefault();
        }

        /**
         * 將 bankinfo 的 currency 轉換為 bd_company_category 的 base_currency 格式
         * @param currency bankinfo 的 currency 代號
         * @return 轉換後的 base_currency 代號
         */
        private string ConvertCurrencyToBaseCurrency(string currency)
        {
            if (string.IsNullOrEmpty(currency))
            {
                return currency;
            }

            // 幣別轉換對應表
            var currencyMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "TWD", "NTD" },  // 台幣：TWD -> NTD
                { "CNY", "RMB" }   // 人民幣：CNY -> RMB
            };

            // 如果存在轉換對應，返回轉換後的值；否則返回原值
            return currencyMap.ContainsKey(currency) ? currencyMap[currency] : currency;
        }

        /**
         * 根據員工ID和公司別查詢銀行資訊
         */
        public async Task<BankInfoDto> GetBankByEmpIdAndCompany(string userId, string company = null)
        {
            // 查詢 Bankinfo 資料表
            var bankInfoList = (await _bankinfoRepository.WithDetailsAsync())
                .Where(i => i.emplid == userId)
                .ToList();

            // 如果只有一筆資料或沒有資料，直接返回
            if (bankInfoList.Count <= 1)
            {
                return bankInfoList.FirstOrDefault() != null
                    ? new BankInfoDto { bank = bankInfoList.FirstOrDefault().bankDesc }
                    : null;
            }

            // 如果有多筆資料且有公司別，使用公司別查詢 base_currency 並篩選
            if (bankInfoList.Count > 1 && !string.IsNullOrEmpty(company))
            {
                // 查詢 bd_company_category 取得 base_currency
                // 使用 CompanyCategory 欄位查詢（company 參數對應 CompanyCategory）
                var companyCategory = (await _CompanyRepository.WithDetailsAsync())
                    .Where(c => c.CompanyCategory == company)
                    .FirstOrDefault();

                if (companyCategory != null && !string.IsNullOrEmpty(companyCategory.BaseCurrency))
                {
                    // 將 bankinfo 的 currency 轉換為 base_currency 格式後再比對
                    var filteredBankInfo = bankInfoList
                        .Where(b =>
                        {
                            // 轉換 bankinfo 的 currency 為 base_currency 格式
                            string convertedCurrency = ConvertCurrencyToBaseCurrency(b.currency);
                            // 與 company 的 base_currency 比對
                            return convertedCurrency == companyCategory.BaseCurrency;
                        })
                        .FirstOrDefault();

                    if (filteredBankInfo != null)
                    {
                        return new BankInfoDto { bank = filteredBankInfo.bankDesc };
                    }
                }
            }

            // 如果沒有符合條件的資料，返回第一筆
            return bankInfoList.FirstOrDefault() != null
                ? new BankInfoDto { bank = bankInfoList.FirstOrDefault().bankDesc }
                : null;
        }

        public async Task SyncDsp()
        {
            await _EmployeeInfoRepository.SyncVCFCode(); //其他的都轉移至airflow更新procedure
        }
    }
}
