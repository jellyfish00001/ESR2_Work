﻿using ERS.DTO.AppConfig;
using ERS.DTO.VcfCode;
using ERS.Entities;
using ERS.IRepositories;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    public class VCFCodeService : ApplicationService, IVCFCodeService
    {

        private IAppConfigNewService _appConfigNewService;
        private IVCFCodeRepository _VCFCodeRepository;
        public VCFCodeService(
            IAppConfigNewService appConfigNewService,
            IVCFCodeRepository vcfCodeRepository

        )
        {
            _appConfigNewService = appConfigNewService;
            _VCFCodeRepository = vcfCodeRepository;
        }

        // 公司使用英里
        public async Task<bool> VcfCodeIsExit(string company, string payeeId)
        {

            string vatNum = "EM_" + payeeId;
            VCFCode vendorInfo = (await _VCFCodeRepository.WithDetailsAsync()).Where(w => w.VatNumber == vatNum).FirstOrDefault();

            if (vendorInfo != null)
            {
                return true; 
            }

            // 如果 value 為空或者未找到匹配結果，返回 false
            return false;
        }
    }
}
