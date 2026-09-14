using System;

namespace ERS.DTO.PubAirflowBarcode
{
    /// <summary>
    /// 載具條碼拋送 Airflow Dto
    /// </summary>
    public class PubAirflowBarcodeDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 員工代號（來自 ar_sys_barcode.emplid）
        /// </summary>
        public string emplid { get; set; }

        /// <summary>
        /// 員工姓名
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 部門代號
        /// </summary>
        public string deptid { get; set; }

        /// <summary>
        /// 載具條碼（來自 ar_sys_barcode.barcode_id）
        /// </summary>
        public string barcodeid { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public string cuser { get; set; }

        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime? mdate { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string muser { get; set; }
    }
}
