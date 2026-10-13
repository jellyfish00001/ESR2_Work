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
        public IFormFile[] uploadedFiles { get; set; } = new IFormFile[] { };
    }

    public class ArPaymentSlipOptionsDto
    {
        public List<BDCompanyCategoryParamDto> companies { get; set; } = new List<BDCompanyCategoryParamDto>();
        public List<ArPaymentOptionDto> paymentOptions { get; set; } = new List<ArPaymentOptionDto>();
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
    }
}
