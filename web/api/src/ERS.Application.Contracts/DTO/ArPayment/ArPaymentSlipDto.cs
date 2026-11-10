using ERS.DTO.BDCompanyCategory;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace ERS.DTO.ArPayment
{
    public class ArPaymentSlipDto
    {
        public ArPaymentHeadDto head { get; set; } = new ArPaymentHeadDto();
        public List<ArPaymentDetailDto> details { get; set; } = new List<ArPaymentDetailDto>();
        public List<ArPaymentFileDto> files { get; set; } = new List<ArPaymentFileDto>();
        public List<ArPaymentProjectDto> projects {get; set; } = new List<ArPaymentProjectDto>();
        public ArPaymentOptionDto option { get; set; }
        public IFormFile[] uploadedFiles { get; set; } = new IFormFile[] { };
    }

    public class ArPaymentSlipOptionsDto
    {
        public List<BDCompanyCategoryParamDto> companies { get; set; } = new List<BDCompanyCategoryParamDto>();
        public List<ArPaymentOptionDto> paymentOptions { get; set; } = new List<ArPaymentOptionDto>();

        /// <summary>
        /// TW 富邦銀行代碼（appsettings Fubon:BankCode）
        /// </summary>
        public string fubon_bank_code { get; set; }

        /// <summary>
        /// TW 富邦銀行名稱（appsettings Fubon:BankName）
        /// </summary>
        public string fubon_bank_name { get; set; }
    }

    public class ArPaymentOptionDto
    {
        public string code { get; set; }
        public string name { get; set; }
        public string company { get; set; }
        public string paymentTypeCode { get; set; }
        public string paymentTypeNameZhcn { get; set; }
        public string paymentTypeNameZhtw { get; set; }
        public string paymentTypeNameEn { get; set; }
        public string paymentTypeNameEs { get; set; }
        public string module { get; set; }
        public string customerCode { get; set; }
        public string costCenter { get; set; }
        public string sop_path_url { get; set; }
        public string tax_gl_account { get; set; }
        public decimal? tax_rate { get; set; }
        public string comments { get; set; }
    }
}
