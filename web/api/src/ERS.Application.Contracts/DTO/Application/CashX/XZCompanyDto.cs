namespace ERS.DTO.Application.CashX
{
    public class XZCompanyDto
    {
        /// <summary>
        /// 公司名稱
        /// </summary> <summary>
        public string company { get; set; }
        /// <summary>
        /// 公司代碼
        /// </summary>
        public string companyCode { get; set; }
        /// <summary>
        /// 公司類別
        /// </summary>
        /// <value></value>
        public string companyCategory { get; set; }
        /// <summary>
        /// 公司所在區域
        /// </summary>
        /// <value></value>
        public string area { get; set; }
    }
}