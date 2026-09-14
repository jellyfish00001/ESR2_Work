using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities;
[Table("mcp_form_status")]
public class McpFormStatus : SuperBaseEntity
{
    [Required]
    [StringLength(20)]
    [Comment("MCP 回傳唯一ID")]
    public string messageid { get; set; }

    [StringLength(20)]
    public string formid { get; set; }

    [StringLength(20)]
    public string userid { get; set; }

    [StringLength(20)]
    public string status { get; set; }

    [StringLength(20)]
    public string result { get; set; }
}
