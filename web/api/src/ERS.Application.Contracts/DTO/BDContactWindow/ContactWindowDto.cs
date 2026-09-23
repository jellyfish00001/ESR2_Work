using System;
using System.Collections.Generic;
namespace ERS.DTO.BDContactWindow
{
    /// <summary>
    /// 查詢結果Dto
    /// </summary>
    public class ContactWindowDto
    {
        /// <summary>
        /// id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 角色
        /// </summary>
        public string rolekey { get; set; }

        /// <summary>
        /// 工號
        /// </summary>
        public string emplid { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 英文姓名
        /// </summary>
        public string name_a { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 信箱
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 模組
        /// </summary>
        public string module { get; set; }

        public List<string> companyList { get; set; }
    }
}