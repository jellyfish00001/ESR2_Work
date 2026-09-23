
namespace ERS.DTO.BDInvoiceFolder
{
    [IgnoreTimeZoneConvert]
    public class ConsecutiveInvoiceNo
    {
        /// <summary>
        /// 發票號碼
        /// </summary>
        /// <value></value>
        public string invno { get; set; }

        /// <summary>
        /// projectCode
        /// </summary>
        /// <value></value>
        public string projectCode { get; set; }

        /// <summary>
        /// 费用归属部门
        /// </summary>
        /// <value></value>
        public string deptid { get; set; }//费用归属部门

        /// <summary>
        /// 费用类别
        /// </summary>
        /// <value></value>
        public string expcode { get; set; }//费用类别

        /// <summary>
        ///表单类型
        /// </summary>
        /// <value></value>
        public string formcode { get; set; }//表单类型
        /// <summary>
        ///公司
        /// </summary>
        /// <value></value>
        public string company { get; set; }//公司

    }
}

