using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.UberFare
{
    /// <summary>
    /// Witravel 更新 Uber 行程方案請求資料
    /// </summary>
    public class UberWitravelDto
    {
        /// <summary>
        /// Uber 行程編號（Trip ID），對應 Uber 日結行程資料
        /// </summary>
        [Required(ErrorMessage = "TripId不可為空")]
        public string TripId { get; set; }

        /// <summary>
        /// 方案名稱，須為系統定義的 Uber 方案之一（可由 GET /api/Uber/getProgramList 取得），例如：一般車資、夜間加班
        /// </summary>
        [Required(ErrorMessage = "方案不可為空")]
        public string Program { get; set; }

        /// <summary>
        /// 申請人工號，將記錄為此筆資料的修改人
        /// </summary>
        [Required(ErrorMessage = "申請人工號不可為空")]
        public string userid { get; set; }
    }
}
