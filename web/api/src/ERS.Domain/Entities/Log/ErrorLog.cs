using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("error_log")]
    public class ErrorLog : SuperBaseEntity
    {
        [StringLength(50)]
        [Column("name")]
        [Comment("请求人")]
        public string Name { get; set; }

        [StringLength(200)]
        [Column("api_path")]
        [Comment("API 路径")]
        public string ApiPath { get; set; }

        [Column("error_msg", TypeName = "text")]
        [Comment("错误信息")]
        public string ErrorMsg { get; set; }

        [Column("stack_trace", TypeName = "text")]
        [Comment("堆栈跟踪")]
        public string StackTrace { get; set; }

        [Column("request_content", TypeName = "text")]
        [Comment("请求体内容")]
        public string RequestContent { get; set; }
    }
}
