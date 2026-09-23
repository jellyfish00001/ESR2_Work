using Spire.Additions.Xps.Schema;
using System;
using System.Collections.Generic;
using System.IO;

namespace ERS.Model
{
    public class MailParam
    {
        public string company { get; set; }
        public string rno { get; set; }//申请单号，传票号，付款批次号

        public string formcode { get; set; }
        public string cuser { get; set; } //申请人
        public string cdate { get; set; } //申请日期
        public string subject { get; set; }
        public string remark { get; set; } //签核意见
        public string signUser { get; set; }//当前签核人
        public string NextSign { get; set; }//下一关签核人
        public string signTable { get; set; }
        public bool finishToSign { get; set; } = false;//单据是否签核完成，默认false
        public Stream file { get; set; }
        public string fileName { get; set; }

        public int mailType { get; set; }//如果是1，入账待签核页面 否则默认待签核页面

        /// <summary>
        /// mailtemple.module（空白視為 AP）
        /// </summary>
        public string module { get; set; }

        /// <summary>
        /// 多附件（虛擬帳號 QR 等）
        /// </summary>
        public List<MailFile> files { get; set; }

        public List<resignedEmplids> resignedEmplidsList { get; set; }  // 離職人員清單
    }

    /// <summary>
    /// 郵件附件
    /// </summary>
    public class MailFile
    {
        public Stream file { get; set; }
        public string fileName { get; set; }
    }

    public class resignedEmplids
    { 
        public string emplid { get; set; }
        public string name { get; set; }
        public string stepname { get; set; }
        public DateTime? termination_dt { get; set; }
    }
}
