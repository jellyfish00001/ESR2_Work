using ERS.DTO;
using ERS.DTO.ArSysBarcode;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    /// <summary>
    /// 手機條碼主檔
    /// </summary>
    public class ArSysBarcodeService : ApplicationService, IArSysBarcodeService
    {
        private readonly IArSysBarcodeDomainService _ArSysBarcodeDomainService;

        public ArSysBarcodeService(IArSysBarcodeDomainService ArSysBarcodeDomainService)
        {
            _ArSysBarcodeDomainService = ArSysBarcodeDomainService;
        }

        /// <summary>
        /// 查詢登入者手機條碼
        /// </summary>
        public async Task<Result<ArSysBarcodeDto>> GetMine(string emplid)
        {
            return await _ArSysBarcodeDomainService.GetMine(emplid);
        }

        /// <summary>
        /// 根據工號查詢手機條碼列表
        /// </summary>
        public async Task<Result<List<ArSysBarcodeDto>>> GetByEmplid(string emplid)
        {
            return await _ArSysBarcodeDomainService.GetByEmplid(emplid);
        }

        /// <summary>
        /// 愛心碼下拉
        /// </summary>
        public async Task<Result<List<ArSysCharityOptionDto>>> GetCharities()
        {
            return await _ArSysBarcodeDomainService.GetCharities();
        }

        /// <summary>
        /// 儲存登入者手機條碼
        /// </summary>
        public async Task<Result<string>> Save(ArSysBarcodeSaveDto request, string userId)
        {
            return await _ArSysBarcodeDomainService.Save(request, userId);
        }

        /// <summary>
        /// 大量上傳
        /// </summary>
        public async Task<Result<string>> BatchUpload(IFormFile excelFile, string userId)
        {
            return await _ArSysBarcodeDomainService.BatchUpload(excelFile, userId);
        }
    }
}
