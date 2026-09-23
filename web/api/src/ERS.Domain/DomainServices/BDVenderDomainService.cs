﻿
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.BDVender;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class BDVenderDomainService : CommonDomainService, IBDVenderDomainService
    {
        private const string InvalidStatusValid = "valid";
        private const string InvalidStatusInvalid = "invalid";
        private const string InvalidStatusSkip = "skip";

        private IBDVenderRepository _iBDVenderRepository;
        private ICorporateRegistrationRepository _iCorporateRegistrationRepository;
        private IObjectMapper _iObjectMapper;

        public BDVenderDomainService(
            IBDVenderRepository iBDVenderRepository,
            ICorporateRegistrationRepository iCorporateRegistrationRepository,
            IObjectMapper iObjectMapper)
        {
            _iBDVenderRepository = iBDVenderRepository;
            _iCorporateRegistrationRepository = iCorporateRegistrationRepository;
            _iObjectMapper = iObjectMapper;
        }

        public async Task<Result<string>> Create(BDVenderParamDto model, string userId)
        {
            Result<string> result = new Result<string>();
            if (string.IsNullOrEmpty(model.UnifyCode))
            {
                result.message = L["SaveFailMsg"] + "：" + L["UnifiedNoNotEmpty"];
                result.status = 2;
                return result;
            }
            List<BDVender> ls = (await _iBDVenderRepository.WithDetailsAsync()).Where(x => x.VenderCode == model.VenderCode).ToList();//await _supplierRepository.FindAsync(x => x.unifiedNo == model.unifiedNo || x.supplierNo == model.supplierNo);
            if (ls.Count == 0)
            {
                BDVender en = new BDVender();
                en.UnifyCode = model.UnifyCode;
                en.VenderCode = model.VenderCode;
                en.VenderName = model.VenderName;
                en.VendorTax = model.VendorTax;
                en.company = "All";
                en.mdate = System.DateTime.Now;
                en.muser = userId;
                await _iBDVenderRepository.InsertAsync(en);
                result.status = 1;
                result.message = L["SaveSuccessMsg"];
            }
            else
            {
                result.message = L["SaveFailMsg"] + "：" + L["VenderCodeExist"];
                result.status = 2;
            }
            return result;
        }

        public async Task<Result<List<BDVenderParamDto>>> Search(Request<BDVenderParamDto> request)
        {
            request ??= new Request<BDVenderParamDto>();
            request.data ??= new BDVenderParamDto();

            List<BDVender> ls = await QueryVendersAsync(request.data);
            List<BDVenderParamDto> res = _iObjectMapper.Map<IList<BDVender>, IList<BDVenderParamDto>>(ls).ToList();

            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            res = await PrepareVendorListAsync(res, request.data.InvalidStatus);
            int count = res.Count;
            // 若目前頁碼已超出篩選後的資料範圍（例如在第二頁搜尋只得到一筆），改回第一頁以免 result.data 被 Skip 掉成空
            if (count > 0 && (pageIndex - 1) * pageSize >= count)
                pageIndex = 1;
            Result<List<BDVenderParamDto>> result = new Result<List<BDVenderParamDto>>()
            {
                data = new List<BDVenderParamDto>()
            };
            result.data = res.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = count;
            return result;
        }

        public async Task<Result<string>> UpdateSupplierInfo(BDVenderParamDto en, string userId)
        {
            Result<string> result = new Result<string>();
            bool isDuplicate = false;
            List<BDVender> ls = (await _iBDVenderRepository.WithDetailsAsync()).Where(x => x.VenderCode == en.VenderCode).ToList();
            foreach (BDVender supplier in ls)
            {
                if (!supplier.Id.ToString().Equals(en.Id))
                {
                    isDuplicate = true;
                    break;
                }
            }

            if (!isDuplicate)
            {
                BDVender oldData = await _iBDVenderRepository.FindAsync(x => en.Id.Equals(x.Id.ToString()));
                if (oldData != null)
                {
                    oldData.UnifyCode = en.UnifyCode;
                    oldData.VenderCode = en.VenderCode;
                    oldData.VenderName = en.VenderName;
                    oldData.VendorTax = en.VendorTax;
                    oldData.mdate = System.DateTime.Now;
                    oldData.muser = userId;
                    await _iBDVenderRepository.UpdateAsync(oldData);
                    result.status = 1;
                    result.message = L["SaveSuccessMsg"];
                }
                else
                {
                    result.message = L["SaveFailMsg"] + "：" + L["VenderNotExist"];
                    result.status = 2;

                }
            }
            else
            {
                result.message = L["SaveFailMsg"] + "：" + L["VenderCodeExist"];
                result.status = 2;
            }

            return result;
        }

        public async Task<Result<string>> DeleteSupplier(List<string> ids)
        {
            Result<string> result = new Result<string>();
            List<BDVender> toRemove = new List<BDVender>();
            foreach (string id in ids)
            {
                BDVender en = await _iBDVenderRepository.FindAsync(x => x.Id.ToString() == id);
                if (en != null)
                    toRemove.Add(en);
            }
            if (toRemove.Count > 0)
                await _iBDVenderRepository.DeleteManyAsync(toRemove);
            result.status = 1;
            return result;
        }

        /// <summary>
        /// 批量調整供應商 PassInvalid（是否跳過無效提醒）。
        /// </summary>
        public async Task<Result<string>> UpdatePassInvalidBatch(List<BDVenderParamDto> request, string userId)
        {
            Result<string> result = new Result<string>();
            if (request == null || request.Count == 0)
            {
                result.status = 2;
                result.message = L["SaveFailMsg"];
                return result;
            }

            List<BDVender> toUpdate = new List<BDVender>();
            foreach (BDVenderParamDto item in request)
            {
                if (string.IsNullOrEmpty(item?.Id))
                {
                    continue;
                }
                BDVender vendor = await _iBDVenderRepository.FindAsync(x => x.Id.ToString() == item.Id);
                if (vendor != null)
                {
                    vendor.PassInvalid = item.PassInvalid;
                    vendor.mdate = System.DateTime.Now;
                    vendor.muser = userId;
                    toUpdate.Add(vendor);
                }
            }

            if (toUpdate.Count > 0)
            {
                await _iBDVenderRepository.UpdateManyAsync(toUpdate);
            }

            result.status = 1;
            result.message = L["SaveSuccessMsg"];
            return result;
        }

        public async Task<Result<List<BDVenderParamDto>>> Download(Request<BDVenderParamDto> request)
        {
            request ??= new Request<BDVenderParamDto>();
            request.data ??= new BDVenderParamDto();

            List<BDVender> ls = await QueryVendersAsync(request.data);
            List<BDVenderParamDto> res = _iObjectMapper.Map<IList<BDVender>, IList<BDVenderParamDto>>(ls).ToList();
            res = await PrepareVendorListAsync(res, request.data.InvalidStatus);
            Result<List<BDVenderParamDto>> result = new Result<List<BDVenderParamDto>>()
            {
                data = res,
                total = res.Count
            };
            return result;
        }

        /// <summary>
        /// 查找所有供应商unify_code和vender_name信息
        /// </summary>
        public async Task<Result<List<BDVenderParamDto>>> GetAllVendors()
        {
            List<BDVender> ls = (await _iBDVenderRepository.WithDetailsAsync()).
                                 OrderBy(e => e.VenderName)
                                 .ToList();
            List<BDVenderParamDto> res = _iObjectMapper.Map<IList<BDVender>, IList<BDVenderParamDto>>(ls).ToList();
            Result<List<BDVenderParamDto>> result = new Result<List<BDVenderParamDto>>()
            {
                data = res,
                total = res.Count
            };
            return result;
        }

        public async Task<Result<BDVenderParamDto>> QuerVendorDetail(string vendorNo) 
        {
            BDVender vendorDetail = (await _iBDVenderRepository.WithDetailsAsync()).Where( w => w.VenderCode == vendorNo).FirstOrDefault();

            if (vendorDetail == null)
            {
                return new Result<BDVenderParamDto>
                {
                    status = 2,
                };
            }

            BDVenderParamDto vendorDetailDto = _iObjectMapper.Map<BDVender, BDVenderParamDto>(vendorDetail);
            return new Result<BDVenderParamDto>
            {
                data = vendorDetailDto,
                status = 1,
            };

        }

        /// <summary>
        /// 依查詢條件篩選供應商清單。
        /// </summary>
        private async Task<List<BDVender>> QueryVendersAsync(BDVenderParamDto filter)
        {
            filter ??= new BDVenderParamDto();

            return (await _iBDVenderRepository.WithDetailsAsync())
                .WhereIf(!string.IsNullOrEmpty(filter.UnifyCode), e => e.UnifyCode.Contains(filter.UnifyCode))
                .WhereIf(!string.IsNullOrEmpty(filter.VenderCode), e => e.VenderCode.Contains(filter.VenderCode))
                .WhereIf(!string.IsNullOrEmpty(filter.VenderName), e => e.VenderName.Contains(filter.VenderName))
                .ToList();
        }

        /// <summary>
        /// 比對登記狀態、依條件篩選並排序。
        /// </summary>
        private async Task<List<BDVenderParamDto>> PrepareVendorListAsync(List<BDVenderParamDto> vendors, string invalidStatus)
        {
            await EnrichInvalidStatusAsync(vendors);
            vendors = FilterByInvalidStatus(vendors, invalidStatus);
            return vendors
                .OrderByDescending(GetInvalidSortWeight)
                .ThenBy(v => v.VenderCode)
                .ToList();
        }

        /// <summary>
        /// 依有效性條件篩選：有效、無效、跳過。
        /// </summary>
        private static List<BDVenderParamDto> FilterByInvalidStatus(List<BDVenderParamDto> vendors, string invalidStatus)
        {
            if (string.IsNullOrEmpty(invalidStatus))
            {
                return vendors;
            }

            if (invalidStatus == InvalidStatusValid)
            {
                return vendors.Where(v => !v.IsInvalid).ToList();
            }

            if (invalidStatus == InvalidStatusInvalid)
            {
                return vendors.Where(v => v.IsInvalid && !v.PassInvalid).ToList();
            }

            if (invalidStatus == InvalidStatusSkip)
            {
                return vendors.Where(v => v.IsInvalid && v.PassInvalid).ToList();
            }

            return vendors;
        }

        /// <summary>
        /// 比對供應商統一編號登記狀態（僅查詢結果內的統一編號）。
        /// </summary>
        private async Task EnrichInvalidStatusAsync(List<BDVenderParamDto> vendors)
        {
            if (vendors == null || vendors.Count == 0)
            {
                return;
            }

            List<string> unifyCodes = vendors
                .Select(v => v.UnifyCode)
                .Where(code => !string.IsNullOrEmpty(code))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            HashSet<string> registeredUnifiedNos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (unifyCodes.Count > 0)
            {
                IQueryable<CorporateRegistration> query = await _iCorporateRegistrationRepository.WithDetailsAsync();
                List<string> registered = await query
                    .Where(x => unifyCodes.Contains(x.unifiedNo))
                    .Select(x => x.unifiedNo)
                    .ToListAsync();
                registeredUnifiedNos = registered.ToHashSet(StringComparer.OrdinalIgnoreCase);
            }

            foreach (BDVenderParamDto vendor in vendors)
            {
                vendor.IsInvalid = string.IsNullOrEmpty(vendor.UnifyCode)
                    || !registeredUnifiedNos.Contains(vendor.UnifyCode);
            }
        }

        /// <summary>
        /// 無效狀態排序權重：無效(2) &gt; 跳過(1) &gt; 有效(0)。
        /// </summary>
        private static int GetInvalidSortWeight(BDVenderParamDto vendor)
        {
            if (!vendor.IsInvalid)
            {
                return 0;
            }
            if (vendor.PassInvalid)
            {
                return 1;
            }
            return 2;
        }
        
    }
}
