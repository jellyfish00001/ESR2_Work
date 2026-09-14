using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("maillog")]
    public class MailLog : BaseEntity
    {
        [StringLength(20)]
        public string formcode { get; set; }
        //收件人
        [StringLength(800)]
        public string emplid { get; set; }
        //收件人邮箱地址
        [StringLength(800)]
        public string emailAddress { get; set; }
        //邮件发送状态：成功、失败
        [StringLength(50)]
        public string status { get; set; }
        //邮件发送主旨
        [StringLength(800)]
        public string mail { get; set; }
        //单号
        [StringLength(800)]
        public string rno { get; set; }
        //记录接口抛出异常信息
        [Column(TypeName = "text")]
        public string exception { get; set; }
        //记录发送的邮件内容
        [Column(TypeName = "text")]
        public string mailContent { get; set; }
        //备注
        [StringLength(800)]
        public string remark { get; set; }
    }
}
