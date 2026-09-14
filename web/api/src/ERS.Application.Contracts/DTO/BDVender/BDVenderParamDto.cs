namespace ERS.DTO.BDVender
{

    public class BDVenderParamDto
    {
        public string Id { get; set; }
        /// <summary>
        /// 供应商名称
        /// </summary>
        public string VenderName { get; set; }
        /// <summary>
        /// 供应商编号
        /// </summary>
        public string VenderCode { get; set; }
        /// <summary>
        /// 统一编号
        /// </summary>
        public string UnifyCode { get; set; }
        /// <summary>
        /// 供应商税号
        /// </summary>
        public string VendorTax { get; set; }

        /// <summary>
        /// 跳過無效提示（bd_vender.pass_invalid）
        /// </summary>
        public bool PassInvalid { get; set; }

        /// <summary>
        /// 統一編號是否未登記於 corporate_registration（僅供列表顯示）
        /// </summary>
        public bool IsInvalid { get; set; }

        /// <summary>
        /// 有效性篩選：valid=有效、invalid=無效、skip=跳過；空值不篩選
        /// </summary>
        public string InvalidStatus { get; set; }
    }
}