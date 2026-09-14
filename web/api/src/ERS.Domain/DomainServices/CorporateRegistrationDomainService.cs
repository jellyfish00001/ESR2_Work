﻿
using ERS.DTO;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace ERS.DomainServices
{
    public class CorporateRegistrationDomainService : CommonDomainService, ICorporateRegistrationDomainService
    {
        private ICorporateRegistrationRepository _iCorporateRegistrationRepository;
        private ITaxDataSyncService _taxDataSyncService;
        public CorporateRegistrationDomainService(ICorporateRegistrationRepository iCorporateRegistrationRepository, ITaxDataSyncService taxDataSyncService)
        {
            _iCorporateRegistrationRepository = iCorporateRegistrationRepository;
            _taxDataSyncService = taxDataSyncService;
        }

        public async Task<Result<List<CorporateRegistration>>> Search(string unifyNo, string name, int pageIdx, int pageSize)
        {
            List<CorporateRegistration> list = (await _iCorporateRegistrationRepository.WithDetailsAsync())
                .WhereIf(!string.IsNullOrEmpty(unifyNo), (x => x.unifiedNo.Contains(unifyNo)))
                .WhereIf(!string.IsNullOrEmpty(name), (x => x.name.Contains(name)))
                .Skip((pageIdx - 1) * pageSize) // 跳过前面的数据
                .Take(pageSize) // 获取当前页数据
                .ToList();
            int count = (await _iCorporateRegistrationRepository.WithDetailsAsync())
                .WhereIf(!string.IsNullOrEmpty(unifyNo), (x => x.unifiedNo.Contains(unifyNo)))
                .WhereIf(!string.IsNullOrEmpty(name), (x => x.name.Contains(name))).Count();
            Result<List<CorporateRegistration>> result = new Result<List<CorporateRegistration>>()
            {
                data = new List<CorporateRegistration>()
            };
            result.data = list;//.Skip((pageIdx - 1) * pageSize).Take(pageSize).ToList();
            result.total = count;

            return result;
        }

        public async Task<Result<bool>> CheckUseInvoice(string sellerTaxNo){
            Result<bool> result = new Result<bool>()
            {
                data = false
            };
            var query = await _iCorporateRegistrationRepository.WithDetailsAsync();
            CorporateRegistration list = await query
                                    .WhereIf(!string.IsNullOrEmpty(sellerTaxNo), x => x.unifiedNo.Contains(sellerTaxNo))
                                    .FirstOrDefaultAsync();
            string useInvoice = "";                        
            if (list != null){
                useInvoice = list.usesInvoice;
            }

            result.data = useInvoice == "Y";
            return result;                        
        }
    }
}
